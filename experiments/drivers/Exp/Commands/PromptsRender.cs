using System.Text.Json.Nodes;

namespace Experiments.Drivers;

/// <summary>
/// `exp prompts render`: renders the prompt of every cell of a run again. A prompt whose hash is
/// in the ledger must come out the same, or nothing is written.
/// </summary>
internal static class PromptsRender
{
    public static readonly Command Command = new(
        "prompts render",
        "prompts render <run folder> [--inputs <root>] [--update-unattempted]",
        ["inputs"],
        ["update-unattempted"],
        Run);

    /// <summary>The folder of the inputs of a run: named on the command line, named in the manifest, or `inputs/`.</summary>
    public static string InputsRoot(Layout layout, JsonObject manifest, string? named) =>
        named ?? (manifest["inputs"]?.GetValue<string>() is { Length: > 0 } recorded ? Path.Combine(layout.Root, recorded) : layout.Inputs);

    /// <summary>The prompt of every cell, by cell.</summary>
    public static Dictionary<string, string> RenderAll(Layout layout, string inputsRoot, IReadOnlyDictionary<string, string> templates, IReadOnlyList<Cell> cells)
    {
        var frameworks = Frameworks.Load(layout);
        var renderer = new Renderer(frameworks, layout.Forbidden());
        var loadedTemplates = new Dictionary<string, Template>(StringComparer.Ordinal);
        var loadedInputs = new Dictionary<string, Input>(StringComparer.Ordinal);
        var prompts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var cell in cells)
        {
            if (!templates.TryGetValue(cell.Variant, out var templateId))
            {
                throw new ExpException($"The run names no template for the variant '{cell.Variant}'.");
            }

            if (!loadedTemplates.TryGetValue(templateId, out var template))
            {
                loadedTemplates[templateId] = template = Template.Load(layout, templateId);
            }

            if (!loadedInputs.TryGetValue(cell.Input, out var input))
            {
                loadedInputs[cell.Input] = input = Inputs.Load(inputsRoot, cell.Input, frameworks);
            }

            prompts[cell.Id] = renderer.Render(template, input, cell.Target, cell.Variant);
        }

        return prompts;
    }

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var layout = Layout.Find(context, run.Folder);
        var manifest = run.ReadManifest();
        var cells = run.Cells();
        var prompts = RenderAll(layout, InputsRoot(layout, manifest, arguments.Option("inputs")), run.Templates(manifest), cells);
        var ledger = run.ReadLedger();

        var changed = new List<string>();
        var updated = 0;
        foreach (var cell in cells)
        {
            var hash = Text.Sha256(prompts[cell.Id]);
            var rows = ledger.Rows.Where(row => row["cell"] == cell.Id && row["promptSha256"].Length > 0 && row["promptSha256"] != hash).ToList();
            if (rows.Count == 0)
            {
                continue;
            }

            var attempted = ledger.Rows.Any(row => row["cell"] == cell.Id
                && (row["status"].Length > 0 || row["startedUtc"].Length > 0 || Directory.Exists(run.Attempt(row["attempt"]))));
            if (attempted || !arguments.Flag("update-unattempted"))
            {
                changed.Add(cell.Id);
                continue;
            }

            foreach (var row in rows)
            {
                row["promptSha256"] = hash;
                updated++;
            }
        }

        if (changed.Count > 0)
        {
            foreach (var cell in changed)
            {
                context.Out.WriteLine($"{cell}: the prompt would change, and its hash is in the ledger.");
            }

            context.Out.WriteLine($"{changed.Count} prompts would change. Nothing was written.");
            return 1;
        }

        var written = 0;
        foreach (var cell in cells)
        {
            var file = run.Prompt(cell.Id);
            if (!File.Exists(file) || Text.Read(file) != prompts[cell.Id])
            {
                Text.Write(file, prompts[cell.Id]);
                written++;
            }
        }

        if (updated > 0)
        {
            ledger.Write(run.LedgerFile);
        }

        context.Out.WriteLine($"{cells.Count} prompts rendered, {written} written, {updated} hashes of the ledger updated.");
        return 0;
    }
}
