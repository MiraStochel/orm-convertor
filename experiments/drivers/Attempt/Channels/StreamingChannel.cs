using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts.Channels;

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
}

/// <summary>
/// A request to a model over HTTP whose answer is a stream of server-sent events: one POST, one
/// user message, no system prompt, no tool. The clock runs from just before the request is sent to
/// the end of the stream. A request is never repeated by the driver: a failure is a row of the
/// ledger.
/// </summary>
internal abstract class StreamingChannel(Producer producer) : IChannel
{
    private readonly HttpClient http = new(new SocketsHttpHandler { AllowAutoRedirect = false }) { Timeout = Timeout.InfiniteTimeSpan };

    protected Producer Producer { get; } = producer;

    public bool SendsPrompt => true;

    /// <summary>The fields of <c>extra</c> that are settings of the driver and not fields of the request body.</summary>
    protected abstract ISet<string> DriverFields { get; }

    protected abstract Uri Endpoint { get; }

    protected abstract JsonObject Body(string prompt);

    protected abstract void Headers(HttpRequestHeaders headers);

    protected abstract void Handle(string? eventName, JsonObject data, StreamState state, Func<double> clock);

    protected abstract void Finish(StreamState state, AttemptOutcome outcome);

    /// <summary>Whether the channel counts reasoning tokens inside its output tokens.</summary>
    protected bool ReasoningInsideOutput => Producer.ExtraBool("reasoningTokensInOutput", fallback: true);

    public virtual Task PrepareAsync(RunFolder run, MakeOptions options, TextWriter output, CancellationToken cancellation)
    {
        Producer.ApiKey();
        _ = Endpoint;
        var body = Body("prompt");
        if (Json.HasProperty(body, "cache_control"))
        {
            throw new DriverException($"{Producer.File}: the request would carry a cache_control marker. Attempts are priced without a cache and send none.");
        }

        if (body["tools"] is not null || body["system"] is not null)
        {
            throw new DriverException($"{Producer.File}: \"extra\" adds tools or a system prompt. An attempt carries neither.");
        }

        return Task.CompletedTask;
    }

    /// <summary>The body with the fields of <c>extra</c> merged in.</summary>
    protected JsonObject WithExtra(JsonObject body)
    {
        Json.Merge(body, Producer.Extra, DriverFields);
        return body;
    }

    public async Task<AttemptOutcome> MakeAsync(AttemptRequest request, CancellationToken cancellation)
    {
        var body = Body(request.PromptText);
        request.Transcript("request.json", body.ToJsonString(Json.Indented) + "\n");

        using var message = new HttpRequestMessage(HttpMethod.Post, Endpoint)
        {
            Content = new ByteArrayContent(Text.Utf8.GetBytes(body.ToJsonString(Json.Compact))),
        };
        message.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        message.Headers.Accept.ParseAdd("text/event-stream");
        Headers(message.Headers);
        if (Json.Obj(Producer.Extra, "headers") is { } headers)
        {
            foreach (var (name, value) in headers)
            {
                message.Headers.TryAddWithoutValidation(name, value?.ToString());
            }
        }

        var timeout = TimeSpan.FromSeconds((double)(Producer.ExtraDecimal("timeoutSeconds") ?? 3600m));
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        limit.CancelAfter(timeout);

        var state = new StreamState();
        var raw = new StringBuilder();
        var outcome = new AttemptOutcome { Frontend = Driver.Name, StartedUtc = DateTime.UtcNow };
        var watch = Stopwatch.StartNew();
        string? failure = null;
        try
        {
            using var response = await http.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, limit.Token);
            if (!response.IsSuccessStatusCode)
            {
                var text = await response.Content.ReadAsStringAsync(limit.Token);
                raw.Append(text);
                failure = $"HTTP {(int)response.StatusCode}: {Text.OneLine(text, 300)}";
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

                failure = state.Error ?? (state.Ended ? null : "the stream ended before the reply was complete");
            }
        }
        catch (OperationCanceledException) when (!cancellation.IsCancellationRequested)
        {
            failure = $"no complete reply within {timeout.TotalSeconds:0} s";
        }
        catch (Exception e) when (e is HttpRequestException or IOException)
        {
            failure = $"{e.GetType().Name}: {Text.OneLine(e.Message, 300)}";
        }
        finally
        {
            watch.Stop();
        }

        outcome.Seconds = watch.Elapsed.TotalSeconds;
        outcome.SecondsToFirstToken = state.FirstTokenSeconds;
        outcome.Model = state.Model;
        outcome.Version = state.Version;
        outcome.Notes.AddRange(state.Notes);
        Finish(state, outcome);
        Cost.Apply(Producer, outcome, ReasoningInsideOutput);

        request.Transcript("stream.txt", raw.ToString());
        if (state.Reasoning.Length > 0)
        {
            request.Transcript("reasoning.md", state.Reasoning.ToString());
        }

        if (failure is not null)
        {
            if (state.Reply.Length > 0)
            {
                request.Transcript("partial.md", state.Reply.ToString());
            }

            return outcome.Fail(failure);
        }

        outcome.Reply = state.Reply.ToString();
        return outcome;
    }

    public ValueTask DisposeAsync()
    {
        http.Dispose();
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
