using System.Text.Json.Nodes;
using Experiments.Drivers.Shared;

namespace Experiments.Drivers;

/// <summary>
/// `exp repair`: the rows of a repair round, after the first round is judged. For every attempt of
/// the variant named by `--from`, the same input and target under the variant `repair` get one row
/// with the same number. An attempt that left something to repair gets a prompt of its own: the
/// first prompt, the first reply and the feedback of its normalized verdict, in a new single request.
/// An attempt with nothing to repair, every attempt of the tool and an attempt without a reply are
/// carried: the row takes the first status and the first reply, with no time and no cost. So the
/// variant `repair` has the cells and the denominators of the variant it comes from.
/// </summary>
internal static class Repair
{
    public const string DefaultTemplate = "repair-1";

    public static readonly Command Command = new(
        "repair",
        "repair <run folder> [--from <variant>] [--template <template id>] [--producers <key,key…>] [--inputs <root>]",
        ["from", "template", "producers", "inputs"],
        [],
        Run);

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var layout = Layout.Find(context, run.Folder);
        var manifest = run.ReadManifest();
        var from = arguments.Option("from") ?? Renderer.Schema;
        if (Renderer.Derived(from) || from == Renderer.Tools)
        {
            throw new ExpException($"A repair round follows an attempt of one request: --from does not take the variant {from}.");
        }

        var templateId = arguments.Option("template") ?? DefaultTemplate;
        if (manifest["repair"] is JsonObject recorded
            && (recorded["from"]?.ToString() != from || recorded["template"]?.ToString() != templateId))
        {
            throw new ExpException($"The run has its repair round from the variant {recorded["from"]} with the template {recorded["template"]}. A run has one repair round, and the cell of an input and a target under `repair` is one.");
        }

        if (run.Templates(manifest).TryGetValue(Renderer.Repair, out var named) && named != templateId)
        {
            throw new ExpException($"run.json names the template {named} for the variant {Renderer.Repair}, not {templateId}.");
        }

        var template = Template.Load(layout, templateId);
        var cells = run.Cells();
        var byId = cells.ToDictionary(cell => cell.Id, StringComparer.Ordinal);
        if (!cells.Any(cell => cell.Variant == from))
        {
            throw new ExpException($"The run has no cell of the variant {from}.");
        }

        var inputsRoot = PromptsRender.RunInputsRoot(layout, run, manifest, arguments.Option("inputs"), context.Error);
        var renderer = new Renderer(Frameworks.Load(layout), layout.Forbidden());
        var itemsOf = Items.FromInputs(layout, inputsRoot);
        var producers = arguments.List("producers");

        using var guard = Tsv.Lock(run.LedgerFile);
        var ledger = run.ReadLedger();
        foreach (var producer in producers.Where(producer => !ledger.Rows.Any(row => row["producer"] == producer)))
        {
            throw new ExpException($"The ledger has no row of the producer {producer}.");
        }

        var firsts = ledger.Rows
            .Where(row => byId.TryGetValue(row["cell"], out var cell) && cell.Variant == from && (producers.Length == 0 || producers.Contains(row["producer"])))
            .ToList();

        var tools = new Dictionary<string, bool>(StringComparer.Ordinal);
        bool IsTool(Tsv.Row row)
        {
            if (!tools.TryGetValue(row["producer"], out var tool))
            {
                var file = Path.Combine(layout.Producers, row["producer"] + ".json");
                tool = row["channel"] == "tool" || (File.Exists(file) && Text.ReadJsonObject(file)["kind"]?.ToString() == "tool");
                tools[row["producer"]] = tool;
            }

            return tool;
        }

        var problems = new List<string>();
        var newCells = new List<Cell>();
        var prompts = new List<(string File, string Text)>();
        var copies = new List<(string From, string To)>();
        int waiting = 0, carried = 0, present = 0;
        foreach (var first in firsts)
        {
            var cell = byId[first["cell"]];
            var repairCell = Cell.IdOf(cell.Input, cell.Target, Renderer.Repair);
            var attempt = $"{repairCell}-{first["producer"]}-{first["n"]}";
            if (ledger.Rows.Any(row => row["attempt"] == attempt))
            {
                present++;
                continue;
            }

            var status = first["status"];
            var hasReply = Ledger.HasReply(status) && File.Exists(run.Reply(first["attempt"]));
            string? reason = null;
            string? prompt = null;
            if (status.Length == 0)
            {
                problems.Add($"{first["attempt"]}: not made yet. Its repair row is added once it is made and judged.");
                continue;
            }

            if (Ledger.HasReply(status) && !hasReply)
            {
                problems.Add($"{first["attempt"]}: the status is {status} and the attempt has no reply.md.");
                continue;
            }

            if (!hasReply)
            {
                reason = $"the first attempt has no reply (status {status})";
            }
            else if (IsTool(first))
            {
                reason = "the tool has no second round";
            }
            else
            {
                var verdict = run.Verdict(first["attempt"], normalized: true);
                if (!File.Exists(verdict))
                {
                    problems.Add($"{first["attempt"]}: not judged after normalization yet. `exp judge` judges it.");
                    continue;
                }

                Feedback feedback;
                try
                {
                    feedback = Feedback.FromVerdict(Text.Read(verdict), itemsOf(cell.Input));
                }
                catch (InvalidDataException exception)
                {
                    problems.Add($"{first["attempt"]}: {Path.GetFileName(verdict)}: {exception.Message}");
                    continue;
                }

                if (!feedback.NeedsRepair)
                {
                    reason = "nothing to repair, every item agrees at level 3 after normalization";
                }
                else
                {
                    var firstPrompt = run.PromptOf(first);
                    if (!File.Exists(firstPrompt) || (first["promptSha256"].Length > 0 && Text.Sha256OfTextFile(firstPrompt) != first["promptSha256"]))
                    {
                        problems.Add($"{first["attempt"]}: its prompt {Path.GetFileName(firstPrompt)} is missing or does not have the hash of the ledger.");
                        continue;
                    }

                    try
                    {
                        prompt = renderer.RenderRepair(template, Text.Read(firstPrompt), Text.Read(run.Reply(first["attempt"])), feedback.Text, attempt);
                    }
                    catch (ExpException exception)
                    {
                        problems.Add($"{first["attempt"]}: {exception.Message}");
                        continue;
                    }
                }
            }

            if (!byId.ContainsKey(repairCell))
            {
                var added = cell with { Id = repairCell, Variant = Renderer.Repair };
                byId[repairCell] = added;
                newCells.Add(added);
            }

            var row = ledger.Add();
            (row["attempt"], row["cell"], row["n"], row["producer"]) = (attempt, repairCell, first["n"], first["producer"]);
            if (prompt is not null)
            {
                prompts.Add((attempt + ".md", prompt));
                (row["prompt"], row["promptSha256"]) = (attempt + ".md", Text.Sha256(prompt));
                waiting++;
                continue;
            }

            // Carried: the first status and the first reply, byte for byte, and no request.
            foreach (var column in new[] { "model", "version", "channel", "frontend", "site" })
            {
                row[column] = first[column];
            }

            row["status"] = status;
            row["note"] = $"{Ledger.CarriedPrefix}{first["attempt"]}: {reason}";
            if (hasReply)
            {
                copies.Add((run.Reply(first["attempt"]), run.Reply(attempt)));
                var records = Path.Combine(run.Attempt(first["attempt"]), "records.json");
                if (File.Exists(records))
                {
                    copies.Add((records, Path.Combine(run.Attempt(attempt), "records.json")));
                }
            }

            carried++;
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
        }

        if (waiting + carried > 0)
        {
            ledger.Write(run.LedgerFile);
        }

        if (manifest["repair"] is null || !run.Templates(manifest).ContainsKey(Renderer.Repair))
        {
            if (manifest["templates"] is not JsonObject templates)
            {
                manifest["templates"] = templates = [];
            }

            templates[Renderer.Repair] = templateId;
            manifest["repair"] = new JsonObject { ["from"] = from, ["template"] = templateId };
            run.WriteManifest(manifest);
        }

        foreach (var problem in problems)
        {
            context.Out.WriteLine(problem);
        }

        context.Out.WriteLine($"{run.Name}: {waiting + carried} rows of the variant {Renderer.Repair} added from {from}, {waiting} wait for a second request, {carried} carried; {present} were there"
            + (problems.Count > 0 ? $"; {problems.Count} first attempts skipped." : "."));
        return problems.Count > 0 ? 1 : 0;
    }
}
