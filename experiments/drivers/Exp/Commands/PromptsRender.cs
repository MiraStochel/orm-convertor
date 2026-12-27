using System.Text.Json.Nodes;
using Experiments.Drivers.Shared;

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
    /// <summary>The inputs of the working tree, as the manifest names their folder: what a fact read now about an input comes from (its `origin.firstPublic`), never the task of a run.</summary>
    public static string InputsRoot(Layout layout, JsonObject manifest, string? named) =>
        named ?? (manifest["inputs"]?.GetValue<string>() is { Length: > 0 } recorded ? Path.Combine(layout.Root, recorded) : layout.Inputs);

    /// <summary>
    /// The inputs that define the task of a run: those of its commit, taken out of git into the work
    /// folder of the run (`Shared/RunInputs.cs`), or the folder `--inputs` names. A line on the
    /// console says where they were taken out, or that the working tree's serve.
    /// </summary>
    public static string RunInputsRoot(Layout layout, RunFolder run, JsonObject manifest, string? named, TextWriter notes)
    {
        if (named is not null)
        {
            return named;
        }

        var resolved = Experiments.Drivers.Shared.RunInputs.Of(layout.Root, run.Folder, manifest["commit"]?.ToString(), manifest["inputs"]?.ToString());
        if (resolved.Note is { } note)
        {
            notes.WriteLine(note);
        }

        return resolved.Folder;
    }

    /// <summary>The variants that use the corpus: `docs` in its prompt, `tools` in the tool `search_documentation`.</summary>
    public static bool UsesCorpus(string variant) => variant is Renderer.Docs or Renderer.Tools;

    /// <summary>
    /// The prompt of every cell, by cell, and the number of passages of the documentation skipped for a
    /// forbidden name. A cell of the variants `repair` and `after-tool` has none here: its prompts are derived
    /// by `exp repair` and `exp after-tool`. The corpus is opened when a prompt needs it.
    /// </summary>
    public static (Dictionary<string, string> Prompts, int SkippedPassages) RenderAll(Layout layout, string inputsRoot, IReadOnlyDictionary<string, string> templates, IReadOnlyList<Cell> cells)
    {
        var frameworks = Frameworks.Load(layout);
        CorpusLibrary? library = null;
        FewShot? examples = null;
        var renderer = new Renderer(frameworks, layout.Forbidden(), () => library ??= layout.Corpus(), () => examples ??= FewShot.Load(layout));
        var loadedTemplates = new Dictionary<string, Template>(StringComparer.Ordinal);
        var loadedInputs = new Dictionary<string, Input>(StringComparer.Ordinal);
        var prompts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var cell in cells.Where(cell => !Renderer.Derived(cell.Variant)))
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

        return (prompts, renderer.SkippedPassages);
    }

    /// <summary>
    /// The SHA-256 of `prompts/corpus.json` that a run records (`corpus.sha256` of `run.json`), and a
    /// check that the manifest still has it. A run keeps the corpus it was initialized with.
    /// </summary>
    public static void CheckCorpus(Layout layout, JsonObject manifest)
    {
        if (manifest["corpus"]?["sha256"]?.GetValue<string>() is not { Length: > 0 } recorded)
        {
            return;
        }

        var current = layout.Corpus().Manifest.Sha256;
        if (current != recorded)
        {
            throw new ExpException($"prompts/corpus.json has the SHA-256 {current}, and the run was initialized with {recorded}. A run keeps the corpus it was initialized with.");
        }
    }

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var layout = Layout.Find(context, run.Folder);
        var manifest = run.ReadManifest();
        var cells = run.Cells();
        CheckCorpus(layout, manifest);
        var (prompts, _) = RenderAll(layout, RunInputsRoot(layout, run, manifest, arguments.Option("inputs"), context.Error), run.Templates(manifest), cells);
        var ledger = run.ReadLedger();

        var changed = new List<string>();
        var updated = 0;

        // A prompt of `repair` or `after-tool` is derived from a first attempt and is not rendered again: its hash is verified.
        var derived = cells.Where(cell => Renderer.Derived(cell.Variant)).Select(cell => cell.Id).ToHashSet(StringComparer.Ordinal);
        var broken = new List<string>();
        foreach (var row in ledger.Rows.Where(row => derived.Contains(row["cell"]) && row["promptSha256"].Length > 0))
        {
            var file = run.PromptOf(row);
            if (!File.Exists(file))
            {
                broken.Add($"{row["attempt"]}: the derived prompt {Path.GetFileName(file)} is missing. It is derived from the first attempt and not rendered again.");
            }
            else if (Text.Sha256OfTextFile(file) != row["promptSha256"])
            {
                broken.Add($"{row["attempt"]}: the derived prompt {Path.GetFileName(file)} does not have the hash the ledger holds for it.");
            }
        }

        foreach (var cell in cells.Where(cell => !derived.Contains(cell.Id)))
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

        if (changed.Count > 0 || broken.Count > 0)
        {
            foreach (var cell in changed)
            {
                context.Out.WriteLine($"{cell}: the prompt would change, and its hash is in the ledger.");
            }

            foreach (var line in broken)
            {
                context.Out.WriteLine(line);
            }

            context.Out.WriteLine(changed.Count > 0 ? $"{changed.Count} prompts would change. Nothing was written." : $"{broken.Count} derived prompts are not as the ledger records them. Nothing was written.");
            return 1;
        }

        var written = 0;
        foreach (var cell in cells.Where(cell => !derived.Contains(cell.Id)))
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

        context.Out.WriteLine($"{cells.Count - derived.Count} prompts rendered, {written} written, {updated} hashes of the ledger updated"
            + (derived.Count > 0 ? $", the derived prompts of {derived.Count} cells verified." : "."));
        return 0;
    }
}
