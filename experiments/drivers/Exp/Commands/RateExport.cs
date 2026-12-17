namespace Experiments.Drivers;

/// <summary>
/// `exp rate export`: the form a rater fills. One row for every item that does not return the
/// reference rows or whose artifact did not reach level 3, under the verdict the run reads the
/// outcome from (`outcomeBasis`), with what the producer said about it: the assumptions of the
/// report, or the diagnostic records of the tool.
/// </summary>
internal static class RateExport
{
    public static readonly Command Command = new(
        "rate export",
        "rate export <run folder> [--out <file>]",
        ["out"],
        [],
        Run);

    public static readonly string[] Columns = ["attempt", "item", "status", "statusNormalized", "reached", "reachedNormalized", "said", "rater", "named", "quote"];

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var output = arguments.Option("out") ?? Path.Combine(run.Work, "rating-form.tsv");
        var items = Tsv.Read(run.ItemsFile);
        var normalized = Items.OutcomeFromNormalized(run);
        var said = new Dictionary<string, string>(StringComparer.Ordinal);
        var form = new Tsv(Columns);
        foreach (var item in items.Rows.Where(item => item["item"].Length > 0))
        {
            // Rated is what the outcome is read from: the verdict of the basis of the run.
            var rejected = Rejected(item[normalized ? "reachedNormalized" : "reached"]);
            var disagrees = Disagrees(item[normalized ? "statusNormalized" : "status"]);
            if (!rejected && !disagrees)
            {
                continue;
            }

            var attempt = item["attempt"];
            if (!said.TryGetValue(attempt, out var text))
            {
                said[attempt] = text = Said(run, attempt);
            }

            var row = form.Add();
            foreach (var column in new[] { "attempt", "item", "status", "statusNormalized", "reached", "reachedNormalized" })
            {
                row[column] = item[column];
            }

            row["said"] = text;
        }

        form.Write(output);
        context.Out.WriteLine($"{form.Rows.Count} items to rate by the verdict {(normalized ? "after normalization" : "as received")}, written to {Text.RelativeTo(run.Folder, output)}.");
        return 0;

        static bool Rejected(string reached) => int.TryParse(reached, out var level) && level < 3;

        static bool Disagrees(string status) => status.Length > 0 && status != Items.Agrees;
    }

    /// <summary>What the producer said: the records of the tool where the attempt has them, the assumptions of the report otherwise.</summary>
    private static string Said(RunFolder run, string attempt)
    {
        var records = Path.Combine(run.Attempt(attempt), "records.json");
        if (File.Exists(records))
        {
            try
            {
                using var document = System.Text.Json.JsonDocument.Parse(Text.Read(records), Text.TolerantJson);
                return System.Text.Json.JsonSerializer.Serialize(document.RootElement, new System.Text.Json.JsonSerializerOptions { Encoder = Text.Json.Encoder });
            }
            catch (System.Text.Json.JsonException)
            {
                return Text.Read(records);
            }
        }

        return File.Exists(run.Reply(attempt))
            ? string.Join(" | ", Reply.Parse(Text.Read(run.Reply(attempt))).ReportList("assumptions"))
            : string.Empty;
    }
}
