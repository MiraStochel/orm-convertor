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
        "run init <run folder> --cells <cells.tsv> --producers <key,key…> --attempts <n> --protocol <version> [--inputs <root>] [--templates <variant=template,…>] [--outcome-basis normalized|received] [--skip-producer-check]",
        ["cells", "producers", "attempts", "protocol", "inputs", "templates", "outcome-basis"],
        ["skip-producer-check"],
        Run);

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"), mustExist: false);
        if (File.Exists(run.Manifest))
        {
            throw new ExpException($"{run.Name}: the run exists. A run is not initialized twice.");
        }

        var cellsFile = arguments.Required("cells");
        var layout = Layout.Find(context, run.Folder, cellsFile);
        var cells = Cell.Read(cellsFile);
        if (cells.Any(cell => cell.Variant == Renderer.Repair))
        {
            throw new ExpException($"{cellsFile} holds cells of the variant {Renderer.Repair}. Its cells and rows are added by `exp repair` after the first round is judged.");
        }

        var producers = arguments.List("producers");
        if (producers.Length == 0)
        {
            throw new ExpException("The option --producers is required.");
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

        var attempts = arguments.Integer("attempts");
        if (attempts < 1)
        {
            throw new ExpException("The number of attempts is at least 1.");
        }

        var templates = cells.Select(cell => cell.Variant).Distinct(StringComparer.Ordinal).ToDictionary(variant => variant, variant => variant + "-1", StringComparer.Ordinal);
        foreach (var pair in arguments.List("templates"))
        {
            var parts = pair.Split('=', 2);
            if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0)
            {
                throw new ExpException($"--templates takes pairs variant=template, not '{pair}'.");
            }

            templates[parts[0]] = parts[1];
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
            ["templates"] = new JsonObject(templates.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => KeyValuePair.Create(pair.Key, (JsonNode?)pair.Value))),
            ["attemptsPerCell"] = attempts,
            ["outcomeBasis"] = basis,
        };

        var recorded = Text.RelativeTo(layout.Root, inputsRoot);
        if (!Path.IsPathRooted(recorded))
        {
            manifest["inputs"] = recorded;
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
        manifest["sites"] = new JsonArray();
        manifest["environment"] = new JsonArray();
        manifest["deviations"] = basis == Items.BasisReceived
            ? new JsonArray("The outcome of an item is read from the verdict as received, not from the verdict after normalization (METHODOLOGY 6.4).")
            : new JsonArray();

        var ledger = new Tsv(Ledger.Columns);
        foreach (var cell in cells)
        {
            var hash = Text.Sha256(prompts[cell.Id]);
            foreach (var producer in producers)
            {
                for (var n = 1; n <= attempts; n++)
                {
                    var row = ledger.Add();
                    row["attempt"] = Ledger.AttemptId(cell.Id, producer, n);
                    row["cell"] = cell.Id;
                    row["prompt"] = cell.Id + ".md";
                    row["promptSha256"] = hash;
                    row["n"] = n.ToString();
                    row["producer"] = producer;
                }
            }
        }

        Directory.CreateDirectory(run.Folder);
        Cell.Table(cells).Write(run.CellsFile);
        foreach (var cell in cells)
        {
            Text.Write(run.Prompt(cell.Id), prompts[cell.Id]);
        }

        ledger.Write(run.LedgerFile);
        run.WriteManifest(manifest);
        context.Out.WriteLine($"{run.Name}: {cells.Count} cells, {producers.Length} producers, {ledger.Rows.Count} rows in the ledger.");
        if (cells.Any(cell => cell.Variant == Renderer.Docs))
        {
            context.Out.WriteLine($"{skipped} passages of the documentation were skipped because they hold a name of prompts/forbidden.txt.");
        }

        return 0;

        static JsonNode? Whole(string text) => long.TryParse(text, out var number) ? number : text;
    }

    /// <summary>The commit of the working copy and whether its tree is clean. Null where git or a repository is missing.</summary>
    private static (string? Commit, bool? Clean) Git(string folder)
    {
        var commit = Read("rev-parse", "HEAD");
        if (commit is null || commit.Length == 0)
        {
            return (null, null);
        }

        var status = Read("status", "--porcelain");
        return (commit, status is null ? null : status.Length == 0);

        string? Read(params string[] arguments)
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
}
