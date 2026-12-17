using System.Text;
using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>
/// `exp summary`: writes `summary.md` from the ledger, the cells and `items.tsv`. Every table
/// belongs to one population and one variant: populations are never pooled. Every share stands
/// beside its count and its denominator.
/// </summary>
internal static class Summary
{
    public static readonly Command Command = new(
        "summary",
        "summary <run folder> [--seed <seed of the bootstrap>]",
        ["seed"],
        [],
        Run);

    private const string Received = "as received";
    private const string Normalized = "normalized";

    /// <summary>What `items.tsv` holds about one attempt.</summary>
    private sealed class Judged
    {
        public int? Reached;
        public int? ReachedNormalized;
        public List<(string Item, string Status, string StatusNormalized, string Outcome)> Items = [];
    }

    /// <summary>One judged attempt under one of the two verdicts.</summary>
    private sealed record View(int Reached, IReadOnlyList<(string Item, bool Agrees)> Items)
    {
        public bool EveryItemAgrees => Items.Count > 0 && Items.All(item => item.Agrees);
    }

    /// <summary>The judged attempts of one producer over one cell: the unit the bootstrap resamples.</summary>
    private sealed record Unit(string Cell, IReadOnlyList<View> Attempts);

    private sealed record Measure(string Label, Func<Unit, (double Count, double Of)> Of);

    private static readonly Measure ItemsPerAttempt = new("items that agree, per attempt", unit =>
        (unit.Attempts.Sum(attempt => attempt.Items.Count(item => item.Agrees)), unit.Attempts.Sum(attempt => attempt.Items.Count)));

    private static readonly Measure AttemptsEveryItem = new("attempts whose every item agrees", unit =>
        (unit.Attempts.Count(attempt => attempt.EveryItemAgrees), unit.Attempts.Count(attempt => attempt.Items.Count > 0)));

    private static readonly Measure CellsEveryItem = new("cells whose every item agrees, best of n", unit =>
        (unit.Attempts.Any(attempt => attempt.EveryItemAgrees) ? 1 : 0, unit.Attempts.Any(attempt => attempt.Items.Count > 0) ? 1 : 0));

    private static readonly Measure[] Measures =
    [
        Level(0, "unreadable"),
        Level(1, "read"),
        Level(2, "compiled"),
        Level(3, "accepted"),
        AttemptsEveryItem,
        ItemsPerAttempt,
        new("cells that reached level 3, best of n", unit => (unit.Attempts.Any(attempt => attempt.Reached >= 3) ? 1 : 0, 1)),
        CellsEveryItem,
        new("items that agree, best of n", unit =>
        {
            var names = unit.Attempts.SelectMany(attempt => attempt.Items.Select(item => item.Item)).Distinct(StringComparer.Ordinal).ToList();
            return (names.Count(name => unit.Attempts.Any(attempt => attempt.Items.Any(item => item.Item == name && item.Agrees))), names.Count);
        }),
    ];

    private static readonly Measure[] PairedMeasures = [ItemsPerAttempt, AttemptsEveryItem, CellsEveryItem];

    private static Measure Level(int level, string name) =>
        new($"attempts whose highest level is {level} ({name})", unit => (unit.Attempts.Count(attempt => attempt.Reached == level), unit.Attempts.Count));

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var text = Write(run, context, arguments.Option("seed"));
        Text.Write(run.SummaryFile, text);
        context.Out.WriteLine($"{run.Name}: summary.md written.");
        return 0;
    }

    private static string Write(RunFolder run, Context context, string? seedOption)
    {
        var manifest = run.ReadManifest();
        var cells = run.Cells();
        var ledger = run.ReadLedger();
        var items = File.Exists(run.ItemsFile) ? Tsv.Read(run.ItemsFile) : new Tsv(Items.Columns);
        var seed = seedOption ?? manifest["seed"]?.ToString() ?? "1";

        var judged = new Dictionary<string, Judged>(StringComparer.Ordinal);
        foreach (var row in items.Rows)
        {
            if (!judged.TryGetValue(row["attempt"], out var entry))
            {
                judged[row["attempt"]] = entry = new Judged();
            }

            entry.Reached ??= int.TryParse(row["reached"], out var reached) ? reached : null;
            entry.ReachedNormalized ??= int.TryParse(row["reachedNormalized"], out var reachedNormalized) ? reachedNormalized : null;
            if (row["item"].Length > 0)
            {
                entry.Items.Add((row["item"], row["status"], row["statusNormalized"], row["outcome"]));
            }
        }

        // The channel of a row, or of the settings of its producer where the row names none.
        var producerChannel = new Dictionary<string, string>(StringComparer.Ordinal);
        string Channel(Tsv.Row row)
        {
            if (row["channel"].Length > 0)
            {
                return row["channel"];
            }

            if (!producerChannel.TryGetValue(row["producer"], out var channel))
            {
                channel = "not recorded";
                try
                {
                    var file = Path.Combine(Layout.Find(context, run.Folder).Producers, row["producer"] + ".json");
                    if (File.Exists(file) && Text.ReadJsonObject(file)["channel"]?.ToString() is { Length: > 0 } named)
                    {
                        channel = named;
                    }
                }
                catch (ExpException)
                {
                    // A summary is written from the run alone where the settings cannot be read.
                }

                producerChannel[row["producer"]] = channel;
            }

            return channel;
        }

        var producers = (manifest["producers"] as JsonArray ?? []).Select(node => node?.ToString() ?? string.Empty)
            .Concat(ledger.Rows.Select(row => row["producer"]).Order(StringComparer.Ordinal))
            .Where(producer => producer.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        var populations = Inputs.Populations.Concat(cells.Select(cell => cell.Population).Order(StringComparer.Ordinal))
            .Distinct(StringComparer.Ordinal).Where(population => cells.Any(cell => cell.Population == population)).ToList();
        var normalizedBasis = Items.OutcomeFromNormalized(manifest);
        var cutoffs = manifest["trainingCutoffs"] as JsonObject ?? [];
        var firstPublic = FirstPublic(run, context, manifest, cells);

        var md = new StringBuilder();
        md.Append($"# Summary of {run.Name}\n\n");
        md.Append("Generated by `exp summary` from `attempts.tsv`, `cells.tsv` and `items.tsv`.\n\n");
        md.Append("| | |\n|---|---|\n");
        md.Append($"| Protocol | {manifest["protocol"]} |\n");
        md.Append($"| Commit | {manifest["commit"]?.ToString() ?? "not recorded"}{(manifest["treeClean"] is JsonValue clean ? clean.GetValue<bool>() ? ", clean tree" : ", tree with changes" : string.Empty)} |\n");
        md.Append($"| Templates | {string.Join(", ", run.Templates(manifest).OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => $"`{pair.Key}`: `{pair.Value}`"))} |\n");
        // A producer added after the run was frozen (`exp run add-producer`) is marked with the date and the commit of its addition.
        var added = (manifest["addedProducers"] as JsonArray ?? []).OfType<JsonObject>()
            .Where(entry => entry["producer"]?.ToString() is { Length: > 0 })
            .GroupBy(entry => entry["producer"]!.ToString(), StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        string Named(string producer) => added.TryGetValue(producer, out var entry)
            ? $"`{producer}` (added {entry["date"]?.ToString() ?? "on a date not recorded"}"
                + (entry["commit"]?.ToString() is { Length: > 0 } commit ? $" at commit {commit[..Math.Min(12, commit.Length)]}" : string.Empty)
                + (entry["attempts"]?.ToString() is { Length: > 0 } count ? $", {count} attempts per cell" : string.Empty) + ")"
            : $"`{producer}`";
        md.Append($"| Producers | {string.Join(", ", producers.Select(Named))} |\n");
        if (manifest["attemptsOf"] is JsonObject attemptsOf && attemptsOf.Count > 0)
        {
            md.Append($"| Attempts per cell | {manifest["attemptsPerCell"]}, and {string.Join(", ", attemptsOf.Select(pair => $"`{pair.Key}` {pair.Value}"))} |\n");
        }

        if (manifest["excludedCells"] is JsonObject excludedCells && excludedCells.Count > 0)
        {
            md.Append($"| Cells a producer could not take | {string.Join(", ", excludedCells.Select(pair => $"`{pair.Key}` {(pair.Value?["cells"] as JsonArray)?.Count ?? 0} cells with a prompt longer than {pair.Value?["maxPromptCharacters"]} characters"))} |\n");
        }

        if (manifest["assistance"] is JsonArray assistance && assistance.Count > 0)
        {
            md.Append($"| Help of a model in the tool and the judges | {string.Join(" ", assistance.Select(node => node?.ToString()))} |\n");
        }

        md.Append($"| Cells | {cells.Count} |\n");
        md.Append($"| Seed of the sample | {manifest["seed"]?.ToString() ?? "not recorded"} |\n");
        md.Append($"| Bootstrap | {Stats.Resamples} resamples of cells, seed `{seed}`, 95 % percentile interval |\n");
        md.Append($"| Outcome of an item is read from | the verdict {(normalizedBasis ? "after normalization" : Received + ", a deviation from the method")} |\n\n");
        md.Append("How to read the tables:\n\n");
        md.Append("- A share is written as `count/denominator (percent)`. An interval is the 95 % bootstrap interval over cells: cells are resampled, attempts of one cell stay together.\n");
        md.Append("- Levels: 0 unreadable, 1 read, 2 compiled, 3 accepted. An item is at level 4 when it agrees with its reference rows.\n");
        md.Append("- Every artifact has two verdicts: as received, and after normalization of the file envelope.\n");
        md.Append("- Per attempt: every judged attempt counts. Best of n: a cell counts once, with its best attempt.\n");
        md.Append("- A denominator of attempts holds the attempts that have a verdict. Refused and failed attempts and attempts not yet judged are counted in the first table of each section and enter no share.\n");
        md.Append("- Quantiles are interpolated linearly between the two nearest order statistics.\n");
        md.Append("- Numbers of different populations are never pooled. Channels are never mixed in one number of time or cost.\n");
        if (added.Count > 0)
        {
            md.Append("- A producer marked `added` joined the run after its freeze, over the same cells, prompts and judge. It may have seen the inputs and the replies of the others once they were public: its results are read with the date of its attempts (METHODOLOGY 3.4), and its times are compared only where they were measured at the same site.\n");
        }

        foreach (var population in populations)
        {
            var variants = cells.Where(cell => cell.Population == population).Select(cell => cell.Variant).Distinct(StringComparer.Ordinal).ToList();
            foreach (var variant in variants)
            {
                var group = cells.Where(cell => cell.Population == population && cell.Variant == variant).ToList();
                var ids = group.Select(cell => cell.Id).ToHashSet(StringComparer.Ordinal);
                var rows = ledger.Rows.Where(row => ids.Contains(row["cell"])).ToList();
                md.Append($"\n## Population `{population}`, variant `{variant}`\n\n{group.Count} cells.\n");
                VariantNote(md, variant, manifest, rows, producers);

                Attempts(md, group, rows, producers, judged);
                foreach (var kind in new[] { Received, Normalized })
                {
                    Correctness(md, kind, $"{seed}|{population}|{variant}", group, rows, producers, judged);
                }

                Cutoffs(md, group, rows, producers, judged, cutoffs, firstPublic);
                Paired(md, $"{seed}|{population}|{variant}", group, rows, producers, judged);
                Outcomes(md, rows, producers, judged);
                Time(md, rows, producers, Channel);
                Cost(md, rows, producers, judged, Channel);
                Timings(md, run, ids);
            }

            Variants(md, $"{seed}|{population}", cells.Where(cell => cell.Population == population).ToList(), variants, ledger, producers, judged);
        }

        return md.ToString();
    }

    /// <summary>`origin.firstPublic` of every input of the run, read from the inputs; empty where the inputs cannot be read.</summary>
    private static Dictionary<string, string> FirstPublic(RunFolder run, Context context, JsonObject manifest, List<Cell> cells)
    {
        var dates = new Dictionary<string, string>(StringComparer.Ordinal);
        string root;
        try
        {
            root = PromptsRender.InputsRoot(Layout.Find(context, run.Folder), manifest, null);
        }
        catch (ExpException)
        {
            return dates;
        }

        foreach (var input in cells.Select(cell => cell.Input).Distinct(StringComparer.Ordinal))
        {
            var file = Path.Combine(root, input, "input.json");
            try
            {
                if (File.Exists(file) && Text.ReadJsonObject(file)["origin"]?["firstPublic"]?.ToString() is { Length: > 0 } date)
                {
                    dates[input] = date;
                }
            }
            catch (ExpException)
            {
                // An input that cannot be read has no date: its cells count as of an unknown date.
            }
        }

        return dates;
    }

    /// <summary>
    /// Correctness after normalization apart for the cells whose input was public by the training
    /// cutoff of the model of a producer and those public after it (METHODOLOGY 3.4).
    /// </summary>
    private static void Cutoffs(StringBuilder md, List<Cell> group, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged, JsonObject cutoffs, Dictionary<string, string> firstPublic)
    {
        var withUnits = producers.Where(producer => Units(group, rows, producer, Normalized, judged).Count > 0).ToList();
        if (withUnits.Count == 0)
        {
            return;
        }

        var input = group.ToDictionary(cell => cell.Id, cell => cell.Input, StringComparer.Ordinal);
        md.Append("\n### Correctness by the training cutoff\n\nAfter normalization, apart for the cells whose input was first public by the training cutoff of the model and those first public after it (METHODOLOGY 3.4). A cutoff that is a month counts the whole month.\n\n");
        md.Append("| Producer | Training cutoff | Cells public by it | items that agree, per attempt | Cells public after it | items that agree, per attempt | Cells of no date |\n|---|---|---|---|---|---|---|\n");
        foreach (var producer in withUnits)
        {
            var units = Units(group, rows, producer, Normalized, judged);
            var cutoff = cutoffs[producer]?.ToString();
            if (cutoff is not { Length: > 0 })
            {
                md.Append($"| `{producer}` | not stated | | | | | {units.Count} |\n");
                continue;
            }

            var dated = units.Where(unit => firstPublic.ContainsKey(input[unit.Cell])).ToList();
            var before = dated.Where(unit => ProducerFile.PublicByCutoff(firstPublic[input[unit.Cell]], cutoff)).ToList();
            var after = dated.Except(before).ToList();
            var (b, bOf) = Total(before, ItemsPerAttempt);
            var (a, aOf) = Total(after, ItemsPerAttempt);
            md.Append($"| `{producer}` | {cutoff} | {before.Count} | {Share(b, bOf)} | {after.Count} | {Share(a, aOf)} | {units.Count - dated.Count} |\n");
        }
    }

    /// <summary>What the rows of a further variant stand for.</summary>
    private static void VariantNote(StringBuilder md, string variant, JsonObject manifest, List<Tsv.Row> rows, List<string> producers)
    {
        if (variant == Renderer.Repair)
        {
            var from = (manifest["repair"] as JsonObject)?["from"]?.ToString() ?? "not recorded";
            md.Append($"\nA repair attempt is a second request, made after the attempt of the same input, target and number under the variant `{from}`: its prompt holds the first prompt, the first reply and what the judge found in it after normalization. ");
            md.Append($"Its time and cost are those of the second request alone. The first round's stand in the sections of the variant `{from}`. ");
            md.Append("A row is carried where the first attempt left nothing to repair, where the producer has no second round (the tool), or where the first attempt has no reply: it keeps the first status and the first reply, and has no time and no cost.\n\n");
            foreach (var producer in producers)
            {
                var own = rows.Where(row => row["producer"] == producer).ToList();
                if (own.Count == 0)
                {
                    continue;
                }

                var carried = own.Where(Ledger.Carried).ToList();
                var reasons = carried.GroupBy(row => row["note"].Split(": ", 2) is [_, var reason] ? reason.Split(';')[0] : "carried").OrderBy(group => group.Key, StringComparer.Ordinal);
                md.Append($"- `{producer}`: {own.Count} rows, {own.Count - carried.Count} second requests, {carried.Count} carried");
                md.Append(carried.Count == 0 ? ".\n" : $" ({string.Join("; ", reasons.Select(group => $"{group.Count()} {group.Key}"))}).\n");
            }
        }
        else if (variant == Renderer.Tools)
        {
            md.Append("\nAn attempt of the variant `tools` is several requests: the model calls the tools of the request and answers at last without a call. Its time is the whole loop, the tools included, its time to the first token that of the first request, and its tokens and cost the sums over its requests.\n");
        }
        else if (variant == Renderer.Docs)
        {
            md.Append("\nThe prompt of the variant `docs` is the prompt of `schema` with excerpts of the documentation of the target, retrieved for the input. A target without documentation in the corpus has no cell of this variant.\n");
        }
    }

    private static View? ViewOf(Judged? judged, string kind)
    {
        if (judged is null || (kind == Received ? judged.Reached : judged.ReachedNormalized) is not { } reached)
        {
            return null;
        }

        return new View(reached, [.. judged.Items.Select(item => (item.Item, (kind == Received ? item.Status : item.StatusNormalized) == Items.Agrees))]);
    }

    /// <summary>The units of a producer over the given cells: one per cell that has at least one judged attempt.</summary>
    private static List<Unit> Units(IEnumerable<Cell> cells, IEnumerable<Tsv.Row> rows, string producer, string kind, Dictionary<string, Judged> judged)
    {
        var byCell = rows.Where(row => row["producer"] == producer).ToLookup(row => row["cell"], StringComparer.Ordinal);
        var units = new List<Unit>();
        foreach (var cell in cells)
        {
            var views = byCell[cell.Id].Select(row => ViewOf(judged.GetValueOrDefault(row["attempt"]), kind)).OfType<View>().ToList();
            if (views.Count > 0)
            {
                units.Add(new Unit(cell.Id, views));
            }
        }

        return units;
    }

    private static (double Count, double Of) Total(IEnumerable<Unit> units, Measure measure)
    {
        double count = 0, of = 0;
        foreach (var unit in units)
        {
            var (c, o) = measure.Of(unit);
            count += c;
            of += o;
        }

        return (count, of);
    }

    private static (double Low, double High)? Interval(IReadOnlyList<Unit> units, Measure measure, string seed)
    {
        var parts = units.Select(measure.Of).ToArray();
        return Stats.Bootstrap(parts.Length, seed, sample =>
        {
            double count = 0, of = 0;
            foreach (var index in sample)
            {
                count += parts[index].Count;
                of += parts[index].Of;
            }

            return of == 0 ? null : count / of;
        });
    }

    private static string Share(double count, double of) =>
        of == 0 ? $"{Number(count)}/0" : $"{Number(count)}/{Number(of)} ({Text.Invariant(100 * count / of, "0.0")} %)";

    private static string Number(double value) => Text.Invariant(value, "0.####");

    private static string Percent((double Low, double High)? interval, string unit = "%") =>
        interval is { } known ? $"{Text.Invariant(100 * known.Low, "0.0")} to {Text.Invariant(100 * known.High, "0.0")} {unit}" : "none";

    private static void Attempts(StringBuilder md, List<Cell> group, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged)
    {
        md.Append("\n### Attempts\n\n");
        md.Append("| Producer | Rows of the ledger | ok | truncated | refused | failed | not made | Judged as received | Judged normalized | Cells without a reply |\n");
        md.Append("|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            var own = rows.Where(row => row["producer"] == producer).ToList();
            if (own.Count == 0)
            {
                md.Append($"| `{producer}` | 0 | | | | | | | | all {group.Count} |\n");
                continue;
            }

            int Status(string status) => own.Count(row => row["status"] == status);
            var without = group.Where(cell => !own.Any(row => row["cell"] == cell.Id && Ledger.HasReply(row["status"]))).Select(cell => cell.Id).ToList();
            md.Append($"| `{producer}` | {own.Count} | {Status(Ledger.Ok)} | {Status(Ledger.Truncated)} | {Status(Ledger.Refused)} | {Status(Ledger.Failed)} | {Status(string.Empty)} ");
            md.Append($"| {own.Count(row => judged.GetValueOrDefault(row["attempt"])?.Reached is not null)} | {own.Count(row => judged.GetValueOrDefault(row["attempt"])?.ReachedNormalized is not null)} ");
            // The cells are named while the list is short. A longer one is the rows of the ledger without `ok` and `truncated`.
            md.Append($"| {(without.Count == 0 ? "none" : without.Count == group.Count ? $"all {group.Count}" : without.Count > 40 ? without.Count.ToString() : $"{without.Count}: {string.Join(", ", without)}")} |\n");
        }
    }

    private static void Correctness(StringBuilder md, string kind, string seed, List<Cell> group, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged)
    {
        var byProducer = producers.ToDictionary(producer => producer, producer => Units(group, rows, producer, kind, judged), StringComparer.Ordinal);
        if (byProducer.Values.All(units => units.Count == 0))
        {
            return;
        }

        md.Append($"\n### Correctness, verdict {kind}\n\n");
        md.Append("| Producer | Measure | Share | 95 % interval | Cells |\n|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            var units = byProducer[producer];
            foreach (var measure in units.Count == 0 ? [] : Measures)
            {
                var (count, of) = Total(units, measure);
                md.Append($"| `{producer}` | {measure.Label} | {Share(count, of)} | {Percent(Interval(units, measure, $"{seed}|{producer}|{kind}"))} | {units.Count} |\n");
            }
        }

        // Where a producer lacks cells, every producer is also shown over the cells all of them have.
        var withUnits = producers.Where(producer => byProducer[producer].Count > 0).ToList();
        if (withUnits.Count < 2)
        {
            return;
        }

        var common = withUnits.Select(producer => byProducer[producer].Select(unit => unit.Cell)).Aggregate((left, right) => left.Intersect(right, StringComparer.Ordinal)).ToHashSet(StringComparer.Ordinal);
        if (withUnits.All(producer => byProducer[producer].Count == common.Count))
        {
            return;
        }

        md.Append($"\nOver the {common.Count} cells every producer has a verdict for ({kind}):\n\n");
        md.Append("| Producer | Measure | Share | 95 % interval | Cells |\n|---|---|---|---|---|\n");
        foreach (var producer in withUnits)
        {
            var units = byProducer[producer].Where(unit => common.Contains(unit.Cell)).ToList();
            foreach (var measure in PairedMeasures)
            {
                var (count, of) = Total(units, measure);
                md.Append($"| `{producer}` | {measure.Label} | {Share(count, of)} | {Percent(Interval(units, measure, $"{seed}|common|{producer}|{kind}"))} | {units.Count} |\n");
            }
        }
    }

    /// <summary>The rows of a paired comparison: the share of each side over the same units, their difference and its interval.</summary>
    private static void PairedRows(StringBuilder md, string label, string kind, List<(Unit Left, Unit Right)> pairs, string seed)
    {
        foreach (var measure in PairedMeasures)
        {
            var left = pairs.Select(pair => measure.Of(pair.Left)).ToArray();
            var right = pairs.Select(pair => measure.Of(pair.Right)).ToArray();
            double? Difference(IEnumerable<int> sample)
            {
                double leftCount = 0, leftOf = 0, rightCount = 0, rightOf = 0;
                foreach (var index in sample)
                {
                    leftCount += left[index].Count;
                    leftOf += left[index].Of;
                    rightCount += right[index].Count;
                    rightOf += right[index].Of;
                }

                return leftOf == 0 || rightOf == 0 ? null : (leftCount / leftOf) - (rightCount / rightOf);
            }

            var difference = Difference(Enumerable.Range(0, pairs.Count));
            var interval = Stats.Bootstrap(pairs.Count, seed, sample => Difference(sample));
            md.Append($"| {label} | {kind} | {measure.Label} | {pairs.Count} ");
            md.Append($"| {Share(left.Sum(part => part.Count), left.Sum(part => part.Of))} | {Share(right.Sum(part => part.Count), right.Sum(part => part.Of))} ");
            md.Append($"| {(difference is { } value ? Text.Invariant(100 * value, "+0.0;-0.0;0.0") + " pp" : "none")} | {Percent(interval, "pp")} |\n");
        }
    }

    private static void Paired(StringBuilder md, string seed, List<Cell> group, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged)
    {
        var header = false;
        for (var first = 0; first < producers.Count; first++)
        {
            for (var second = first + 1; second < producers.Count; second++)
            {
                foreach (var kind in new[] { Received, Normalized })
                {
                    var left = Units(group, rows, producers[first], kind, judged).ToDictionary(unit => unit.Cell, StringComparer.Ordinal);
                    var pairs = Units(group, rows, producers[second], kind, judged)
                        .Where(unit => left.ContainsKey(unit.Cell)).Select(unit => (left[unit.Cell], unit)).ToList();
                    if (pairs.Count == 0)
                    {
                        continue;
                    }

                    if (!header)
                    {
                        md.Append("\n### Paired differences between producers\n\nOver the cells both producers have a verdict for. The difference is the first producer minus the second, in percentage points (pp).\n\n");
                        md.Append("| Producers | Verdict | Measure | Cells | First | Second | Difference | 95 % interval |\n|---|---|---|---|---|---|---|---|\n");
                        header = true;
                    }

                    PairedRows(md, $"`{producers[first]}` minus `{producers[second]}`", kind, pairs, $"{seed}|{producers[first]}|{producers[second]}|{kind}");
                }
            }
        }
    }

    /// <summary>Within one population: the same input and target under two variants, for every producer.</summary>
    private static void Variants(StringBuilder md, string seed, List<Cell> cells, List<string> variants, Tsv ledger, List<string> producers, Dictionary<string, Judged> judged)
    {
        var header = false;
        var population = cells.Count > 0 ? cells[0].Population : string.Empty;
        for (var first = 0; first < variants.Count; first++)
        {
            for (var second = first + 1; second < variants.Count; second++)
            {
                var leftCells = cells.Where(cell => cell.Variant == variants[first]).ToList();
                var rightCells = cells.Where(cell => cell.Variant == variants[second]).ToDictionary(cell => $"{cell.Input}|{cell.Target}", StringComparer.Ordinal);
                foreach (var producer in producers)
                {
                    foreach (var kind in new[] { Received, Normalized })
                    {
                        var left = Units(leftCells, ledger.Rows, producer, kind, judged).ToDictionary(unit => unit.Cell, StringComparer.Ordinal);
                        var pairs = new List<(Unit, Unit)>();
                        foreach (var cell in leftCells.Where(cell => left.ContainsKey(cell.Id) && rightCells.ContainsKey($"{cell.Input}|{cell.Target}")))
                        {
                            if (Units([rightCells[$"{cell.Input}|{cell.Target}"]], ledger.Rows, producer, kind, judged) is [var other])
                            {
                                pairs.Add((left[cell.Id], other));
                            }
                        }

                        if (pairs.Count == 0)
                        {
                            continue;
                        }

                        if (!header)
                        {
                            md.Append($"\n## Population `{population}`, difference between variants\n\nOver the pairs of an input and a target that a producer has a verdict for under both variants. The difference is the first variant minus the second, in percentage points (pp).\n\n");
                            md.Append("| Producer, variants | Verdict | Measure | Pairs | First | Second | Difference | 95 % interval |\n|---|---|---|---|---|---|---|---|\n");
                            header = true;
                        }

                        PairedRows(md, $"`{producer}`, `{variants[first]}` minus `{variants[second]}`", kind, pairs, $"{seed}|{producer}|{variants[first]}|{variants[second]}|{kind}");
                    }
                }
            }
        }
    }

    private static void Outcomes(StringBuilder md, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged)
    {
        var byProducer = producers.ToDictionary(
            producer => producer,
            producer => rows.Where(row => row["producer"] == producer).SelectMany(row => judged.GetValueOrDefault(row["attempt"])?.Items ?? []).Select(item => item.Outcome).ToList(),
            StringComparer.Ordinal);
        if (byProducer.Values.All(outcomes => outcomes.All(outcome => outcome.Length == 0)))
        {
            return;
        }

        md.Append("\n### Outcome of items\n\nPer attempt. An item with other rows has no outcome until its report is rated.\n\n");
        md.Append("| Producer | correct | loud failure | flagged error | silent error | unresolved | not rated |\n|---|---|---|---|---|---|---|\n");
        foreach (var producer in producers.Where(producer => byProducer[producer].Count > 0))
        {
            var outcomes = byProducer[producer];
            md.Append($"| `{producer}` ");
            foreach (var outcome in new[] { Items.Correct, Items.LoudFailure, Items.FlaggedError, Items.SilentError, Items.Unresolved, string.Empty })
            {
                md.Append($"| {Share(outcomes.Count(value => value == outcome), outcomes.Count)} ");
            }

            md.Append("|\n");
        }
    }

    private static void Time(StringBuilder md, List<Tsv.Row> rows, List<string> producers, Func<Tsv.Row, string> channel)
    {
        // A carried row was no request: it has no time.
        var timed = rows.Where(row => Ledger.HasReply(row["status"]) && !Ledger.Carried(row)).ToList();
        if (!timed.Any(row => Text.Number(row["seconds"]) is not null))
        {
            return;
        }

        md.Append("\n### Time\n\nSeconds of the attempts that gave a reply. Times of different channels and of different sites are not comparable with each other.\n\n");
        md.Append("| Producer | Channel | Attempts | With a reply | With a time | Median s | Lower quartile s | Upper quartile s | Sum s | Median s to first token |\n|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            foreach (var byChannel in timed.Where(row => row["producer"] == producer).GroupBy(channel).OrderBy(grouping => grouping.Key, StringComparer.Ordinal))
            {
                foreach (var (label, subset) in new[]
                {
                    ("all", byChannel.ToList()),
                    ("first of a cell", byChannel.Where(row => row["n"] == "1").ToList()),
                    ("later of a cell", byChannel.Where(row => row["n"] != "1").ToList()),
                })
                {
                    var seconds = Stats.Sorted(subset.Select(row => Text.Number(row["seconds"])).OfType<double>());
                    var first = Stats.Sorted(subset.Select(row => Text.Number(row["secondsToFirstToken"])).OfType<double>());
                    if (subset.Count == 0)
                    {
                        continue;
                    }

                    md.Append($"| `{producer}` | {byChannel.Key} | {label} | {subset.Count} | {seconds.Count} ");
                    md.Append(seconds.Count == 0
                        ? "| | | | "
                        : $"| {Seconds(Stats.Quantile(seconds, 0.5))} | {Seconds(Stats.Quantile(seconds, 0.25))} | {Seconds(Stats.Quantile(seconds, 0.75))} | {Seconds(seconds.Sum())} ");
                    md.Append(first.Count == 0 ? "| |\n" : $"| {Seconds(Stats.Quantile(first, 0.5))} (of {first.Count}) |\n");
                }
            }
        }

        static string Seconds(double value) => Text.Invariant(value, "0.0##");
    }

    private static void Cost(StringBuilder md, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged, Func<Tsv.Row, string> channel)
    {
        var sent = rows.Where(row => (row["status"].Length > 0 && !Ledger.Carried(row)) || Earlier.Read(row["note"]).Earlier.Requests > 0).ToList();
        if (sent.Count == 0)
        {
            return;
        }

        md.Append("\n### Tokens and cost\n\nEvery request that was sent, refused and failed ones included, and the earlier requests of an attempt that was made again, as the head of its note records them. A sum is followed by the number of rows of the ledger that gave a value to it. Costs of different bases are never added.\n\n");
        md.Append("| Producer | Channel | Cost basis | Requests | Tokens in | Tokens out | Tokens reasoning | Tokens cache read | Tokens cache write | Cost USD | USD per cell | USD per item | USD per correct item, as received | USD per correct item, normalized |\n");
        md.Append("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            foreach (var part in sent.Where(row => row["producer"] == producer)
                .GroupBy(row => (Channel: channel(row), Basis: row["costBasis"].Length > 0 ? row["costBasis"] : "none"))
                .OrderBy(grouping => grouping.Key.Channel, StringComparer.Ordinal).ThenBy(grouping => grouping.Key.Basis, StringComparer.Ordinal))
            {
                var earlier = part.Select(row => Earlier.Read(row["note"]).Earlier).ToList();
                md.Append($"| `{producer}` | {part.Key.Channel} | {part.Key.Basis} | {part.Sum(Ledger.Requests) + earlier.Sum(history => history.Requests)} ");
                foreach (var column in new[] { "tokensIn", "tokensOut", "tokensReasoning", "tokensCacheRead", "tokensCacheWrite" })
                {
                    var values = part.Zip(earlier, (row, history) => Sum(Text.Number(row[column]), column == "tokensIn" ? history.TokensIn : column == "tokensOut" ? history.TokensOut : 0)).OfType<double>().ToList();
                    md.Append(values.Count == 0 ? "| " : $"| {Number(values.Sum())} (of {values.Count}) ");
                }

                var costs = part.Zip(earlier, (row, history) => Sum(Text.Number(row["costUsd"]), (double)history.CostUsd)).OfType<double>().ToList();
                if (costs.Count == 0)
                {
                    md.Append("| | | | | |\n");
                    continue;
                }

                var cost = costs.Sum();
                var cellCount = part.Select(row => row["cell"]).Distinct(StringComparer.Ordinal).Count();
                var itemResults = part.SelectMany(row => judged.GetValueOrDefault(row["attempt"])?.Items ?? []).ToList();
                var correct = itemResults.Count(item => item.Status == Items.Agrees);
                var correctNormalized = itemResults.Count(item => item.StatusNormalized == Items.Agrees);
                md.Append($"| {Usd(cost)} (of {costs.Count}) | {Per(cost, cellCount, "cells")} | {Per(cost, itemResults.Count, "items")} | {Per(cost, correct, "correct items as received")} | {Per(cost, correctNormalized, "correct items normalized")} |\n");
            }
        }

        // The value of a row with what its earlier requests add to it. Null where neither holds anything.
        static double? Sum(double? value, double earlier) => value is null && earlier == 0 ? null : (value ?? 0) + earlier;

        // Four decimal places, and three significant digits below 0.0001 USD, where four places
        // would write the cost of a conversion by the tool as zero.
        static string Usd(double value)
        {
            if (value == 0 || Math.Abs(value) >= 0.0001)
            {
                return Text.Invariant(value, "0.0000");
            }

            var places = Math.Min(15, 2 - (int)Math.Floor(Math.Log10(Math.Abs(value))));
            return Text.Invariant(value, "0." + new string('0', places));
        }

        static string Per(double cost, int count, string what) => count == 0 ? $"none (0 {what})" : $"{Usd(cost / count)} ({Usd(cost)}/{count} {what})";
    }

    /// <summary>`timings.tsv` of the tool, where the run has it: every numeric column over the cells of the section.</summary>
    private static void Timings(StringBuilder md, RunFolder run, HashSet<string> cells)
    {
        if (!File.Exists(run.TimingsFile))
        {
            return;
        }

        var timings = Tsv.Read(run.TimingsFile);
        if (!timings.Has("cell"))
        {
            return;
        }

        var rows = timings.Rows.Where(row => cells.Contains(row["cell"])).ToList();
        var columns = timings.Header
            .Where(column => column != "cell" && rows.Any(row => row[column].Length > 0) && rows.All(row => row[column].Length == 0 || Text.Number(row[column]) is not null))
            .ToList();
        if (rows.Count == 0 || columns.Count == 0)
        {
            return;
        }

        md.Append("\n### Timings of the tool\n\nFrom `timings.tsv`, every numeric column, over the rows of the cells of this section.\n\n");
        md.Append("| Column | Rows | With a value | Median | Lower quartile | Upper quartile | Sum |\n|---|---|---|---|---|---|---|\n");
        foreach (var column in columns)
        {
            var values = Stats.Sorted(rows.Select(row => Text.Number(row[column])).OfType<double>());
            md.Append($"| `{column}` | {rows.Count} | {values.Count} | {Number(Stats.Quantile(values, 0.5))} | {Number(Stats.Quantile(values, 0.25))} | {Number(Stats.Quantile(values, 0.75))} | {Number(values.Sum())} |\n");
        }
    }
}
