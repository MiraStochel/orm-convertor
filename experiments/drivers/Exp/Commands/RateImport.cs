namespace Experiments.Drivers;

/// <summary>
/// `exp rate import`: takes the filled forms of one or two raters into `ratings.tsv` and fills
/// the outcome of every item in `items.tsv`. Two raters who disagree leave the item unresolved.
/// </summary>
internal static class RateImport
{
    public static readonly Command Command = new(
        "rate import",
        "rate import <run folder> <file> [<file>] [--rater <name for rows without one>]",
        ["rater"],
        [],
        Run);

    private static int Run(Arguments arguments, Context context)
    {
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        arguments.PositionalAt(1, "a filled form");
        var items = Tsv.Read(run.ItemsFile);
        var known = items.Rows.ToDictionary(item => (item["attempt"], item["item"]));
        var normalized = Items.OutcomeFromNormalized(run);
        var ratings = File.Exists(run.RatingsFile) ? Tsv.Read(run.RatingsFile) : new Tsv(Items.RatingColumns);
        ratings.Ensure(Items.RatingColumns);

        var problems = new List<string>();
        var taken = 0;
        foreach (var file in arguments.Positional.Skip(1))
        {
            var form = Tsv.Read(file);
            var name = Path.GetFileName(file);
            for (var index = 0; index < form.Rows.Count; index++)
            {
                var row = form.Rows[index];
                var named = row["named"].ToLowerInvariant();
                if (named.Length == 0)
                {
                    continue;
                }

                var where = $"{name}, row {index + 1}";
                var rater = row["rater"].Length > 0 ? row["rater"] : arguments.Option("rater") ?? string.Empty;
                if (!known.TryGetValue((row["attempt"], row["item"]), out var item))
                {
                    problems.Add($"{where}: the run has no item {row["item"]} of the attempt {row["attempt"]}.");
                }
                else if (named is not ("yes" or "no"))
                {
                    problems.Add($"{where}: `named` is yes or no.");
                }
                else if (rater.Length == 0)
                {
                    problems.Add($"{where}: no rater. Fill the column or name one with --rater.");
                }
                else if (named == "yes" && row["quote"].Length == 0)
                {
                    problems.Add($"{where}: `named` is yes and the quoted sentence is missing.");
                }
                else
                {
                    var rating = ratings.Rows.FirstOrDefault(candidate =>
                        candidate["attempt"] == row["attempt"] && candidate["item"] == row["item"] && candidate["rater"] == rater) ?? ratings.Add();
                    (rating["attempt"], rating["item"], rating["status"], rating["rater"], rating["named"], rating["quote"]) =
                        (row["attempt"], row["item"], item[normalized ? "statusNormalized" : "status"], rater, named, row["quote"]);
                    taken++;
                }
            }
        }

        if (problems.Count > 0)
        {
            foreach (var problem in problems)
            {
                context.Out.WriteLine(problem);
            }

            context.Out.WriteLine($"{problems.Count} problems. Nothing was written.");
            return 1;
        }

        ratings.Write(run.RatingsFile);
        var rewritten = Items.ApplyOutcomes(run);
        var outcomes = rewritten.Rows
            .Where(row => row["item"].Length > 0)
            .GroupBy(row => row["outcome"].Length == 0 ? "not rated" : row["outcome"])
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => $"{group.Count()} {group.Key}");
        context.Out.WriteLine($"{taken} ratings taken. Items: {string.Join(", ", outcomes)}.");
        return 0;
    }
}
