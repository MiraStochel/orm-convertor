// Two analyses over committed runs, computed after their results were known (findings.md beside this file).
// Run from experiments/:  dotnet run analyses/2026-12-27-tool-and-model/Analysis.cs
// Reads items.tsv, cells.tsv and the normalized verdicts of the runs. Writes nothing, prints the tables.
using System.Text.Json;

const string Tool = "orm-convertor-2-5-1-tool";
const string Opus = "claude-opus-5-6-subscription";
const string Fable = "claude-fable-5-2-subscription";
string[] outcomes = ["correct", "silent error", "flagged error", "rejected", "not delivered"];

List<Dictionary<string, string>> Read(string file)
{
    var lines = File.ReadAllText(file).Replace("\r", "").TrimEnd('\n').Split('\n');
    var head = lines[0].Split('\t');
    return [.. lines.Skip(1).Select(line => line.Split('\t')).Select(row => head.Select((name, i) => (name, i)).ToDictionary(x => x.name, x => x.i < row.Length ? row[x.i] : ""))];
}

string Runs(string run, string file) => Path.Combine("runs", run, file);
string N(string attempt) => attempt[(attempt.LastIndexOf('-') + 1)..];

Console.WriteLine("## The tool first, the model where the tool is wrong\n");
Console.WriteLine($"| Run | Population | Model | Items | {string.Join(" | ", new[] { "tool", "model", "both" }.Select(who => who + ": " + string.Join(" / ", outcomes)))} | Items taken from the model |");
Console.WriteLine("|---|---|---|---|---|---|---|---|");
foreach (var run in new[] { "2026-12-23-subscription", "2026-12-24-subscription-external", "2026-12-24-subscription-benchmark", "2026-12-25-subscription-attempts" })
{
    var items = Read(Runs(run, "items.tsv")).Where(row => row["item"].Length > 0 && row["variant"] == "schema").ToList();
    var tool = items.Where(row => row["producer"] == Tool).ToDictionary(row => (row["cell"], row["item"]), row => row["outcome"]);
    foreach (var population in items.Select(row => row["population"]).Distinct().Order(StringComparer.Ordinal))
    {
        foreach (var model in new[] { Opus, Fable })
        {
            var own = items.Where(row => row["population"] == population && row["producer"] == model).ToList();
            var alone = own.Select(row => row["outcome"]).ToList();
            var ofTool = own.Select(row => tool[(row["cell"], row["item"])]).ToList();
            var both = alone.Zip(ofTool, (m, t) => t == "correct" ? t : m).ToList();
            string Counts(List<string> list) => string.Join(" / ", outcomes.Select(outcome => list.Count(value => value == outcome)));
            Console.WriteLine($"| `{run}` | `{population}` | `{model}` | {own.Count} | {Counts(ofTool)} | {Counts(alone)} | {Counts(both)} | {ofTool.Count(outcome => outcome != "correct")} |");
        }
    }
}

// The rows an attempt returned, as their difference from the reference: two attempts with the same difference returned
// the same rows. "none" is a query that is missing or failed. The word "same" is only compared, never shown as a result.
string Rows(string run, Dictionary<string, string> row)
{
    using var verdict = JsonDocument.Parse(File.ReadAllText(Runs(run, $"verdicts/{row["attempt"]}.normalized.json")));
    var found = verdict.RootElement.GetProperty("items").EnumerateArray().FirstOrDefault(item => string.Equals(item.GetProperty("name").GetString(), row["item"], StringComparison.OrdinalIgnoreCase));
    return found.ValueKind != JsonValueKind.Object ? "none" : found.GetProperty("status").GetString() switch
    {
        "agrees" => "reference",
        "differs" => $"{found.GetProperty("actual")}|{found.GetProperty("missingRows").GetRawText()}|{found.GetProperty("extraRows").GetRawText()}",
        _ => "none",
    };
}

const string Attempts = "2026-12-25-subscription-attempts";
Console.WriteLine("\n## Three attempts compared with each other\n");
Console.WriteLine("| Population | Model | Items | Attempts differ in their rows | of these, no attempt correct | Correct in some attempts and wrong in others | Silent errors | in items whose attempts differ | in items whose attempts agree | Items whose attempts agree on other rows than the reference | Majority of the rows: correct / other rows / no rows / no majority |");
Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
var all = Read(Runs(Attempts, "items.tsv")).Where(row => row["item"].Length > 0).ToList();
foreach (var population in new[] { "adversarial-model", "untranslatable" })
{
    foreach (var model in new[] { Opus, Fable })
    {
        var groups = all.Where(row => row["population"] == population && row["producer"] == model)
            .GroupBy(row => (row["cell"], row["item"]))
            .Select(group => group.OrderBy(row => N(row["attempt"]), StringComparer.Ordinal).Select(row => (Outcome: row["outcome"], Rows: Rows(Attempts, row))).ToList())
            .ToList();
        var differ = groups.Where(group => group.Select(attempt => attempt.Rows).Distinct().Count() > 1).ToList();
        var agree = groups.Except(differ).ToList();
        int Silent(IEnumerable<List<(string Outcome, string Rows)>> of) => of.Sum(group => group.Count(attempt => attempt.Outcome == "silent error"));
        var majority = groups.Select(group => group.GroupBy(attempt => attempt.Rows).Where(rows => rows.Count() >= 2).Select(rows => rows.Key).FirstOrDefault() ?? "no majority").ToList();
        Console.WriteLine($"| `{population}` | `{model}` | {groups.Count} | {differ.Count} | {differ.Count(group => group.All(attempt => attempt.Outcome != "correct"))} | "
            + $"{groups.Count(group => group.Select(attempt => attempt.Outcome == "correct").Distinct().Count() > 1)} | {Silent(groups)} | {Silent(differ)} | {Silent(agree)} | "
            + $"{agree.Count(group => group[0].Rows is not ("reference" or "none"))} | "
            + $"{majority.Count(rows => rows == "reference")} / {majority.Count(rows => rows is not ("reference" or "none" or "no majority"))} / {majority.Count(rows => rows == "none")} / {majority.Count(rows => rows == "no majority")} |");
    }
}
