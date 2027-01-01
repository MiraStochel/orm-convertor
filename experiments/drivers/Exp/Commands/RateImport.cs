namespace Experiments.Drivers;

/// <summary>
/// `exp rate import`: takes the filled forms of the raters (of `exp rate export`, of the page of `exp rate sheet` or its text sheet, filled)
/// into `ratings.tsv` and fills the outcome of every item in `items.tsv`: the answer at least two raters share. One reading, or two that differ, leave the item unresolved.
/// </summary>
internal static class RateImport
{
    public static readonly Command Command = new(
        "rate import",
        "rate import <run folder> <file> [<file>…] [--rater <alias for rows without one>] [--rater-is <person|model:<model id>>] [--key <key.tsv of a sheet>]",
        ["rater", "rater-is", "key"],
        [],
        Run);

    private static int Run(Arguments arguments, Context context)
    {
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        arguments.PositionalAt(1, "a filled form");
        var items = Tsv.Read(run.ItemsFile);
        var known = items.Rows.ToDictionary(item => (item["attempt"], item["item"]));
        var manifest = run.ReadManifest();
        var normalized = Items.OutcomeFromNormalized(manifest);
        var kind = arguments.Option("rater-is") is { } stated ? Raters.Parse(stated) : null;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var ratings = File.Exists(run.RatingsFile) ? Tsv.Read(run.RatingsFile) : new Tsv(Items.RatingColumns);
        ratings.Ensure(Items.RatingColumns);

        var problems = new List<string>();
        var taken = 0;
        foreach (var file in arguments.Positional.Skip(1))
        {
            var form = RateSheet.TextAnswers(file) ?? Tsv.Read(file);
            var name = Path.GetFileName(file);
            if (form.Has("id"))
            {
                ByKey(form, file);
            }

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
                else if (item[normalized ? "statusNormalized" : "status"].Length == 0)
                {
                    problems.Add($"{where}: the item has no verdict.");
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
                    seen.Add(rater);
                    taken++;
                }
            }
        }

        // Who a rater is, is recorded with the first reading. One call names one kind.
        var unknown = seen.Where(rater => !Raters.Known(manifest, rater)).Order(StringComparer.Ordinal).ToList();
        if (kind is null && unknown.Count > 0)
        {
            problems.Add($"run.json does not say who {string.Join(" and ", unknown)} is. Import the form of one rater with --rater-is person or --rater-is model:<model id>.");
        }
        else if (kind is not null && seen.Count > 1)
        {
            problems.Add($"--rater-is speaks of one rater, and the forms hold {string.Join(", ", seen.Order(StringComparer.Ordinal))}. Import them one by one.");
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

        if (kind is not null && seen.Count == 1)
        {
            Raters.Add(manifest, seen.Single(), kind);
            run.WriteManifest(manifest);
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

        // The answers of a sheet name its numbers. The key beside the sheet says which item each is.
        void ByKey(Tsv form, string file)
        {
            form.Ensure(["attempt", "item"]);
            var keys = new Dictionary<string, Dictionary<string, Tsv.Row>>(StringComparer.Ordinal);
            foreach (var row in form.Rows)
            {
                var rater = row["rater"].Length > 0 ? row["rater"] : arguments.Option("rater") ?? string.Empty;
                var path = arguments.Option("key") ?? Path.Combine(RateSheet.Folder(run, rater), RateSheet.KeyFile);
                if (!keys.TryGetValue(path, out var key))
                {
                    if (!File.Exists(path))
                    {
                        throw new ExpException($"{Path.GetFileName(file)} is the answer to a sheet, and its key {Text.RelativeTo(run.Folder, path)} was not found. Name it with --key.");
                    }

                    keys[path] = key = Tsv.Read(path).Rows.ToDictionary(entry => entry["id"], StringComparer.Ordinal);
                }

                if (key.TryGetValue(row["id"], out var named))
                {
                    (row["attempt"], row["item"]) = (named["attempt"], named["item"]);
                }
            }
        }
    }
}
