using System.Globalization;
using System.Text.Json.Nodes;
using Experiments.Drivers.Shared;

namespace Experiments.Drivers;

/// <summary>
/// `exp after-tool`: the rows of the variant `after-tool`, after the tool's attempts of `schema` are
/// judged. Every cell of `schema` gets the same input and target under the variant `after-tool`, with the
/// rows of the models `run init --after-tool` named. A cell where a user of the tool sees that something
/// is wrong (<see cref="ToolFindings"/>) gets one prompt: the prompt of `schema`, the reply of the tool
/// and what the user sees. Every other cell keeps the translation of the tool: its rows are carried, with
/// no time and no cost. So the variant has the cells of `schema` and says what the two reach together.
/// </summary>
internal static class AfterTool
{
    public static readonly Command Command = new(
        "after-tool",
        "after-tool <run folder> [--inputs <root>]",
        ["inputs"],
        [],
        Run);

    /// <summary>What `run init` writes into the manifest for the option `--after-tool`: the rule and the producers are fixed before the first attempt of the tool.</summary>
    public static JsonObject Entry(string tool, IEnumerable<KeyValuePair<string, int>> models) => new()
    {
        ["from"] = Renderer.Schema,
        ["tool"] = tool,
        ["models"] = new JsonObject(models.Select(pair => KeyValuePair.Create(pair.Key, (JsonNode?)pair.Value))),
        ["rule"] = ToolFindings.Rule,
    };

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var layout = Layout.Find(context, run.Folder);
        var manifest = run.ReadManifest();
        if (manifest["afterTool"] is not JsonObject entry || entry["models"] is not JsonObject models || entry["tool"]?.ToString() is not { } tool)
        {
            throw new ExpException($"The run names no model for the variant {Renderer.AfterTool}. `exp run init --after-tool <key>` names them before the first attempt.");
        }

        var template = Template.Load(layout, run.Templates(manifest)[Renderer.AfterTool]);
        var cells = run.Cells();
        var inputsRoot = PromptsRender.RunInputsRoot(layout, run, manifest, arguments.Option("inputs"), context.Error);
        var frameworks = Frameworks.Load(layout);
        var renderer = new Renderer(frameworks, layout.Forbidden());

        using var guard = Tsv.Lock(run.LedgerFile);
        var ledger = run.ReadLedger();
        var known = cells.Select(cell => cell.Id).ToHashSet(StringComparer.Ordinal);
        var problems = new List<string>();
        var newCells = new List<Cell>();
        var prompts = new List<(string File, string Text)>();
        var copies = new List<(string From, string To)>();
        int waiting = 0, carried = 0, present = 0, sent = 0;
        foreach (var cell in cells.Where(cell => cell.Variant == Renderer.Schema))
        {
            var id = Cell.IdOf(cell.Input, cell.Target, Renderer.AfterTool);
            if (known.Contains(id))
            {
                present++;
                continue;
            }

            var first = ledger.Rows.FirstOrDefault(row => row["cell"] == cell.Id && row["producer"] == tool && row["n"] == "1")
                ?? throw new ExpException($"The ledger has no first attempt of {tool} for the cell {cell.Id}.");
            var attempt = first["attempt"];
            var verdict = run.Verdict(attempt, normalized: true);
            if (!Ledger.HasReply(first["status"]) || !File.Exists(run.Reply(attempt)) || !File.Exists(verdict))
            {
                problems.Add($"{attempt}: {(first["status"].Length == 0 ? "not made yet" : !Ledger.HasReply(first["status"]) ? $"no reply (status {first["status"]})" : "not judged after normalization yet")}. The cell is added once the tool's attempt is made and judged.");
                continue;
            }

            string? prompt = null;
            try
            {
                var reply = Text.Read(run.Reply(attempt));
                var items = Inputs.Load(inputsRoot, cell.Input, frameworks).Items.Select(item => (item.Name, item.Query)).ToList();
                var findings = ToolFindings.Of(Text.Read(verdict), reply, items);
                if (findings.NeedsModel)
                {
                    var firstPrompt = run.PromptOf(first);
                    if (!File.Exists(firstPrompt) || Text.Sha256OfTextFile(firstPrompt) != first["promptSha256"])
                    {
                        throw new ExpException($"its prompt {Path.GetFileName(firstPrompt)} is missing or does not have the hash of the ledger.");
                    }

                    prompt = renderer.RenderRepair(template, Text.Read(firstPrompt), reply, findings.Text, id);
                }
            }
            catch (Exception exception) when (exception is ExpException or InvalidDataException)
            {
                problems.Add($"{attempt}: {exception.Message}");
                continue;
            }

            newCells.Add(cell with { Id = id, Variant = Renderer.AfterTool });
            if (prompt is not null)
            {
                prompts.Add((id + ".md", prompt));
                sent++;
            }

            foreach (var (model, count) in models)
            {
                for (var n = 1; n <= (int)count!; n++)
                {
                    var row = ledger.Add();
                    var added = Ledger.AttemptId(id, model, n);
                    (row["attempt"], row["cell"], row["n"], row["producer"]) = (added, id, n.ToString(CultureInfo.InvariantCulture), model);
                    if (prompt is not null)
                    {
                        (row["prompt"], row["promptSha256"]) = (id + ".md", Text.Sha256(prompt));
                        waiting++;
                        continue;
                    }

                    foreach (var column in new[] { "model", "version", "channel", "frontend", "site", "status" })
                    {
                        row[column] = first[column];
                    }

                    row["note"] = $"{Ledger.CarriedPrefix}{attempt}: nothing a user of the tool sees asks for a model";
                    copies.Add((run.Reply(attempt), run.Reply(added)));
                    if (Path.Combine(run.Attempt(attempt), "records.json") is var records && File.Exists(records))
                    {
                        copies.Add((records, Path.Combine(run.Attempt(added), "records.json")));
                    }

                    carried++;
                }
            }
        }

        foreach (var (file, text) in prompts)
        {
            Text.Write(Path.Combine(run.Prompts, file), text);
        }

        foreach (var (source, target) in copies)
        {
            Text.WriteBytes(target, File.ReadAllBytes(source));
        }

        if (newCells.Count > 0)
        {
            Cell.Table([.. cells, .. newCells]).Write(run.CellsFile);
            ledger.Write(run.LedgerFile);
        }

        foreach (var problem in problems)
        {
            context.Out.WriteLine(problem);
        }

        context.Out.WriteLine($"{run.Name}: {newCells.Count} cells of the variant {Renderer.AfterTool} added, {sent} with a request, {newCells.Count - sent} that keep the translation of {tool}; {waiting} rows wait, {carried} carried; {present} cells were there"
            + (problems.Count > 0 ? $"; {problems.Count} cells skipped." : "."));
        return problems.Count > 0 ? 1 : 0;
    }
}
