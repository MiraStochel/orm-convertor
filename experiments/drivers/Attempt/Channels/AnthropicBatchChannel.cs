using System.Net;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts.Channels;

/// <summary>
/// The protocol <c>anthropic-batch</c>: the Message Batches API of the vendor, which answers the requests
/// of the protocol <c>anthropic</c> when it suits it, within 24 hours, at half the price. A request has the
/// body it has over <c>anthropic</c>, without <c>stream</c>. An attempt runs the same code, the loop of the
/// variant <c>tools</c> included; only the way of a request is another. All attempts of a call are under
/// way at once, each until it waits for a reply. When every one of them waits, their requests go out as
/// one batch: a round. So the attempts of one request take one round, and those of <c>tools</c> as many as
/// the longest of them has requests. A row has no time: a batch says nothing of how long a user waits.
/// </summary>
internal sealed class AnthropicBatchChannel(Producer producer) : AnthropicChannel(producer)
{
    /// <summary>The most requests of a batch, as the vendor bounds it.</summary>
    public const int MaxRequests = 100_000;

    /// <summary>The most bytes of the bodies of a batch: below the vendor's bound of 256 MB for the whole.</summary>
    public const long MaxBytes = 200_000_000;

    /// <summary>The most seconds between two questions for the state of a batch, by default.</summary>
    public const int DefaultPollSeconds = 60;

    /// <summary>How often a question about a batch may fail in a row before the call stops. The batches stay on record.</summary>
    private const int MaxReadFailures = 60;

    private static readonly TimeSpan HttpBound = TimeSpan.FromMinutes(10);

    /// <summary>A request that waits for its round.</summary>
    private sealed record Waiting(string Attempt, int Number, string Body, string Sha256)
    {
        public TaskCompletionSource<Exchange> Answer { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private readonly Lock gate = new();
    private readonly List<Waiting> waiting = [];
    private readonly SemaphoreSlim changed = new(0);
    private readonly SemaphoreSlim oneTool = new(1);
    private readonly Dictionary<string, Dictionary<string, JsonObject>> results = new(StringComparer.Ordinal);
    private BatchJournal? journal;
    private TextWriter output = TextWriter.Null;
    private int open;
    private Exception? stopped;

    private BatchJournal Journal => journal ?? throw new InvalidOperationException("The channel was not prepared.");

    protected override bool Timed => false;

    protected override ISet<string> DriverFields { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "anthropicVersion", "anthropicBeta", "reasoningTokensInOutput", "headers", "maxToolCalls", "pollSeconds",
    };

    private double PollSeconds => Producer.Extra["pollSeconds"] is null
        ? DefaultPollSeconds
        : Producer.ExtraDecimal("pollSeconds") is { } seconds and > 0 and <= 3600
            ? (double)seconds
            : throw new DriverException($"{Producer.File}: \"extra.pollSeconds\" is a number above 0 and at most 3600.");

    private string Batches => Endpoint.AbsoluteUri + "/batches";

    public override void CheckSettings()
    {
        base.CheckSettings();
        _ = PollSeconds;
        if (Producer.Extra["timeoutSeconds"] is not null)
        {
            throw new DriverException($"{Producer.File}: \"extra.timeoutSeconds\" bounds a request that is waited for. A batch has the vendor's bound of 24 hours: leave the field out.");
        }

        if (Producer.Extra["speed"] is not null)
        {
            throw new DriverException($"{Producer.File}: \"extra.speed\" is not taken in a batch.");
        }
    }

    public override async Task PrepareAsync(RunFolder run, MakeOptions options, TextWriter output, CancellationToken cancellation)
    {
        await base.PrepareAsync(run, options, output, cancellation);
        this.output = TextWriter.Synchronized(output);
        journal = BatchJournal.Open(run, Producer.Key);
    }

    protected override JsonObject Body(JsonArray messages, JsonArray? tools)
    {
        var body = base.Body(messages, tools);
        body.Remove("stream");
        return body;
    }

    /// <summary>Whether a request of the attempt is in a batch whose result is not in the ledger yet.</summary>
    public bool Holds(string attempt) => Journal.Holds(attempt);

    /// <summary>Takes attempts off the record: their rows have their results.</summary>
    public void Forget(IReadOnlyCollection<string> attempts) => Journal.Forget(attempts);

    /// <summary>The <c>custom_id</c> of a request: letters, digits, hyphens and underscores, at most 64, as the vendor bounds it.</summary>
    internal static string CustomId(string attempt, int number)
    {
        var id = $"{attempt}-r{number}";
        return id.Length <= 64 && id.All(character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_')
            ? id
            : "h" + Text.Sha256(id)[..48];
    }

    /// <summary>Cuts a round into batches the vendor takes, in the order given.</summary>
    internal static List<List<T>> Cut<T>(IEnumerable<T> items, Func<T, long> bytes, int maxCount, long maxBytes)
    {
        var parts = new List<List<T>>();
        long size = 0;
        foreach (var item in items)
        {
            var own = bytes(item);
            if (parts.Count == 0 || parts[^1].Count >= maxCount || size + own > maxBytes)
            {
                parts.Add([]);
                size = 0;
            }

            parts[^1].Add(item);
            size += own;
        }

        return parts;
    }

    /// <summary>Runs the attempts, each a call of <see cref="IChannel.MakeAsync"/> that writes its row, and the rounds of their requests, until every attempt has ended.</summary>
    public async Task RunAsync(IReadOnlyList<Func<Task>> attempts, CancellationToken cancellation)
    {
        open = attempts.Count;
        await using var wake = cancellation.Register(() => changed.Release());
        var tasks = attempts.Select(attempt => Task.Run(
            async () =>
            {
                try
                {
                    await attempt();
                }
                finally
                {
                    lock (gate)
                    {
                        open--;
                    }

                    changed.Release();
                }
            },
            CancellationToken.None)).ToList();

        while (true)
        {
            List<Waiting> round = [];
            lock (gate)
            {
                if (open == 0)
                {
                    break;
                }

                if (cancellation.IsCancellationRequested)
                {
                    stopped ??= new OperationCanceledException(cancellation);
                }

                // A round goes out when every attempt waits. A call that stops does not wait for the others.
                if (stopped is not null || waiting.Count == open)
                {
                    round = [.. waiting];
                    waiting.Clear();
                }
            }

            if (round.Count == 0)
            {
                await changed.WaitAsync(CancellationToken.None);
                continue;
            }

            if (stopped is null)
            {
                try
                {
                    var answers = await RoundAsync(round, cancellation);
                    for (var i = 0; i < round.Count; i++)
                    {
                        round[i].Answer.SetResult(answers[i]);
                    }

                    continue;
                }
                catch (Exception e)
                {
                    lock (gate)
                    {
                        stopped ??= e;
                    }
                }
            }

            foreach (var request in round)
            {
                request.Answer.SetException(stopped!);
            }
        }

        await Task.WhenAll(tasks);
    }

    protected override Task<Exchange> SendAsync(AttemptRequest request, int number, JsonObject body, CancellationToken cancellation)
    {
        var text = body.ToJsonString(Json.Compact);
        var item = new Waiting(request.Attempt, number, text, Text.Sha256(text));
        if (Journal.Find(item.Attempt, number) is { } sent && sent.Request.Sha256 != item.Sha256)
        {
            throw new DriverException($"The request {number} of {item.Attempt} is not the one that was sent in the batch {sent.Batch.Id ?? "on record"} (work/batches/{Producer.Key}.json): the producer file or the program changed since. Nothing was sent for it.");
        }

        lock (gate)
        {
            if (stopped is not null)
            {
                throw stopped;
            }

            waiting.Add(item);
        }

        changed.Release();
        return item.Answer.Task;
    }

    /// <summary>
    /// One tool at a time: the judges share a database server and a work folder. A result is kept until
    /// the attempt is in the ledger, so an attempt taken up again sends the same requests. A tool that
    /// cannot be run fails its attempt and stops the call; the other attempts keep what they have.
    /// </summary>
    protected override async Task<(string Result, double Seconds)> RunToolAsync(ToolContext context, int request, int index, Func<Task<string>> run, CancellationToken cancellation)
    {
        await oneTool.WaitAsync(cancellation);
        try
        {
            if (stopped is { } reason)
            {
                throw reason;
            }

            if (Journal.ToolResult(context.Attempt, request, index) is { } kept)
            {
                return kept;
            }

            var made = await base.RunToolAsync(context, request, index, run, cancellation);
            Journal.KeepToolResult(context.Attempt, request, index, made.Result, made.Seconds);
            return made;
        }
        catch (ToolFailure e)
        {
            lock (gate)
            {
                stopped ??= new DriverException($"a tool could not be run: {e.Message}");
            }

            throw;
        }
        finally
        {
            oneTool.Release();
        }
    }

    private async Task<List<Exchange>> RoundAsync(List<Waiting> round, CancellationToken cancellation)
    {
        await FindLostAsync(cancellation);
        foreach (var part in Cut(round.Where(item => Journal.Find(item.Attempt, item.Number) is null), item => Text.Utf8.GetByteCount(item.Body), MaxRequests, MaxBytes))
        {
            await SubmitAsync(part, cancellation);
        }

        var answers = new List<Exchange>();
        foreach (var item in round)
        {
            var (batch, request) = Journal.Find(item.Attempt, item.Number)!.Value;
            answers.Add(Read(batch, (await ResultsAsync(batch.Id!, cancellation)).GetValueOrDefault(request.CustomId)));
        }

        return answers;
    }

    /// <summary>
    /// A batch without an identifier: the call that sent it ended before the vendor's answer. The vendor
    /// is asked for its batches of that time, and the one whose results name every request of ours is it.
    /// Where there is none, nothing was created and the requests go out again.
    /// </summary>
    private async Task FindLostAsync(CancellationToken cancellation)
    {
        foreach (var lost in Journal.Unnamed())
        {
            output.WriteLine($"a batch of {lost.Count} requests was being sent at {Text.Utc(lost.SubmittedUtc)} when the call ended: looking for it");
            string? found = null;
            foreach (var id in await CreatedSinceAsync(lost.SubmittedUtc.AddMinutes(-5), lost.Count, cancellation))
            {
                var own = await ResultsAsync(id, cancellation);
                if (lost.Requests.All(request => own.ContainsKey(request.CustomId)))
                {
                    found = id;
                    break;
                }
            }

            if (found is null)
            {
                output.WriteLine("it was not created: its requests are sent now");
                Journal.Remove(lost);
            }
            else
            {
                output.WriteLine($"it is the batch {found}");
                Journal.Name(lost, found);
            }
        }
    }

    /// <summary>The batches of the workspace created since a moment with a number of requests, but for those on record. The vendor lists the newest first.</summary>
    private async Task<List<string>> CreatedSinceAsync(DateTime since, int count, CancellationToken cancellation)
    {
        var ids = new List<string>();
        string? after = null;
        while (true)
        {
            var page = await AskAsync(Batches + "?limit=100" + (after is null ? string.Empty : "&after_id=" + Uri.EscapeDataString(after)), ObjectAsync, cancellation);
            var items = Json.Arr(page, "data") ?? [];
            foreach (var item in items)
            {
                if (!DateTimeOffset.TryParse(Json.Str(item, "created_at"), System.Globalization.CultureInfo.InvariantCulture, out var created) || created.UtcDateTime < since)
                {
                    return ids;
                }

                var requests = Json.Obj(item, "request_counts")?.Sum(pair => pair.Value is JsonValue value && value.TryGetValue<long>(out var own) ? own : 0);
                if (Json.Str(item, "id") is { } id && requests == count && !Journal.Knows(id))
                {
                    ids.Add(id);
                }
            }

            after = Json.Str(page, "last_id");
            if (Json.Bool(page, "has_more") != true || after is null)
            {
                return ids;
            }
        }
    }

    private async Task SubmitAsync(List<Waiting> part, CancellationToken cancellation)
    {
        using var content = new MemoryStream();
        content.Write("{\"requests\":["u8);
        for (var i = 0; i < part.Count; i++)
        {
            content.Write(Text.Utf8.GetBytes($"{(i == 0 ? string.Empty : ",")}{{\"custom_id\":\"{CustomId(part[i].Attempt, part[i].Number)}\",\"params\":{part[i].Body}}}"));
        }

        content.Write("]}"u8);
        using var message = new HttpRequestMessage(HttpMethod.Post, Batches) { Content = new ByteArrayContent(content.GetBuffer(), 0, (int)content.Length) };
        message.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        SetHeaders(message.Headers);

        // On record before it is sent: from here on the batch may exist.
        cancellation.ThrowIfCancellationRequested();
        var batch = Journal.Add(part.Select(item => new BatchRequest(item.Attempt, item.Number, CustomId(item.Attempt, item.Number), item.Sha256)));
        string text;
        HttpStatusCode status;
        try
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            limit.CancelAfter(HttpBound);
            using var response = await Http.SendAsync(message, limit.Token);
            status = response.StatusCode;
            text = await response.Content.ReadAsStringAsync(limit.Token);
        }
        catch (Exception e) when (e is HttpRequestException or IOException || (e is OperationCanceledException && !cancellation.IsCancellationRequested))
        {
            throw new DriverException($"no answer to a batch of {part.Count} requests ({e.GetType().Name}: {Text.OneLine(e.Message, 200)}). Whether it was created is not known: the next call asks the vendor before it sends anything");
        }

        if ((int)status is >= 400 and < 500)
        {
            Journal.Remove(batch);
            throw new DriverException($"the vendor did not take a batch of {part.Count} requests; HTTP {(int)status}: {Text.OneLine(text, 300)}");
        }

        if (Json.Str(Json.TryParse(text), "id") is not { Length: > 0 } id || (int)status is < 200 or > 299)
        {
            throw new DriverException($"no identifier for a batch of {part.Count} requests; HTTP {(int)status}: {Text.OneLine(text, 300)}. Whether it was created is not known: the next call asks the vendor before it sends anything");
        }

        Journal.Name(batch, id);
        output.WriteLine($"batch {id}: {part.Count} requests sent");
    }

    /// <summary>The results of a batch by <c>custom_id</c>, from the file an earlier call kept or from the vendor once the batch has ended.</summary>
    private async Task<Dictionary<string, JsonObject>> ResultsAsync(string id, CancellationToken cancellation)
    {
        if (results.TryGetValue(id, out var known))
        {
            return known;
        }

        var file = Journal.ResultsFile(id);
        if (!File.Exists(file))
        {
            await EndAsync(id, cancellation);
            var part = file + ".part";
            await AskAsync(
                $"{Batches}/{id}/results",
                async (response, bound) =>
                {
                    await using var target = File.Create(part);
                    await response.Content.CopyToAsync(target, bound);
                    return true;
                },
                cancellation);
            File.Move(part, file, overwrite: true);
        }

        var lines = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        foreach (var line in File.ReadLines(file, Text.Utf8))
        {
            if (Json.TryParse(line.Length == 0 ? "null" : line) is JsonObject item && Json.Str(item, "custom_id") is { } name)
            {
                lines[name] = item;
            }
        }

        return results[id] = lines;
    }

    /// <summary>Waits until every request of a batch has its result.</summary>
    private async Task EndAsync(string id, CancellationToken cancellation)
    {
        while (true)
        {
            var state = await AskAsync($"{Batches}/{id}", ObjectAsync, cancellation);
            if (Json.Str(state, "processing_status") == "ended")
            {
                var counts = Json.Obj(state, "request_counts");
                output.WriteLine($"batch {id}: ended, {string.Join(", ", new[] { "succeeded", "errored", "expired", "canceled" }.Select(name => $"{Json.Long(counts, name) ?? 0} {name}"))}");
                return;
            }

            await Task.Delay(TimeSpan.FromSeconds(PollSeconds), cancellation);
        }
    }

    private static async Task<JsonObject> ObjectAsync(HttpResponseMessage response, CancellationToken cancellation)
        => Json.TryParse(await response.Content.ReadAsStringAsync(cancellation)) as JsonObject ?? throw new IOException("the answer is no JSON object");

    /// <summary>A question that changes nothing at the vendor. It is asked again where it fails for a passing cause.</summary>
    private async Task<T> AskAsync<T>(string address, Func<HttpResponseMessage, CancellationToken, Task<T>> read, CancellationToken cancellation)
    {
        for (var failures = 1; ; failures++)
        {
            string problem;
            try
            {
                using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
                limit.CancelAfter(HttpBound);
                using var message = new HttpRequestMessage(HttpMethod.Get, address);
                SetHeaders(message.Headers);
                using var response = await Http.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, limit.Token);
                if (response.IsSuccessStatusCode)
                {
                    return await read(response, limit.Token);
                }

                problem = $"HTTP {(int)response.StatusCode}: {Text.OneLine(await response.Content.ReadAsStringAsync(limit.Token), 300)}";
                if ((int)response.StatusCode is >= 400 and < 500 and not 408 and not 429)
                {
                    throw new DriverException($"the vendor did not answer about a batch; {problem}");
                }
            }
            catch (Exception e) when (e is HttpRequestException or IOException || (e is OperationCanceledException && !cancellation.IsCancellationRequested))
            {
                problem = $"{e.GetType().Name}: {Text.OneLine(e.Message, 200)}";
            }

            if (failures >= MaxReadFailures)
            {
                throw new DriverException($"the vendor did not answer about a batch {failures} times in a row; {problem}");
            }

            output.WriteLine($"asking about a batch failed and is repeated in {PollSeconds:0.###} s; {problem}");
            await Task.Delay(TimeSpan.FromSeconds(PollSeconds), cancellation);
        }
    }

    /// <summary>
    /// The result of one request as the code of an attempt takes it. The vendor bills no request that
    /// errored, expired or was canceled: its tokens are known, and none.
    /// </summary>
    private static Exchange Read(SentBatch batch, JsonObject? line)
    {
        var state = new StreamState();
        state.Notes.Add($"batch {batch.Id}");
        var result = Json.Obj(line, "result");
        string? failure = null;
        switch (Json.Str(result, "type"))
        {
            case "succeeded" when Json.Obj(result, "message") is { } message:
                ReadMessage(message, state);
                break;
            case "errored":
                var error = Json.Obj(Json.Obj(result, "error"), "error") ?? Json.Obj(result, "error");
                failure = $"cause: the API reported {Json.Str(error, "type") ?? "an error"}: {Text.OneLine(Json.Str(error, "message"), 300)}; not billed";
                break;
            case "expired":
                failure = "cause: the batch reached its 24 hours before the request was sent to the model; not billed";
                break;
            case "canceled":
                failure = "cause: the batch was canceled before the request was sent to the model; not billed";
                break;
            default:
                failure = "cause: the results of the batch hold none for the request";
                return new Exchange(state, failure, null, line?.ToJsonString(Json.Compact) ?? string.Empty, batch.SubmittedUtc);
        }

        if (failure is not null)
        {
            (state.Usage["input_tokens"], state.Usage["output_tokens"]) = (0L, 0L);
        }

        return new Exchange(state, failure, null, line!.ToJsonString(Json.Compact) + "\n", batch.SubmittedUtc);
    }

    /// <summary>A whole message in the form a stream builds up.</summary>
    private static void ReadMessage(JsonObject message, StreamState state)
    {
        state.Ended = true;
        state.Model = Json.Str(message, "model");
        state.StopReason = Json.Str(message, "stop_reason");
        if (Json.Str(Json.Obj(message, "stop_details"), "category") is { } category)
        {
            state.Notes.Add($"stop category {category}");
        }

        if (Json.Obj(message, "usage") is { } usage)
        {
            Json.Merge(state.Usage, usage);
        }

        var index = 0;
        foreach (var block in (Json.Arr(message, "content") ?? []).OfType<JsonObject>())
        {
            state.Blocks[index] = block.DeepClone().AsObject();
            switch (Json.Str(block, "type"))
            {
                case "text":
                    state.Reply.Append(Json.Str(block, "text"));
                    break;
                case "thinking":
                    state.Reasoning.Append(Json.Str(block, "thinking"));
                    break;
                case "tool_use":
                    var call = new StreamedCall { Id = Json.Str(block, "id"), Name = Json.Str(block, "name") ?? string.Empty };
                    call.Arguments.Append((Json.Obj(block, "input") ?? []).ToJsonString(Json.Compact));
                    state.Calls[index] = call;
                    break;
            }

            index++;
        }
    }

    public override async ValueTask DisposeAsync()
    {
        journal?.Dispose();
        await base.DisposeAsync();
    }
}
