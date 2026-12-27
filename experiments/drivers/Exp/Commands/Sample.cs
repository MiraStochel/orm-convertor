namespace Experiments.Drivers;

/// <summary>
/// `exp sample`: the list of cells. Every pair of an input and a target other than its source
/// falls into a stratum (population, kind of input, ecosystems of source and target, category).
/// A stratum above the quota gives a seeded draw of the quota, a stratum at or below it is taken
/// whole, and every drawn pair gets every variant.
/// </summary>
internal static class Sample
{
    public static readonly Command Command = new(
        "sample",
        "sample --inputs <root> --populations <list> [--all <populations taken whole>] --targets <all|list> --variants <list> --quota <n per stratum> --seed <n> --out <cells.tsv> | sample --rehearsal-of <cells.tsv,…> --out <cells.tsv>",
        ["inputs", "populations", "all", "targets", "variants", "quota", "seed", "out", "rehearsal-of"],
        [],
        Run);

    public static readonly string[] StrataColumns = ["population", "stratum", "size", "quota", "drawn", "seed"];

    /// <summary>The file of the strata beside a file of cells: `cells.tsv` gives `cells.strata.tsv`.</summary>
    public static string StrataFile(string cellsFile) =>
        Path.Combine(Path.GetDirectoryName(Path.GetFullPath(cellsFile))!, Path.GetFileNameWithoutExtension(cellsFile) + ".strata.tsv");

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(0);
        if (arguments.List("rehearsal-of") is { Length: > 0 } lists)
        {
            if (new[] { "inputs", "populations", "all", "targets", "variants", "quota", "seed" }.FirstOrDefault(option => arguments.Option(option) is not null) is { } other)
            {
                throw new ExpException($"--rehearsal-of draws from the lists it names: --{other} does not go with it.");
            }

            var missing = lists.FirstOrDefault(list => !File.Exists(list));
            var chosen = OfRehearsal([.. lists.SelectMany(list => missing is null ? Cell.Read(list) : throw new ExpException($"{missing} was not found."))]);
            Cell.Table(chosen).Write(arguments.Required("out"));
            context.Out.WriteLine($"{chosen.Count} cells for a rehearsal: {string.Join(", ", chosen.GroupBy(cell => cell.Population).Select(group => $"{group.Key} {group.Count()}"))}.");
            return 0;
        }

        var layout = Layout.Find(context, arguments.Option("inputs"));
        var frameworks = Frameworks.Load(layout);
        var root = arguments.Option("inputs") ?? layout.Inputs;
        var sampled = arguments.List("populations");
        var whole = arguments.List("all");
        var populations = sampled.Concat(whole).Distinct(StringComparer.Ordinal).ToList();
        if (populations.Count == 0)
        {
            throw new ExpException("Name at least one population with --populations or --all.");
        }

        foreach (var population in populations.Where(population => !Inputs.Populations.Contains(population)))
        {
            throw new ExpException($"Unknown population '{population}'. Known: {string.Join(", ", Inputs.Populations)}.");
        }

        var targets = arguments.Required("targets") == "all" ? [.. frameworks.All.Select(framework => framework.Id)] : arguments.List("targets");
        foreach (var target in targets)
        {
            frameworks.Get(target);
        }

        var variants = arguments.List("variants");
        if (variants.Length == 0)
        {
            throw new ExpException("The option --variants is required.");
        }

        if (variants.FirstOrDefault(Renderer.Derived) is { } derived)
        {
            throw new ExpException($"The variant {derived} is not sampled: {Renderer.DerivedBy(derived)} adds its cells after the first round is judged.");
        }

        var quota = arguments.Integer("quota", whole.Length == populations.Count ? int.MaxValue : null);
        if (quota < 1)
        {
            throw new ExpException("The quota is at least 1.");
        }

        if (!long.TryParse(arguments.Required("seed"), out var seed))
        {
            throw new ExpException("The option --seed needs a whole number.");
        }

        var output = arguments.Required("out");
        var problems = new List<string>();
        var inputs = Inputs.LoadAll(root, frameworks, problems).Where(input => populations.Contains(input.Population)).ToList();
        if (problems.Count > 0)
        {
            throw new ExpException($"{problems[0]} (`exp inputs check` lists every problem.)");
        }

        // The variant docs has a cell only where the corpus holds documentation of the target.
        Func<string, bool>? documented = null;
        if (variants.Contains(Renderer.Docs))
        {
            var corpus = layout.Corpus().Manifest;
            documented = target => corpus.For(target)?.HasDocuments == true;
        }

        var (cells, strata, undocumented) = Draw(inputs, frameworks, targets, variants, whole, quota, seed, documented);
        if (cells.Count == 0)
        {
            throw new ExpException("No input of the named populations has a target among the named ones.");
        }

        Cell.Table(cells).Write(output);
        strata.Write(StrataFile(output));
        context.Out.WriteLine($"{cells.Count} cells of {strata.Rows.Count} strata, seed {seed}.");
        // Named are the targets of drawn pairs that got no cell of docs, and no other.
        if (undocumented.Count > 0)
        {
            context.Out.WriteLine($"No cell of the variant {Renderer.Docs} for {string.Join(", ", undocumented)}: prompts/corpus.json holds no documentation of it.");
        }

        return 0;
    }

    /// <summary>
    /// The cells of a rehearsal of the runs over the given lists: one of every population and variant,
    /// each with the target taken least often so far, and one more for every target still without a
    /// cell. Among equals the smallest cell id wins, which is a hash: the choice looks at nothing of the input.
    /// </summary>
    internal static List<Cell> OfRehearsal(IReadOnlyList<Cell> cells)
    {
        var byId = cells.DistinctBy(cell => cell.Id).OrderBy(cell => cell.Id, StringComparer.Ordinal).ToList();
        var chosen = new List<Cell>();
        foreach (var group in byId
            .GroupBy(cell => (cell.Population, cell.Variant))
            .OrderBy(group => group.Key.Population, StringComparer.Ordinal)
            .ThenBy(group => group.Key.Variant, StringComparer.Ordinal))
        {
            chosen.Add(group.OrderBy(cell => chosen.Count(taken => taken.Target == cell.Target)).First());
        }

        foreach (var target in byId.Select(cell => cell.Target).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).Where(target => chosen.All(cell => cell.Target != target)).ToList())
        {
            chosen.Add(byId.First(cell => cell.Target == target));
        }

        return [.. chosen.OrderBy(cell => cell.Input, StringComparer.Ordinal).ThenBy(cell => cell.Target, StringComparer.Ordinal).ThenBy(cell => cell.Variant, StringComparer.Ordinal)];
    }

    /// <summary>
    /// The draw. Within a stratum the pairs are sorted ordinally by `&lt;set&gt;/&lt;input&gt;|&lt;target&gt;`,
    /// shuffled by a generator seeded with `&lt;seed&gt;|&lt;population&gt;|&lt;stratum&gt;`, and the first
    /// `quota` pairs are taken. A stratum therefore keeps its draw when another stratum changes.
    /// </summary>
    /// <returns>The cells, the strata, and the targets of the drawn pairs that got no cell of docs because the corpus has no documentation of them.</returns>
    internal static (List<Cell> Cells, Tsv Strata, List<string> Undocumented) Draw(
        IReadOnlyList<Input> inputs, Frameworks frameworks, IReadOnlyList<string> targets, IReadOnlyList<string> variants,
        IReadOnlyList<string> whole, int quota, long seed, Func<string, bool>? documented = null)
    {
        var pairs = new List<(Input Input, string Target, string Stratum)>();
        foreach (var input in inputs)
        {
            var source = frameworks.Get(input.Source);
            foreach (var target in targets.Where(target => target != input.Source && (input.Targets.Count == 0 || input.Targets.Contains(target))))
            {
                pairs.Add((input, target, $"{input.Kind}|{source.Ecosystem}>{frameworks.Get(target).Ecosystem}|{input.Category}"));
            }
        }

        var strata = new Tsv(StrataColumns);
        var drawn = new List<(Input Input, string Target, string Stratum)>();
        foreach (var stratum in pairs
            .GroupBy(pair => (pair.Input.Population, pair.Stratum))
            .OrderBy(group => group.Key.Population, StringComparer.Ordinal)
            .ThenBy(group => group.Key.Stratum, StringComparer.Ordinal))
        {
            var members = stratum.OrderBy(pair => $"{pair.Input.Key}|{pair.Target}", StringComparer.Ordinal).ToList();
            var all = whole.Contains(stratum.Key.Population);
            var taken = members;
            if (!all && members.Count > quota)
            {
                var random = Prng.From($"{seed}|{stratum.Key.Population}|{stratum.Key.Stratum}");
                var shuffled = members.ToList();
                random.Shuffle(shuffled);
                taken = [.. shuffled.Take(quota)];
            }

            drawn.AddRange(taken);
            var row = strata.Add();
            row["population"] = stratum.Key.Population;
            row["stratum"] = stratum.Key.Stratum;
            row["size"] = members.Count.ToString();
            row["quota"] = all ? "all" : quota.ToString();
            row["drawn"] = taken.Count.ToString();
            row["seed"] = seed.ToString();
        }

        var cells = drawn
            .OrderBy(pair => pair.Input.Key, StringComparer.Ordinal)
            .ThenBy(pair => pair.Target, StringComparer.Ordinal)
            .SelectMany(pair => variants.Where(variant => variant != Renderer.Docs || documented is null || documented(pair.Target)).Select(variant =>
                new Cell(Cell.IdOf(pair.Input.Key, pair.Target, variant), pair.Input.Key, pair.Target, variant, pair.Input.Population, pair.Stratum)))
            .ToList();
        var undocumented = documented is null || !variants.Contains(Renderer.Docs)
            ? []
            : drawn.Select(pair => pair.Target).Where(target => !documented(target)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        return (cells, strata, undocumented);
    }
}
