using System.Text.Json;

namespace Experiments.Drivers;

/// <summary>`items.tsv`: one row per attempt and item, from the verdicts, with the outcome of each item once it is rated.</summary>
internal static class Items
{
    public static readonly string[] Columns =
    [
        "attempt", "cell", "producer", "input", "target", "variant", "population", "item", "reached", "status",
        "reachedNormalized", "statusNormalized", "outcome",
    ];

    public static readonly string[] RatingColumns = ["attempt", "item", "status", "rater", "named", "quote"];

    public const string Agrees = "agrees";
    public const string Differs = "differs";
    public const string Failed = "failed";
    public const string Missing = "missing";

    public const string Correct = "correct";
    public const string NotDelivered = "not delivered";
    public const string Rejected = "rejected";

    /// <summary>The one word of protocol 1 for <see cref="NotDelivered"/> and <see cref="Rejected"/>. A run of that protocol keeps it.</summary>
    public const string LoudFailure = "loud failure";
    public const string FlaggedError = "flagged error";
    public const string SilentError = "silent error";
    public const string Unresolved = "unresolved";

    public const string BasisNormalized = "normalized";
    public const string BasisReceived = "received";

    /// <summary>
    /// The verdict producers are compared on and the outcome of an item is read from: the one
    /// after normalization (METHODOLOGY 6.4), unless the manifest of the run states `received`,
    /// a deviation. A manifest without the field is read as `normalized`.
    /// </summary>
    public static bool OutcomeFromNormalized(System.Text.Json.Nodes.JsonObject manifest) =>
        manifest["outcomeBasis"]?.ToString() switch
        {
            null or BasisNormalized => true,
            BasisReceived => false,
            var other => throw new ExpException($"run.json: `outcomeBasis` is `{other}`; it is `{BasisNormalized}` or `{BasisReceived}`."),
        };

    public static bool OutcomeFromNormalized(RunFolder run) => OutcomeFromNormalized(run.ReadManifest());

    /// <summary>Whether the run keeps the outcomes of protocol 1, which has the one word `loud failure`.</summary>
    public static bool OneWordOfFailure(System.Text.Json.Nodes.JsonObject manifest) => manifest["protocol"]?.ToString() == "1";

    /// <summary>
    /// The outcome of an item. Reference rows are correct. An item the reply does not deliver (its
    /// query is not found, or the reply holds no file) is not delivered; an item that failed in an
    /// artifact that was given - the compiler, the framework, the database or the call refused it -
    /// is rejected. Other rows are a flagged error when at least two raters, and more than said
    /// otherwise, found the cause named in the report, and a silent error when as many did not.
    /// One reading alone, or as many of one answer as of the other, leaves the item unresolved.
    /// Other rows without a rating have no outcome yet.
    /// </summary>
    public static string Outcome(string status, IReadOnlyCollection<string> named, bool withoutFile = false, bool oneWord = false) => status switch
    {
        Agrees => Correct,
        Failed or Missing when oneWord => LoudFailure,
        Missing => NotDelivered,
        Failed => withoutFile ? NotDelivered : Rejected,
        Differs when named.Count == 0 => string.Empty,
        Differs => Majority(named.Count(value => value == "yes"), named.Count(value => value == "no")),
        _ => string.Empty,
    };

    /// <summary>The answer at least two raters gave, and more raters than gave the other (METHODOLOGY 6.3).</summary>
    private static string Majority(int yes, int no) =>
        yes >= 2 && yes > no ? FlaggedError : no >= 2 && no > yes ? SilentError : Unresolved;

    /// <summary>The verdict file as far as the items need it, or null where there is none.</summary>
    private static (string Reached, List<(string Name, string Status)> Items, bool WithoutFile)? Verdict(string file)
    {
        if (!File.Exists(file))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(Text.Read(file), Text.TolerantJson);
            var root = document.RootElement;
            var reached = root.TryGetProperty("reached", out var level) && level.ValueKind == JsonValueKind.Number ? level.GetInt32().ToString() : "0";
            var items = new List<(string, string)>();
            if (root.TryGetProperty("items", out var list) && list.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in list.EnumerateArray().Where(item => item.ValueKind == JsonValueKind.Object))
                {
                    items.Add((
                        item.TryGetProperty("name", out var name) ? name.ToString() : string.Empty,
                        item.TryGetProperty("status", out var status) ? status.ToString() : string.Empty));
                }
            }

            var withoutFile = root.TryGetProperty("files", out var files) && files.ValueKind == JsonValueKind.Array && files.GetArrayLength() == 0;
            return (reached, items, withoutFile);
        }
        catch (Exception exception) when (exception is JsonException or FormatException or InvalidOperationException)
        {
            throw new ExpException($"{file}: {exception.Message}");
        }
    }

    /// <summary>The readings of `ratings.tsv`: for an attempt and an item, what each rater found.</summary>
    private static Dictionary<(string, string), Dictionary<string, string>> Ratings(RunFolder run)
    {
        var ratings = new Dictionary<(string, string), Dictionary<string, string>>();
        if (File.Exists(run.RatingsFile))
        {
            foreach (var row in Tsv.Read(run.RatingsFile).Rows)
            {
                if (!ratings.TryGetValue((row["attempt"], row["item"]), out var byRater))
                {
                    ratings[(row["attempt"], row["item"])] = byRater = new Dictionary<string, string>(StringComparer.Ordinal);
                }

                byRater[row["rater"]] = row["named"];
            }
        }

        return ratings;
    }

    /// <summary>Fills the outcome of every row of `items.tsv` from its status and the ratings. The verdict columns stay as they are.</summary>
    public static Tsv ApplyOutcomes(RunFolder run)
    {
        var manifest = run.ReadManifest();
        var normalizedBasis = OutcomeFromNormalized(manifest);
        var oneWord = OneWordOfFailure(manifest);
        var ratings = Ratings(run);
        var withoutFile = new Dictionary<string, bool>(StringComparer.Ordinal);
        var table = Tsv.Read(run.ItemsFile);
        table.Ensure(Columns);
        foreach (var row in table.Rows)
        {
            var status = normalizedBasis ? row["statusNormalized"] : row["status"];
            row["outcome"] = row["item"].Length == 0
                ? string.Empty
                : Outcome(status, ratings.TryGetValue((row["attempt"], row["item"]), out var byRater) ? byRater.Values : [], !oneWord && status == Failed && WithoutFile(row["attempt"]), oneWord);
        }

        table.Write(run.ItemsFile);
        return table;

        bool WithoutFile(string attempt)
        {
            if (!withoutFile.TryGetValue(attempt, out var without))
            {
                withoutFile[attempt] = without = Verdict(run.Verdict(attempt, normalizedBasis))?.WithoutFile == true;
            }

            return without;
        }
    }

    /// <summary>
    /// Writes `items.tsv` again from the ledger, the cells, the verdicts and the ratings. The
    /// items of an attempt are those of its input and those its verdicts name. An item a verdict
    /// does not name is `missing` in it. An attempt whose input has no item gets one row without one.
    /// </summary>
    /// <param name="itemsOf">The names of the items of an input, or null where the input cannot be read.</param>
    public static Tsv Rewrite(RunFolder run, Func<string, IReadOnlyList<string>?> itemsOf)
    {
        var cells = run.Cells().ToDictionary(cell => cell.Id, StringComparer.Ordinal);
        var manifest = run.ReadManifest();
        var normalizedBasis = OutcomeFromNormalized(manifest);
        var oneWord = OneWordOfFailure(manifest);
        var ratings = Ratings(run);
        var rated = File.Exists(run.RatingsFile);
        var table = new Tsv(Columns);
        foreach (var attempt in run.ReadLedger().Rows)
        {
            var id = attempt["attempt"];
            var received = Verdict(run.Verdict(id, normalized: false));
            var normalized = Verdict(run.Verdict(id, normalized: true));
            if ((received is null && normalized is null) || !cells.TryGetValue(attempt["cell"], out var cell))
            {
                continue;
            }

            var names = new List<string>(itemsOf(cell.Input) ?? []);
            foreach (var name in (received?.Items ?? []).Concat(normalized?.Items ?? []).Select(item => item.Name).Where(name => !names.Contains(name, StringComparer.OrdinalIgnoreCase)))
            {
                names.Add(name);
            }

            if (names.Count == 0)
            {
                names.Add(string.Empty);
            }

            foreach (var name in names)
            {
                var row = table.Add();
                row["attempt"] = id;
                row["cell"] = cell.Id;
                row["producer"] = attempt["producer"];
                row["input"] = cell.Input;
                row["target"] = cell.Target;
                row["variant"] = cell.Variant;
                row["population"] = cell.Population;
                row["item"] = name;
                row["reached"] = received?.Reached ?? string.Empty;
                row["status"] = Status(received, name);
                row["reachedNormalized"] = normalized?.Reached ?? string.Empty;
                row["statusNormalized"] = Status(normalized, name);
                // The outcome stays empty until the run has ratings. With ratings, a new verdict keeps the outcomes in step.
                row["outcome"] = name.Length == 0 || !rated
                    ? string.Empty
                    : Outcome(normalizedBasis ? row["statusNormalized"] : row["status"], ratings.TryGetValue((id, name), out var byRater) ? byRater.Values : [],
                        (normalizedBasis ? normalized : received)?.WithoutFile == true, oneWord);
            }
        }

        table.Write(run.ItemsFile);
        return table;

        static string Status((string Reached, List<(string Name, string Status)> Items, bool WithoutFile)? verdict, string name)
        {
            if (verdict is not { } known || name.Length == 0)
            {
                return string.Empty;
            }

            var index = known.Items.FindIndex(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase));
            return index < 0 || known.Items[index].Status.Length == 0 ? Missing : known.Items[index].Status;
        }
    }

    /// <summary>The items of an input by its `input.json`, or null where the input cannot be read. Results are kept.</summary>
    public static Func<string, IReadOnlyList<string>?> FromInputs(Layout layout, string inputsRoot)
    {
        var frameworks = Frameworks.Load(layout);
        var known = new Dictionary<string, IReadOnlyList<string>?>(StringComparer.Ordinal);
        return key =>
        {
            if (!known.TryGetValue(key, out var names))
            {
                try
                {
                    names = [.. Inputs.Load(inputsRoot, key, frameworks).Items.Select(item => item.Name)];
                }
                catch (ExpException)
                {
                    names = null;
                }

                known[key] = names;
            }

            return names;
        };
    }
}
