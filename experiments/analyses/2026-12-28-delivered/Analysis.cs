// Which classes and queries of the source every judged reply of the reported runs delivers (findings.md beside this file).
// Run from experiments/:  dotnet run analyses/2026-12-28-delivered/Analysis.cs [--incomplete]
// Reads expected.tsv, the replies, items.tsv and cells.tsv of the runs. Writes nothing. Prints the counts by population, variant and
// producer; with --incomplete the attempts that lack a part, as a table with tabs.
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = new UTF8Encoding(false);
var list = args.Contains("--incomplete");

List<Dictionary<string, string>> Read(string file)
{
    var lines = File.ReadAllText(file).Replace("\r", "").TrimEnd('\n').Split('\n');
    var head = lines[0].Split('\t');
    return [.. lines.Skip(1).Select(line => line.Split('\t')).Select(row => head.Select((name, i) => (name, i)).ToDictionary(x => x.name, x => x.i < row.Length ? row[x.i] : ""))];
}

var expected = Read("analyses/2026-12-28-delivered/expected.tsv").GroupBy(row => row["input"])
    .ToDictionary(group => group.Key, group => (Classes: group.Where(row => row["kind"] == "class").Select(row => row["name"]).ToList(), Queries: group.Where(row => row["kind"] == "query").Select(row => row["name"]).ToList()));

string Plain(string name) => Regex.Replace(name, @"[^A-Za-z0-9]", "").ToLowerInvariant();
string Stem(string name) => Regex.Replace(Regex.Replace(name, @"\.\w+$", ""), @"(?:Linq)?(?:Query|Mapper)?\d*$", "");

var rows = new List<Row>();
var without = 0;   // queries that no item calls, over all replies
foreach (var run in Directory.GetDirectories("runs").Where(run => !run.Contains("rehearsal") && File.Exists(Path.Combine(run, "items.tsv"))).Order(StringComparer.Ordinal))
{
    var cells = Read(Path.Combine(run, "cells.tsv")).ToDictionary(cell => cell["cell"]);
    foreach (var attempt in Read(Path.Combine(run, "items.tsv")).GroupBy(row => row["attempt"]))
    {
        var first = attempt.First();
        var cell = cells[first["cell"]];
        var items = attempt.Where(row => row["item"].Length > 0).ToList();
        var (classes, queries) = expected[cell["input"]];

        var text = File.ReadAllText(Path.Combine(run, "attempts", attempt.Key, "reply.md")).Replace("\r", "");
        var marks = Regex.Matches(text, @"^[\s#>*`]*FILE:\s*[`*]*(.+?)[`*]*\s*\|\s*[`*]*(\w+)[`*\s]*$|^[\s#>*`]*REPORT:", RegexOptions.Multiline).ToList();
        var files = marks.Select((mark, i) => (Name: mark.Groups[1].Value, Role: mark.Groups[2].Value, Text: text[mark.Index..(i + 1 < marks.Count ? marks[i + 1].Index : text.Length)])).Where(file => file.Role.Length > 0).ToList();

        var declared = files.Where(file => file.Role.EndsWith("Entity")).SelectMany(file => Regex.Matches(file.Text, @"\b(?:class|record)\s+(\w+)").Select(match => match.Groups[1].Value)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var missingClasses = classes.Where(name => !declared.Contains(name)).ToList();

        var code = files.Where(file => file.Role is "CSharpQuery" or "JavaQuery" or "CSharpLinqQuery").ToList();
        var stems = code.Select(file => Plain(Stem(file.Name))).ToHashSet();
        var methods = code.SelectMany(file => Regex.Matches(file.Text, @"\b(\w+?)(?:Async)?\s*\(").Select(match => match.Groups[1].Value)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        List<string> missingQueries;
        if (cell["population"] == "external" && !cell["input"].Contains("jpetstore"))
        {
            // Producers name these queries each in their own way, so they are counted. A query given as HQL and as LINQ counts once.
            var linq = code.Count(file => file.Role == "CSharpLinqQuery");
            var other = code.Count - linq;
            var twice = code.Where(file => file.Role == "CSharpLinqQuery").Count(file => code.Any(pair => pair.Role == "CSharpQuery" && Plain(Stem(pair.Name)) == Plain(Stem(file.Name))));
            var count = other + linq - twice;
            missingQueries = [.. Enumerable.Repeat("?", Math.Max(0, queries.Count - count))];
        }
        else
        {
            // The judge has looked for every query that has an item: `missing`, or `failed` in a reply without a file, is not delivered.
            // An item is named after its query, with a suffix where several items call one, and the one query of an input is any item's.
            missingQueries = [.. queries.Where(name =>
            {
                var own = items.Where(row => queries.Count == 1 || Regex.IsMatch(row["item"], $"^{name}(?:_\\w+)?$", RegexOptions.IgnoreCase)).ToList();
                return own.Count > 0
                    ? own.All(row => row["statusNormalized"] == "missing" || (row["statusNormalized"] == "failed" && files.Count == 0))
                    : !methods.Contains(name) && !stems.Contains(Plain(name));
            })];
            without += queries.Count(name => queries.Count > 1 && !items.Any(row => Regex.IsMatch(row["item"], $"^{name}(?:_\\w+)?$", RegexOptions.IgnoreCase)));
        }

        var correct = items.Count > 0 ? items.All(row => row["statusNormalized"] == "agrees") : int.TryParse(first["reachedNormalized"], out var level) && level >= 3;
        rows.Add(new(Path.GetFileName(run), attempt.Key, first["producer"], cell["input"], cell["target"], cell["variant"], cell["population"], items.Count > 0, correct, classes.Count, missingClasses, queries.Count, missingQueries));
    }
}

if (list)
{
    Console.Write("run\tattempt\tproducer\tinput\ttarget\tvariant\tcorrect\tclasses\tqueries\tmissing classes\tmissing queries\n");
    foreach (var row in rows.Where(row => row.MissingClasses.Count + row.MissingQueries.Count > 0))
        Console.Write($"{row.Run}\t{row.Attempt}\t{row.Producer}\t{row.Input}\t{row.Target}\t{row.Variant}\t{(row.Correct ? "yes" : "no")}\t{row.Classes - row.MissingClasses.Count}/{row.Classes}\t{row.Queries - row.MissingQueries.Count}/{row.Queries}\t{string.Join(' ', row.MissingClasses)}\t{string.Join(' ', row.MissingQueries.Where(name => name != "?"))}\n");
    return;
}

Console.WriteLine($"Judged replies: {rows.Count}. Queries of inputs with items that no item calls, matched by their name: {without}.\n");
Console.WriteLine("| Population | Rows compared | Variant | Producer | Attempts | Classes | Queries | Complete attempts | Correct attempts | Correct and not complete |");
Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|");
foreach (var group in rows.GroupBy(row => (row.Population, row.Rows, row.Variant, row.Producer)).OrderBy(group => group.Key))
{
    int Complete(IEnumerable<Row> some) => some.Count(row => row.MissingClasses.Count + row.MissingQueries.Count == 0);
    var (classes, queries, right) = (group.Sum(row => row.Classes), group.Sum(row => row.Queries), group.Where(row => row.Correct).ToList());
    Console.WriteLine($"| `{group.Key.Population}` | {(group.Key.Rows ? "yes" : "no")} | `{group.Key.Variant}` | `{group.Key.Producer}` | {group.Count()} | {classes - group.Sum(row => row.MissingClasses.Count)}/{classes} | {queries - group.Sum(row => row.MissingQueries.Count)}/{queries} | {Complete(group)} | {right.Count} | {right.Count - Complete(right)} |");
}

record Row(string Run, string Attempt, string Producer, string Input, string Target, string Variant, string Population, bool Rows, bool Correct, int Classes, List<string> MissingClasses, int Queries, List<string> MissingQueries);
