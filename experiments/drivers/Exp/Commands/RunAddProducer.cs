using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>
/// `exp run add-producer`: a producer joins a run that exists, after its freeze or even after its
/// summary. It gets the cells of the run with the prompts and hashes the run holds, under the same
/// templates and the same judge. The manifest records the addition, with its date and the commit of
/// the folder, so that a summary tells a producer added later from one frozen with the run.
/// With `--after-tool` the producer joins the models of the variant `after-tool`: it gets no row of
/// the cells sampled, and `exp after-tool` adds its rows over the prompts the run holds.
/// </summary>
internal static class RunAddProducer
{
    public static readonly Command Command = new(
        "run add-producer",
        "run add-producer <run folder> --producers <key,key…> [--attempts <n>] [--after-tool] [--skip-producer-check]",
        ["producers", "attempts"],
        ["skip-producer-check", "after-tool"],
        Run);

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var layout = Layout.Find(context, run.Folder);
        var producers = arguments.List("producers");
        if (producers.Length == 0)
        {
            throw new ExpException("The option --producers is required.");
        }

        if (producers.Distinct(StringComparer.Ordinal).Count() != producers.Length)
        {
            throw new ExpException("A producer is named twice.");
        }

        var manifest = run.ReadManifest();
        var attempts = arguments.Integer("attempts", manifest["attemptsPerCell"] is JsonValue value && value.TryGetValue<int>(out var recorded) ? recorded : null);
        if (attempts < 1)
        {
            throw new ExpException("The number of attempts is at least 1.");
        }

        if (!arguments.Flag("skip-producer-check"))
        {
            foreach (var producer in producers.Where(producer => !File.Exists(Path.Combine(layout.Producers, producer + ".json"))))
            {
                throw new ExpException($"producers/{producer}.json was not found. The settings of a producer are written before its first attempt.");
            }
        }

        ProducerFile.RefuseChecks(layout, producers, manifest["isRehearsal"]?.ToString() == "true");

        // A model of the variant after-tool completes the translation of the tool and has no attempt of its own over the cells sampled.
        JsonObject? afterTool = null;
        if (arguments.Flag("after-tool"))
        {
            afterTool = (manifest["afterTool"] as JsonObject)?["models"] as JsonObject
                ?? throw new ExpException($"{run.Name} has no variant {Renderer.AfterTool}: --after-tool adds a model to a run made with `exp run init --after-tool`.");
            if (producers.FirstOrDefault(producer => RunInit.IsTool(layout, producer)) is { } tool)
            {
                throw new ExpException($"--after-tool takes models, and {tool} is a tool.");
            }
        }

        var cells = run.Cells();

        // Read before the lock: its file stands in the run folder, and git would count it as a change of the tree.
        var (commit, clean) = RunInit.Git(layout.Root);
        using var guard = Tsv.Lock(run.LedgerFile);
        var ledger = run.ReadLedger();
        var listed = (manifest["producers"] as JsonArray ?? []).Select(node => node?.ToString() ?? string.Empty).ToList();
        foreach (var producer in producers.Where(producer => listed.Contains(producer, StringComparer.Ordinal) || ledger.Rows.Any(row => row["producer"] == producer)))
        {
            throw new ExpException($"{producer} is a producer of the run already. A producer is added once; its rows are made by the drivers or a package.");
        }

        // The prompt of a cell is the run's: its file, with the hash every row of the cell records.
        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var cell in cells.Where(cell => !Renderer.Derived(cell.Variant)))
        {
            var file = run.Prompt(cell.Id);
            if (!File.Exists(file))
            {
                throw new ExpException($"{run.Name}: the prompt of the cell {cell.Id} is missing (prompts/{cell.Id}.md). `exp prompts render` writes it again.");
            }

            var text = Text.Read(file);
            var hash = Text.Sha256(text);
            var recordedHashes = ledger.Rows.Where(row => row["cell"] == cell.Id && row["promptSha256"].Length > 0).Select(row => row["promptSha256"]).Distinct(StringComparer.Ordinal).ToList();
            if (recordedHashes.Count > 1 || (recordedHashes.Count == 1 && recordedHashes[0] != hash))
            {
                throw new ExpException($"{run.Name}: the prompt of the cell {cell.Id} does not have the hash its rows record. Nothing was added.");
            }

            texts[cell.Id] = text;
        }

        var plans = producers.Select(producer => RunInit.RowPlan.Of(layout, producer, afterTool is null ? attempts : 0)).ToList();
        var before = ledger.Rows.Count;
        var rows = RunInit.AddRows(ledger, cells, plans, cell => texts[cell.Id]);
        var lines = new StringWriter();
        RunInit.Record(manifest, layout, plans, rows, lines);

        if (manifest["producers"] is not JsonArray producerList)
        {
            manifest["producers"] = producerList = [];
        }

        if (manifest["addedProducers"] is not JsonArray added)
        {
            manifest["addedProducers"] = added = [];
        }

        // The settings of the added producers are copied whole, as they stand at the addition.
        manifest["producerSettings"] = RunInit.Snapshot(layout, producers, manifest["producerSettings"] as JsonObject);

        foreach (var producer in producers)
        {
            producerList.Add(producer);
            if (afterTool is not null)
            {
                afterTool[producer] = attempts;
            }

            added.Add(new JsonObject
            {
                ["producer"] = producer,
                ["date"] = context.Date,
                ["commit"] = commit,
                ["treeClean"] = clean,
                ["attempts"] = attempts,
            });
        }

        ledger.Write(run.LedgerFile);
        run.WriteManifest(manifest);

        context.Out.Write(lines.ToString());

        var repairCells = cells.Count(cell => cell.Variant == Renderer.Repair);
        if (repairCells > 0)
        {
            context.Out.WriteLine($"{repairCells} cells of the variant {Renderer.Repair} got no rows: `exp repair` adds them once the first attempts of the producer are made and judged.");
        }

        if (afterTool is not null)
        {
            context.Out.WriteLine($"{string.Join(", ", producers)}: no rows yet. `exp after-tool` adds them over the cells of the variant {Renderer.AfterTool}.");
        }

        context.Out.WriteLine($"{run.Name}: {string.Join(", ", producers)} added on {context.Date}, {ledger.Rows.Count - before} rows in the ledger, {attempts} attempts per cell.");
        return 0;
    }
}
