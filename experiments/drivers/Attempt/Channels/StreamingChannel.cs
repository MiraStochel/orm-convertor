using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>A tool call as it streams in: its identifier, its name and the fragments of its arguments.</summary>
internal sealed class StreamedCall
{
    public string? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public StringBuilder Arguments { get; } = new();
}

/// <summary>What a stream of server-sent events has given so far.</summary>
internal sealed class StreamState
{
    public StringBuilder Reply { get; } = new();

    /// <summary>Reasoning the channel streamed. Kept in the transcript, never in the reply.</summary>
    public StringBuilder Reasoning { get; } = new();

    public string? Model { get; set; }

    public string? Version { get; set; }

    public string? StopReason { get; set; }

    public JsonObject Usage { get; } = [];

    public double? FirstTokenSeconds { get; set; }

    public string? Error { get; set; }

    public bool Ended { get; set; }

    public List<string> Notes { get; } = [];

    /// <summary>The tool calls of the turn, by the index the stream gives them.</summary>
    public SortedDictionary<int, StreamedCall> Calls { get; } = [];

    /// <summary>The content blocks of the turn, by index, where the protocol streams blocks: sent back unchanged in the next request of a tool loop.</summary>
    public SortedDictionary<int, JsonObject> Blocks { get; } = [];
}

/// <summary>
/// A request to a model over HTTP whose answer is a stream of server-sent events: one POST, one
/// user message, no system prompt, no tool. The clock runs from just before the request is sent to
/// the end of the stream. A request is never repeated by the driver: a failure is a row of the
/// ledger. An attempt of the variant <c>tools</c> is a loop of such requests: the request declares
/// the tools of <see cref="ToolList"/>, the driver runs every call and sends its result back, until
/// the model answers without a call or the bound <c>extra.maxToolCalls</c> is passed.
/// </summary>
internal abstract class StreamingChannel(Producer producer) : IChannel
{
    public const string ToolsVariant = "tools";

    public const int DefaultMaxToolCalls = 10;

    /// <summary>The result of a call made after the bound was reached.</summary>
    public const string NoCallLeft = "No tool call is left: this call was not run. Give the final answer now: the whole reply in the form the task gives, as plain text in a message without a tool call.";

    /// <summary>Added to the result of the call that reaches the bound.</summary>
    public const string LastCall = "This was the last tool call of this task: no call is left. Give the final answer now: the whole reply in the form the task gives, as plain text in a message without a tool call.";

    protected HttpClient Http { get; } = new(new SocketsHttpHandler { AllowAutoRedirect = false }) { Timeout = Timeout.InfiniteTimeSpan };

    protected Producer Producer { get; } = producer;

    public bool SendsPrompt => true;

    public bool ServesTools => true;

    public bool RunsToolLoop => true;

    /// <summary>Whether the seconds of a request say how long a user waits. False where the vendor answers when it suits it: the row then has no time.</summary>
    protected virtual bool Timed => true;

    /// <summary>The fields of <c>extra</c> that are settings of the driver and not fields of the request body.</summary>
    protected abstract ISet<string> DriverFields { get; }

    protected abstract Uri Endpoint { get; }

    /// <summary>The first message of every request: the prompt as the one user message.</summary>
    protected static JsonObject UserMessage(string prompt) => new() { ["role"] = "user", ["content"] = prompt };

    /// <summary>The body of a request over the messages so far, with the tools declared where they are given.</summary>
    protected abstract JsonObject Body(JsonArray messages, JsonArray? tools);

    /// <summary>The tools in the form of the protocol.</summary>
    protected abstract JsonArray Declare(IReadOnlyList<ToolSpec> tools);

    /// <summary>The tool calls of a finished turn, in their order. A call without an identifier gets one, kept in the state.</summary>
    protected abstract IReadOnlyList<ToolCall> CallsOf(StreamState state, int request);

    /// <summary>Appends the turn of the model as the protocol takes it back, and the results of its calls.</summary>
    protected abstract void AppendTurn(JsonArray messages, StreamState state, IReadOnlyList<(ToolCall Call, string Result)> results);

    protected abstract void Headers(HttpRequestHeaders headers);

    protected abstract void Handle(string? eventName, JsonObject data, StreamState state, Func<double> clock);

    protected abstract void Finish(StreamState state, AttemptOutcome outcome);

    /// <summary>Whether the channel counts reasoning tokens inside its output tokens.</summary>
    protected bool ReasoningInsideOutput => Producer.ExtraBool("reasoningTokensInOutput", fallback: true);

    /// <summary>The bound of tool calls of one attempt of the variant <c>tools</c>.</summary>
    private int MaxToolCalls => Producer.Extra["maxToolCalls"] is null
        ? DefaultMaxToolCalls
        : Producer.ExtraLong("maxToolCalls") is long bound and >= 0 and <= 1000
            ? (int)bound
            : throw new DriverException($"{Producer.File}: \"extra.maxToolCalls\" is a whole number from 0 to 1000.");

    public virtual Task PrepareAsync(RunFolder run, MakeOptions options, TextWriter output, CancellationToken cancellation)
    {
        CheckSettings();
        Producer.ApiKey();
        return Task.CompletedTask;
    }

    public virtual void CheckSettings()
    {
        _ = Endpoint;
        _ = MaxToolCalls;
        var body = Body(new JsonArray(UserMessage("prompt")), null);
        if (Json.HasProperty(body, "cache_control"))
        {
            throw new DriverException($"{Producer.File}: the request would carry a cache_control marker. Attempts are priced without a cache and send none.");
        }

        if (body["tools"] is not null || body["system"] is not null)
        {
            throw new DriverException($"{Producer.File}: \"extra\" adds tools or a system prompt. An attempt carries neither, and the tools of the variant tools are the driver's.");
        }
    }

    /// <summary>The body with the fields of <c>extra</c> merged in.</summary>
    protected JsonObject WithExtra(JsonObject body)
    {
        Json.Merge(body, Producer.Extra, DriverFields);
        return body;
    }

    /// <summary>
    /// One request and its stream. <see cref="Failure"/> is set where the request gave no complete
    /// reply, with its cause; <see cref="CutAfterOutput"/> where the cause is the time bound and the
    /// output had begun: a reply cut short, which the attempt keeps as <c>truncated</c>.
    /// </summary>
    protected sealed record Exchange(StreamState State, string? Failure, double? Seconds, string Raw, DateTime StartedUtc, bool CutAfterOutput = false);

    /// <summary>Whether the model had begun its output: a first token, text or reasoning.</summary>
    private static bool OutputBegan(StreamState state) => state.FirstTokenSeconds is not null || state.Reply.Length > 0 || state.Reasoning.Length > 0;

    /// <summary>The headers of a request: those of the protocol and those of <c>extra.headers</c>.</summary>
    protected void SetHeaders(HttpRequestHeaders target)
    {
        Headers(target);
        if (Json.Obj(Producer.Extra, "headers") is { } headers)
        {
            foreach (var (name, value) in headers)
            {
                target.TryAddWithoutValidation(name, value?.ToString());
            }
        }
    }

    /// <summary>Sends the request <paramref name="number"/> of an attempt, from 1, and returns what it gave.</summary>
    protected virtual async Task<Exchange> SendAsync(AttemptRequest request, int number, JsonObject body, CancellationToken cancellation)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, Endpoint)
        {
            Content = new ByteArrayContent(Text.Utf8.GetBytes(body.ToJsonString(Json.Compact))),
        };
        message.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        message.Headers.Accept.ParseAdd("text/event-stream");
        SetHeaders(message.Headers);

        var timeout = TimeSpan.FromSeconds((double)(Producer.ExtraDecimal("timeoutSeconds") ?? 3600m));
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        limit.CancelAfter(timeout);

        var state = new StreamState();
        var raw = new StringBuilder();
        var started = DateTime.UtcNow;
        var watch = Stopwatch.StartNew();
        string? failure = null;
        var cut = false;
        try
        {
            using var response = await Http.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, limit.Token);
            if (!response.IsSuccessStatusCode)
            {
                var text = await response.Content.ReadAsStringAsync(limit.Token);
                raw.Append(text);
                failure = $"cause: HTTP error before any output; HTTP {(int)response.StatusCode}: {Text.OneLine(text, 300)}";
            }
            else
            {
                await using var stream = await response.Content.ReadAsStreamAsync(limit.Token);
                await foreach (var (name, data) in Sse.ReadAsync(stream, raw, limit.Token))
                {
                    if (data == "[DONE]")
                    {
                        state.Ended = true;
                        continue;
                    }

                    if (Json.TryParse(data) is not JsonObject item)
                    {
                        state.Notes.Add("a stream event was not a JSON object");
                        continue;
                    }

                    Handle(name, item, state, () => watch.Elapsed.TotalSeconds);
                }

                failure = state.Error is { } error
                    ? $"cause: an error event of the stream {(OutputBegan(state) ? "after the output began" : "before any output")}; {error}"
                    : state.Ended ? null : $"cause: the stream ended before the reply was complete{(OutputBegan(state) ? ", after the output began" : ", before any output")}";
            }
        }
        catch (OperationCanceledException) when (!cancellation.IsCancellationRequested)
        {
            // The time bound: after the output began the reply is cut short, before it nothing came.
            cut = OutputBegan(state);
            failure = cut
                ? $"cut by the time bound of {timeout.TotalSeconds:0} s after the output began: the reply is the text received"
                : $"cause: no output within the time bound; nothing within {timeout.TotalSeconds:0} s";
        }
        catch (Exception e) when (e is HttpRequestException or IOException)
        {
            failure = $"cause: the connection{(OutputBegan(state) ? ", after the output began" : string.Empty)}; {e.GetType().Name}: {Text.OneLine(e.Message, 300)}";
        }
        finally
        {
            watch.Stop();
        }

        return new Exchange(state, failure, watch.Elapsed.TotalSeconds, raw.ToString(), started, cut);
    }

    /// <summary>
    /// Runs one tool call of an attempt and returns its result with the seconds it took.
    /// <paramref name="request"/> and <paramref name="index"/> name the call: the request whose turn made it and its place in the turn.
    /// </summary>
    protected virtual async Task<(string Result, double Seconds)> RunToolAsync(ToolContext context, int request, int index, Func<Task<string>> run, CancellationToken cancellation)
    {
        var clock = Stopwatch.StartNew();
        var result = await run();
        return (result, clock.Elapsed.TotalSeconds);
    }

    public async Task<AttemptOutcome> MakeAsync(AttemptRequest request, CancellationToken cancellation)
    {
        if (request.Cell?.Variant == ToolsVariant)
        {
            return await LoopAsync(request, cancellation);
        }

        var body = Body(new JsonArray(UserMessage(request.PromptText)), null);
        request.Transcript("request.json", body.ToJsonString(Json.Indented) + "\n");
        var exchange = await SendAsync(request, 1, body, cancellation);
        var state = exchange.State;

        var outcome = new AttemptOutcome
        {
            Frontend = Driver.Name,
            StartedUtc = exchange.StartedUtc,
            Seconds = exchange.Seconds,
            SecondsToFirstToken = state.FirstTokenSeconds,
            Model = state.Model,
            Version = state.Version,
        };
        outcome.Notes.AddRange(state.Notes);
        Finish(state, outcome);
        Cost.Apply(Producer, outcome, ReasoningInsideOutput);

        request.Transcript("stream.txt", exchange.Raw);
        if (state.Reasoning.Length > 0)
        {
            request.Transcript("reasoning.md", state.Reasoning.ToString());
        }

        if (exchange.CutAfterOutput)
        {
            outcome.Reply = state.Reply.ToString();
            outcome.Status = AttemptOutcome.Truncated;
            outcome.Notes.Add(exchange.Failure!);
            return outcome;
        }

        if (exchange.Failure is not null)
        {
            if (state.Reply.Length > 0)
            {
                request.Transcript("partial.md", state.Reply.ToString());
            }

            return outcome.Fail(exchange.Failure);
        }

        outcome.Reply = state.Reply.ToString();
        return outcome;
    }

    /// <summary>
    /// The attempt of the variant <c>tools</c>: requests until the model answers without a tool call.
    /// The text of that answer is the reply. Every call counts towards the bound: the result of the
    /// call that reaches it says that no call is left, a further call of the same turn is not run,
    /// and a turn that still calls ends the attempt as <c>truncated</c> with what the model last
    /// wrote as text. The row sums the tokens of every request; its time is the whole loop.
    /// </summary>
    private async Task<AttemptOutcome> LoopAsync(AttemptRequest request, CancellationToken cancellation)
    {
        var context = request.Tools ?? throw new DriverException($"The attempt {request.Attempt} of the variant tools has no tools.");
        var tools = ToolList.All;
        var declared = Declare(tools);
        var bound = MaxToolCalls;
        var messages = new JsonArray(UserMessage(request.PromptText));
        var outcome = new AttemptOutcome { Frontend = Driver.Name, StartedUtc = DateTime.UtcNow };
        var counts = tools.ToDictionary(tool => tool.Name, _ => 0, StringComparer.Ordinal);
        var turns = new JsonArray();
        var raw = new StringBuilder();
        var reasoning = new StringBuilder();
        var notes = new List<string>();
        long? tokensIn = null, tokensOut = null, tokensReasoning = null, cacheRead = null, cacheWrite = null;
        decimal? listPrice = null;
        var requests = 0;
        var calls = 0;
        var exhausted = false;
        double toolSeconds = 0;
        string? lastText = null;
        string? failure = null;
        string? reply = null;
        var status = AttemptOutcome.Ok;
        var watch = Stopwatch.StartNew();

        while (true)
        {
            requests++;
            var body = Body(messages, declared);
            request.Transcript($"request-{requests}.json", body.ToJsonString(Json.Indented) + "\n");
            var exchange = await SendAsync(request, requests, body, cancellation);
            var state = exchange.State;
            raw.Append($"--- request {requests}\n").Append(exchange.Raw);
            reasoning.Append(state.Reasoning);

            var part = new AttemptOutcome { Seconds = exchange.Seconds, SecondsToFirstToken = state.FirstTokenSeconds, Model = state.Model, Version = state.Version };
            Finish(state, part);
            if (requests == 1)
            {
                outcome.StartedUtc = exchange.StartedUtc;
                outcome.SecondsToFirstToken = state.FirstTokenSeconds;
            }

            outcome.Model = part.Model ?? outcome.Model;
            outcome.Version = part.Version ?? outcome.Version;
            tokensIn = Add(tokensIn, part.TokensIn);
            tokensOut = Add(tokensOut, part.TokensOut);
            tokensReasoning = Add(tokensReasoning, part.TokensReasoning);
            cacheRead = Add(cacheRead, part.TokensCacheRead);
            cacheWrite = Add(cacheWrite, part.TokensCacheWrite);

            // Each request is priced on its own: a tier of the price list applies to the input of one request, not to the sum.
            if (Cost.FromPrices(Producer.Prices, part.TokensIn, part.TokensOut, part.TokensReasoning, ReasoningInsideOutput) is { } price)
            {
                listPrice = (listPrice ?? 0m) + price;
            }
            foreach (var note in state.Notes.Concat(part.Notes).Where(note => !notes.Contains(note)))
            {
                notes.Add(note);
            }

            var text = state.Reply.ToString();
            var turnCalls = exchange.Failure is null ? CallsOf(state, requests) : [];
            var turn = new JsonObject
            {
                ["request"] = requests,
                ["seconds"] = exchange.Seconds is { } taken ? Math.Round(taken, 3) : null,
                ["stopReason"] = state.StopReason,
                ["usage"] = state.Usage.DeepClone(),
                ["text"] = text,
                ["toolCalls"] = new JsonArray([.. turnCalls.Select(call => (JsonNode)new JsonObject { ["id"] = call.Id, ["name"] = call.Name, ["arguments"] = call.Arguments })]),
            };
            turns.Add(turn);

            if (exchange.CutAfterOutput)
            {
                // The time bound cut this request after its output began: the attempt ends with the text received.
                (status, reply) = (AttemptOutcome.Truncated, text.Trim().Length > 0 ? text : lastText ?? string.Empty);
                notes.Add($"request {requests}: {exchange.Failure}");
                break;
            }

            if (exchange.Failure is not null)
            {
                failure = $"request {requests}: {exchange.Failure}";
                if (text.Length > 0)
                {
                    request.Transcript("partial.md", text);
                }

                break;
            }

            if (text.Trim().Length > 0)
            {
                lastText = text;
            }

            if (part.Status == AttemptOutcome.Truncated)
            {
                (status, reply) = (AttemptOutcome.Truncated, text);
                notes.Add($"request {requests} stopped at the output cap");
                break;
            }

            if (turnCalls.Count == 0)
            {
                reply = text;
                break;
            }

            if (exhausted)
            {
                (status, reply) = (AttemptOutcome.Truncated, lastText ?? string.Empty);
                notes.Add($"the bound of {bound} tool calls (extra.maxToolCalls) was reached and the model called a tool again");
                break;
            }

            var results = new List<(ToolCall Call, string Result)>();
            var resultNodes = new JsonArray();
            foreach (var call in turnCalls)
            {
                string result;
                double seconds = 0;
                if (calls >= bound)
                {
                    result = NoCallLeft;
                }
                else
                {
                    calls++;
                    var tool = tools.FirstOrDefault(candidate => candidate.Name == call.Name);
                    if (tool is null)
                    {
                        result = $"There is no tool `{call.Name}`. The tools of this task: {string.Join(", ", tools.Select(candidate => $"`{candidate.Name}`"))}.";
                    }
                    else
                    {
                        counts[tool.Name]++;
                        var clock = Stopwatch.StartNew();
                        try
                        {
                            (result, seconds) = Json.TryParse(call.Arguments.Trim().Length == 0 ? "{}" : call.Arguments) is JsonObject arguments
                                ? await RunToolAsync(context, requests, results.Count, () => tool.Run(context, arguments, cancellation), cancellation)
                                : ("The arguments of the call are no JSON object. Nothing was run.", 0);
                            toolSeconds += seconds;
                        }
                        catch (ToolFailure e)
                        {
                            failure = $"the tool {tool.Name} could not be run: {e.Message}";
                            seconds = clock.Elapsed.TotalSeconds;
                            toolSeconds += seconds;
                            break;
                        }
                    }

                    if (calls == bound)
                    {
                        result += "\n\n" + LastCall;
                    }
                }

                results.Add((call, result));
                resultNodes.Add(new JsonObject { ["id"] = call.Id, ["name"] = call.Name, ["seconds"] = Math.Round(seconds, 3), ["content"] = result });
            }

            turn["results"] = resultNodes;
            if (failure is not null)
            {
                outcome.StopRun = "a tool could not be run: " + failure;
                break;
            }

            exhausted = calls >= bound;
            AppendTurn(messages, state, results);
        }

        watch.Stop();
        outcome.Seconds = Timed ? watch.Elapsed.TotalSeconds : null;
        (outcome.TokensIn, outcome.TokensOut, outcome.TokensReasoning, outcome.TokensCacheRead, outcome.TokensCacheWrite) = (tokensIn, tokensOut, tokensReasoning, cacheRead, cacheWrite);
        outcome.Notes.Add($"requests {requests}, {string.Join(", ", counts.Select(count => $"{count.Key} {count.Value}"))}, tool seconds {Text.Seconds(toolSeconds)}");
        outcome.Notes.AddRange(notes);
        Cost.Apply(Producer, outcome, ReasoningInsideOutput, listPrice);

        var document = new JsonObject
        {
            ["maxToolCalls"] = bound,
            ["tools"] = new JsonArray([.. tools.Select(tool => (JsonNode)tool.Declaration())]),
            ["turns"] = turns,
        };
        var documentText = Text.Lf(document.ToJsonString(Json.Indented)) + "\n";
        request.Transcript("stream.txt", raw.ToString());
        if (reasoning.Length > 0)
        {
            request.Transcript("reasoning.md", reasoning.ToString());
        }

        if (failure is not null)
        {
            request.Transcript("turns.json", documentText);
            return outcome.Fail(failure);
        }

        outcome.Files["turns.json"] = documentText;
        outcome.Reply = reply ?? string.Empty;
        outcome.Status = status;
        return outcome;

        static long? Add(long? sum, long? value) => value is null ? sum : (sum ?? 0) + value;
    }

    public virtual ValueTask DisposeAsync()
    {
        Http.Dispose();
        return ValueTask.CompletedTask;
    }
}

internal static class Sse
{
    /// <summary>Reads server-sent events: the name of each event, or null, and its data. Every line read is appended to <paramref name="raw"/>.</summary>
    public static async IAsyncEnumerable<(string? Name, string Data)> ReadAsync(
        Stream stream, StringBuilder raw, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellation)
    {
        using var reader = new StreamReader(stream, Text.Utf8);
        string? name = null;
        var data = new StringBuilder();
        var any = false;
        while (await reader.ReadLineAsync(cancellation) is { } line)
        {
            raw.Append(line).Append('\n');
            if (line.Length == 0)
            {
                if (any)
                {
                    yield return (name, data.ToString());
                }

                name = null;
                data.Clear();
                any = false;
                continue;
            }

            if (line.StartsWith(':'))
            {
                continue;
            }

            var colon = line.IndexOf(':');
            var field = colon < 0 ? line : line[..colon];
            var value = colon < 0 ? string.Empty : line[(colon + 1)..];
            if (value.StartsWith(' '))
            {
                value = value[1..];
            }

            switch (field)
            {
                case "event":
                    name = value;
                    break;
                case "data":
                    if (any)
                    {
                        data.Append('\n');
                    }

                    data.Append(value);
                    any = true;
                    break;
            }
        }

        if (any)
        {
            yield return (name, data.ToString());
        }
    }
}

internal static class Driver
{
    /// <summary>The name and version of this program, as the ledger names the frontend of a request it made itself.</summary>
    public static string Name { get; } = $"attempt {typeof(Driver).Assembly.GetName().Version?.ToString(3) ?? "0"}";
}
