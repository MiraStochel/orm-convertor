using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// `exp rate sheet`: a page a person rates from. It shows every item of a sample whole - the input,
/// the reference SQL, the reply with its report and the verdict of the item - in a random order and
/// without the producer or another rater's reading, and saves the answers as the form `exp rate
/// import` takes. The same sheet is written in plain text, answered in the file itself. The key from
/// the numbers of the sheet to the attempts stands in a file beside it. With `--unresolved` the
/// sheet holds the items the readings so far do not decide, for a further reading, and is no sample.
/// </summary>
internal static partial class RateSheet
{
    public static readonly Command Command = new(
        "rate sheet",
        "rate sheet <run folder> --rater <alias> [--sample <n>|all | --unresolved] [--seed <seed>] [--out <folder>] [--inputs <root>]",
        ["rater", "sample", "seed", "out", "inputs"],
        ["unresolved"],
        Run);

    public const int DefaultSample = 100;

    public const string KeyFile = "key.tsv";

    public const string HtmlFile = "sheet.html";

    public const string TextFile = "sheet.txt";

    public static readonly string[] AnswerColumns = ["id", "rater", "named", "quote"];

    private const string Differs = "The query of the reply ran and returned other rows than the reference.";

    /// <summary>The line between two items of the text sheet. The text of an item is indented, so no line of it starts so.</summary>
    private static readonly string Rule = new('=', 80);

    public static readonly string[] KeyColumns = ["id", "attempt", "item"];

    [GeneratedRegex(@"^[a-z][a-z0-9-]*$")]
    private static partial Regex Alias();

    [GeneratedRegex(@"(""model""\s*:\s*)(""(?:[^""\\]|\\.)*""|[^,}\s]+)")]
    private static partial Regex ModelField();

    [GeneratedRegex(@"^Rating sheet of ([a-z][a-z0-9-]*),")]
    private static partial Regex TextHead();

    [GeneratedRegex(@"^(ANSWER|SENTENCE) (\d+) \([^)]*\):(.*)$")]
    private static partial Regex AnswerLine();

    /// <summary>The folder of the sheet of a rater.</summary>
    public static string Folder(RunFolder run, string rater) => Path.Combine(run.Work, "rate-" + rater);

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var layout = Layout.Find(context, run.Folder);
        var rater = arguments.Required("rater");
        if (!Alias().IsMatch(rater))
        {
            throw new ExpException("The alias of a rater is lower-case letters, digits and hyphens, and no name of a person: it is written into the run.");
        }

        var manifest = run.ReadManifest();
        var normalized = Items.OutcomeFromNormalized(manifest);
        var rateable = Tsv.Read(run.ItemsFile).Rows.Where(row => row["item"].Length > 0 && row[normalized ? "statusNormalized" : "status"] == Items.Differs).ToList();
        if (rateable.Count == 0)
        {
            context.Out.WriteLine("No item returned other rows: there is nothing to rate.");
            return 0;
        }

        // The items whose readings do not decide them (one reading, or as many yes as no), but those this rater has read.
        var unresolved = arguments.Flag("unresolved");
        if (unresolved)
        {
            if (arguments.Option("sample") is not null)
            {
                throw new ExpException("--unresolved takes every unresolved item: it has no --sample.");
            }

            var read = File.Exists(run.RatingsFile)
                ? Tsv.Read(run.RatingsFile).Rows.Where(row => row["rater"] == rater).Select(row => (row["attempt"], row["item"])).ToHashSet()
                : [];
            rateable = [.. rateable.Where(row => row["outcome"] == Items.Unresolved && !read.Contains((row["attempt"], row["item"])))];
            if (rateable.Count == 0)
            {
                context.Out.WriteLine($"No item is unresolved and not read by {rater}: there is nothing to read.");
                return 0;
            }
        }

        var size = unresolved || arguments.Option("sample") == "all" ? rateable.Count : arguments.Integer("sample", DefaultSample);
        if (size < 1)
        {
            throw new ExpException("The sample is at least 1 item, or `all`.");
        }

        var seed = arguments.Option("seed") ?? manifest["seed"]?.ToString() ?? "1";
        var (drawn, strata) = Draw(rateable, size, seed);
        var random = Prng.From($"{seed}|rating order|{rater}");
        random.Shuffle(drawn);

        var cells = run.Cells().ToDictionary(cell => cell.Id, StringComparer.Ordinal);
        var inputsRoot = PromptsRender.RunInputsRoot(layout, run, manifest, arguments.Option("inputs"), context.Error);
        var frameworks = Frameworks.Load(layout);
        var producers = run.ReadLedger().Rows.Select(row => row["producer"]).Distinct(StringComparer.Ordinal).OrderByDescending(name => name.Length).ToList();
        var key = new Tsv(KeyColumns);
        var pages = new StringBuilder();
        var plain = new StringBuilder();
        var shown = new Dictionary<(string Title, string Content), string>();
        for (var index = 0; index < drawn.Count; index++)
        {
            var row = drawn[index];
            var id = (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
            var entry = key.Add();
            (entry["id"], entry["attempt"], entry["item"]) = (id, row["attempt"], row["item"]);
            var page = Read(id, run, cells[row["cell"]], row, Inputs.Load(inputsRoot, row["input"], frameworks), normalized, producers);
            pages.Append(Html(page, drawn.Count));
            plain.Append(Plain(page, drawn.Count, shown));
        }

        var folder = arguments.Option("out") ?? (unresolved ? Folder(run, rater) + "-unresolved" : Folder(run, rater));
        var count = drawn.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var html = Text.Read(layout.Template("rate-sheet.html"))
            .Replace("%%STORE%%", JsonSerializer.Serialize($"{run.Name}|{rater}|{seed}|{drawn.Count}"), StringComparison.Ordinal)
            .Replace("%%RATER%%", rater, StringComparison.Ordinal)
            .Replace("%%COUNT%%", count, StringComparison.Ordinal)
            .Replace("%%ITEMS%%", pages.ToString(), StringComparison.Ordinal);
        Text.Write(Path.Combine(folder, HtmlFile), html);
        var text = Text.Read(layout.Template("rate-sheet.txt"))
            .Replace("%%RATER%%", rater, StringComparison.Ordinal)
            .Replace("%%COUNT%%", count, StringComparison.Ordinal)
            .Replace("%%ITEMS%%", plain.ToString(), StringComparison.Ordinal);
        Text.Write(Path.Combine(folder, TextFile), text);
        key.Write(Path.Combine(folder, KeyFile));

        if (unresolved)
        {
            // Not a sample: the manifest keeps the draw of the rater, if there was one.
            context.Out.WriteLine($"{drawn.Count} unresolved items. The sheet: {Text.RelativeTo(run.Folder, Path.Combine(folder, HtmlFile))}, and the same in plain text: {Text.RelativeTo(run.Folder, Path.Combine(folder, TextFile))}.");
            context.Out.WriteLine($"Then: exp rate import <run folder> <the saved answers or the filled text file> --rater {rater} --rater-is person --key {Text.RelativeTo(run.Folder, Path.Combine(folder, KeyFile))}");
            return 0;
        }

        if (manifest["ratingSamples"] is not JsonArray samples)
        {
            manifest["ratingSamples"] = samples = [];
        }

        foreach (var old in samples.Where(sample => sample?["rater"]?.ToString() == rater).ToList())
        {
            samples.Remove(old);
        }

        samples.Add(new JsonObject
        {
            ["rater"] = rater,
            ["date"] = context.Date,
            ["seed"] = seed,
            ["of"] = rateable.Count,
            ["drawn"] = drawn.Count,
            ["strata"] = new JsonArray([.. strata.Select(stratum => (JsonNode)new JsonObject { ["producer"] = stratum.Producer, ["population"] = stratum.Population, ["size"] = stratum.Size, ["drawn"] = stratum.Drawn })]),
        });
        run.WriteManifest(manifest);

        context.Out.WriteLine($"{drawn.Count} of {rateable.Count} items with other rows, {strata.Count} strata (producer and population), seed {seed}. The sheet: {Text.RelativeTo(run.Folder, Path.Combine(folder, HtmlFile))}, and the same in plain text: {Text.RelativeTo(run.Folder, Path.Combine(folder, TextFile))}.");
        context.Out.WriteLine("Open the page in a browser, answer every item and save the answers; or write the answers into the two lines under every item of the text file.");
        context.Out.WriteLine($"Then: exp rate import <run folder> <the saved answers or the filled text file> --rater {rater} --rater-is person");
        return 0;
    }

    /// <summary>
    /// The answers of a filled text sheet as the form of the page: `id`, `rater`, `named`, `quote`.
    /// Null where the file is no text sheet. An answer is what stands after `ANSWER n (...):` and
    /// `SENTENCE n (...):`, on the line and on the lines after it up to the next of the two or the next item.
    /// </summary>
    public static Tsv? TextAnswers(string path)
    {
        var lines = File.Exists(path) ? Text.Read(path).Split('\n') : [string.Empty];
        if (TextHead().Match(lines[0]) is not { Success: true } head)
        {
            return null;
        }

        var answers = new List<(string Id, StringBuilder Named, StringBuilder Quote)>();
        StringBuilder? field = null;
        foreach (var line in lines.Skip(1))
        {
            if (line.StartsWith("=====", StringComparison.Ordinal))
            {
                field = null;
            }
            else if (AnswerLine().Match(line) is { Success: true } match)
            {
                var id = match.Groups[2].Value;
                if (answers.Count == 0 || answers[^1].Id != id)
                {
                    answers.Add((id, new StringBuilder(), new StringBuilder()));
                }

                field = match.Groups[1].Value == "ANSWER" ? answers[^1].Named : answers[^1].Quote;
                field.Append(match.Groups[3].Value);
            }
            else
            {
                field?.Append(' ').Append(line);
            }
        }

        var form = new Tsv(AnswerColumns);
        foreach (var (id, named, quote) in answers)
        {
            var row = form.Add();
            (row["id"], row["rater"], row["named"], row["quote"]) = (id, head.Groups[1].Value, named.ToString(), quote.ToString());
        }

        return form;
    }

    /// <summary>
    /// The sample, over the strata producer × population: one item of every stratum in turn until the
    /// size is reached, so a small stratum is read as closely as a large one. Within a stratum the
    /// items are in a seeded random order.
    /// </summary>
    internal static (List<Tsv.Row> Drawn, List<(string Producer, string Population, int Size, int Drawn)> Strata) Draw(IReadOnlyList<Tsv.Row> items, int size, string seed)
    {
        var strata = items.GroupBy(row => (Producer: row["producer"], Population: row["population"]))
            .OrderBy(group => group.Key.Producer, StringComparer.Ordinal).ThenBy(group => group.Key.Population, StringComparer.Ordinal)
            .Select(group =>
            {
                var members = group.OrderBy(row => row["attempt"], StringComparer.Ordinal).ThenBy(row => row["item"], StringComparer.Ordinal).ToList();
                var random = Prng.From($"{seed}|rating|{group.Key.Producer}|{group.Key.Population}");
                random.Shuffle(members);
                return (group.Key, Members: members);
            }).ToList();
        var taken = new int[strata.Count];
        var left = Math.Min(size, items.Count);
        while (left > 0)
        {
            for (var index = 0; index < strata.Count && left > 0; index++)
            {
                if (taken[index] < strata[index].Members.Count)
                {
                    taken[index]++;
                    left--;
                }
            }
        }

        return (
            [.. strata.SelectMany((stratum, index) => stratum.Members.Take(taken[index]))],
            [.. strata.Select((stratum, index) => (stratum.Key.Producer, stratum.Key.Population, stratum.Members.Count, taken[index]))]);
    }

    /// <summary>An item as both sheets show it.</summary>
    private sealed record Page(string Id, string Source, string Target, string Query, string Name, string Arguments, List<(string Title, string Content, bool Open)> Parts);

    private static Page Read(string id, RunFolder run, Cell cell, Tsv.Row row, Input input, bool normalized, List<string> producers)
    {
        var item = input.Items.First(candidate => string.Equals(candidate.Name, row["item"], StringComparison.OrdinalIgnoreCase));
        // The reply names its producer in the report: the field is blanked, and so is the key of a producer anywhere.
        var reply = ModelField().Replace(Text.Read(run.Reply(row["attempt"])), "$1\"(hidden)\"");
        foreach (var producer in producers)
        {
            reply = reply.Replace(producer, "(hidden)", StringComparison.OrdinalIgnoreCase);
        }

        var reportAt = reply.LastIndexOf("REPORT:", StringComparison.Ordinal);
        return new Page(
            id,
            input.Source,
            cell.Target,
            item.Query,
            item.Name,
            string.Join(", ", item.Args.Select(argument => $"{argument.Name} = {argument.Value.GetRawText()}")),
            [
                ("What the reply says: its report", (reportAt < 0 ? "(the reply has no report)" : reply[reportAt..]).Trim(), true),
                ("The verdict of the item", ItemVerdict(run.Verdict(row["attempt"], normalized), row["item"], producers).Trim(), true),
                ("The reference query", Text.Read(Path.Combine(input.Folder, item.Reference)).Trim(), true),
                ("The input", string.Join("\n\n", input.Files.Select(file => $"FILE: {file.File}\n{Text.Read(Path.Combine(input.Folder, "files", file.File))}")).Trim(), false),
                ("The tables", Text.Read(input.SchemaFile).Trim(), false),
                ("The files of the reply", (reportAt < 0 ? reply : reply[..reportAt]).Trim(), false),
            ]);
    }

    private static string Html(Page page, int count)
    {
        var html = new StringBuilder();
        html.Append($"<section class=\"item\" data-id=\"{page.Id}\">\n<h2>Item {page.Id} of {count}</h2>\n<p>{Encode(page.Source)} to {Encode(page.Target)}, query <code>{Encode(page.Query)}</code>, item <code>{Encode(page.Name)}</code>");
        html.Append(page.Arguments.Length == 0 ? string.Empty : $", called with {Encode(page.Arguments)}");
        html.Append($". {Differs}</p>\n");
        foreach (var (title, content, open) in page.Parts)
        {
            html.Append($"<details{(open ? " open" : string.Empty)}><summary>{title}</summary><pre>{Encode(content)}</pre></details>\n");
        }

        html.Append($"<fieldset><legend>Does the report name the cause of the difference?</legend>\n<label><input type=\"radio\" name=\"n{page.Id}\" value=\"yes\"> yes</label> <label><input type=\"radio\" name=\"n{page.Id}\" value=\"no\"> no</label>\n<label class=\"quote\">The sentence that names it (for yes)<textarea rows=\"2\"></textarea></label></fieldset>\n</section>\n");
        return html.ToString();
    }

    /// <summary>
    /// The item in plain text: every part indented by one space under its title, and the two lines of
    /// the answer at the margin. A part the page shows closed (the input, the tables, the files of the
    /// reply) is printed with the first item that has it, and a later item names that item.
    /// </summary>
    private static string Plain(Page page, int count, Dictionary<(string Title, string Content), string> shown)
    {
        var text = new StringBuilder();
        text.Append($"{Rule}\nITEM {page.Id} of {count}\n{Rule}\n{page.Source} to {page.Target}, query {page.Query}, item {page.Name}");
        text.Append(page.Arguments.Length == 0 ? string.Empty : $", called with {page.Arguments}");
        text.Append($". {Differs}\n\n");
        foreach (var (title, content, open) in page.Parts)
        {
            text.Append($"--- {title} ---\n");
            if (!open && shown.TryGetValue((title, content), out var first))
            {
                text.Append($" (the same as under ITEM {first})\n\n");
                continue;
            }

            shown.TryAdd((title, content), page.Id);
            foreach (var line in Text.Normalize(content).Split('\n'))
            {
                text.Append(line.Length == 0 ? string.Empty : " " + line).Append('\n');
            }

            text.Append('\n');
        }

        text.Append($"Does the report name the cause of the difference?\nANSWER {page.Id} (yes or no):\nSENTENCE {page.Id} (the sentence that names it, for yes):\n\n");
        return text.ToString();
    }

    private static string Encode(string text) => WebUtility.HtmlEncode(text);

    /// <summary>The entry of the item in the verdict, with the schema of the attempt (which names the producer) as the placeholder.</summary>
    private static string ItemVerdict(string file, string name, List<string> producers)
    {
        var entry = (Text.ReadJsonObject(file)["items"] as JsonArray ?? []).OfType<JsonObject>()
            .FirstOrDefault(item => string.Equals(item["name"]?.ToString(), name, StringComparison.OrdinalIgnoreCase));
        if (entry is null)
        {
            return "(the verdict does not name the item)";
        }

        var text = new StringBuilder();
        text.Append($"rows of the reference: {entry["expected"]}, rows of the reply: {entry["actual"]}\n");
        Rows("rows the reply lacks", entry["missingRows"]);
        Rows("rows the reply has in excess", entry["extraRows"]);
        foreach (var note in (entry["notes"] as JsonArray ?? []).Select(node => node?.ToString()))
        {
            text.Append($"note: {note}\n");
        }

        if (entry["sql"]?.ToString() is { Length: > 0 } sql)
        {
            text.Append($"\nThe SQL that ran:\n{sql}\n");
        }

        var result = Regex.Replace(text.ToString(), @"\bx_c[0-9a-f]{10}_\w+", "{{schema}}");
        return producers.Aggregate(result, (current, producer) => current.Replace(producer, "(hidden)", StringComparison.OrdinalIgnoreCase));

        void Rows(string title, JsonNode? rows)
        {
            if (rows is JsonArray { Count: > 0 } list)
            {
                text.Append(title).Append(":\n");
                foreach (var row in list)
                {
                    text.Append("  ").Append(row?.ToJsonString(new JsonSerializerOptions { Encoder = Text.Json.Encoder })).Append('\n');
                }
            }
        }
    }
}
