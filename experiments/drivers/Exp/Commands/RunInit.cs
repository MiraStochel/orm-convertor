using System.Diagnostics;
using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>
/// `exp run init`: the folder of a run before its first attempt: the cells, the manifest, the
/// rendered prompts, and the ledger with one row per cell, producer and attempt number.
/// </summary>
internal static class RunInit
{
    public static readonly Command Command = new(
        "run init",
        "run init <run folder> --cells <cells.tsv> --producers <key,key…> --attempts <n> --protocol <version> (--rehearsal <run folder> | --as-rehearsal | --no-rehearsal <reason>) [--attempts-of <key=n,…>] [--after-tool <key,key…>] [--inputs <root>] [--templates <variant=template,…>] [--outcome-basis normalized|received] [--skip-producer-check]",
        ["cells", "producers", "attempts", "attempts-of", "after-tool", "protocol", "inputs", "templates", "outcome-basis", "rehearsal", "no-rehearsal"],
        ["skip-producer-check", "as-rehearsal"],
        Run);

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"), mustExist: false);
        if (File.Exists(run.Manifest))
        {
            throw new ExpException($"{run.Name}: the run exists. A run is not initialized twice.");
        }

        // A reported run follows a rehearsal, or states that it had none (METHODOLOGY 11).
        var asRehearsal = arguments.Flag("as-rehearsal");
        var withoutRehearsal = arguments.Option("no-rehearsal");
        var rehearsal = arguments.Option("rehearsal") is { } named ? new RunFolder(named) : null;
        if ((asRehearsal ? 1 : 0) + (withoutRehearsal is null ? 0 : 1) + (rehearsal is null ? 0 : 1) != 1)
        {
            throw new ExpException("Name one of --rehearsal <run folder> (the rehearsal of this run), --as-rehearsal (this run is a rehearsal) and --no-rehearsal \"<reason>\" (a deviation).");
        }

        if (withoutRehearsal is not null && string.IsNullOrWhiteSpace(withoutRehearsal))
        {
            throw new ExpException("--no-rehearsal needs the reason: it is written as a deviation.");
        }

        if (rehearsal is not null && Rehearsal.Problems(rehearsal) is { Count: > 0 } problems)
        {
            throw new ExpException($"{rehearsal.Name} is no finished rehearsal: {string.Join(" ", problems)}");
        }

        var cellsFile = arguments.Required("cells");
        var layout = Layout.Find(context, run.Folder, cellsFile);
        var cells = Cell.Read(cellsFile);
        if (cells.FirstOrDefault(cell => Renderer.Derived(cell.Variant)) is { } derived)
        {
            throw new ExpException($"{cellsFile} holds cells of the variant {derived.Variant}. Its cells and rows are added by {Renderer.DerivedBy(derived.Variant)} after the first round is judged.");
        }

        var producers = arguments.List("producers");
        if (producers.Length == 0)
        {
            throw new ExpException("The option --producers is required.");
        }

        // The models that complete the translation of the tool get no row of the cells sampled: `exp after-tool` adds theirs.
        var firsts = producers;
        var afterTool = arguments.List("after-tool");
        if (afterTool.Length > 0)
        {
            if (firsts.Length != 1 || !IsTool(layout, firsts[0]) || afterTool.Any(model => IsTool(layout, model)))
            {
                throw new ExpException("--after-tool takes models, and --producers then names the tool alone: the variant after-tool completes the translation of one tool.");
            }

            if (cells.All(cell => cell.Variant != Renderer.Schema))
            {
                throw new ExpException($"--after-tool needs cells of the variant {Renderer.Schema}: the translation of the tool there is what the models get.");
            }

            producers = [.. producers, .. afterTool];
        }

        if (producers.Distinct(StringComparer.Ordinal).Count() != producers.Length)
        {
            throw new ExpException("A producer is named twice.");
        }

        if (!arguments.Flag("skip-producer-check"))
        {
            foreach (var producer in producers.Where(producer => !File.Exists(Path.Combine(layout.Producers, producer + ".json"))))
            {
                throw new ExpException($"producers/{producer}.json was not found. The settings of a producer are written before its first attempt.");
            }
        }

        ProducerFile.RefuseChecks(layout, producers, asRehearsal);
        var attempts = arguments.Integer("attempts");
        if (attempts < 1)
        {
            throw new ExpException("The number of attempts is at least 1.");
        }

        // A producer may make another number of attempts than the run, the same for every cell (METHODOLOGY 3.3).
        var attemptsOf = AttemptsOf(arguments.List("attempts-of"), producers);

        var templates = cells.Select(cell => cell.Variant).Distinct(StringComparer.Ordinal).ToDictionary(variant => variant, _ => string.Empty, StringComparer.Ordinal);
        if (afterTool.Length > 0)
        {
            templates[Renderer.AfterTool] = string.Empty;
        }

        foreach (var pair in arguments.List("templates"))
        {
            var parts = pair.Split('=', 2);
            if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0)
            {
                throw new ExpException($"--templates takes pairs variant=template, not '{pair}'.");
            }

            templates[parts[0]] = parts[1];
        }

        // Without a name a variant takes its newest template.
        foreach (var variant in templates.Keys.Where(variant => templates[variant].Length == 0).ToList())
        {
            templates[variant] = Template.Newest(layout, variant);
        }

        // Producers are compared on the verdict after normalization (METHODOLOGY 6.4). The verdict as
        // received can be named instead, and the run then states it as a deviation.
        var basis = arguments.Option("outcome-basis") ?? Items.BasisNormalized;
        if (basis is not (Items.BasisNormalized or Items.BasisReceived))
        {
            throw new ExpException($"--outcome-basis takes {Items.BasisNormalized} or {Items.BasisReceived}, not '{basis}'.");
        }

        var inputsRoot = arguments.Option("inputs") ?? layout.Inputs;
        var (prompts, skipped) = PromptsRender.RenderAll(layout, inputsRoot, templates, cells);

        // The variants docs and tools read the corpus. The run records the manifest it was made with.
        var corpus = cells.Any(cell => PromptsRender.UsesCorpus(cell.Variant)) ? layout.Corpus().Manifest : null;

        var (commit, clean) = Git(layout.Root);
        var manifest = new JsonObject
        {
            ["protocol"] = arguments.Required("protocol"),
            ["created"] = context.Date,
            ["commit"] = commit,
            ["treeClean"] = clean,
            ["isRehearsal"] = asRehearsal,
            ["templates"] = new JsonObject(templates.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => KeyValuePair.Create(pair.Key, (JsonNode?)pair.Value))),
            ["attemptsPerCell"] = attempts,
        };

        if (attemptsOf.Count > 0)
        {
            manifest["attemptsOf"] = new JsonObject(attemptsOf.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => KeyValuePair.Create(pair.Key, (JsonNode?)pair.Value)));
        }

        if (afterTool.Length > 0)
        {
            Template.Load(layout, templates[Renderer.AfterTool]);
            manifest["afterTool"] = AfterTool.Entry(firsts[0], afterTool.Select(model => KeyValuePair.Create(model, attemptsOf.GetValueOrDefault(model, attempts))));
        }

        manifest["outcomeBasis"] = basis;

        var recorded = Text.RelativeTo(layout.Root, inputsRoot);
        if (!Path.IsPathRooted(recorded))
        {
            manifest["inputs"] = recorded;
        }

        var notRehearsed = rehearsal is null ? [] : Rehearsal.NotRehearsed(rehearsal, producers, cells, templates);
        if (rehearsal is not null)
        {
            manifest["rehearsal"] = Rehearsal.Entry(layout, rehearsal, notRehearsed);
        }

        manifest["seed"] = null;
        manifest["sampling"] = null;
        var strataFile = Sample.StrataFile(cellsFile);
        if (File.Exists(strataFile))
        {
            var strata = Tsv.Read(strataFile);
            if (strata.Rows.Count > 0 && long.TryParse(strata.Rows[0]["seed"], out var seed))
            {
                manifest["seed"] = seed;
            }

            manifest["sampling"] = new JsonObject
            {
                ["draw"] = "per stratum: pairs sorted ordinally, Fisher-Yates with SplitMix64 seeded by the SHA-256 of `<seed>|<population>|<stratum>`, the first `quota` pairs",
                ["strata"] = new JsonArray([.. strata.Rows.Select(row => (JsonNode)new JsonObject
                {
                    ["population"] = row["population"],
                    ["stratum"] = row["stratum"],
                    ["size"] = Whole(row["size"]),
                    ["quota"] = row["quota"] == "all" ? "all" : Whole(row["quota"]),
                    ["drawn"] = Whole(row["drawn"]),
                })]),
            };
        }

        if (corpus is not null)
        {
            manifest["corpus"] = new JsonObject
            {
                ["manifest"] = "prompts/corpus.json",
                ["sha256"] = corpus.Sha256,
                ["frameworks"] = new JsonArray([.. corpus.Frameworks.Where(entry => entry.HasDocuments).Select(entry => (JsonNode)entry.Id)]),
            };
        }

        manifest["producers"] = new JsonArray([.. producers.Select(producer => (JsonNode)producer)]);
        manifest["producerSettings"] = Snapshot(layout, producers);
        manifest["assistance"] = new JsonArray(Assistance);
        manifest["sites"] = new JsonArray();
        manifest["environment"] = new JsonArray();
        var deviations = new JsonArray();
        if (basis == Items.BasisReceived)
        {
            deviations.Add("The outcome of an item is read from the verdict as received, not from the verdict after normalization (METHODOLOGY 6.4).");
        }

        if (withoutRehearsal is not null)
        {
            deviations.Add($"The run had no rehearsal (METHODOLOGY 11): {withoutRehearsal.Trim()}");
        }

        manifest["deviations"] = deviations;

        var ledger = new Tsv(Ledger.Columns);
        var plans = producers.Select(producer => RowPlan.Of(layout, producer, afterTool.Contains(producer, StringComparer.Ordinal) ? 0 : attemptsOf.GetValueOrDefault(producer, attempts))).ToList();
        Record(manifest, layout, plans, AddRows(ledger, cells, plans, cell => prompts[cell.Id]), context.Out);

        Directory.CreateDirectory(run.Folder);
        Cell.Table(cells).Write(run.CellsFile);
        foreach (var cell in cells)
        {
            Text.Write(run.Prompt(cell.Id), prompts[cell.Id]);
        }

        ledger.Write(run.LedgerFile);
        run.WriteManifest(manifest);
        if (asRehearsal)
        {
            Text.Write(Path.Combine(run.Folder, Rehearsal.FileName), Rehearsal.Form(run.Name));
            context.Out.WriteLine($"This run is a rehearsal. {Rehearsal.FileName} is its form: fill it once the run is made, judged and summarized.");
        }

        if (notRehearsed.Count > 0)
        {
            context.Out.WriteLine($"Not in the rehearsal {rehearsal!.Name}: {string.Join(", ", notRehearsed)}. It is recorded in run.json.");
        }

        context.Out.WriteLine($"{run.Name}: {cells.Count} cells, {producers.Length} producers, {ledger.Rows.Count} rows in the ledger.");
        if (cells.Any(cell => cell.Variant == Renderer.Docs))
        {
            context.Out.WriteLine($"{skipped} passages of the documentation were skipped because they hold a name of prompts/forbidden.txt.");
        }

        if (afterTool.Length > 0)
        {
            context.Out.WriteLine($"{string.Join(", ", afterTool)}: no rows yet. `exp after-tool` adds them once the attempts of {firsts[0]} are made and judged.");
        }

        return 0;

        static JsonNode? Whole(string text) => long.TryParse(text, out var number) ? number : text;
    }

    /// <summary>Whether the file of the producer says that it is the tool.</summary>
    internal static bool IsTool(Layout layout, string producer) => ProducerFile.Read(layout, producer)?["kind"]?.ToString() == "tool";

    /// <summary>
    /// What the manifest of every run says of the help of a model in the tool and the judges
    /// (METHODOLOGY 10): Anthropic is a measured vendor. A run that knows more adds it by hand.
    /// </summary>
    internal const string Assistance = "The tool, the judges, the drivers and the inputs of this folder were written with the help of models of Anthropic (Claude), a vendor whose models a run may measure, and the inputs of adversarial-model were chosen after trial attempts of Claude Opus 5.5, Sonnet 5.5 and Haiku 5.5.";

    /// <summary>
    /// `producerSettings`: every producer file copied whole, as it stands at the freeze or at the
    /// addition of the producer. The summary and the driver read the settings of a run from it, not
    /// from `producers/`, whose files may change after the run (a machine block, a measured context,
    /// the bounds of a usage window). A producer without a file (`--skip-producer-check`) has none.
    /// </summary>
    internal static JsonObject Snapshot(Layout layout, IEnumerable<string> producers, JsonObject? into = null)
    {
        var settings = into ?? [];
        foreach (var producer in producers)
        {
            if (ProducerFile.Read(layout, producer) is { } file)
            {
                settings[producer] = file;
            }
        }

        return settings;
    }

    /// <summary>
    /// The rows one producer gets: its number of attempts per cell, whether its protocol serves the
    /// variant `tools`, the longest prompt it takes (`maxPromptCharacters`), and the training cutoff of its model.
    /// </summary>
    internal sealed record RowPlan(string Producer, int Attempts, bool ServesTools, long? MaxPromptCharacters = null, string? TrainingCutoff = null)
    {
        public static RowPlan Of(Layout layout, string producer, int attempts) =>
            new(producer, attempts, ProducerFile.ServesTools(layout, producer), ProducerFile.MaxPromptCharacters(layout, producer), ProducerFile.TrainingCutoff(layout, producer));
    }

    /// <summary>What a producer did not get: the cells of `tools` its protocol does not serve, and the cells whose prompt is longer than it takes.</summary>
    internal sealed record RowsAdded(Dictionary<string, int> SkippedTools, Dictionary<string, List<string>> Excluded);

    /// <summary>
    /// Adds one row per cell, producer and attempt number, cell by cell. A cell of a derived variant gets
    /// no row: `exp repair` and `exp after-tool` add them. A producer whose protocol does not serve `tools` gets no row of a
    /// cell of `tools`, and a producer with `maxPromptCharacters` no row of a cell whose rendered prompt
    /// is longer (METHODOLOGY 3.3).
    /// </summary>
    internal static RowsAdded AddRows(Tsv ledger, IEnumerable<Cell> cells, IReadOnlyList<RowPlan> plans, Func<Cell, string> promptOf)
    {
        var skipped = plans.ToDictionary(plan => plan.Producer, _ => 0, StringComparer.Ordinal);
        var excluded = plans.ToDictionary(plan => plan.Producer, _ => new List<string>(), StringComparer.Ordinal);
        foreach (var cell in cells.Where(cell => !Renderer.Derived(cell.Variant)))
        {
            var prompt = promptOf(cell);
            var hash = Text.Sha256(prompt);
            foreach (var plan in plans)
            {
                if (cell.Variant == Renderer.Tools && !plan.ServesTools)
                {
                    skipped[plan.Producer]++;
                    continue;
                }

                if (plan.MaxPromptCharacters is { } most && Text.Normalize(prompt).Length > most)
                {
                    excluded[plan.Producer].Add(cell.Id);
                    continue;
                }

                for (var n = 1; n <= plan.Attempts; n++)
                {
                    var row = ledger.Add();
                    row["attempt"] = Ledger.AttemptId(cell.Id, plan.Producer, n);
                    row["cell"] = cell.Id;
                    row["prompt"] = cell.Id + ".md";
                    row["promptSha256"] = hash;
                    row["n"] = n.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    row["producer"] = plan.Producer;
                }
            }
        }

        return new RowsAdded(skipped, excluded);
    }

    /// <summary>
    /// Writes into the manifest what the plans of the producers say beyond their rows, and prints a
    /// line for every cell kind a producer got no rows of: `excludedCells` (per producer its bound and
    /// the cells beyond it) and `trainingCutoffs` (per producer the cutoff of its file, or null).
    /// </summary>
    internal static void Record(JsonObject manifest, Layout layout, IReadOnlyList<RowPlan> plans, RowsAdded added, TextWriter output)
    {
        foreach (var plan in plans)
        {
            if (added.SkippedTools[plan.Producer] > 0)
            {
                output.WriteLine(ToolsLine(plan.Producer, ProducerFile.Protocol(layout, plan.Producer), added.SkippedTools[plan.Producer]));
            }

            if (added.Excluded[plan.Producer].Count > 0)
            {
                if (manifest["excludedCells"] is not JsonObject excluded)
                {
                    manifest["excludedCells"] = excluded = [];
                }

                excluded[plan.Producer] = new JsonObject
                {
                    ["maxPromptCharacters"] = plan.MaxPromptCharacters,
                    ["cells"] = new JsonArray([.. added.Excluded[plan.Producer].Select(cell => (JsonNode)cell)]),
                };
                output.WriteLine($"{plan.Producer}: no rows for {added.Excluded[plan.Producer].Count} cells whose prompt is longer than its maxPromptCharacters {plan.MaxPromptCharacters}. They are listed in run.json under excludedCells, and the producers are compared also over the cells all of them have.");
            }

            if (manifest["trainingCutoffs"] is not JsonObject cutoffs)
            {
                manifest["trainingCutoffs"] = cutoffs = [];
            }

            cutoffs[plan.Producer] = plan.TrainingCutoff;
        }
    }

    /// <summary>The line that says a producer got no rows of `tools`.</summary>
    internal static string ToolsLine(string producer, string? protocol, int cells) =>
        $"{producer}: no rows of the variant {Renderer.Tools} for {cells} cells. {(protocol is not null && ProducerFile.ToolsProtocols.Contains(protocol, StringComparer.Ordinal) ? "Its file says that the model takes no tools over its protocol (servesTools)." : $"Its protocol {protocol} does not serve the variant: the driver's tools cannot be given to a client or to a person.")} The variant compares the producers that have its cells.";

    /// <summary>The pairs of `--attempts-of`: a producer of the run and its number of attempts per cell.</summary>
    internal static Dictionary<string, int> AttemptsOf(string[] pairs, IReadOnlyCollection<string> producers)
    {
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var pair in pairs)
        {
            var parts = pair.Split('=', 2);
            if (parts.Length != 2 || !int.TryParse(parts[1], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var count) || count < 1)
            {
                throw new ExpException($"--attempts-of takes pairs producer=n with n at least 1, not '{pair}'.");
            }

            if (!producers.Contains(parts[0], StringComparer.Ordinal))
            {
                throw new ExpException($"--attempts-of names {parts[0]}, which is no producer of the call.");
            }

            result[parts[0]] = count;
        }

        return result;
    }

    /// <summary>The commit of the working copy and whether its tree is clean. Null where git or a repository is missing.</summary>
    internal static (string? Commit, bool? Clean) Git(string folder)
    {
        var commit = GitOutput(folder, "rev-parse", "HEAD");
        if (commit is null || commit.Length == 0)
        {
            return (null, null);
        }

        var status = GitOutput(folder, "status", "--porcelain");
        return (commit, status is null ? null : status.Length == 0);
    }

    /// <summary>What a git command prints in a folder, trimmed. Null where git fails or is missing.</summary>
    internal static string? GitOutput(string folder, params string[] arguments)
    {
        try
        {
            var start = new ProcessStartInfo("git")
            {
                WorkingDirectory = folder,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            foreach (var argument in arguments)
            {
                start.ArgumentList.Add(argument);
            }

            using var process = Process.Start(start);
            if (process is null)
            {
                return null;
            }

            process.ErrorDataReceived += (_, _) => { };
            process.BeginErrorReadLine();
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            return process.ExitCode == 0 ? output.Trim() : null;
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            return null;
        }
    }
}
