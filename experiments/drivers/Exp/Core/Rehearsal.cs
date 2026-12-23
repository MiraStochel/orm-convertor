using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// The rehearsal of a reported run (METHODOLOGY 11): a run made with `--as-rehearsal`, complete,
/// judged and summarized, with `rehearsal.md` filled by the person who read it.
/// </summary>
internal static partial class Rehearsal
{
    public const string FileName = "rehearsal.md";

    private const string Placeholder = "(fill in)";

    private static readonly string[] Sections = ["What was read", "What was found", "What was changed"];

    [GeneratedRegex(@"^\| Decision \| *(?<value>.*?) *\|$", RegexOptions.Multiline)]
    private static partial Regex Decision();

    [GeneratedRegex(@"^\| Date \| *(?<value>.*?) *\|$", RegexOptions.Multiline)]
    private static partial Regex Date();

    /// <summary>The empty form `exp run init --as-rehearsal` writes into the folder of the run.</summary>
    public static string Form(string run) =>
        $"# Rehearsal {run}\n\nFilled by hand once every row of the rehearsal is made and judged and `summary.md` is written. `exp run init --rehearsal` reads it before a reported run: the decision is `go` or `no-go`, the date has the form 2026-12-24, and no section stays as it is here.\n\n"
        + $"| | |\n|---|---|\n| Decision | {Placeholder} |\n| Date | {Placeholder} |\n\n"
        + $"## {Sections[0]}\n\n{Placeholder}: the replies, verdicts, times and costs that were read, by attempt.\n\n"
        + $"## {Sections[1]}\n\n{Placeholder}: every defect of a prompt, an input, a judge, a driver or a producer file, or that there was none.\n\n"
        + $"## {Sections[2]}\n\n{Placeholder}: what was changed because of it, and what was rehearsed again.\n";

    /// <summary>What keeps a run from being the rehearsal of a reported run. Empty: it is one.</summary>
    public static List<string> Problems(RunFolder run)
    {
        var problems = new List<string>();
        if (run.ReadManifest()["isRehearsal"]?.ToString() != "true")
        {
            problems.Add("it was not made with --as-rehearsal.");
        }

        var rows = run.ReadLedger().Rows.ToList();
        var open = rows.Count(row => !Ledger.HasReply(row["status"]));
        if (rows.Count == 0 || open > 0)
        {
            problems.Add(rows.Count == 0 ? "its ledger has no row." : $"{open} of its {rows.Count} rows have no reply (waiting, failed or refused).");
        }

        var unjudged = Summary.Unjudged(run).Count;
        if (unjudged > 0)
        {
            problems.Add($"{unjudged} attempts lack a verdict.");
        }

        if (!File.Exists(run.SummaryFile))
        {
            problems.Add("it has no summary.md.");
        }

        var file = Path.Combine(run.Folder, FileName);
        if (!File.Exists(file))
        {
            problems.Add($"it has no {FileName}.");
            return problems;
        }

        var (decision, date) = Read(run);
        if (decision != "go")
        {
            problems.Add($"the decision in {FileName} is '{decision}', not 'go'.");
        }

        if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out _))
        {
            problems.Add($"the date in {FileName} is '{date}', not a date of the form 2026-12-24.");
        }

        var text = Text.Read(file);
        foreach (var section in Sections)
        {
            var match = Regex.Match(text, $@"^## {Regex.Escape(section)}\n(?<body>.*?)(?=^## |\z)", RegexOptions.Multiline | RegexOptions.Singleline);
            if (!match.Success || match.Groups["body"].Value.Trim().Length == 0 || match.Groups["body"].Value.Contains(Placeholder, StringComparison.Ordinal))
            {
                problems.Add($"the section '{section}' of {FileName} is not filled.");
            }
        }

        return problems;
    }

    public static (string Decision, string Date) Read(RunFolder run)
    {
        var text = Text.Read(Path.Combine(run.Folder, FileName));
        return (Decision().Match(text).Groups["value"].Value.Trim('`'), Date().Match(text).Groups["value"].Value);
    }

    /// <summary>What the reported run has and its rehearsal did not: producers, populations, variants, templates. Recorded and printed, never a refusal.</summary>
    public static List<string> NotRehearsed(RunFolder rehearsal, IEnumerable<string> producers, IReadOnlyList<Cell> cells, IReadOnlyDictionary<string, string> templates)
    {
        var made = rehearsal.ReadLedger().Rows.Select(row => row["producer"]).ToHashSet(StringComparer.Ordinal);
        var own = rehearsal.Cells();
        var used = rehearsal.Templates(rehearsal.ReadManifest());
        return
        [
            .. producers.Where(producer => !made.Contains(producer)).Select(producer => "producer " + producer),
            .. cells.Select(cell => cell.Population).Distinct(StringComparer.Ordinal).Where(population => own.All(cell => cell.Population != population)).Select(population => "population " + population),
            .. cells.Select(cell => cell.Variant).Distinct(StringComparer.Ordinal).Where(variant => own.All(cell => cell.Variant != variant)).Select(variant => "variant " + variant),
            .. cells.Select(cell => cell.Target).Distinct(StringComparer.Ordinal).Where(target => own.All(cell => cell.Target != target)).Select(target => "target " + target),
            .. templates.Where(pair => used.TryGetValue(pair.Key, out var template) && template != pair.Value).Select(pair => "template " + pair.Value),
        ];
    }

    /// <summary>The entry `rehearsal` of the manifest of the reported run.</summary>
    public static JsonObject Entry(Layout layout, RunFolder rehearsal, List<string> notRehearsed)
    {
        var (decision, date) = Read(rehearsal);
        var recorded = Text.RelativeTo(layout.Root, rehearsal.Folder);
        return new JsonObject
        {
            ["run"] = Path.IsPathRooted(recorded) ? rehearsal.Name : recorded,
            ["date"] = date,
            ["decision"] = decision,
            ["sha256"] = Text.Sha256OfTextFile(Path.Combine(rehearsal.Folder, FileName)),
            ["notRehearsed"] = new JsonArray([.. notRehearsed.Select(entry => (JsonNode)entry)]),
        };
    }
}
