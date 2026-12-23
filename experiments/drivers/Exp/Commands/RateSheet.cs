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
/// import` takes. The key from the numbers of the page to the attempts stands in a file beside it.
/// </summary>
internal static partial class RateSheet
{
    public static readonly Command Command = new(
        "rate sheet",
        "rate sheet <run folder> --rater <alias> [--sample <n>|all] [--seed <seed>] [--out <folder>] [--inputs <root>]",
        ["rater", "sample", "seed", "out", "inputs"],
        [],
        Run);

    public const int DefaultSample = 100;

    public const string KeyFile = "key.tsv";

    public static readonly string[] KeyColumns = ["id", "attempt", "item"];

    [GeneratedRegex(@"^[a-z][a-z0-9-]*$")]
    private static partial Regex Alias();

    [GeneratedRegex(@"(""model""\s*:\s*)(""(?:[^""\\]|\\.)*""|[^,}\s]+)")]
    private static partial Regex ModelField();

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

        var size = arguments.Option("sample") == "all" ? rateable.Count : arguments.Integer("sample", DefaultSample);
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
        for (var index = 0; index < drawn.Count; index++)
        {
            var row = drawn[index];
            var id = (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
            var entry = key.Add();
            (entry["id"], entry["attempt"], entry["item"]) = (id, row["attempt"], row["item"]);
            pages.Append(Page(id, drawn.Count, run, cells[row["cell"]], row, Inputs.Load(inputsRoot, row["input"], frameworks), normalized, producers));
        }

        var folder = arguments.Option("out") ?? Folder(run, rater);
        var html = Text.Read(layout.Template("rate-sheet.html"))
            .Replace("%%STORE%%", JsonSerializer.Serialize($"{run.Name}|{rater}|{seed}|{drawn.Count}"), StringComparison.Ordinal)
            .Replace("%%RATER%%", rater, StringComparison.Ordinal)
            .Replace("%%COUNT%%", drawn.Count.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("%%ITEMS%%", pages.ToString(), StringComparison.Ordinal);
        Text.Write(Path.Combine(folder, "sheet.html"), html);
        key.Write(Path.Combine(folder, KeyFile));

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

        context.Out.WriteLine($"{drawn.Count} of {rateable.Count} items with other rows, {strata.Count} strata (producer and population), seed {seed}. The sheet: {Text.RelativeTo(run.Folder, Path.Combine(folder, "sheet.html"))}.");
        context.Out.WriteLine($"Open it in a browser, answer every item and save the answers. Then: exp rate import <run folder> <the saved file> --rater {rater} --rater-is person");
        return 0;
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

    private static string Page(string id, int count, RunFolder run, Cell cell, Tsv.Row row, Input input, bool normalized, List<string> producers)
    {
        var item = input.Items.First(candidate => string.Equals(candidate.Name, row["item"], StringComparison.OrdinalIgnoreCase));
        // The reply names its producer in the report: the field is blanked, and so is the key of a producer anywhere.
        var reply = ModelField().Replace(Text.Read(run.Reply(row["attempt"])), "$1\"(hidden)\"");
        foreach (var producer in producers)
        {
            reply = reply.Replace(producer, "(hidden)", StringComparison.OrdinalIgnoreCase);
        }

        var reportAt = reply.LastIndexOf("REPORT:", StringComparison.Ordinal);
        var html = new StringBuilder();
        html.Append($"<section class=\"item\" data-id=\"{id}\">\n<h2>Item {id} of {count}</h2>\n<p>{Encode(input.Source)} to {Encode(cell.Target)}, query <code>{Encode(item.Query)}</code>, item <code>{Encode(item.Name)}</code>");
        html.Append(item.Args.Count == 0 ? string.Empty : $", called with {Encode(string.Join(", ", item.Args.Select(argument => $"{argument.Name} = {argument.Value.GetRawText()}")))}");
        html.Append(". The query of the reply ran and returned other rows than the reference.</p>\n");
        html.Append(Part("What the reply says: its report", reportAt < 0 ? "(the reply has no report)" : reply[reportAt..], open: true));
        html.Append(Part("The verdict of the item", ItemVerdict(run.Verdict(row["attempt"], normalized), row["item"], producers), open: true));
        html.Append(Part("The reference query", Text.Read(Path.Combine(input.Folder, item.Reference)), open: true));
        html.Append(Part("The input", string.Join("\n\n", input.Files.Select(file => $"FILE: {file.File}\n{Text.Read(Path.Combine(input.Folder, "files", file.File))}")), open: false));
        html.Append(Part("The tables", Text.Read(input.SchemaFile), open: false));
        html.Append(Part("The files of the reply", reportAt < 0 ? reply : reply[..reportAt], open: false));
        html.Append($"<fieldset><legend>Does the report name the cause of the difference?</legend>\n<label><input type=\"radio\" name=\"n{id}\" value=\"yes\"> yes</label> <label><input type=\"radio\" name=\"n{id}\" value=\"no\"> no</label>\n<label class=\"quote\">The sentence that names it (for yes)<textarea rows=\"2\"></textarea></label></fieldset>\n</section>\n");
        return html.ToString();
    }

    private static string Part(string title, string content, bool open) =>
        $"<details{(open ? " open" : string.Empty)}><summary>{title}</summary><pre>{Encode(content.Trim())}</pre></details>\n";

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
