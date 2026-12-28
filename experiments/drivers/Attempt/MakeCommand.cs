using System.Globalization;
using System.Text.RegularExpressions;
using Experiments.Drivers.Attempts.Channels;

namespace Experiments.Drivers.Attempts;

/// <summary>
/// <c>attempt make</c>: makes the attempts of one producer that the ledger of a run still waits
/// for, one at a time, and writes the ledger after every one of them.
/// </summary>
internal sealed partial class MakeCommand(MakeOptions options, TextWriter output, TextWriter error)
{
    public const int Done = 0;
    public const int Incomplete = 3;

    [GeneratedRegex(@"^earlier requests: (\d+) failed, (\d+) refused, (\d+) interrupted, tokensIn (\d*), tokensOut (\d*), costUsd ([0-9.]*)(?:, unknown (\d+))?(?:; )?")]
    private static partial Regex Earlier();

    /// <summary>
    /// The requests a row has already cost: what a repeated attempt must not lose from the sum.
    /// <see cref="Unknown"/> of them have no tokens and no cost on record (an interrupted request,
    /// a failed one that reported no usage): the sums leave them out, and they are empty where no
    /// earlier request has a value.
    /// </summary>
    internal sealed record History(int Failed, int Refused, int Interrupted, long TokensIn, long TokensOut, decimal CostUsd, int Unknown = 0)
    {
        public bool Any => Failed + Refused + Interrupted > 0;

        /// <summary>Whether any earlier request has tokens on record.</summary>
        public bool Known => Failed + Refused + Interrupted > Unknown;

        public override string ToString()
            => $"earlier requests: {Failed} failed, {Refused} refused, {Interrupted} interrupted, "
               + (Known ? $"tokensIn {TokensIn}, tokensOut {TokensOut}, costUsd {Text.Money(CostUsd)}" : "tokensIn , tokensOut , costUsd ")
               + (Unknown > 0 ? $", unknown {Unknown}" : string.Empty);

        /// <summary>
        /// The history of a row as it stands, with the request the row itself records added to it.
        /// <paramref name="held"/>: the request of a start without a status is not lost, its batch is on record and its result is still to come.
        /// </summary>
        public static History Of(TsvRow row, bool held = false)
        {
            var match = Earlier().Match(row["note"]);
            var history = new History(0, 0, 0, 0, 0, 0m);
            if (match.Success)
            {
                var interrupted = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
                history = new History(
                    int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture),
                    int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture),
                    interrupted,
                    match.Groups[4].Value.Length > 0 ? long.Parse(match.Groups[4].Value, CultureInfo.InvariantCulture) : 0,
                    match.Groups[5].Value.Length > 0 ? long.Parse(match.Groups[5].Value, CultureInfo.InvariantCulture) : 0,
                    match.Groups[6].Value.Length > 0 ? decimal.Parse(match.Groups[6].Value, CultureInfo.InvariantCulture) : 0m,
                    // A note written before the count was kept: an interrupted request never has tokens.
                    match.Groups[7].Success ? int.Parse(match.Groups[7].Value, CultureInfo.InvariantCulture) : interrupted);
            }

            long Tokens(string column) => long.TryParse(row[column], NumberStyles.Integer, CultureInfo.InvariantCulture, out var count) ? count : 0;
            var cost = decimal.TryParse(row["costUsd"], NumberStyles.Float, CultureInfo.InvariantCulture, out var paid) ? paid : 0m;

            // A request whose row records no tokens is counted as unknown, not as zero.
            var known = row["tokensIn"].Trim().Length > 0;
            History Sent(History counted) => known
                ? counted with { TokensIn = counted.TokensIn + Tokens("tokensIn"), TokensOut = counted.TokensOut + Tokens("tokensOut"), CostUsd = counted.CostUsd + cost }
                : counted with { Unknown = counted.Unknown + 1 };
            return row["status"] switch
            {
                AttemptOutcome.Failed => Sent(history with { Failed = history.Failed + 1 }),
                AttemptOutcome.Refused => Sent(history with { Refused = history.Refused + 1 }),
                // A start without a status: the driver was stopped while the request was out. Its tokens are unknown.
                "" when row["startedUtc"].Length > 0 && !held => history with { Interrupted = history.Interrupted + 1, Unknown = history.Unknown + 1 },
                _ => history,
            };
        }
    }

    public async Task<int> RunAsync(CancellationToken cancellation)
    {
        var run = RunFolder.Open(options.RunFolder, options.ProducersDirectory, options.InputsDirectory);
        run.Log = output;
        var producer = Producer.Load(Path.Combine(run.ProducersDirectory, options.Producer + ".json"), options.Producer);
        if (run.ManifestProducers() is { Count: > 0 } listed && !listed.Contains(producer.Key, StringComparer.Ordinal))
        {
            error.WriteLine($"warning: run.json does not list the producer {producer.Key} ({string.Join(", ", listed)}).");
        }

        // The settings the run copied at its freeze or at the addition of the producer: the request
        // they define must be the one the file still defines, and the cost is priced by their list.
        if (run.ProducerSnapshot(producer.Key) is { } snapshot)
        {
            if (Producer.RequestDifferences(snapshot, Producer.ReadObject(producer.File)) is { Count: > 0 } changed)
            {
                throw new DriverException($"{producer.File} defines another request than the settings run.json recorded for {producer.Key} (producerSettings): {string.Join(", ", changed)}. A changed request is a new producer key. Nothing was sent.");
            }

            producer.UseCostOf(Producer.Parse(snapshot, $"run.json producerSettings.{producer.Key}", producer.Key));
        }

        var forbidden = Shared.CorpusLibrary.Forbidden(Path.GetFullPath(Path.Combine(run.Root, "..", "..")));

        var ledger = new Ledger(run.LedgerPath);
        var table = ledger.Read();
        var waiting = table.Rows.Where(row => row["producer"] == producer.Key && Waits(row)).ToList();

        ulong? seed = null;
        if (options.RandomOrder)
        {
            seed = options.Seed ?? (run.Seed is { } recorded ? unchecked((ulong)recorded) : (ulong)DateTime.UtcNow.Ticks);
            new Prng(seed.Value).Shuffle(waiting);
        }

        await using IChannel channel = producer.Protocol switch
        {
            Producer.OpenAi => new OpenAiChannel(producer),
            Producer.Anthropic => new AnthropicChannel(producer),
            Producer.AnthropicBatch => new AnthropicBatchChannel(producer),
            Producer.Client => new ClientChannel(producer),
            Producer.Tool => new ToolChannel(producer),
            "manual" => throw new DriverException($"{producer.File}: the protocol manual has no driver. Its attempts are made by a person."),
            _ => throw new DriverException($"{producer.File}: the protocol \"{producer.Protocol}\" is not known."),
        };

        var cells = channel.SendsPrompt && !File.Exists(run.CellsPath) ? null : run.ReadCells();

        // The variant tools: a model over an API runs the loop of tool calls, the tool takes the cell
        // as one of schema. A client and a package do not serve it: nothing is sent.
        var toolRows = waiting.Where(row => cells?.GetValueOrDefault(row["cell"])?.Variant == ToolsVariant).ToList();
        if (toolRows.Count > 0 && !channel.ServesTools)
        {
            throw new DriverException($"{toolRows.Count} attempts of {producer.Key} are of the variant {ToolsVariant}, which the protocol {producer.Protocol} does not serve: its requests carry no tools of the driver. The variant is made over the protocols openai, anthropic and anthropic-batch.");
        }

        if (toolRows.Count > 0 && !producer.ServesTools)
        {
            throw new DriverException($"{toolRows.Count} attempts of {producer.Key} are of the variant {ToolsVariant}, and its file says that the model takes no tools over its protocol (servesTools).");
        }

        JudgeRunner? judge = null;
        DocumentationCorpus? corpus = null;
        if (toolRows.Count > 0 && channel.RunsToolLoop)
        {
            judge = new JudgeRunner(options.StartJudge);
            judge.Prepare(run, toolRows.Select(row => cells![row["cell"]].Target));
            corpus = DocumentationCorpus.Prepare(run, judge.Root, toolRows.Select(row => cells![row["cell"]].Target));
        }

        // Every prompt is checked before the first request: a changed prompt stops the call with nothing sent.
        var prompts = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        if (channel.SendsPrompt)
        {
            foreach (var row in waiting)
            {
                prompts[row["attempt"]] = Prompt(run, row);
            }
        }

        var most = new[] { options.Limit, channel.StopAfterAttempts, options.MeasureContext ? 1 : (int?)null }.Where(bound => bound is not null).Min();
        output.WriteLine(
            $"{producer.Key} ({producer.Protocol}, channel {producer.Channel}): {waiting.Count} attempts wait"
            + (most is { } bound1 ? $", at most {bound1} in this call" : string.Empty)
            + (seed is { } used ? $", random order with the seed {used}" : ", in the order of the ledger"));

        if (options.DryRun)
        {
            channel.CheckSettings();
            foreach (var row in waiting)
            {
                channel.Check(new AttemptRequest { Attempt = row["attempt"], CellId = row["cell"], Run = run, Options = options, Cell = cells?.GetValueOrDefault(row["cell"]) });
            }

            foreach (var row in waiting.Take(most ?? int.MaxValue))
            {
                output.WriteLine($"would make {row["attempt"]}");
            }

            return Done;
        }

        if (waiting.Count == 0)
        {
            return Done;
        }

        await channel.PrepareAsync(run, options, output, cancellation);
        run.WriteWork("logs", $"make-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{producer.Key}.txt",
            $"producer {producer.Key}\nsite {options.Site}\nseed {seed?.ToString(CultureInfo.InvariantCulture) ?? "none (order of the ledger)"}\nattempts waiting {waiting.Count}\n");

        AttemptRequest RequestOf(TsvRow row) => new()
        {
            Attempt = row["attempt"],
            CellId = row["cell"],
            Run = run,
            Options = options,
            PromptBytes = channel.SendsPrompt ? Prompt(run, row, prompts[row["attempt"]]) : null,
            Cell = cells?.GetValueOrDefault(row["cell"]),
            Tools = judge is not null && corpus is not null && cells?.GetValueOrDefault(row["cell"]) is { Variant: ToolsVariant } toolCell
                ? new ToolContext(run, row["attempt"], toolCell, judge, corpus)
                : null,
            Siblings = [.. table.Rows
                .Where(other => other["cell"] == row["cell"] && other["producer"] == producer.Key && other["attempt"] != row["attempt"])
                .Select(other => other["attempt"])
                .Where(other => File.Exists(Path.Combine(run.AttemptDirectory(other), "reply.md")))
                .Order(StringComparer.Ordinal)],
        };

        if (channel is AnthropicBatchChannel batches)
        {
            return await InBatchesAsync(batches, run, producer, ledger, waiting, most, RequestOf, forbidden, cancellation);
        }

        var made = 0;
        var failures = 0;
        var refusals = 0;
        var consecutive = 0;
        var skipped = 0;
        string? stopped = null;
        foreach (var row in waiting)
        {
            if (most is { } bound && made >= bound)
            {
                stopped = $"the bound of {bound} attempts of this call is reached";
                break;
            }

            if (made > 0 && channel.PauseSeconds > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(channel.PauseSeconds), cancellation);
            }

            var attempt = row["attempt"];

            // The row as the ledger has it now: another call of the driver may have made the attempt meanwhile.
            var current = ledger.Read().Rows.FirstOrDefault(candidate => candidate["attempt"] == attempt);
            if (current is null || !Waits(current))
            {
                output.WriteLine($"{attempt}: no longer waits, left as it is");
                skipped++;
                continue;
            }

            var history = History.Of(current);
            var request = RequestOf(row);

            // The start is written before the request goes out, so a request cut off from outside leaves a trace.
            // What the row recorded of an earlier request moves into the note with it.
            ledger.Update(attempt, Opening(Text.Utc(DateTime.UtcNow), history));

            AttemptOutcome outcome;
            try
            {
                outcome = await channel.MakeAsync(request, cancellation);
            }
            catch (DriverException)
            {
                // The channel stopped before it sent anything: the row goes back to what it was.
                ledger.Update(attempt, AsItWas(current));
                throw;
            }

            Record(run, producer, ledger, attempt, outcome, history, forbidden);
            made++;

            if (outcome.Status == AttemptOutcome.Failed)
            {
                failures++;
                consecutive++;
                if (consecutive >= options.MaxConsecutiveFailures)
                {
                    stopped = $"{consecutive} requests failed in a row";
                    break;
                }
            }
            else
            {
                consecutive = 0;
                refusals += outcome.Status == AttemptOutcome.Refused ? 1 : 0;
            }

            if (outcome.StopRun is not null)
            {
                stopped = outcome.StopRun;
                break;
            }
        }

        var left = waiting.Count - made - skipped;
        output.WriteLine($"made {made} attempts, {failures} failed, {refusals} refused, {left} still wait" + (stopped is null ? string.Empty : $"; stopped: {stopped}"));
        return failures > 0 || refusals > 0 || left > 0 ? Incomplete : Done;
    }

    /// <summary>
    /// The attempts of a channel that sends them in batches: all of them are under way at once, and the
    /// channel puts the requests that wait into one batch a round. A row gets its result when its
    /// attempt is done. Where the call stops, a row whose request is in a batch on record keeps its
    /// start and the next call collects it; a row of which nothing was sent goes back to what it was.
    /// </summary>
    private async Task<int> InBatchesAsync(
        AnthropicBatchChannel channel, RunFolder run, Producer producer, Ledger ledger, List<TsvRow> waiting, int? most,
        Func<TsvRow, AttemptRequest> requestOf, IReadOnlyList<string> forbidden, CancellationToken cancellation)
    {
        // The rows as the ledger has them now. A row without a status whose request is on record was sent by an
        // earlier call: it is collected, before anything new. What is on record of any other row is of an attempt already in the ledger.
        var rows = ledger.Read().Rows.ToLookup(row => row["attempt"], StringComparer.Ordinal);
        var current = waiting.Select(row => rows[row["attempt"]].FirstOrDefault()).OfType<TsvRow>().Where(Waits).ToList();
        bool Held(TsvRow row) => row["status"].Length == 0 && channel.Holds(row["attempt"]);
        var chosen = current.OrderBy(row => Held(row) ? 0 : 1).Take(most ?? int.MaxValue).Select(row => (Row: row, Held: Held(row), History: History.Of(row, Held(row)))).ToList();
        channel.Forget([.. chosen.Where(item => !item.Held).Select(item => item.Row["attempt"])]);
        if (chosen.Count(item => item.Held) is > 0 and var held)
        {
            output.WriteLine($"{held} attempts are in batches an earlier call sent: they are collected, not sent again");
        }

        var now = Text.Utc(DateTime.UtcNow);
        ledger.Update([.. chosen.Select(item => (item.Row["attempt"], (IReadOnlyDictionary<string, string>)Opening(item.Held && item.Row["startedUtc"].Length > 0 ? item.Row["startedUtc"] : now, item.History)))]);

        var gate = new object();
        int made = 0, failures = 0, refusals = 0;
        string? stopped = null;
        Exception? first = null;
        async Task MakeOneAsync(TsvRow row, History history)
        {
            var attempt = row["attempt"];
            AttemptOutcome outcome;
            try
            {
                outcome = await channel.MakeAsync(requestOf(row), cancellation);
            }
            catch (Exception e) when (e is DriverException or OperationCanceledException)
            {
                lock (gate)
                {
                    first ??= e;
                    if (!channel.Holds(attempt))
                    {
                        ledger.Update(attempt, AsItWas(row));
                    }
                }

                return;
            }

            lock (gate)
            {
                Record(run, producer, ledger, attempt, outcome, history, forbidden);
                channel.Forget([attempt]);
                made++;
                failures += outcome.Status == AttemptOutcome.Failed ? 1 : 0;
                refusals += outcome.Status == AttemptOutcome.Refused ? 1 : 0;
                stopped ??= outcome.StopRun;
            }
        }

        await channel.RunAsync([.. chosen.Select(item => (Func<Task>)(() => MakeOneAsync(item.Row, item.History)))], cancellation);

        var onRecord = chosen.Count(item => channel.Holds(item.Row["attempt"]));
        if (first is DriverException && made == 0 && onRecord == 0)
        {
            throw first;
        }

        var left = waiting.Count - made;
        stopped ??= first is OperationCanceledException ? "the call was interrupted" : first?.Message;
        stopped ??= left > 0 && most is { } bound ? $"the bound of {bound} attempts of this call is reached" : null;
        output.WriteLine($"made {made} attempts, {failures} failed, {refusals} refused, {left} still wait" + (stopped is null ? string.Empty : $"; stopped: {stopped}"));
        if (onRecord > 0)
        {
            output.WriteLine($"{onRecord} of them have requests in batches on record (work/batches/). The vendor goes on with a batch that was sent, and the same call collects it. Its results are kept for 29 days.");
        }

        return failures > 0 || refusals > 0 || left > 0 ? Incomplete : Done;
    }

    /// <summary>The cells of a row whose attempt begins: a start, and what the row recorded of earlier requests in the note.</summary>
    private static Dictionary<string, string> Opening(string startedUtc, History history)
    {
        var opening = Ledger.Columns.SkipWhile(column => column != "model").ToDictionary(column => column, _ => string.Empty);
        opening["startedUtc"] = startedUtc;
        opening["note"] = history.Any ? history.ToString() : string.Empty;
        return opening;
    }

    /// <summary>The cells an attempt writes, as the row had them before it.</summary>
    private static Dictionary<string, string> AsItWas(TsvRow row)
        => Ledger.Columns.SkipWhile(column => column != "model").ToDictionary(column => column, column => row[column]);

    /// <summary>Writes what an attempt gave: its files, its row and a line of output.</summary>
    private void Record(RunFolder run, Producer producer, Ledger ledger, string attempt, AttemptOutcome outcome, History history, IReadOnlyList<string> forbidden)
    {
        // A reply that holds a name a prompt must not hold shows a trace of the tool or of a search: refused.
        if (outcome.Status is AttemptOutcome.Ok or AttemptOutcome.Truncated
            && ForbiddenIn(outcome.Reply ?? string.Empty, forbidden) is { Count: > 0 } names)
        {
            outcome.Refuse(string.Join("; ", names.Select(name => $"the reply holds the forbidden name '{name}' (prompts/forbidden.txt)")));
        }

        Store(run, attempt, outcome);
        ledger.Update(attempt, Cells(producer, outcome, history));

        output.WriteLine(
            $"{attempt}: {outcome.Status}"
            + (outcome.Seconds is { } seconds ? $", {Text.Seconds(seconds)} s" : string.Empty)
            + (outcome.TokensIn is { } tokensIn ? $", {tokensIn} in" : string.Empty)
            + (outcome.TokensOut is { } tokensOut ? $", {tokensOut} out" : string.Empty)
            + (outcome.Reason is { } reason ? $" - {Text.OneLine(reason, 200)}" : string.Empty));
    }

    /// <summary>The variant whose attempts run the loop of tool calls.</summary>
    private const string ToolsVariant = StreamingChannel.ToolsVariant;

    /// <summary>The head of the note of a row that <c>exp repair</c> carried over from a first attempt. Such a row was no request and never waits.</summary>
    public const string CarriedPrefix = "carried from ";

    /// <summary>The names of <c>prompts/forbidden.txt</c> the text holds, compared without regard to case.</summary>
    internal static List<string> ForbiddenIn(string text, IReadOnlyList<string> forbidden)
        => [.. forbidden.Where(name => text.Contains(name, StringComparison.OrdinalIgnoreCase))];

    /// <summary>
    /// Whether a row is made in this call: one not made yet, a failed one with <c>--retry-failed</c>
    /// (a failed row is one without a reply for a cause of the infrastructure: a reply cut by a time
    /// bound is truncated and stays), a refused one with <c>--retry-refused</c>.
    /// </summary>
    private bool Waits(TsvRow row) => row["note"].StartsWith(CarriedPrefix, StringComparison.Ordinal) ? false : row["status"] switch
    {
        "" => true,
        AttemptOutcome.Failed => options.RetryFailed,
        AttemptOutcome.Refused => options.RetryRefused,
        _ => false,
    };

    /// <summary>
    /// The bytes of the prompt that are sent: the bytes whose SHA-256 the ledger carries. The file is
    /// sent as it is. Where a checkout turned its line ends into CRLF, the LF form is sent, which is
    /// the form the hash was computed over. Any other difference stops the call.
    /// </summary>
    private static byte[] Prompt(RunFolder run, TsvRow row, byte[]? expected = null)
    {
        var path = run.PromptPath(row);
        var bytes = File.ReadAllBytes(path);
        var hash = row["promptSha256"].Trim().ToLowerInvariant();
        if (hash.Length == 0)
        {
            throw new DriverException($"The attempt {row["attempt"]} has no promptSha256 in the ledger.");
        }

        if (Text.Sha256(bytes) != hash)
        {
            var lf = Text.Lf(bytes);
            if (Text.Sha256(lf) != hash)
            {
                throw new DriverException($"{path} does not have the SHA-256 the ledger records for {row["attempt"]} ({hash}). The prompt changed after the ledger was written. Nothing was sent.");
            }

            bytes = lf;
        }

        if (expected is not null && !bytes.AsSpan().SequenceEqual(expected))
        {
            throw new DriverException($"{path} changed while the attempts were being made.");
        }

        return bytes;
    }

    /// <summary>Writes the files of the attempt folder: the reply, or the refused reply with its reason.</summary>
    private static void Store(RunFolder run, string attempt, AttemptOutcome outcome)
    {
        var folder = run.AttemptDirectory(attempt);
        switch (outcome.Status)
        {
            case AttemptOutcome.Ok or AttemptOutcome.Truncated:
                Directory.CreateDirectory(folder);
                File.WriteAllText(Path.Combine(folder, "reply.md"), Text.Lf(outcome.Reply ?? string.Empty), Text.Utf8);
                foreach (var (name, content) in outcome.Files)
                {
                    File.WriteAllText(Path.Combine(folder, name), content, Text.Utf8);
                }

                break;

            case AttemptOutcome.Refused:
                Directory.CreateDirectory(folder);
                var number = Directory.GetFiles(folder, "refused-*.txt").Length + 1;
                File.WriteAllText(Path.Combine(folder, $"refused-{number}.txt"), (outcome.Reason ?? string.Empty) + "\n", Text.Utf8);
                if (outcome.Reply is not null)
                {
                    File.WriteAllText(Path.Combine(folder, $"refused-{number}.md"), Text.Lf(outcome.Reply), Text.Utf8);
                }

                break;
        }
    }

    private Dictionary<string, string> Cells(Producer producer, AttemptOutcome outcome, History history)
    {
        static string Count(long? value) => value is { } count ? Text.Number(count) : string.Empty;

        var notes = new List<string>();
        if (history.Any)
        {
            notes.Add(history.ToString());
        }

        if (outcome.Reason is not null)
        {
            notes.Add(Text.OneLine(outcome.Reason, 600));
        }

        notes.AddRange(outcome.Notes.Select(note => Text.OneLine(note, 300)));

        return new Dictionary<string, string>
        {
            ["model"] = outcome.Model ?? producer.Model ?? string.Empty,
            ["version"] = outcome.Version ?? producer.Version ?? string.Empty,
            ["channel"] = producer.Channel,
            ["frontend"] = outcome.Frontend ?? string.Empty,
            ["site"] = options.Site ?? string.Empty,
            ["startedUtc"] = Text.Utc(outcome.StartedUtc),
            ["seconds"] = outcome.Seconds is { } seconds ? Text.Seconds(seconds) : string.Empty,
            ["secondsToFirstToken"] = outcome.SecondsToFirstToken is { } first ? Text.Seconds(first) : string.Empty,
            ["tokensIn"] = Count(outcome.TokensIn),
            ["tokensOut"] = Count(outcome.TokensOut),
            ["tokensReasoning"] = Count(outcome.TokensReasoning),
            ["tokensCacheRead"] = Count(outcome.TokensCacheRead),
            ["tokensCacheWrite"] = Count(outcome.TokensCacheWrite),
            ["costUsd"] = outcome.CostUsd is { } cost ? Text.Money(cost) : string.Empty,
            ["costBasis"] = outcome.CostUsd is null ? string.Empty : outcome.CostBasis ?? string.Empty,
            ["status"] = outcome.Status,
            ["note"] = string.Join("; ", notes),
        };
    }
}
