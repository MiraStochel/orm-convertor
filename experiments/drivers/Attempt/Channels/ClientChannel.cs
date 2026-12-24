using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>What a client printed: its closing result, and the other events where it printed a stream of them.</summary>
internal sealed class ClientOutput
{
    public JsonObject? Result { get; private init; }

    public List<JsonObject> Events { get; } = [];

    public static ClientOutput Parse(string stdout)
    {
        var events = new List<JsonObject>();
        switch (Json.TryParse(stdout.Trim()))
        {
            case JsonObject single:
                events.Add(single);
                break;
            case JsonArray array:
                events.AddRange(array.OfType<JsonObject>());
                break;
            default:
                foreach (var line in stdout.Split('\n'))
                {
                    if (line.Trim().Length > 0 && Json.TryParse(line.Trim()) is JsonObject item)
                    {
                        events.Add(item);
                    }
                }

                break;
        }

        var result = events.LastOrDefault(item => Json.Str(item, "type") == "result")
            ?? (events.Count == 1 && events[0]["result"] is not null ? events[0] : null);
        var output = new ClientOutput { Result = result };
        output.Events.AddRange(events);
        return output;
    }

    /// <summary>The usage of the call: that of the closing result, or of the last assistant message where the client was stopped before its result.</summary>
    private JsonObject? UsageObject => Json.Obj(Result, "usage")
        ?? Events.Where(item => Json.Str(item, "type") == "assistant").Select(item => Json.Obj(Json.Obj(item, "message"), "usage")).LastOrDefault(usage => usage is not null);

    public long? Usage(string name) => Json.Long(UsageObject, name);

    public long? ThinkingTokens
    {
        get
        {
            var split = Json.Obj(UsageObject, "output_tokens_details");
            return Json.Long(split, "thinking_tokens") ?? Json.Long(split, "reasoning_tokens");
        }
    }

    /// <summary>
    /// Whether the model had begun its output: the client printed a message of the assistant, a
    /// streamed event or a count of thinking tokens. A call stopped at the time bound after that is
    /// a reply cut short, not a failure of the infrastructure.
    /// </summary>
    public bool OutputBegan => Events.Any(item => Json.Str(item, "type") is "assistant" or "stream_event"
        || (Json.Str(item, "type") == "system" && Json.Str(item, "subtype") == "thinking_tokens"));

    /// <summary>The text of the messages of the assistant the client printed before it was stopped.</summary>
    public string PartialText => TextOf(Events);

    /// <summary>The first words of the message by which the client asks the model to go on after a reply that reached the output cap.</summary>
    private const string ResumeOpening = "Output token limit hit";

    /// <summary>
    /// How many times the client asked the model to go on by itself, because a reply had reached the
    /// output cap. Claude Code prints each such message as an event of the type <c>user</c> marked
    /// <c>isSynthetic</c>, and names no stop reason of the reply before it.
    /// </summary>
    public int Resumes => Events.Count(IsResume);

    /// <summary>The text of the reply that reached the output cap: what the assistant wrote before the client first asked it to go on.</summary>
    public string CappedText => TextOf(Events.TakeWhile(item => !IsResume(item)));

    private static bool IsResume(JsonObject item) => Json.Str(item, "type") == "user" && Json.Bool(item, "isSynthetic") == true
        && (Json.Arr(Json.Obj(item, "message"), "content") ?? []).Any(block => Json.Str(block, "text")?.TrimStart().StartsWith(ResumeOpening, StringComparison.Ordinal) == true);

    private static string TextOf(IEnumerable<JsonObject> events) => string.Concat(events
        .Where(item => Json.Str(item, "type") == "assistant")
        .SelectMany(item => Json.Arr(Json.Obj(item, "message"), "content") ?? [])
        .Where(block => Json.Str(block, "type") == "text")
        .Select(block => Json.Str(block, "text")));

    /// <summary>
    /// Every utilization of a usage window the output states, as the name of the window and a share.
    /// <c>Other</c> marks a window the client lists under <c>others</c>: a scope the request of this
    /// call did not draw on, such as the weekly window of another model.
    /// </summary>
    public List<(string Window, decimal Share, bool Other)> Utilizations()
    {
        var found = new List<(string, decimal, bool)>();
        foreach (var item in Events)
        {
            Walk(item, string.Empty, false, found);
        }

        return found;
    }

    private static void Walk(JsonNode? node, string name, bool other, List<(string, decimal, bool)> found)
    {
        switch (node)
        {
            case JsonObject item:
                if (Json.Decimal(item, "utilization") is { } share)
                {
                    // An event states the share of the window it is about beside the name of that window.
                    var window = Json.Str(item, "rateLimitType") ?? name;
                    found.RemoveAll(entry => entry.Item1 == window);
                    found.Add((window, share, other));
                }

                foreach (var (key, value) in item)
                {
                    Walk(value, key, other || key == "others", found);
                }

                break;
            case JsonArray array:
                foreach (var child in array)
                {
                    Walk(child, name, other, found);
                }

                break;
        }
    }
}

/// <summary>
/// The protocol <c>client</c>: one non-interactive call of a vendor's command-line client per
/// attempt, with the prompt on its standard input, in an empty folder outside any repository. The
/// producer file describes the call. With the capture on, every request of the client passes a
/// proxy of the driver and the attempt counts only when the capture check accepts it.
/// </summary>
internal sealed class ClientChannel(Producer producer) : IChannel
{
    private string command = string.Empty;
    private string workingDirectory = string.Empty;
    private string frontend = string.Empty;
    private bool measureContext;
    private TextWriter output = TextWriter.Null;

    public bool SendsPrompt => true;

    public double PauseSeconds => (double)(producer.ExtraDecimal("pauseSecondsBetweenAttempts") ?? 0m);

    public int? StopAfterAttempts => producer.ExtraLong("stopAfterAttempts") is > 0 and var count ? (int)count : null;

    private bool Capture => producer.ExtraBool("capture");

    private TimeSpan Limit => TimeSpan.FromSeconds((double)(producer.ExtraDecimal("timeoutSeconds") ?? 7200m));

    public async Task PrepareAsync(RunFolder run, MakeOptions options, TextWriter output, CancellationToken cancellation)
    {
        this.output = output;
        measureContext = options.MeasureContext;
        if (measureContext && !Capture)
        {
            throw new DriverException($"{producer.File}: --measure-context needs \"capture\": true in \"extra\".");
        }

        CheckSettings();
        command = ResolveCommand(producer.ExtraString("command") ?? throw new DriverException($"{producer.File}: \"extra.command\" is missing."));
        workingDirectory = Path.GetFullPath(WorkingDirectory(producer));
        CheckWorkingDirectory();

        // The client is asked for its version once per run. The answer names the frontend of every attempt.
        var versionArguments = producer.Extra["versionArgs"] is JsonArray ? Json.Strings(producer.Extra, "versionArgs") : ["--version"];
        var (exit, stdout, stderr, _) = await RunAsync(versionArguments, null, null, TimeSpan.FromSeconds(120), cancellation);
        var version = stdout.Split('\n').Select(line => line.Trim()).FirstOrDefault(line => line.Length > 0);
        if (exit != 0 || version is null)
        {
            throw new DriverException($"{command} {string.Join(' ', versionArguments)} gave no version (exit code {exit}): {Text.OneLine(stderr.Length > 0 ? stderr : stdout, 200)}");
        }

        frontend = $"{Path.GetFileNameWithoutExtension(command)} {Text.OneLine(version, 80)}";
        CheckWorkingDirectory();
    }

    /// <summary>The producer file names the command, its arguments and one way to the working directory. Their values are checked at the start of a call.</summary>
    public void CheckSettings()
    {
        if (producer.ExtraString("command") is null)
        {
            throw new DriverException($"{producer.File}: \"extra.command\" is missing.");
        }

        if (producer.Extra["args"] is not JsonArray)
        {
            throw new DriverException($"{producer.File}: \"extra.args\" is missing. It is the array of the arguments of every call.");
        }

        var literal = producer.ExtraString("workingDirectory");
        var variable = producer.ExtraString("workingDirectoryVariable");
        if ((literal is null) == (variable is null))
        {
            throw new DriverException($"{producer.File}: \"extra\" names one of \"workingDirectory\" and \"workingDirectoryVariable\".");
        }
    }

    /// <summary>
    /// The folder the client runs in: <c>extra.workingDirectory</c>, or the value of the environment
    /// variable <c>extra.workingDirectoryVariable</c> names, so that a producer file in git carries no
    /// path of a user's machine. Exactly one of the two.
    /// </summary>
    internal static string WorkingDirectory(Producer producer)
    {
        var literal = producer.ExtraString("workingDirectory");
        var variable = producer.ExtraString("workingDirectoryVariable");
        if (literal is not null && variable is not null)
        {
            throw new DriverException($"{producer.File}: \"extra\" names both \"workingDirectory\" and \"workingDirectoryVariable\". It names one of them.");
        }

        if (variable is not null)
        {
            return Environment.GetEnvironmentVariable(variable) is { Length: > 0 } value
                ? value.Trim()
                : throw new DriverException($"The environment variable {variable}, named by {producer.File} as the working directory of the client, is not set.");
        }

        return literal ?? throw new DriverException($"{producer.File}: \"extra.workingDirectory\" or \"extra.workingDirectoryVariable\" is missing.");
    }

    /// <summary>
    /// The folder the client runs in exists and is empty, and neither it nor a folder above it holds
    /// a <c>.git</c> or an instruction file a client reads on its own: a Markdown file
    /// whose name begins with the name of the client in capitals, <c>AGENTS.md</c>, or a name of
    /// <c>extra.instructionFiles</c>.
    /// </summary>
    public void CheckWorkingDirectory()
    {
        if (!Directory.Exists(workingDirectory))
        {
            throw new DriverException($"The working directory of {producer.File}, {workingDirectory}, does not exist.");
        }

        if (Directory.EnumerateFileSystemEntries(workingDirectory).FirstOrDefault() is { } entry)
        {
            throw new DriverException($"The working directory {workingDirectory} is not empty (it holds {Path.GetFileName(entry)}). The client runs in an empty folder.");
        }

        // A client reads an instruction file named after itself in capitals: every Markdown file whose name begins so counts.
        var client = Path.GetFileNameWithoutExtension(command).ToUpperInvariant();
        var comparison = OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        var names = new List<string> { ".git", "AGENTS.md" };
        names.AddRange(Json.Strings(producer.Extra, "instructionFiles"));
        for (var directory = new DirectoryInfo(workingDirectory); directory is not null; directory = directory.Parent)
        {
            var found = names.Select(name => Path.Combine(directory.FullName, name)).FirstOrDefault(path => File.Exists(path) || Directory.Exists(path));
            try
            {
                found ??= directory.EnumerateFiles("*.md").Select(file => file.Name).Where(name => name.StartsWith(client, comparison)).Select(name => Path.Combine(directory.FullName, name)).FirstOrDefault();
            }
            catch (Exception e) when (e is UnauthorizedAccessException or IOException)
            {
                // A folder above that cannot be listed: the names given outright were still checked.
            }

            if (found is not null)
            {
                throw new DriverException($"{found} stands at or above the working directory {workingDirectory}. The client runs outside any repository and reads no instruction file.");
            }
        }
    }

    public async Task<AttemptOutcome> MakeAsync(AttemptRequest request, CancellationToken cancellation)
    {
        CheckWorkingDirectory();

        var arguments = Json.Strings(producer.Extra, "args").Select(Fill).ToList();
        await using var proxy = Capture
            ? await CaptureProxy.StartAsync(new Uri(producer.ExtraString("upstream") ?? AnthropicChannel.DefaultUrl))
            : null;

        var outcome = new AttemptOutcome { Frontend = frontend, Version = producer.Version, StartedUtc = DateTime.UtcNow };
        var (exit, stdout, stderr, elapsed) = await RunAsync(arguments, request.PromptBytes, proxy?.Address, Limit, cancellation);
        outcome.Seconds = elapsed.TotalSeconds;

        request.Transcript("client.stdout.txt", stdout);
        if (stderr.Length > 0)
        {
            request.Transcript("client.stderr.txt", stderr);
        }

        var requests = proxy?.Requests ?? [];
        if (proxy is not null)
        {
            // The capture carries account data: it is written under work/ and nowhere else.
            request.Run.WriteWork("captures", $"{request.Attempt}.json", CaptureProxy.Document(request.Attempt, requests).ToJsonString(Json.Indented) + "\n");
        }

        var parsed = ClientOutput.Parse(stdout);
        Usage(parsed, outcome);

        // Failed: no reply, for a cause of the infrastructure. A call the time bound stopped after
        // the output began is a reply cut short: truncated, with the text received.
        // So is a reply that reached the output cap where the client then asked the model to go on:
        // the reply is the text up to the cap, as over an API, whatever became of the further request.
        var cut = false;
        var resumes = parsed.Resumes;
        if (resumes > 0)
        {
            cut = true;
        }
        else if (exit is null)
        {
            if (!parsed.OutputBegan)
            {
                return outcome.Fail($"cause: no output within the time bound; the client printed nothing of a reply within {Limit.TotalSeconds:0} s and was stopped");
            }

            cut = true;
        }
        else if (exit != 0)
        {
            return outcome.Fail($"cause: the client process; it ended with exit code {exit}: {Text.OneLine(Tail(stderr.Length > 0 ? stderr : stdout), 300)}");
        }
        else if (parsed.Result is null)
        {
            return outcome.Fail($"cause: the client process; it printed no result: {Text.OneLine(Tail(stdout.Length > 0 ? stdout : stderr), 300)}");
        }

        string? text;
        if (resumes > 0)
        {
            text = parsed.CappedText;
            outcome.Status = AttemptOutcome.Truncated;
            outcome.Notes.Add($"cut at the output cap: the reply is the text up to it; the client then asked the model to go on ({resumes} further requests), which is left out of the reply; seconds, tokens and cost are of the whole call"
                + (exit == 0 && parsed.Result is not null ? string.Empty : ", which did not end well, so its tokens are not complete"));
        }
        else if (cut)
        {
            text = parsed.PartialText;
            outcome.Status = AttemptOutcome.Truncated;
            outcome.Notes.Add($"cut by the time bound of {Limit.TotalSeconds:0} s after the output began: the reply is the text received");
        }
        else
        {
            text = Json.Str(parsed.Result, "result");
            if (Json.Bool(parsed.Result, "is_error") == true)
            {
                var status = Json.Str(parsed.Result, "api_error_status") is { Length: > 0 } code ? $", API status {code}" : string.Empty;
                return outcome.Fail($"cause: the client reported an error ({Json.Str(parsed.Result, "subtype") ?? "?"}{status}): {Text.OneLine(text, 300)}");
            }
        }

        outcome.Reply = text ?? string.Empty;
        var problems = new List<string>();
        if (Json.Long(parsed.Result, "num_turns") is { } turns && turns != 1 + resumes)
        {
            problems.Add(resumes == 0 ? $"the call took {turns} turns, not one" : $"the call took {turns} turns, not one and {resumes} after the output cap");
        }

        var promptText = request.PromptText;
        if (proxy is null)
        {
            outcome.Notes.Add("unverified context");
        }
        else
        {
            var check = new CaptureCheck(workingDirectory, Measured(), Json.Strings(producer.Extra, "volatilePatterns"));
            var finding = check.Evaluate(requests, promptText, judgeContext: !measureContext, CaptureExpectation.Of(producer), resumes);
            outcome.Model = finding.Model ?? outcome.Model;
            problems.AddRange(finding.Problems);
            var size = $"{finding.Context.Count} context blocks, {finding.Context.Sum(block => block.Characters)} characters";
            if (measureContext)
            {
                PrintContext(request, finding);
                problems.Add($"control request: the context was measured, not judged ({size})");
            }
            else if (finding.Problems.Count == 0)
            {
                outcome.Notes.Add($"capture accepted: {(resumes == 0 ? "1 request" : $"the first of {finding.ModelRequests} requests")}, {size}" + (finding.OtherRequests > 0 ? $", {finding.OtherRequests} other requests ({string.Join(", ", finding.Others)}; none to the model)" : string.Empty));
            }
        }

        if (!cut && Json.Str(parsed.Result, "stop_reason") is { } stop)
        {
            if (stop == "max_tokens")
            {
                outcome.Status = AttemptOutcome.Truncated;
            }
            else if (stop is not ("end_turn" or "stop_sequence"))
            {
                outcome.Notes.Add($"stop_reason={stop}");
            }
        }

        foreach (var (window, share, other) in parsed.Utilizations())
        {
            outcome.Notes.Add($"window {window}{(other ? " (not of this call)" : string.Empty)}: {(share * 100).ToString("0.##", CultureInfo.InvariantCulture)} % used");

            // The bound of the window by its name, where the file states one, else the bound of every window.
            var stopAt = Json.Decimal(producer.Extra["stopAtUtilizationOf"], window) ?? producer.ExtraDecimal("stopAtUtilization");
            if (!other && stopAt is { } bound && share >= bound)
            {
                outcome.StopRun = $"the usage window {window} is at {(share * 100).ToString("0.##", CultureInfo.InvariantCulture)} %, the bound is {(bound * 100).ToString("0.##", CultureInfo.InvariantCulture)} %";
            }
        }

        return problems.Count > 0 ? outcome.Refuse(string.Join("; ", problems)) : outcome;
    }

    /// <summary>
    /// Tokens as the client reported them, and the cost computed from them by the price list of the
    /// producer as for the channel <c>api</c>: every input token, those read from and written to a
    /// cache included, at the plain input price, without cache pricing. A subscription bills none, so
    /// this is the list-price equivalent. The figure the client reports itself (with its cache pricing)
    /// stands in the note as <c>client cost</c>.
    /// </summary>
    private void Usage(ClientOutput parsed, AttemptOutcome outcome)
    {
        if (parsed.Result is null && !parsed.OutputBegan)
        {
            return;
        }

        var plain = parsed.Usage("input_tokens");
        var read = parsed.Usage("cache_read_input_tokens");
        var written = parsed.Usage("cache_creation_input_tokens");
        outcome.TokensIn = plain is null ? null : plain + (read ?? 0) + (written ?? 0);
        outcome.TokensCacheRead = read;
        outcome.TokensCacheWrite = written;
        outcome.TokensOut = parsed.Usage("output_tokens");
        outcome.TokensReasoning = parsed.ThinkingTokens;

        var models = Json.Obj(parsed.Result, "modelUsage")?.Select(pair => pair.Key).ToList() ?? [];
        outcome.Model = models.Count == 1 ? models[0] : producer.Model;
        if (models.Count > 1)
        {
            outcome.Notes.Add($"the call used the models {string.Join(", ", models)}");
        }

        if (Cost.FromPrices(producer.Prices, outcome.TokensIn, outcome.TokensOut, outcome.TokensReasoning, reasoningInsideOutput: true) is { } computed)
        {
            outcome.CostUsd = computed;
            outcome.CostBasis = Cost.ListPrice;
        }

        if (Json.Decimal(parsed.Result, "total_cost_usd") is { } reported)
        {
            outcome.Notes.Add($"client cost {Text.Money(reported)}");
        }
    }

    private IEnumerable<string> Measured()
        => (producer.Extra["measuredContext"] as JsonArray ?? [])
            .Select(item => item is JsonValue value && value.TryGetValue<string>(out var hash) ? hash : Json.Str(item, "sha256"))
            .OfType<string>();

    private void PrintContext(AttemptRequest request, CaptureFinding finding)
    {
        var document = new JsonObject
        {
            ["attempt"] = request.Attempt,
            ["blocks"] = new JsonArray([.. finding.Context.Select(block => (JsonNode)new JsonObject
            {
                ["where"] = block.Where,
                ["characters"] = block.Characters,
                ["sha256"] = block.Sha256,
                ["normalized"] = block.Normalized,
            })]),
            ["measuredContext"] = new JsonArray([.. finding.Context.Select(block => block.Sha256).Distinct().Select(hash => (JsonNode)hash)]),
        };
        request.Run.WriteWork("captures", $"{request.Attempt}.context.json", document.ToJsonString(Json.Indented) + "\n");

        output.WriteLine($"measured context of {request.Attempt}: {finding.ModelRequests} requests to the model, {finding.Context.Count} blocks beside the prompt, {finding.Context.Sum(block => block.Characters)} characters");
        for (var i = 0; i < finding.Context.Count; i++)
        {
            var block = finding.Context[i];
            output.WriteLine($"--- block {i + 1}: {block.Where}, {block.Characters} characters, sha256 {block.Sha256}");
            output.WriteLine(block.Normalized);
        }

        output.WriteLine("--- for \"extra\" of the producer file:");
        output.WriteLine($"\"measuredContext\": {document["measuredContext"]!.ToJsonString(Json.Compact)}");
        foreach (var problem in finding.Problems)
        {
            output.WriteLine($"problem: {problem}");
        }
    }

    private string Fill(string text) => text
        .Replace("{model}", producer.Model ?? string.Empty, StringComparison.Ordinal)
        .Replace("{effort}", producer.Effort ?? string.Empty, StringComparison.Ordinal)
        .Replace("{maxTokens}", producer.MaxTokens?.ToString(CultureInfo.InvariantCulture) ?? string.Empty, StringComparison.Ordinal);

    private async Task<(int? Exit, string Stdout, string Stderr, TimeSpan Elapsed)> RunAsync(
        IReadOnlyList<string> arguments, byte[]? standardInput, string? captureAddress, TimeSpan limit, CancellationToken cancellation)
    {
        var start = new ProcessStartInfo(command)
        {
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = Text.Utf8,
            StandardOutputEncoding = Text.Utf8,
            StandardErrorEncoding = Text.Utf8,
        };

        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        PrepareEnvironment(start.Environment, captureAddress);

        // The clock of the attempt: around the client process, its start-up included.
        var watch = Stopwatch.StartNew();
        using var process = Process.Start(start) ?? throw new DriverException($"{command} did not start.");
        var stdout = process.StandardOutput.ReadToEndAsync(cancellation);
        var stderr = process.StandardError.ReadToEndAsync(cancellation);
        try
        {
            if (standardInput is not null)
            {
                await process.StandardInput.BaseStream.WriteAsync(standardInput, cancellation);
                await process.StandardInput.BaseStream.FlushAsync(cancellation);
            }

            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // The client closed its input before it read all of it. Its exit code and output say why.
        }

        using var timer = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        timer.CancelAfter(limit);
        int? exit;
        try
        {
            await process.WaitForExitAsync(timer.Token);
            exit = process.ExitCode;
        }
        catch (OperationCanceledException)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
            }

            cancellation.ThrowIfCancellationRequested();
            exit = null;
        }

        watch.Stop();

        // What a client printed before it was stopped is read too: it tells a reply cut short from no reply.
        var printed = await Drain(stdout);
        var errors = await Drain(stderr);
        return (exit, printed, errors, watch.Elapsed);

        static async Task<string> Drain(Task<string> reading)
        {
            try
            {
                return await reading.WaitAsync(TimeSpan.FromSeconds(30));
            }
            catch (Exception e) when (e is TimeoutException or OperationCanceledException or IOException)
            {
                return string.Empty;
            }
        }
    }

    /// <summary>The environment of the client: the driver's, without the names <c>unsetEnvironment</c> matches, with the variables of <c>environment</c>, and with the capture as the base address.</summary>
    private void PrepareEnvironment(IDictionary<string, string?> environment, string? captureAddress)
    {
        var keep = new HashSet<string>(Json.Strings(producer.Extra, "keepEnvironment"), StringComparer.OrdinalIgnoreCase);
        var unset = Json.Strings(producer.Extra, "unsetEnvironment")
            .Select(pattern => new Regex("^" + Regex.Escape(pattern).Replace("\\*", ".*", StringComparison.Ordinal) + "$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            .ToList();
        foreach (var name in environment.Keys.ToList())
        {
            if (!keep.Contains(name) && unset.Any(pattern => pattern.IsMatch(name)))
            {
                environment.Remove(name);
            }
        }

        if (Json.Obj(producer.Extra, "environment") is { } set)
        {
            foreach (var (name, value) in set)
            {
                environment[name] = Fill(value?.ToString() ?? string.Empty);
            }
        }

        if (captureAddress is not null)
        {
            environment[producer.ExtraString("baseUrlVariable") ?? "ANTHROPIC_BASE_URL"] = captureAddress;
        }
    }

    /// <summary>The executable behind a command name: the name as given where it holds a folder, the first match on PATH otherwise.</summary>
    private static string ResolveCommand(string name)
    {
        if (name.Contains('/') || name.Contains('\\'))
        {
            return Path.GetFullPath(name);
        }

        var extensions = OperatingSystem.IsWindows()
            ? (Environment.GetEnvironmentVariable("PATHEXT") ?? ".COM;.EXE;.BAT;.CMD").Split(';', StringSplitOptions.RemoveEmptyEntries)
            : [string.Empty];
        if (Path.HasExtension(name))
        {
            extensions = [string.Empty];
        }

        foreach (var directory in (Environment.GetEnvironmentVariable("PATH") ?? string.Empty).Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var extension in extensions)
            {
                var candidate = Path.Combine(directory.Trim('"'), name + extension);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        throw new DriverException($"The command {name} was not found on PATH.");
    }

    private static string Tail(string text) => text.Length > 400 ? "…" + text[^400..] : text;

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
