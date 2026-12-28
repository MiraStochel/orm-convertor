using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>
/// `exp summary`: writes `summary.md` from the ledger, the cells and `items.tsv`. Every table
/// belongs to one population and one variant: populations are never pooled. Every share stands
/// beside its count and its denominator. The settings of a producer are read from the copy the run
/// keeps (`producerSettings` of `run.json`), and a summary is not written while an attempt with a
/// reply has no verdict, unless `--allow-unjudged` states the gap in its header.
/// </summary>
internal static partial class Summary
{
    public static readonly Command Command = new(
        "summary",
        "summary <run folder> [--seed <seed of the bootstrap>] [--allow-unjudged]",
        ["seed"],
        ["allow-unjudged"],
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

        /// <summary>A correct translation: every item agrees, or, for an input without items, the mapping was accepted.</summary>
        public bool Correct => Items.Count > 0 ? EveryItemAgrees : Reached >= 3;
    }

    /// <summary>
    /// The judged attempts of one producer over one cell. The bootstrap resamples clusters of units:
    /// <see cref="Cluster"/> is the one of the cell (<see cref="ClusterOf"/>).
    /// <see cref="Complete"/>: every row of the producer for the cell has a reply with this verdict,
    /// so a figure best of n stands over all its attempts.
    /// </summary>
    private sealed record Unit(string Cell, string Cluster, IReadOnlyList<View> Attempts, bool Complete);

    /// <summary>
    /// What cells depend on each other through: in `matrix` the category of the query (one query
    /// written for six sources), in every other population the input (one input for several targets).
    /// </summary>
    private static string ClusterOf(Cell cell) =>
        cell.Population == "matrix" && cell.Stratum.Split('|', 3) is [var kind, _, var category] ? $"{kind}|{category}" : cell.Input;

    private static int Clusters(IEnumerable<Unit> units) => units.Select(unit => unit.Cluster).Distinct(StringComparer.Ordinal).Count();

    /// <summary>A measure of a unit. One best of n is taken over the complete units alone.</summary>
    private sealed record Measure(string Label, Func<Unit, (double Count, double Of)> Of, bool BestOfN = false);

    private static readonly Measure ItemsPerAttempt = new("items that agree, per attempt", unit =>
        (unit.Attempts.Sum(attempt => attempt.Items.Count(item => item.Agrees)), unit.Attempts.Sum(attempt => attempt.Items.Count)));

    private static readonly Measure AttemptsEveryItem = new("attempts whose every item agrees", unit =>
        (unit.Attempts.Count(attempt => attempt.EveryItemAgrees), unit.Attempts.Count(attempt => attempt.Items.Count > 0)));

    private static readonly Measure CellsEveryItem = new("cells whose every item agrees, best of n", unit =>
        (unit.Attempts.Any(attempt => attempt.EveryItemAgrees) ? 1 : 0, unit.Attempts.Any(attempt => attempt.Items.Count > 0) ? 1 : 0), BestOfN: true);

    private static readonly Measure CellsLevel3 = new("cells that reached level 3, best of n", unit => (unit.Attempts.Any(attempt => attempt.Reached >= 3) ? 1 : 0, 1), BestOfN: true);

    private static readonly Measure[] Measures =
    [
        Level(0, "unreadable"),
        Level(1, "read"),
        Level(2, "compiled"),
        Level(3, "accepted"),
        AttemptsEveryItem,
        ItemsPerAttempt,
        CellsLevel3,
        CellsEveryItem,
        new("items that agree, best of n", unit =>
        {
            var names = unit.Attempts.SelectMany(attempt => attempt.Items.Select(item => item.Item)).Distinct(StringComparer.Ordinal).ToList();
            return (names.Count(name => unit.Attempts.Any(attempt => attempt.Items.Any(item => item.Item == name && item.Agrees))), names.Count);
        }, BestOfN: true),
    ];

    private static readonly Measure[] PairedMeasures = [ItemsPerAttempt, AttemptsEveryItem, CellsEveryItem];

    private static readonly string[] ReferenceKinds = ["source-run", "canonical", "unverified"];

    private static Measure Level(int level, string name) =>
        new($"attempts whose highest level is {level} ({name})", unit => (unit.Attempts.Count(attempt => attempt.Reached == level), unit.Attempts.Count));

    /// <summary>The units a measure is taken over: for a figure best of n, the complete units alone.</summary>
    private static List<Unit> Over(IEnumerable<Unit> units, Measure measure) => [.. units.Where(unit => !measure.BestOfN || unit.Complete)];

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var unjudged = Unjudged(run);
        var allow = arguments.Flag("allow-unjudged");
        if (unjudged.Count > 0 && !allow)
        {
            context.Out.WriteLine($"{run.Name}: summary.md is not written. {unjudged.Count} attempts have a reply and lack a verdict:");
            foreach (var (attempt, missing) in unjudged)
            {
                context.Out.WriteLine($"  {attempt}: {missing}");
            }

            context.Out.WriteLine("`exp judge` judges them. --allow-unjudged writes the summary with the gap stated in its header.");
            return 1;
        }

        var text = Write(run, context, arguments.Option("seed"), unjudged);
        Text.Write(run.SummaryFile, text);
        context.Out.WriteLine($"{run.Name}: summary.md written{(unjudged.Count > 0 ? $", with {unjudged.Count} attempts that have a reply and no verdict" : string.Empty)}.");
        return 0;
    }

    /// <summary>The attempts that have a reply (`ok`, `truncated`) and lack a verdict in `items.tsv`, with the verdicts they lack.</summary>
    internal static List<(string Attempt, string Missing)> Unjudged(RunFolder run)
    {
        var received = new HashSet<string>(StringComparer.Ordinal);
        var normalized = new HashSet<string>(StringComparer.Ordinal);
        if (File.Exists(run.ItemsFile))
        {
            foreach (var row in Tsv.Read(run.ItemsFile).Rows)
            {
                if (row["reached"].Length > 0)
                {
                    received.Add(row["attempt"]);
                }

                if (row["reachedNormalized"].Length > 0)
                {
                    normalized.Add(row["attempt"]);
                }
            }
        }

        var gaps = new List<(string, string)>();
        foreach (var row in run.ReadLedger().Rows.Where(row => Ledger.HasReply(row["status"])))
        {
            var (r, n) = (received.Contains(row["attempt"]), normalized.Contains(row["attempt"]));
            if (!r || !n)
            {
                gaps.Add((row["attempt"], !r && !n ? "both verdicts" : !r ? "the verdict as received" : "the verdict after normalization"));
            }
        }

        return gaps;
    }

    private static string Write(RunFolder run, Context context, string? seedOption, List<(string Attempt, string Missing)> unjudged)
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

        // The settings of a producer: the copy the run keeps, or its file in producers/ where the run has none.
        Layout? layout = null;
        try
        {
            layout = Layout.Find(context, run.Folder);
        }
        catch (ExpException)
        {
            // A summary is written from the run alone where the folder of the experiments cannot be found.
        }

        var snapshots = manifest["producerSettings"] as JsonObject;
        var settingsCache = new Dictionary<string, (JsonObject? Settings, bool FromRun)>(StringComparer.Ordinal);
        (JsonObject? Settings, bool FromRun) SettingsOf(string producer)
        {
            if (!settingsCache.TryGetValue(producer, out var found))
            {
                if (snapshots?[producer] is JsonObject copy)
                {
                    found = (copy, true);
                }
                else
                {
                    JsonObject? file = null;
                    try
                    {
                        file = layout is null ? null : ProducerFile.Read(layout, producer);
                    }
                    catch (ExpException)
                    {
                    }

                    found = (file, false);
                }

                settingsCache[producer] = found;
            }

            return found;
        }

        // The channel of a row, or of the settings of its producer where the row names none.
        string Channel(Tsv.Row row) =>
            row["channel"].Length > 0 ? row["channel"] : SettingsOf(row["producer"]).Settings?["channel"]?.ToString() is { Length: > 0 } named ? named : "not recorded";

        var producers = (manifest["producers"] as JsonArray ?? []).Select(node => node?.ToString() ?? string.Empty)
            .Concat(ledger.Rows.Select(row => row["producer"]).Order(StringComparer.Ordinal))
            .Where(producer => producer.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        var populations = Inputs.Populations.Concat(cells.Select(cell => cell.Population).Order(StringComparer.Ordinal))
            .Distinct(StringComparer.Ordinal).Where(population => cells.Any(cell => cell.Population == population)).ToList();
        var normalizedBasis = Items.OutcomeFromNormalized(manifest);
        var basisKind = normalizedBasis ? Normalized : Received;
        var cutoffs = manifest["trainingCutoffs"] as JsonObject ?? [];
        var inputsRoot = InputsRoot(run, layout, manifest);
        var firstPublic = FirstPublic(inputsRoot, cells);
        var facts = ItemFactsOf(layout, inputsRoot, manifest["commit"]?.ToString(), cells);
        var repairs = RepairsOf(run, ledger);

        var md = new StringBuilder();
        md.Append($"# Summary of {run.Name}\n\n");
        md.Append("Generated by `exp summary` from `attempts.tsv`, `cells.tsv`, `items.tsv`, the verdicts and `run.json`.\n\n");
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

        md.Append($"| Cells | {cells.Count} |\n");
        md.Append($"| Seed of the sample | {manifest["seed"]?.ToString() ?? "not recorded"} |\n");
        md.Append($"| Bootstrap | {Stats.Resamples} resamples of clusters of cells, seed `{seed}`, 95 % percentile interval. The cluster is the query category in `matrix` and the input in every other population |\n");
        md.Append($"| Outcome of an item is read from | the verdict {(normalizedBasis ? "after normalization" : Received + ", a deviation from the method")} |\n");
        md.Append($"| Settings of the producers | {(snapshots is { Count: > 0 } ? "the copies in `run.json` (`producerSettings`)" : "the files in `producers/` as they stand now: the run keeps no copy")}{(producers.Any(producer => !SettingsOf(producer).FromRun) && snapshots is { Count: > 0 } ? $"; from `producers/` for {string.Join(", ", producers.Where(producer => !SettingsOf(producer).FromRun).Select(producer => $"`{producer}`"))}, which the run has no copy of" : string.Empty)} |\n");
        if (manifest["isRehearsal"]?.ToString() == "true")
        {
            md.Append("| Rehearsal | this run is a rehearsal and reports nothing |\n");
        }
        else if (manifest["rehearsal"] is JsonObject rehearsal)
        {
            var not = (rehearsal["notRehearsed"] as JsonArray ?? []).Select(node => node?.ToString()).ToList();
            md.Append($"| Rehearsal | `{rehearsal["run"]}`, {rehearsal["decision"]} on {rehearsal["date"]}{(not.Count > 0 ? $"; not rehearsed: {string.Join(", ", not)}" : string.Empty)} |\n");
        }

        if (manifest["judgings"] is JsonArray judgings && judgings.Count > 0)
        {
            md.Append($"| Judgings | {string.Join("; ", judgings.OfType<JsonObject>().Select(Judging))} |\n");
        }

        if (unjudged.Count > 0)
        {
            md.Append($"| Attempts with a reply and no verdict | {unjudged.Count} ({unjudged.Count(gap => gap.Missing != "the verdict after normalization")} without the verdict as received, {unjudged.Count(gap => gap.Missing != "the verdict as received")} without the verdict after normalization), written with `--allow-unjudged`: they enter no share, and every share below lacks them |\n");
        }

        md.Append('\n');

        // What the run departs from the method in, and the help of a model in what measures it: read before any number.
        var deviations = (manifest["deviations"] as JsonArray ?? []).Select(node => node?.ToString()).Where(text => text is { Length: > 0 }).ToList();
        md.Append("## Deviations from the method\n\nAs `deviations` of `run.json` lists them.\n\n");
        md.Append(deviations.Count == 0 ? "None listed.\n\n" : string.Concat(deviations.Select(text => $"- {text}\n")) + "\n");
        var assistance = (manifest["assistance"] as JsonArray ?? []).Select(node => node?.ToString()).Where(text => text is { Length: > 0 }).ToList();
        md.Append("## Help of a model in what measures the run\n\nAs `assistance` of `run.json` states it (METHODOLOGY 10).\n\n");
        md.Append(assistance.Count == 0 ? "None stated.\n\n" : string.Concat(assistance.Select(text => $"- {text}\n")) + "\n");

        Overview(md, seed, cells, ledger, producers, judged, populations);
        ProducersTable(md, run, cells, ledger, producers, judged, SettingsOf, Channel);
        NormalizationTable(md, cells, ledger, producers, judged, populations, repairs);
        DeliveredTable(md, run, cells, ledger, producers, judged, populations, inputsRoot);
        RatersTable(md, run, manifest);

        md.Append("How to read the tables:\n\n");
        md.Append("- A share is written as `count/denominator (percent)`. An interval is the 95 % bootstrap interval over clusters of cells: a cluster is resampled whole, with every cell and every attempt in it, and the column `Clusters` says how many there are. Under two clusters no interval is given. An interval says how much a figure moves with the drawn queries or inputs, and nothing of other schemas: the cells of `matrix` share one domain of seven tables (METHODOLOGY 6.5).\n");
        md.Append("- Levels: 0 unreadable, 1 read, 2 compiled, 3 accepted. An item is at level 4 when it agrees with its reference rows.\n");
        md.Append("- Every artifact has two verdicts: as received, and after normalization of the file envelope.\n");
        md.Append("- Per attempt: every judged attempt counts. Best of n: a cell counts once, with its best attempt, and only where every attempt of the producer for the cell has a reply with a verdict; a cell with an attempt still waiting, failed or refused is left out of every figure best of n, and the column `Cells` says over how many cells a figure stands.\n");
        md.Append("- A denominator of attempts holds the attempts that have a verdict. A truncated attempt has a reply and is judged like any other. A failed attempt (no reply, for a cause of the infrastructure) and a refused one enter no share and are made again; both are counted in the first table of each section.\n");
        md.Append("- Quantiles are interpolated linearly between the two nearest order statistics.\n");
        md.Append("- First and later attempts of a cell: the first is the one with the earliest start within the cell and the producer, whatever its number.\n");
        md.Append("- The verdicts judge the replies against the inputs of the commit of the run. Of the inputs, the summary reads `referenceVerified` and `role` of an item as they stood at that commit (a `role` that commit lacks from the inputs as they stand now), and `origin.firstPublic` (beside it `origin.excerptFirstPublic`) from the inputs as they stand now: the date an input was first public is a fact that may have been corrected after the run.\n");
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

                ByTarget(md, group, rows, producers, judged);
                ByRole(md, population, group, rows, producers, judged, facts);
                CausesTable(md, run, normalizedBasis, group, rows, producers);
                ByReference(md, basisKind, group, rows, producers, judged, facts);
                Cutoffs(md, group, rows, producers, judged, cutoffs, firstPublic);
                Paired(md, $"{seed}|{population}|{variant}", group, rows, producers, judged);
                Outcomes(md, rows, producers, judged, Items.OneWordOfFailure(manifest));
                Time(md, rows, producers, Channel);
                PerItemAndDerived(md, basisKind, rows, producers, judged, Channel);
                FirstAndLaterTokens(md, rows, producers, Channel);
                Cost(md, rows, producers, judged, Channel);
                Timings(md, run, ids);
            }

            Variants(md, $"{seed}|{population}", cells.Where(cell => cell.Population == population).ToList(), variants, ledger, producers, judged);
        }

        return md.ToString();
    }

    /// <summary>One entry of `judgings`: its date, the tree of `judge/` it was made with, and its verdicts.</summary>
    private static string Judging(JsonObject judging)
    {
        var tree = judging["judgeTree"]?.ToString() is { Length: > 0 } named ? named[..Math.Min(12, named.Length)] : "not recorded";
        var dirty = judging["judgeUncommitted"] is JsonValue value && value.TryGetValue<bool>(out var changed) && changed ? " with changes not committed" : string.Empty;
        return $"{judging["date"]}, judge tree {tree}{dirty}, {judging["verdicts"]} verdicts";
    }

    /// <summary>The folder of the inputs of the run, or null where it cannot be found.</summary>
    private static string? InputsRoot(RunFolder run, Layout? layout, JsonObject manifest)
    {
        if (layout is null)
        {
            return null;
        }

        try
        {
            return PromptsRender.InputsRoot(layout, manifest, null);
        }
        catch (ExpException)
        {
            return null;
        }
    }

    private static JsonObject? InputJson(string? root, string input)
    {
        if (root is null)
        {
            return null;
        }

        var file = Path.Combine(root, input, "input.json");
        try
        {
            return File.Exists(file) ? Text.ReadJsonObject(file) : null;
        }
        catch (ExpException)
        {
            return null;
        }
    }

    /// <summary>`origin.firstPublic` of every input of the run, read from the inputs; empty where the inputs cannot be read.</summary>
    private static Dictionary<string, string> FirstPublic(string? root, List<Cell> cells)
    {
        var dates = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var input in cells.Select(cell => cell.Input).Distinct(StringComparer.Ordinal))
        {
            if (InputJson(root, input)?["origin"]?["firstPublic"]?.ToString() is { Length: > 0 } date)
            {
                dates[input] = date;
            }
        }

        return dates;
    }

    /// <summary>
    /// `referenceVerified` and `role` of every item of every input of the run, by input and item name
    /// (case ignored): as the input stood at the commit of the run, whose references the verdicts compared
    /// with (an input may be renamed or changed after the run), and from the inputs as they stand
    /// where git or the commit cannot give it. A role the commit does not state is read from the
    /// inputs as they stand: it says what the item was made for and changes no verdict.
    /// </summary>
    private static Dictionary<string, Dictionary<string, ItemFacts>> ItemFactsOf(Layout? layout, string? root, string? commit, List<Cell> cells)
    {
        var kinds = new Dictionary<string, Dictionary<string, ItemFacts>>(StringComparer.Ordinal);
        var relative = layout is not null && root is not null ? Text.RelativeTo(layout.Root, root).Replace('\\', '/') : null;
        foreach (var input in cells.Select(cell => cell.Input).Distinct(StringComparer.Ordinal))
        {
            JsonObject? atCommit = null;
            if (layout is not null && relative is not null && !Path.IsPathRooted(relative) && commit is { Length: > 0 }
                && RunInit.GitOutput(layout.Root, "show", $"{commit}:./{relative}/{input}/input.json") is { Length: > 0 } shown)
            {
                try
                {
                    atCommit = JsonNode.Parse(shown) as JsonObject;
                }
                catch (JsonException)
                {
                }
            }

            var byItem = new Dictionary<string, ItemFacts>(StringComparer.OrdinalIgnoreCase);
            var now = InputJson(root, input);
            var roles = (now?["items"] as JsonArray ?? []).OfType<JsonObject>()
                .Where(item => item["name"] is not null && item["role"] is not null)
                .GroupBy(item => item["name"]!.ToString(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(same => same.Key, same => same.First()["role"]!.ToString(), StringComparer.OrdinalIgnoreCase);
            foreach (var item in ((atCommit ?? now)?["items"] as JsonArray ?? []).OfType<JsonObject>())
            {
                if (item["name"]?.ToString() is { Length: > 0 } name)
                {
                    byItem[name] = new ItemFacts(item["referenceVerified"]?.ToString() ?? string.Empty, item["role"]?.ToString() ?? roles.GetValueOrDefault(name, string.Empty));
                }
            }

            kinds[input] = byItem;
        }

        return kinds;
    }

    /// <summary>Per attempt with a verdict after normalization: whether normalization repaired anything in it.</summary>
    private static Dictionary<string, bool> RepairsOf(RunFolder run, Tsv ledger)
    {
        var repaired = new Dictionary<string, bool>(StringComparer.Ordinal);
        foreach (var row in ledger.Rows)
        {
            var file = run.Verdict(row["attempt"], normalized: true);
            if (!File.Exists(file))
            {
                continue;
            }

            try
            {
                using var document = JsonDocument.Parse(Text.Read(file), Text.TolerantJson);
                repaired[row["attempt"]] = document.RootElement.TryGetProperty("repairs", out var list) && list.ValueKind == JsonValueKind.Array && list.GetArrayLength() > 0;
            }
            catch (JsonException)
            {
                // A verdict that cannot be read counts as one without a repair recorded.
                repaired[row["attempt"]] = false;
            }
        }

        return repaired;
    }

    /// <summary>
    /// One row per producer: its channel and model as its settings name them, the state of its rows
    /// (complete or partial, with the counts), the dates of its attempts and the date of its price list.
    /// </summary>
    private static void ProducersTable(StringBuilder md, RunFolder run, List<Cell> cells, Tsv ledger, List<string> producers, Dictionary<string, Judged> judged,
        Func<string, (JsonObject? Settings, bool FromRun)> settingsOf, Func<Tsv.Row, string> channel)
    {
        md.Append("## Producers\n\n");
        md.Append("A producer is partial while a row of it waits, failed or was refused: its figures per attempt stand over what exists, and its figures best of n over the cells where it has every attempt.\n\n");
        md.Append("| Producer | Channel | Model | Rows | With a reply | Waiting | Failed | Refused | State | Attempts made (UTC) | Price list | Settings from |\n|---|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            var own = ledger.Rows.Where(row => row["producer"] == producer).ToList();
            var (settings, fromRun) = settingsOf(producer);
            var channels = own.Select(channel).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
            var channelText = own.Count == 0 ? settings?["channel"]?.ToString() ?? "not recorded" : string.Join(", ", channels);
            var model = settings?["model"]?.ToString() ?? settings?["version"]?.ToString() ?? string.Empty;
            int Count(Func<Tsv.Row, bool> which) => own.Count(which);
            var withReply = Count(row => Ledger.HasReply(row["status"]));
            var waiting = Count(row => row["status"].Length == 0);
            var failed = Count(row => row["status"] == Ledger.Failed);
            var refused = Count(row => row["status"] == Ledger.Refused);
            var complete = own.GroupBy(row => row["cell"], StringComparer.Ordinal)
                .Count(group => group.All(row => Ledger.HasReply(row["status"]) && judged.GetValueOrDefault(row["attempt"]) is { Reached: not null, ReachedNormalized: not null }));
            var cellsOf = own.Select(row => row["cell"]).Distinct(StringComparer.Ordinal).Count();
            var state = waiting + failed + refused == 0
                ? "complete"
                : $"partial: {withReply} of {own.Count} attempts have a reply; best of n over the {complete} of its {cellsOf} cells where it has every attempt judged";
            var starts = own.Select(row => row["startedUtc"]).Where(start => start.Length >= 16).Order(StringComparer.Ordinal).ToList();
            var dates = starts.Count == 0 ? "none" : $"{starts[0][..16]}Z to {starts[^1][..16]}Z";
            md.Append($"| `{producer}` | {channelText} | {model} | {own.Count} | {withReply} | {waiting} | {failed} | {refused} | {state} | {dates} | {PriceList(settings)} | {(settings is null ? "no settings found" : fromRun ? "`run.json`" : "`producers/` (no copy in the run)")} |\n");
        }

        md.Append('\n');

        static string PriceList(JsonObject? settings)
        {
            if (settings?["prices"] is JsonObject prices)
            {
                var tier = prices["above"] is JsonObject above
                    ? $"; a request of more than {above["inputTokens"]} input tokens {above["usdPerMillionIn"]} in, {above["usdPerMillionOut"]} out"
                    : string.Empty;
                return $"{prices["date"]?.ToString() ?? "no date"}: {prices["usdPerMillionIn"]} in, {prices["usdPerMillionOut"]} out USD per million tokens{tier}";
            }

            return settings?["machine"] is JsonObject machine
                ? $"machine rate: {machine["watts"]} W at {machine["usdPerKwh"]} USD per kWh"
                : "none";
        }
    }

    /// <summary>
    /// Per producer, population and variant: how many verdicts after normalization carry a repair of
    /// the envelope, and the cells that reached level 3 as received and after normalization.
    /// </summary>
    private static void NormalizationTable(StringBuilder md, List<Cell> cells, Tsv ledger, List<string> producers, Dictionary<string, Judged> judged, List<string> populations, Dictionary<string, bool> repairs)
    {
        var lines = new StringBuilder();
        foreach (var producer in producers)
        {
            foreach (var population in populations)
            {
                foreach (var variant in cells.Where(cell => cell.Population == population).Select(cell => cell.Variant).Distinct(StringComparer.Ordinal))
                {
                    var group = cells.Where(cell => cell.Population == population && cell.Variant == variant).ToList();
                    var ids = group.Select(cell => cell.Id).ToHashSet(StringComparer.Ordinal);
                    var rows = ledger.Rows.Where(row => row["producer"] == producer && ids.Contains(row["cell"])).ToList();
                    var verdicts = rows.Where(row => repairs.ContainsKey(row["attempt"])).ToList();
                    if (verdicts.Count == 0)
                    {
                        continue;
                    }

                    var received = Units(group, rows, producer, Received, judged);
                    var normalized = Units(group, rows, producer, Normalized, judged);
                    var (r, rOf) = Total(Over(received, CellsLevel3), CellsLevel3);
                    var (n, nOf) = Total(Over(normalized, CellsLevel3), CellsLevel3);
                    lines.Append($"| `{producer}` | `{population}` | `{variant}` | {Share(verdicts.Count(row => repairs[row["attempt"]]), verdicts.Count)} | {Share(r, rOf)} | {Share(n, nOf)} |\n");
                }
            }
        }

        if (lines.Length == 0)
        {
            return;
        }

        md.Append("## Normalization\n\nHow much of a result rests on the mechanical repairs of the file envelope (METHODOLOGY 6.4): the verdicts after normalization that record a repair, and the cells that reached level 3, best of n, under each verdict.\n\n");
        md.Append("| Producer | Population | Variant | Verdicts with a repair | Cells at level 3, as received | Cells at level 3, normalized |\n|---|---|---|---|---|---|\n");
        md.Append(lines).Append('\n');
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
        if (variant == Renderer.AfterTool)
        {
            var entry = manifest["afterTool"] as JsonObject;
            md.Append($"\nAn attempt of the variant `after-tool` completes the translation `{entry?["tool"]}` made of the same input and target under `schema`: its prompt holds the prompt of `schema`, the reply of the tool and what a user sees of it without a reference. ");
            md.Append($"The model is asked where {entry?["rule"]}. Every other cell keeps the translation of the tool: its row is carried, with no time and no cost. ");
            md.Append("So the numbers of this section are those of the tool and the model together, and time and cost are those of the requests to the model alone.\n\n");
            foreach (var producer in producers)
            {
                var own = rows.Where(row => row["producer"] == producer).ToList();
                if (own.Count > 0)
                {
                    md.Append($"- `{producer}`: {own.Count} rows, {own.Count(row => !Ledger.Carried(row))} requests, {own.Count(Ledger.Carried)} carried from the tool.\n");
                }
            }
        }
        else if (variant == Renderer.Repair)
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
        else if (variant == Renderer.Examples)
        {
            md.Append("\nThe prompt of the variant `few-shot` is the prompt of `schema` with one worked example of the direction: three queries over tables no input has, in the source and in the target framework.\n");
        }
        else if (variant == Renderer.Caution)
        {
            md.Append("\nThe prompt of the variant `caution` is the prompt of `schema` with a section that asks the model to check what it believes of the frameworks and the database, and to state in the report what it is not certain of.\n");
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
            var own = byCell[cell.Id].ToList();
            var views = own.Select(row => ViewOf(judged.GetValueOrDefault(row["attempt"]), kind)).OfType<View>().ToList();
            if (views.Count > 0)
            {
                units.Add(new Unit(cell.Id, ClusterOf(cell), views, views.Count == own.Count));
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
        var parts = units.GroupBy(unit => unit.Cluster, StringComparer.Ordinal).Select(cluster => Total(cluster, measure)).ToArray();
        return parts.Length < 2 ? null : Stats.Bootstrap(parts.Length, seed, sample =>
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
        md.Append("| Producer | Measure | Share | 95 % interval | Cells | Clusters |\n|---|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            var units = byProducer[producer];
            foreach (var measure in units.Count == 0 ? [] : Measures)
            {
                var over = Over(units, measure);
                var (count, of) = Total(over, measure);
                md.Append($"| `{producer}` | {measure.Label} | {Share(count, of)} | {Percent(Interval(over, measure, $"{seed}|{producer}|{kind}"))} | {over.Count}{(over.Count < units.Count ? $" of {units.Count}, with every attempt" : string.Empty)} | {Clusters(over)} |\n");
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

        md.Append($"\nOver the {common.Count} cells every producer has a verdict for ({kind}); a figure best of n over those of them where the producer has every attempt:\n\n");
        md.Append("| Producer | Measure | Share | 95 % interval | Cells | Clusters |\n|---|---|---|---|---|---|\n");
        foreach (var producer in withUnits)
        {
            var units = byProducer[producer].Where(unit => common.Contains(unit.Cell)).ToList();
            foreach (var measure in PairedMeasures)
            {
                var over = Over(units, measure);
                var (count, of) = Total(over, measure);
                md.Append($"| `{producer}` | {measure.Label} | {Share(count, of)} | {Percent(Interval(over, measure, $"{seed}|common|{producer}|{kind}"))} | {over.Count} | {Clusters(over)} |\n");
            }
        }
    }

    /// <summary>Items at level 4 apart by the kind of their reference (`referenceVerified` of the input), under the verdict the outcome is read from.</summary>
    private static void ByReference(StringBuilder md, string kind, List<Cell> group, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged, Dictionary<string, Dictionary<string, ItemFacts>> facts)
    {
        var input = group.ToDictionary(cell => cell.Id, cell => cell.Input, StringComparer.Ordinal);
        var lines = new StringBuilder();
        foreach (var producer in producers)
        {
            var counts = ReferenceKinds.Append(string.Empty).ToDictionary(reference => reference, _ => (Agree: 0, Of: 0), StringComparer.Ordinal);
            foreach (var row in rows.Where(row => row["producer"] == producer))
            {
                if (ViewOf(judged.GetValueOrDefault(row["attempt"]), kind) is not { } view)
                {
                    continue;
                }

                var byItem = facts.GetValueOrDefault(input[row["cell"]]);
                foreach (var (item, agrees) in view.Items)
                {
                    var reference = byItem?.GetValueOrDefault(item)?.Verified is { } named && ReferenceKinds.Contains(named) ? named : string.Empty;
                    var (agree, of) = counts[reference];
                    counts[reference] = (agree + (agrees ? 1 : 0), of + 1);
                }
            }

            if (counts.Values.Sum(count => count.Of) == 0)
            {
                continue;
            }

            lines.Append($"| `{producer}` | {string.Join(" | ", ReferenceKinds.Append(string.Empty).Select(reference => counts[reference].Of == 0 ? string.Empty : Share(counts[reference].Agree, counts[reference].Of)))} |\n");
        }

        if (lines.Length == 0)
        {
            return;
        }

        md.Append($"\n### Items at level 4 by kind of reference\n\nItems that agree, per attempt, verdict {kind}, apart by how the reference of the item was obtained (`referenceVerified` of the input as it stood at the commit of the run): `source-run` the input's own files return it, `canonical` a stored expected result that predates the experiment returns it, `unverified` written by hand and not checked.\n\n");
        md.Append("| Producer | `source-run` | `canonical` | `unverified` | not stated |\n|---|---|---|---|---|\n");
        md.Append(lines);
    }

    /// <summary>The rows of a paired comparison: the share of each side over the same units, their difference and its interval. A figure best of n stands over the pairs whose both units are complete.</summary>
    private static void PairedRows(StringBuilder md, string label, string kind, List<(Unit Left, Unit Right)> allPairs, string seed)
    {
        foreach (var measure in PairedMeasures)
        {
            var pairs = allPairs.Where(pair => !measure.BestOfN || (pair.Left.Complete && pair.Right.Complete)).ToList();
            // Both sides of a pair are of one cluster: a cluster is resampled with both.
            var clusters = pairs.GroupBy(pair => pair.Left.Cluster, StringComparer.Ordinal).ToList();
            var left = clusters.Select(cluster => Total(cluster.Select(pair => pair.Left), measure)).ToArray();
            var right = clusters.Select(cluster => Total(cluster.Select(pair => pair.Right), measure)).ToArray();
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

            var difference = Difference(Enumerable.Range(0, clusters.Count));
            var interval = clusters.Count < 2 ? null : Stats.Bootstrap(clusters.Count, seed, sample => Difference(sample));
            md.Append($"| {label} | {kind} | {measure.Label} | {pairs.Count} | {clusters.Count} ");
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
                        md.Append("\n### Paired differences between producers\n\nOver the cells both producers have a verdict for; a figure best of n over those where both have every attempt. The difference is the first producer minus the second, in percentage points (pp).\n\n");
                        md.Append("| Producers | Verdict | Measure | Cells | Clusters | First | Second | Difference | 95 % interval |\n|---|---|---|---|---|---|---|---|---|\n");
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
                            md.Append($"\n## Population `{population}`, difference between variants\n\nOver the pairs of an input and a target that a producer has a verdict for under both variants; a figure best of n over those where it has every attempt under both. The difference is the first variant minus the second, in percentage points (pp).\n\n");
                            md.Append("| Producer, variants | Verdict | Measure | Pairs | Clusters | First | Second | Difference | 95 % interval |\n|---|---|---|---|---|---|---|---|---|\n");
                            header = true;
                        }

                        PairedRows(md, $"`{producer}`, `{variants[first]}` minus `{variants[second]}`", kind, pairs, $"{seed}|{producer}|{variants[first]}|{variants[second]}|{kind}");
                    }
                }
            }
        }
    }

    private static void Outcomes(StringBuilder md, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged, bool oneWord)
    {
        var byProducer = producers.ToDictionary(
            producer => producer,
            producer => rows.Where(row => row["producer"] == producer).SelectMany(row => judged.GetValueOrDefault(row["attempt"])?.Items ?? []).Select(item => item.Outcome).ToList(),
            StringComparer.Ordinal);
        if (byProducer.Values.All(outcomes => outcomes.All(outcome => outcome.Length == 0)))
        {
            return;
        }

        // A run of protocol 1 has one word for what was not delivered and what was rejected.
        string[] failures = oneWord ? [Items.LoudFailure] : [Items.NotDelivered, Items.Rejected];
        md.Append("\n### Outcome of items\n\nPer attempt. An item with other rows has no outcome until its report is rated.");
        md.Append(oneWord
            ? " `loud failure` is the word of protocol 1 for an item that was not delivered or whose artifact was rejected.\n\n"
            : " `not delivered`: the reply holds no file, or no method of the query was found. `rejected`: the compiler, the framework, the database or the call refused the artifact.\n\n");
        md.Append($"| Producer | correct | {string.Join(" | ", failures)} | flagged error | silent error | unresolved | not rated |\n|---|---|{string.Concat(failures.Select(_ => "---|"))}---|---|---|---|\n");
        foreach (var producer in producers.Where(producer => byProducer[producer].Count > 0))
        {
            var outcomes = byProducer[producer];
            md.Append($"| `{producer}` ");
            foreach (var outcome in (string[])[Items.Correct, .. failures, Items.FlaggedError, Items.SilentError, Items.Unresolved, string.Empty])
            {
                md.Append($"| {Share(outcomes.Count(value => value == outcome), outcomes.Count)} ");
            }

            md.Append("|\n");
        }
    }

    /// <summary>
    /// The attempts of a producer that were the first of their cell: in every cell, the row with the
    /// earliest start (attempts are made in random order, so not the one numbered 1). Rows without a
    /// start follow those with one, by their number.
    /// </summary>
    private static HashSet<string> FirstOfCell(IEnumerable<Tsv.Row> rows) =>
        rows.GroupBy(row => (row["producer"], row["cell"]))
            .Select(group => group
                .OrderBy(row => row["startedUtc"].Length == 0 ? 1 : 0)
                .ThenBy(row => row["startedUtc"], StringComparer.Ordinal)
                .ThenBy(row => int.TryParse(row["n"], out var n) ? n : int.MaxValue)
                .First()["attempt"])
            .ToHashSet(StringComparer.Ordinal);

    /// <summary>The rows that were requests and have a reply: a carried row was no request and has no time.</summary>
    private static List<Tsv.Row> Timed(List<Tsv.Row> rows) => [.. rows.Where(row => Ledger.HasReply(row["status"]) && !Ledger.Carried(row))];

    private static void Time(StringBuilder md, List<Tsv.Row> rows, List<string> producers, Func<Tsv.Row, string> channel)
    {
        var timed = Timed(rows);
        if (!timed.Any(row => Text.Number(row["seconds"]) is not null))
        {
            return;
        }

        var first = FirstOfCell(timed);
        md.Append("\n### Time\n\nSeconds of the attempts that gave a reply. Times of different channels and of different sites are not comparable with each other.\n\n");
        md.Append("| Producer | Channel | Attempts | With a reply | With a time | Median s | Lower quartile s | Upper quartile s | Sum s | Median s to first token |\n|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            foreach (var byChannel in timed.Where(row => row["producer"] == producer).GroupBy(channel).OrderBy(grouping => grouping.Key, StringComparer.Ordinal))
            {
                foreach (var (label, subset) in new[]
                {
                    ("all", byChannel.ToList()),
                    ("first of a cell", byChannel.Where(row => first.Contains(row["attempt"])).ToList()),
                    ("later of a cell", byChannel.Where(row => !first.Contains(row["attempt"])).ToList()),
                })
                {
                    var seconds = Stats.Sorted(subset.Select(row => Text.Number(row["seconds"])).OfType<double>());
                    var toFirst = Stats.Sorted(subset.Select(row => Text.Number(row["secondsToFirstToken"])).OfType<double>());
                    if (subset.Count == 0)
                    {
                        continue;
                    }

                    md.Append($"| `{producer}` | {byChannel.Key} | {label} | {subset.Count} | {seconds.Count} ");
                    md.Append(seconds.Count == 0
                        ? "| | | | "
                        : $"| {Seconds(Stats.Quantile(seconds, 0.5))} | {Seconds(Stats.Quantile(seconds, 0.25))} | {Seconds(Stats.Quantile(seconds, 0.75))} | {Seconds(seconds.Sum())} ");
                    md.Append(toFirst.Count == 0 ? "| |\n" : $"| {Seconds(Stats.Quantile(toFirst, 0.5))} (of {toFirst.Count}) |\n");
                }
            }
        }
    }

    private static string Seconds(double value) => Text.Invariant(value, "0.0##");

    /// <summary>
    /// Seconds per item, and the derived time to a correct translation (METHODOLOGY 7): in every cell
    /// the mean time of its timed attempts divided by the share of its judged attempts that are
    /// correct under the verdict the outcome is read from. A cell without a correct attempt has no
    /// finite derived time and is counted apart.
    /// </summary>
    private static void PerItemAndDerived(StringBuilder md, string kind, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged, Func<Tsv.Row, string> channel)
    {
        var timed = Timed(rows).Where(row => Text.Number(row["seconds"]) is not null).ToList();
        if (timed.Count == 0)
        {
            return;
        }

        md.Append($"\n### Time per item and to a correct translation\n\n`s per item`: the seconds of the timed attempts with a verdict over the items of their inputs (an input without items counts none). `Derived s to a correct translation` (derived, METHODOLOGY 7): per cell, the mean seconds of its attempts divided by the share of its attempts that are correct, verdict {kind} (every item agrees; for an input without items, level 3); the median and quartiles over the cells with a correct attempt, and the cells without one apart.\n\n");
        md.Append("| Producer | Channel | Attempts with a time and a verdict | Items | s per item | Cells | Derived s to a correct translation, median | Lower quartile | Upper quartile | Cells without a correct attempt |\n|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            foreach (var byChannel in timed.Where(row => row["producer"] == producer).GroupBy(channel).OrderBy(grouping => grouping.Key, StringComparer.Ordinal))
            {
                var withVerdict = byChannel.Where(row => ViewOf(judged.GetValueOrDefault(row["attempt"]), kind) is not null).ToList();
                if (withVerdict.Count == 0)
                {
                    continue;
                }

                var itemCount = withVerdict.Sum(row => ViewOf(judged[row["attempt"]], kind)!.Items.Count);
                var itemSeconds = withVerdict.Where(row => ViewOf(judged[row["attempt"]], kind)!.Items.Count > 0).Sum(row => Text.Number(row["seconds"])!.Value);
                var derived = new List<double>();
                var never = 0;
                foreach (var cell in withVerdict.GroupBy(row => row["cell"], StringComparer.Ordinal))
                {
                    var views = cell.Select(row => ViewOf(judged[row["attempt"]], kind)!).ToList();
                    var share = (double)views.Count(view => view.Correct) / views.Count;
                    var mean = cell.Average(row => Text.Number(row["seconds"])!.Value);
                    if (share == 0)
                    {
                        never++;
                    }
                    else
                    {
                        derived.Add(mean / share);
                    }
                }

                derived.Sort();
                var cells = derived.Count + never;
                md.Append($"| `{producer}` | {byChannel.Key} | {withVerdict.Count} | {itemCount} | {(itemCount == 0 ? "none" : Seconds(itemSeconds / itemCount))} | {cells} ");
                md.Append(derived.Count == 0 ? "| | | " : $"| {Seconds(Stats.Quantile(derived, 0.5))} | {Seconds(Stats.Quantile(derived, 0.25))} | {Seconds(Stats.Quantile(derived, 0.75))} ");
                md.Append($"| {never} |\n");
            }
        }
    }

    /// <summary>Tokens of the first and of the later attempts of a cell apart: a client may cache the prompt between the attempts of a cell (METHODOLOGY 5.1).</summary>
    private static void FirstAndLaterTokens(StringBuilder md, List<Tsv.Row> rows, List<string> producers, Func<Tsv.Row, string> channel)
    {
        var sent = Timed(rows).Where(row => row["tokensIn"].Length > 0).ToList();
        if (sent.Count == 0)
        {
            return;
        }

        var first = FirstOfCell(Timed(rows));
        md.Append("\n### Tokens of the first and the later attempts of a cell\n\nThe attempts that gave a reply and report tokens. `Tokens in` holds the tokens read from and written to a cache.\n\n");
        md.Append("| Producer | Channel | Attempts | Of a cell | Median tokens in | Sum tokens in | Median tokens out | Sum tokens out | Median tokens cache read | Sum tokens cache read | Attempts with a cache read |\n|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            foreach (var byChannel in sent.Where(row => row["producer"] == producer).GroupBy(channel).OrderBy(grouping => grouping.Key, StringComparer.Ordinal))
            {
                foreach (var (label, subset) in new[]
                {
                    ("first", byChannel.Where(row => first.Contains(row["attempt"])).ToList()),
                    ("later", byChannel.Where(row => !first.Contains(row["attempt"])).ToList()),
                })
                {
                    if (subset.Count == 0)
                    {
                        continue;
                    }

                    string Column(string name)
                    {
                        var values = Stats.Sorted(subset.Select(row => Text.Number(row[name])).OfType<double>());
                        return values.Count == 0 ? "| | " : $"| {Number(Stats.Quantile(values, 0.5))} | {Number(values.Sum())} ";
                    }

                    md.Append($"| `{producer}` | {byChannel.Key} | {subset.Count} | {label} {Column("tokensIn")}{Column("tokensOut")}{Column("tokensCacheRead")}| {subset.Count(row => Text.Number(row["tokensCacheRead"]) is > 0)} |\n");
                }
            }
        }
    }

    private static void Cost(StringBuilder md, List<Tsv.Row> rows, List<string> producers, Dictionary<string, Judged> judged, Func<Tsv.Row, string> channel)
    {
        var sent = rows.Where(row => (row["status"].Length > 0 && !Ledger.Carried(row)) || Earlier.Read(row["note"]).Earlier.Requests > 0).ToList();
        if (sent.Count == 0)
        {
            return;
        }

        md.Append("\n### Tokens and cost\n\nEvery request that was sent, refused and failed ones included, and the earlier requests of an attempt that was made again, as the head of its note records them. A sum is followed by the number of rows of the ledger that gave a value to it. `Requests with tokens unknown` counts the requests the sums leave out: an interrupted request, or one whose row records no tokens. Costs of different bases are never added. The basis `list price` of the channel `subscription` is a list-price equivalent: tokens × the price list, as for `api`, and no amount was billed (METHODOLOGY 5.1, 8)."
            + (sent.Any(row => channel(row) == "api-batch") ? " The basis `batch list price` of the channel `api-batch` is tokens × the vendor's price list for batches, which is what is billed, and is half of the cost of the same tokens over `api` (METHODOLOGY 8)." : string.Empty) + "\n\n");
        md.Append("| Producer | Channel | Cost basis | Requests | Requests with tokens unknown | Tokens in | Tokens out | Tokens reasoning | Tokens cache read | Tokens cache write | Cost USD | USD per cell | USD per item | USD per correct item, as received | USD per correct item, normalized |\n");
        md.Append("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var producer in producers)
        {
            foreach (var part in sent.Where(row => row["producer"] == producer)
                .GroupBy(row => (Channel: channel(row), Basis: row["costBasis"].Length > 0 ? row["costBasis"] : "none"))
                .OrderBy(grouping => grouping.Key.Channel, StringComparer.Ordinal).ThenBy(grouping => grouping.Key.Basis, StringComparer.Ordinal))
            {
                var earlier = part.Select(row => Earlier.Read(row["note"]).Earlier).ToList();
                var basis = (part.Key.Channel, part.Key.Basis) switch
                {
                    ("subscription", "list price") => "list-price equivalent",
                    ("api-batch", "list price") => "batch list price",
                    _ => part.Key.Basis,
                };

                // The tool reports no tokens at all: nothing of it is unknown.
                var unknown = part.Key.Channel == "tool"
                    ? "n/a"
                    : (part.Count(row => row["status"].Length > 0 && !Ledger.Carried(row) && row["tokensIn"].Trim().Length == 0) + earlier.Sum(history => history.Unknown)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                md.Append($"| `{producer}` | {part.Key.Channel} | {basis} | {part.Sum(Ledger.Requests) + earlier.Sum(history => history.Requests)} | {unknown} ");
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
