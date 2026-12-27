using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>
/// The protocol <c>orm-convertor-http</c>: the deterministic tool as a producer, over the HTTP API
/// of a running instance. For the variant <c>schema</c> the driver first puts the tables of the
/// cell into the database the instance reads its catalog from. For <c>no-schema</c> it calls an
/// instance that has no catalog database. A cell of the variant <c>few-shot</c>, <c>tools</c> or <c>docs</c> is one of
/// <c>schema</c> for the tool, which reads no prompt: the same request to the instance with the catalog. The conversion request is
/// timed: the first request of the cell, then repeated identical requests.
/// </summary>
internal sealed class ToolChannel(Producer producer) : IChannel
{
    public static readonly string[] TimingColumns = ["cell", "attempt", "firstMs", "warmMedianMs", "warmRuns", "catalogReadMs", "inputBytes", "coldMs"];

    private readonly HttpClient http = new(new SocketsHttpHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds((double)(producer.ExtraDecimal("timeoutSeconds") ?? 600m)),
    };

    public bool SendsPrompt => false;

    public bool ServesTools => true;

    /// <summary>The variants <c>few-shot</c>, <c>tools</c>, <c>docs</c> and <c>caution</c> are the variant <c>schema</c> for the tool, which has no tools to call and reads no prompt.</summary>
    private static bool AsSchema(Cell cell) => cell.Variant is "schema" or "few-shot" or "tools" or "docs" or "caution";

    /// <summary>
    /// <c>extra.wholeFiles</c>: whether the request asks for queries as whole files (<c>wholeFiles</c> of
    /// the conversion request, from the release 2.5.1). Left out for an older release: the field is then not sent.
    /// </summary>
    private bool WholeFiles => producer.Extra["wholeFiles"] switch
    {
        null => false,
        System.Text.Json.Nodes.JsonValue value when value.TryGetValue<bool>(out var whole) => whole,
        _ => throw new DriverException($"{producer.File}: \"extra.wholeFiles\" is true or false."),
    };

    private string Schema => producer.ExtraString("catalogSchema") ?? "exp";

    public Task PrepareAsync(RunFolder run, MakeOptions options, TextWriter output, CancellationToken cancellation)
    {
        _ = WholeFiles;
        CatalogDatabase.CheckSchemaName(Schema, producer.File);
        if (CatalogConnection() is { } connection)
        {
            CatalogDatabase.CheckConnection(connection, producer.File);
        }

        if (producer.Url is null && producer.ExtraString("urlNoSchema") is null)
        {
            throw new DriverException($"{producer.File}: neither \"url\" nor \"extra.urlNoSchema\" is given.");
        }

        return Task.CompletedTask;
    }

    public async Task<AttemptOutcome> MakeAsync(AttemptRequest request, CancellationToken cancellation)
    {
        var cell = request.Cell ?? throw new DriverException($"cells.tsv has no cell {request.CellId} (attempt {request.Attempt}).");
        var (inputFolder, input, source, units, inputBytes, mentioned) = Read(request.Run, cell);

        string url;
        string suffix;
        switch (cell.Variant)
        {
            case "schema" or "few-shot" or "tools" or "docs" or "caution":
                url = producer.Url ?? throw new DriverException($"{producer.File}: \"url\" is missing. The variants schema, few-shot, tools, docs and caution need an instance with a catalog database.");
                suffix = string.Empty;
                var connection = CatalogConnection()
                    ?? throw new DriverException($"{producer.File}: \"extra.catalogConnection\" is missing. The variants schema, few-shot, tools, docs and caution put the tables of the cell into that database.");
                var schemaFile = Path.GetFullPath(Path.Combine(inputFolder, Json.Str(input, "schema") ?? "schema.sql"));
                if (!File.Exists(schemaFile))
                {
                    throw new DriverException($"{schemaFile} does not exist (the schema of the input {cell.Input}).");
                }

                try
                {
                    await CatalogDatabase.ResetAsync(connection, Schema, File.ReadAllText(schemaFile), cancellation);
                }
                catch (Microsoft.Data.SqlClient.SqlException e)
                {
                    throw new DriverException($"The catalog database of {producer.File} could not take the tables of {cell.Input} ({Path.GetFileName(schemaFile)}): {Text.OneLine(e.Message, 300)}");
                }

                break;
            case "no-schema":
                url = producer.ExtraString("urlNoSchema")?.TrimEnd('/')
                    ?? throw new DriverException($"{producer.File}: \"extra.urlNoSchema\" is missing. The variant no-schema needs an instance without a catalog database.");
                suffix = "NoSchema";
                break;
            default:
                throw new DriverException($"The cell {cell.Id} has the variant \"{cell.Variant}\". The tool takes part in schema, no-schema, and few-shot, tools, docs and caution (as schema).");
        }

        var body = new JsonObject
        {
            ["sourceOrm"] = ToolApi.Framework(source),
            ["targetOrm"] = ToolApi.Framework(cell.Target),
            ["sources"] = units,
        };
        if (WholeFiles)
        {
            body["wholeFiles"] = true;
        }

        var bytes = Text.Utf8.GetBytes(body.ToJsonString(Json.Compact));
        request.Transcript("request.json", body.ToJsonString(Json.Indented) + "\n");
        var endpoint = new Uri(url + "/convert");

        var outcome = new AttemptOutcome { Frontend = Driver.Name, Model = producer.Model ?? "tool", Version = producer.Version, StartedUtc = DateTime.UtcNow };
        if (mentioned)
        {
            outcome.Notes.Add($"the input names a schema {Schema} beside the placeholder: the reply has the placeholder in both places");
        }

        var cold = false;
        if (request.Options.Cold)
        {
            cold = await RestartAsync(suffix, cancellation);
            outcome.Notes.Add(cold ? "cold: the instance was restarted before the first request" : "cold start is not configured for this variant");
            outcome.StartedUtc = DateTime.UtcNow;
        }

        var first = await SendAsync(endpoint, bytes, cancellation);
        outcome.Seconds = first.Milliseconds / 1000.0;
        if (Cost.FromMachine(producer.Machine, outcome.Seconds) is { } cost)
        {
            outcome.CostUsd = cost;
            outcome.CostBasis = Cost.MachineBasis;
        }

        if (first.Error is not null)
        {
            return outcome.Fail(first.Error);
        }

        request.Transcript("response.json", first.Body);
        if (first.Status is not (200 or 400))
        {
            return outcome.Fail($"HTTP {first.Status}: {Text.OneLine(first.Body, 300)}");
        }

        var response = Json.TryParse(first.Body) as JsonObject;
        if (response is null)
        {
            return outcome.Fail($"HTTP {first.Status} with a body that is no JSON object: {Text.OneLine(first.Body, 200)}");
        }

        // Warm: the same request again, until the count and the total time the method asks for.
        var warm = new List<double>();
        var fixedRepeats = producer.ExtraLong("warmRepeats");
        var signature = Signature(first.Status, response);
        while (fixedRepeats is { } count ? warm.Count < count : warm.Count < 3 || (warm.Sum() < 1000 && warm.Count < 5000))
        {
            var again = await SendAsync(endpoint, bytes, cancellation);
            if (again.Error is not null || again.Status != first.Status)
            {
                outcome.Notes.Add($"warm repeat {warm.Count + 1} failed: {again.Error ?? $"HTTP {again.Status}"}");
                break;
            }

            warm.Add(again.Milliseconds);
            if (Signature(again.Status, Json.TryParse(again.Body) as JsonObject) != signature && !outcome.Notes.Contains("a warm repeat returned other artifacts or records"))
            {
                outcome.Notes.Add("a warm repeat returned other artifacts or records");
            }
        }

        var timing = new Dictionary<string, string>
        {
            ["cell"] = cell.Id,
            ["attempt"] = request.Attempt,
            ["firstMs"] = Text.Milliseconds(first.Milliseconds),
            ["warmMedianMs"] = warm.Count > 0 ? Text.Milliseconds(Median(warm)) : string.Empty,
            ["warmRuns"] = Text.Number(warm.Count),
            ["catalogReadMs"] = Json.Decimal(response, "catalogReadMilliseconds") is { } read ? Text.Milliseconds((double)read) : string.Empty,
            ["inputBytes"] = Text.Number(inputBytes),
            ["coldMs"] = cold ? Text.Milliseconds(first.Milliseconds) : string.Empty,
        };
        WriteTiming(request.Run.TimingsPath, timing);

        string reply;
        if (first.Status == 400)
        {
            // The tool refused the whole request. The reply holds no file, and the judge reads that as level 0.
            var detail = Json.Str(response, "detail") ?? Json.Str(response, "title") ?? "the request was refused";
            outcome.Notes.Add($"HTTP 400: {Text.OneLine(detail, 200)}");
            outcome.Files["records.json"] = "[]\n";
            reply = ToolApi.Reply([], [$"Refused: {detail}"], producer.Version ?? "unknown", cell.Target, Schema, null);
        }
        else
        {
            var version = Json.Str(response, "toolVersion") ?? "unknown";
            var state = ToolApi.CatalogState(response);
            outcome.Version = version;
            var artifacts = Json.Arr(response, "sources")?.OfType<JsonObject>().ToList() ?? [];
            var records = Json.Arr(response, "records") ?? [];
            outcome.Files["records.json"] = Text.Lf(records.ToJsonString(Json.Indented)) + "\n";
            reply = ToolApi.Reply(
                artifacts, [.. records.OfType<JsonObject>().Select(ToolApi.Sentence)], version, cell.Target, Schema,
                AsSchema(cell) ? state : null, WholeFiles);
            outcome.Notes.Add($"catalog {state}; {artifacts.Count} artifacts, {records.Count} records");

            var joined = string.Concat(artifacts.Select(artifact => Json.Str(artifact, "content")));
            if (ToolApi.Mentions(joined, Schema, ignoreCase: true) && !ToolApi.Mentions(joined, Schema))
            {
                outcome.Notes.Add($"the artifacts hold the schema name in another case than {Schema}: it was not written back as the placeholder");
            }

            // The instance must be the one the variant and the producer file name. Otherwise the attempt does not count.
            var problems = new List<string>();
            if (producer.Version is { } named && version != named && !version.StartsWith(named + "+", StringComparison.Ordinal))
            {
                problems.Add($"the instance reports the version {version}, the producer file names {named}");
            }

            if (AsSchema(cell) && state is not ("Reached" or "Unused"))
            {
                problems.Add($"the instance reports the catalog state {state} for the variant {cell.Variant}");
            }

            if (cell.Variant == "no-schema" && state != "NotConfigured")
            {
                problems.Add($"the instance reports the catalog state {state} for the variant no-schema");
            }

            if (problems.Count > 0)
            {
                outcome.Reply = reply;
                return outcome.Refuse(string.Join("; ", problems));
            }
        }

        outcome.Reply = reply;

        // The tool is deterministic: a further attempt of a cell says whether the bytes were the same.
        if (request.Siblings.Count > 0)
        {
            var sibling = request.Siblings[0];
            var earlier = File.ReadAllBytes(Path.Combine(request.Run.AttemptDirectory(sibling), "reply.md"));
            outcome.Notes.Add(earlier.AsSpan().SequenceEqual(Text.Utf8.GetBytes(reply)) ? $"reply identical to {sibling}" : $"reply differs from {sibling}");
        }

        return outcome;
    }

    /// <summary>
    /// Reads the input of a cell and makes its units: every file of the input as one unit, with LF line
    /// ends, without a byte order mark, and with the placeholder replaced by the schema the catalog holds.
    /// </summary>
    private (string Folder, JsonObject Input, string Source, JsonArray Units, long Bytes, bool Mentioned) Read(RunFolder run, Cell cell)
    {
        var inputFolder = Path.GetFullPath(Path.Combine(run.InputsDirectory, cell.Input.Replace('/', Path.DirectorySeparatorChar)));
        var inputFile = Path.Combine(inputFolder, "input.json");
        var input = (File.Exists(inputFile) ? Json.TryParse(File.ReadAllText(inputFile)) : null) as JsonObject
            ?? throw new DriverException($"{inputFile} does not exist or is not a JSON object.");
        var source = Json.Str(input, "source") ?? throw new DriverException($"{inputFile}: \"source\" is missing.");
        ToolApi.Framework(source);
        ToolApi.Framework(cell.Target);

        // The request: every file of the input as one unit, with the placeholder replaced by the schema the catalog holds.
        var units = new JsonArray();
        long inputBytes = 0;
        var mentioned = false;
        foreach (var file in Json.Arr(input, "files")?.OfType<JsonObject>() ?? [])
        {
            var name = Json.Str(file, "file") ?? throw new DriverException($"{inputFile}: an entry of \"files\" has no \"file\".");
            var path = Path.Combine(inputFolder, "files", name.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(path))
            {
                throw new DriverException($"{path} does not exist (a file of the input {cell.Input}).");
            }

            var original = Text.Lf(Text.StrictUtf8.GetString(File.ReadAllBytes(path)).TrimStart(Text.ByteOrderMark));
            mentioned |= ToolApi.Mentions(original, Schema);
            var content = original.Replace("{{schema}}", Schema, StringComparison.Ordinal);
            inputBytes += Text.Utf8.GetByteCount(content);
            units.Add(new JsonObject
            {
                ["contentType"] = ToolApi.ContentType(Json.Str(file, "lang") ?? string.Empty, source, file["contentType"]?.ToString()),
                ["content"] = content,
                ["name"] = name,
            });
        }

        if (units.Count == 0)
        {
            throw new DriverException($"{inputFile}: the input has no files.");
        }

        return (inputFolder, input, source, units, inputBytes, mentioned);
    }

    /// <summary>The dry run: the input of the cell is read and its units are made, and nothing is sent.</summary>
    public void Check(AttemptRequest request)
    {
        var cell = request.Cell ?? throw new DriverException($"cells.tsv has no cell {request.CellId} (attempt {request.Attempt}).");
        if (cell.Variant is not ("schema" or "no-schema" or "few-shot" or "tools" or "docs" or "caution"))
        {
            throw new DriverException($"The cell {cell.Id} has the variant \"{cell.Variant}\". The tool takes part in schema, no-schema, and few-shot, tools, docs and caution (as schema).");
        }

        var (folder, input, _, _, _, _) = Read(request.Run, cell);
        var schemaFile = Path.GetFullPath(Path.Combine(folder, Json.Str(input, "schema") ?? "schema.sql"));
        if (AsSchema(cell) && !File.Exists(schemaFile))
        {
            throw new DriverException($"{schemaFile} does not exist (the schema of the input {cell.Input}).");
        }
    }

    /// <summary>
    /// The connection string of the catalog database: <c>extra.catalogConnection</c>, or the value of
    /// the environment variable <c>extra.catalogConnectionVariable</c> names. A string with a password
    /// belongs in the variable, never in the file.
    /// </summary>
    private string? CatalogConnection()
    {
        if (producer.ExtraString("catalogConnection") is { } written)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(written, @"(?i)(^|;)\s*(password|pwd)\s*="))
            {
                throw new DriverException($"{producer.File}: \"extra.catalogConnection\" holds a password. Put the connection string into an environment variable and name it in \"extra.catalogConnectionVariable\".");
            }

            return written;
        }

        if (producer.ExtraString("catalogConnectionVariable") is not { } variable)
        {
            return null;
        }

        return Environment.GetEnvironmentVariable(variable) is { Length: > 0 } value
            ? value
            : throw new DriverException($"The environment variable {variable}, named by {producer.File}, is not set.");
    }

    private sealed record Answer(int Status, string Body, double Milliseconds, string? Error);

    /// <summary>One conversion request, by a monotonic clock from just before it is sent to the last byte of the answer.</summary>
    private async Task<Answer> SendAsync(Uri endpoint, byte[] body, CancellationToken cancellation)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = new ByteArrayContent(body) };
        message.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        var watch = Stopwatch.StartNew();
        try
        {
            using var response = await http.SendAsync(message, HttpCompletionOption.ResponseContentRead, cancellation);
            var text = await response.Content.ReadAsStringAsync(cancellation);
            watch.Stop();
            return new Answer((int)response.StatusCode, text, watch.Elapsed.TotalMilliseconds, null);
        }
        catch (Exception e) when (e is HttpRequestException or IOException || (e is OperationCanceledException && !cancellation.IsCancellationRequested))
        {
            watch.Stop();
            return new Answer(0, string.Empty, watch.Elapsed.TotalMilliseconds, $"{e.GetType().Name}: {Text.OneLine(e.Message, 300)}");
        }
    }

    /// <summary>What two answers to one request must share: the artifacts and the records. The identifier of the run and the times differ by design.</summary>
    private static string Signature(int status, JsonObject? response)
        => $"{status}|{response?["sources"]?.ToJsonString()}|{response?["records"]?.ToJsonString()}|{Json.Str(response, "detail")}";

    private static double Median(List<double> values)
    {
        var sorted = values.Order().ToList();
        var middle = sorted.Count / 2;
        return sorted.Count % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
    }

    private static void WriteTiming(string path, Dictionary<string, string> timing)
    {
        using var guard = TsvLock.Acquire(path);
        var table = File.Exists(path) ? TsvTable.Read(path) : new TsvTable();
        table.EnsureColumns(TimingColumns);
        var row = table.Rows.FirstOrDefault(candidate => candidate["attempt"] == timing["attempt"]);
        if (row is null)
        {
            row = new TsvRow();
            table.Rows.Add(row);
        }

        foreach (var (column, value) in timing)
        {
            row[column] = value;
        }

        table.Write(path);
    }

    /// <summary>Stops and starts the instance and waits until it answers. False where the producer file gives no commands for the instance.</summary>
    private async Task<bool> RestartAsync(string suffix, CancellationToken cancellation)
    {
        var stop = producer.Extra["stopCommand" + suffix];
        var start = producer.Extra["startCommand" + suffix];
        var ready = producer.ExtraString("readyUrl" + suffix);
        if (stop is null || start is null || ready is null)
        {
            return false;
        }

        var limit = TimeSpan.FromSeconds((double)(producer.ExtraDecimal("commandTimeoutSeconds") ?? 120m));
        using (var stopping = Launch(stop))
        {
            using var timer = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            timer.CancelAfter(limit);
            try
            {
                await stopping.WaitForExitAsync(timer.Token);
            }
            catch (OperationCanceledException) when (!cancellation.IsCancellationRequested)
            {
                throw new DriverException($"The stop command of {producer.File} did not end within {limit.TotalSeconds:0} s.");
            }
        }

        // The start command may be the instance itself: it is not waited for, and it is started
        // detached, without the console and the output handles of this driver, so that a caller
        // that reads the output of the driver does not wait for the instance to end.
        Launch(start, detached: true).Dispose();

        var deadline = DateTime.UtcNow.AddSeconds((double)(producer.ExtraDecimal("readyTimeoutSeconds") ?? 120m));
        while (true)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                using var probe = new HttpRequestMessage(HttpMethod.Get, ready);
                using var response = await http.SendAsync(probe, cancellation);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            catch (Exception e) when (e is HttpRequestException or IOException || (e is OperationCanceledException && !cancellation.IsCancellationRequested))
            {
            }

            if (DateTime.UtcNow > deadline)
            {
                throw new DriverException($"The instance did not answer {ready} after the start command of {producer.File}.");
            }

            await Task.Delay(200, cancellation);
        }
    }

    /// <summary>
    /// Starts a command of the producer file: an array is an executable with its arguments, a
    /// string is a line for the shell. A detached command inherits no handle of the driver: on
    /// Windows it is started through the shell in a hidden window, elsewhere through
    /// <c>/bin/sh</c> with its standard streams on <c>/dev/null</c>.
    /// </summary>
    private Process Launch(JsonNode command, bool detached = false)
    {
        var parts = command is JsonArray array && array.Count > 0 ? array.Select(part => part?.ToString() ?? string.Empty).ToList() : null;
        ProcessStartInfo start;
        if (detached && !OperatingSystem.IsWindows())
        {
            // The shell moves its own standard streams to /dev/null before it runs the command.
            start = new ProcessStartInfo("/bin/sh");
            start.ArgumentList.Add("-c");
            if (parts is not null)
            {
                start.ArgumentList.Add("exec </dev/null >/dev/null 2>&1; exec \"$0\" \"$@\"");
                foreach (var part in parts)
                {
                    start.ArgumentList.Add(part);
                }
            }
            else
            {
                start.ArgumentList.Add("exec </dev/null >/dev/null 2>&1\n" + command);
            }
        }
        else if (parts is not null)
        {
            start = new ProcessStartInfo(parts[0]);
            foreach (var argument in parts.Skip(1))
            {
                start.ArgumentList.Add(argument);
            }
        }
        else if (OperatingSystem.IsWindows())
        {
            start = new ProcessStartInfo("cmd.exe", $"/d /c {command}");
        }
        else
        {
            start = new ProcessStartInfo("/bin/sh");
            start.ArgumentList.Add("-c");
            start.ArgumentList.Add(command.ToString());
        }

        if (detached && OperatingSystem.IsWindows())
        {
            // ShellExecute hands the new process no handle of this one.
            start.UseShellExecute = true;
            start.WindowStyle = ProcessWindowStyle.Hidden;
        }
        else
        {
            start.UseShellExecute = false;
            start.CreateNoWindow = true;
        }

        try
        {
            return Process.Start(start) ?? throw new DriverException($"The command {command.ToJsonString()} of {producer.File} did not start.");
        }
        catch (System.ComponentModel.Win32Exception e)
        {
            throw new DriverException($"The command {command.ToJsonString()} of {producer.File} did not start: {e.Message}");
        }
    }

    public ValueTask DisposeAsync()
    {
        http.Dispose();
        return ValueTask.CompletedTask;
    }
}
