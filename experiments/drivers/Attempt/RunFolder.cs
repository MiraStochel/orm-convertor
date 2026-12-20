using System.Text.Json.Nodes;

namespace Experiments.Drivers.Attempts;

internal sealed record Cell(string Id, string Input, string Target, string Variant);

/// <summary>The folder of one run and the places around it that the driver reads.</summary>
internal sealed class RunFolder
{
    public required string Root { get; init; }

    public required string ProducersDirectory { get; init; }

    private Lazy<string>? inputs;

    /// <summary>
    /// The inputs the attempts of the run are made against: the folder <c>--inputs</c> names, or those
    /// of the commit of the run, taken out of git into its work folder on first use
    /// (<c>Shared/RunInputs.cs</c>), or those of the working tree where the run names no commit or
    /// git cannot give it. A line goes to <see cref="Log"/> where the folder was taken out or is not the run's own.
    /// </summary>
    public string InputsDirectory => inputs?.Value ?? throw new InvalidOperationException("The run folder has no inputs.");

    /// <summary>Where the line about the inputs goes.</summary>
    public TextWriter Log { get; set; } = TextWriter.Null;

    public JsonObject Manifest { get; init; } = [];

    public string LedgerPath => Path.Combine(Root, "attempts.tsv");

    public string CellsPath => Path.Combine(Root, "cells.tsv");

    public string TimingsPath => Path.Combine(Root, "timings.tsv");

    public string WorkDirectory => Path.Combine(Root, "work");

    public string AttemptDirectory(string attempt) => Path.Combine(Root, "attempts", attempt);

    public long? Seed => Json.Long(Manifest, "seed");

    public static RunFolder Open(string root, string? producers, string? inputs)
    {
        root = Path.GetFullPath(root);
        if (!Directory.Exists(root))
        {
            throw new DriverException($"The run folder {root} does not exist.");
        }

        var manifestFile = Path.Combine(root, "run.json");
        if (!File.Exists(manifestFile))
        {
            throw new DriverException($"{manifestFile} does not exist: a run has a manifest before its first attempt.");
        }

        var manifest = Json.TryParse(File.ReadAllText(manifestFile)) as JsonObject
            ?? throw new DriverException($"{manifestFile} is not a JSON object.");

        // runs/<run>/ stands two levels under the folder that holds producers/ and inputs/.
        var experiments = Path.GetFullPath(Path.Combine(root, "..", ".."));
        var folder = new RunFolder
        {
            Root = root,
            Manifest = manifest,
            ProducersDirectory = Path.GetFullPath(producers ?? Path.Combine(experiments, "producers")),
        };
        folder.inputs = new Lazy<string>(() =>
        {
            if (inputs is not null)
            {
                return Path.GetFullPath(inputs);
            }

            var resolved = Shared.RunInputs.Of(experiments, root, Json.Str(manifest, "commit"), Json.Str(manifest, "inputs"));
            if (resolved.Note is { } note)
            {
                folder.Log.WriteLine(note);
            }

            return resolved.Folder;
        });
        return folder;
    }

    /// <summary>The producers the manifest lists, or null where it lists none in a form this program reads.</summary>
    public IReadOnlyList<string>? ManifestProducers()
    {
        if (Manifest["producers"] is not JsonArray array)
        {
            return null;
        }

        var keys = new List<string>();
        foreach (var item in array)
        {
            var text = item is JsonValue value && value.TryGetValue<string>(out var plain)
                ? plain
                : Json.Str(item, "key") ?? Json.Str(item, "file");
            if (text is null)
            {
                return null;
            }

            keys.Add(Path.GetFileNameWithoutExtension(text.Replace('\\', '/').Split('/')[^1]));
        }

        return keys;
    }

    /// <summary>
    /// The settings of a producer as the run copied them (<c>producerSettings</c> of <c>run.json</c>,
    /// written by <c>exp run init</c> and <c>exp run add-producer</c>), or null for a run without them.
    /// </summary>
    public JsonObject? ProducerSnapshot(string key) => Json.Obj(Json.Obj(Manifest, "producerSettings"), key);

    public Dictionary<string, Cell> ReadCells()
    {
        if (!File.Exists(CellsPath))
        {
            throw new DriverException($"{CellsPath} does not exist.");
        }

        var table = TsvTable.Read(CellsPath);
        foreach (var required in (string[])["cell", "input", "target", "variant"])
        {
            if (!table.Columns.Contains(required, StringComparer.Ordinal))
            {
                throw new DriverException($"{CellsPath} has no column \"{required}\".");
            }
        }

        return table.Rows.ToDictionary(row => row["cell"], row => new Cell(row["cell"], row["input"], row["target"], row["variant"]), StringComparer.Ordinal);
    }

    /// <summary>The prompt file a row of the ledger names.</summary>
    public string PromptPath(TsvRow row)
    {
        var name = row["prompt"];
        var candidates = new List<string>();
        if (name.Length > 0)
        {
            candidates.Add(Path.Combine(Root, name));
            candidates.Add(Path.Combine(Root, "prompts", name));
        }

        candidates.Add(Path.Combine(Root, "prompts", row["cell"] + ".md"));
        return candidates.FirstOrDefault(File.Exists)
            ?? throw new DriverException($"The prompt of the attempt {row["attempt"]} was not found ({string.Join(", ", candidates)}).");
    }

    public void WriteWork(string folder, string name, string content)
    {
        var directory = Path.Combine(WorkDirectory, folder);
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, name), content, Text.Utf8);
    }
}
