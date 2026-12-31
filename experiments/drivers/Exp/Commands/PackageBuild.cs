using System.IO.Compression;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// `exp package build`: the attempts of one producer that are still to make, as a folder another
/// person can work from. It holds prompts, a ledger to fill and notices, and nothing else of the
/// inputs. The package is recorded in `packages/`.
/// With `--open` the package names no producer: it holds one attempt for every cell of the run
/// whose prompt is one per cell, for a person who brings the model. `--open manual` is made by a
/// person or an agent, in a chat or with a command-line client; `--open api` by the driver
/// `attempt`, which the package carries as a program.
/// `exp package import --producer` takes it back under a producer of the run.
/// </summary>
internal static partial class PackageBuild
{
    public static readonly Command Command = new(
        "package build",
        "package build <run folder> (--producer <key> | --open manual|api [--variants <v,v…>] [--driver <folder>]) --out <folder> [--zip] [--inputs <root>]",
        ["producer", "out", "inputs", "open", "variants", "driver"],
        ["zip"],
        Run);

    [GeneratedRegex(@"\{\{[A-Z_]+\}\}")]
    private static partial Regex Slot();

    public const string Manual = "manual";

    /// <summary>The form of 2026-12-30, made in a chat alone: no longer built, still imported.</summary>
    public const string Web = "web";
    public const string Api = "api";

    /// <summary>The producer of the rows of an open package: the key of its `model.json`, replaced by a producer of the run on import.</summary>
    public const string OpenKey = "model";

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var run = new RunFolder(arguments.PositionalAt(0, "the run folder"));
        var layout = Layout.Find(context, run.Folder);
        var manifest = run.ReadManifest();
        var kind = arguments.Option("open");
        if (kind is not (null or Manual or Api))
        {
            throw new ExpException($"--open is {Manual} or {Api}, not '{kind}'.");
        }

        if (kind is not null && arguments.Option("producer") is not null)
        {
            throw new ExpException("An open package names no producer: --open and --producer exclude each other.");
        }

        if (kind is null && (arguments.Option("variants") is not null || arguments.Option("driver") is not null))
        {
            throw new ExpException("--variants and --driver belong to an open package (--open).");
        }

        var producer = kind is null ? arguments.Required("producer") : OpenKey;
        var cells = run.Cells().ToDictionary(cell => cell.Id, StringComparer.Ordinal);
        var ledger = kind is null ? run.ReadLedger() : OpenLedger(run, arguments.List("variants"));
        var drivers = kind == Api ? Drivers(arguments.Required("driver")) : [];

        // An attempt is to make while it has no status, and again after its reply was refused. A row
        // carried by `exp repair` was never a request. The variant `tools` needs a driver that runs
        // the tools, so a package does not serve it.
        var open = ledger.Rows
            .Where(row => row["producer"] == producer && row["status"] is "" or Ledger.Refused && !Ledger.Carried(row) && cells.ContainsKey(row["cell"]))
            .ToList();
        var rows = open.Where(row => cells[row["cell"]].Variant != Renderer.Tools).ToList();
        if (open.Count > rows.Count)
        {
            context.Out.WriteLine($"{open.Count - rows.Count} attempts of the variant {Renderer.Tools} are left out: a package serves no tools, `attempt make` over the channel api, api-batch or local does.");
        }

        if (rows.Count == 0)
        {
            throw new ExpException($"The ledger has no attempt of the producer '{producer}' that is still to make" + (open.Count > 0 ? $" outside the variant {Renderer.Tools}." : "."));
        }

        var id = "p" + Text.Sha256(Text.Bytes($"{run.Name}|{(kind is null ? producer : "open " + kind)}|{string.Join('\n', rows.Select(row => row["attempt"]))}"))[..10];
        var folder = Path.Combine(Path.GetFullPath(arguments.Required("out")), "package-" + id + (kind is null ? string.Empty : "-" + kind));
        if (Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any())
        {
            throw new ExpException($"{folder} exists and is not empty. A package that may hold replies is not overwritten.");
        }

        // Prompts: the files of the run, with LF, each under its hash of the ledger. A prompt is one
        // per cell, or one per attempt for a repair round. They are keyed by the name of the file.
        var prompts = new SortedDictionary<string, (string Text, string Hash, string Cell)>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var file = run.PromptOf(row);
            var name = Path.GetFileNameWithoutExtension(file);
            if (prompts.ContainsKey(name))
            {
                continue;
            }

            if (!File.Exists(file))
            {
                throw new ExpException($"prompts/{name}.md is missing." + (Renderer.Derived(cells[row["cell"]].Variant) ? $" It is derived from the first attempt by {Renderer.DerivedBy(cells[row["cell"]].Variant)}." : " `exp prompts render` writes it again."));
            }

            var text = Text.Read(file);
            var hash = Text.Sha256(text);
            if (hash != row["promptSha256"])
            {
                throw new ExpException($"prompts/{name}.md does not have the hash the ledger holds for it.");
            }

            prompts[name] = (text, hash, row["cell"]);
        }

        foreach (var name in layout.Forbidden())
        {
            foreach (var (file, prompt) in prompts)
            {
                if (prompt.Text.Contains(name, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ExpException($"prompts/{file}.md holds the forbidden name '{name}'.");
                }
            }
        }

        // The driver of an open package of the API writes the replies under attempts/, as in a run.
        Directory.CreateDirectory(kind == Api ? folder : Path.Combine(folder, "replies"));
        foreach (var (file, prompt) in prompts)
        {
            Text.Write(Path.Combine(folder, "prompts", file + ".md"), prompt.Text);
        }

        // The rows stand in a seeded random order, so that a pause of the operator does not fall
        // on the cells of one input, and the order shows nothing about the inputs.
        var ordered = rows.ToList();
        Prng.From(id).Shuffle(ordered);
        var packageLedger = new Tsv(Ledger.Columns);
        foreach (var row in ordered)
        {
            var copy = packageLedger.Add();
            foreach (var column in Ledger.PackageSide)
            {
                copy[column] = row[column];
            }

            copy["prompt"] = Ledger.PromptFile(row["prompt"]);
        }

        packageLedger.Write(Path.Combine(folder, "attempts.tsv"));

        // Notices travel with the prompts that quote third-party code. Their folder is named
        // after the first cell of the input in the package, never after the input.
        var inputsRoot = PromptsRender.RunInputsRoot(layout, run, manifest, arguments.Option("inputs"), context.Error);
        var frameworks = Frameworks.Load(layout);
        var notices = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var group in prompts.GroupBy(prompt => cells[prompt.Value.Cell].Input, StringComparer.Ordinal))
        {
            var files = Inputs.Load(inputsRoot, group.Key, frameworks).Notices().ToList();
            if (files.Count == 0)
            {
                continue;
            }

            var name = group.Select(prompt => prompt.Value.Cell).Min(StringComparer.Ordinal)!;
            foreach (var file in files)
            {
                Text.WriteBytes(Path.Combine(folder, "NOTICES", name, Path.GetFileName(file)), File.ReadAllBytes(file));
            }

            foreach (var prompt in group)
            {
                notices[prompt.Key] = "NOTICES/" + name;
            }
        }

        // The prompts of the variant docs quote the documentation of a target: its notices travel too.
        string? documentationNotices = null;
        if (prompts.Values.Any(prompt => cells[prompt.Cell].Variant == Renderer.Docs))
        {
            var corpusNotices = Path.Combine(layout.Prompts, "CORPUS-NOTICES.md");
            if (!File.Exists(corpusNotices))
            {
                Directory.Delete(folder, recursive: true);
                throw new ExpException("prompts/CORPUS-NOTICES.md is missing. The prompts of the variant docs quote the documentation, whose licences ask for these notices. Nothing was built.");
            }

            documentationNotices = "NOTICES/documentation.md";
            Text.WriteBytes(Path.Combine(folder, "NOTICES", "documentation.md"), File.ReadAllBytes(corpusNotices));
        }

        var producerFile = Path.Combine(layout.Producers, producer + ".json");
        var settings = kind switch
        {
            // The channel is that of the way the attempts are made, a chat or a client: the form names it when the package comes back.
            Manual => new JsonObject { ["protocol"] = "manual" },
            Api => Text.ReadJsonObject(layout.Template("package-model.json")),
            _ => File.Exists(producerFile) ? Text.ReadJsonObject(producerFile) : new JsonObject { ["key"] = producer },
        };
        var protocol = manifest["protocol"]?.ToString() ?? string.Empty;
        var package = new JsonObject
        {
            ["package"] = id,
            ["protocol"] = protocol,
            ["date"] = context.Date,
            ["producer"] = kind is null ? producer : null,
            ["open"] = kind,
            ["attempts"] = rows.Count,
            ["prompts"] = new JsonArray([.. prompts.Select(prompt =>
            {
                var entry = new JsonObject { ["file"] = prompt.Key + ".md", ["sha256"] = prompt.Value.Hash };
                if (notices.TryGetValue(prompt.Key, out var notice))
                {
                    entry["notices"] = notice;
                }

                return (JsonNode?)entry;
            })]),
            ["settings"] = settings.DeepClone(),
        };
        if (documentationNotices is not null)
        {
            package["documentationNotices"] = documentationNotices;
        }

        if (kind is null)
        {
            package.Remove("open");
        }

        if (kind == Api)
        {
            // The driver works in the package as in the folder of a run: the manifest it reads, the
            // settings of the model for the operator to fill, the program for each system and a
            // script that starts it.
            var programs = new JsonArray();
            foreach (var driver in drivers)
            {
                var bytes = File.ReadAllBytes(driver.File);
                Text.WriteBytes(Path.Combine(folder, "bin", driver.System, Path.GetFileName(driver.File)), bytes);
                programs.Add(new JsonObject { ["file"] = $"bin/{driver.System}/{Path.GetFileName(driver.File)}", ["sha256"] = Text.Sha256(bytes) });
            }

            package["driver"] = programs;
            Text.WriteJson(Path.Combine(folder, "run.json"), new JsonObject { ["protocol"] = protocol, ["seed"] = Convert.ToInt64(id[1..], 16) });
            Text.WriteJson(Path.Combine(folder, OpenKey + ".json"), settings.DeepClone());
            Text.Write(Path.Combine(folder, "run.sh"), Text.Read(layout.Template("package-run.sh")));
            Text.WriteBytes(Path.Combine(folder, "run.cmd"), Text.Bytes(Text.Read(layout.Template("package-run.cmd")).Replace("\n", "\r\n")));
        }

        Text.WriteJson(Path.Combine(folder, "package.json"), package);

        // The form of the operator. A package of the API has none: the driver fills the ledger.
        if (kind == Manual)
        {
            Text.WriteJson(Path.Combine(folder, "environment.json"), new JsonObject
            {
                ["way"] = string.Empty,
                ["model"] = string.Empty,
                ["effort"] = string.Empty,
                ["client"] = string.Empty,
                ["command"] = string.Empty,
                ["account"] = string.Empty,
                ["dates"] = new JsonArray(),
                ["trainingCutoff"] = string.Empty,
                ["operator"] = string.Empty,
                ["notes"] = string.Empty,
            });
        }
        else if (kind is null)
        {
            Text.WriteJson(Path.Combine(folder, "environment.json"), new JsonObject
            {
                ["machine"] = string.Empty,
                ["operatingSystem"] = string.Empty,
                ["client"] = string.Empty,
                ["clientVersion"] = string.Empty,
                ["account"] = string.Empty,
                ["network"] = string.Empty,
                ["dates"] = new JsonArray(),
                ["trainingCutoff"] = string.Empty,
                ["notes"] = string.Empty,
            });
        }

        var tokens = rows.Sum(row => (long)prompts[Path.GetFileNameWithoutExtension(run.PromptOf(row))].Text.Length) / 4;
        var slots = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["{{PACKAGE}}"] = id,
            ["{{PROTOCOL}}"] = protocol,
            ["{{DATE}}"] = context.Date,
            ["{{ATTEMPTS}}"] = rows.Count.ToString(),
            ["{{PROMPTS}}"] = prompts.Count.ToString(),
            ["{{TOKENS}}"] = tokens.ToString(),
            ["{{LONGEST}}"] = prompts.Values.Max(prompt => prompt.Text.Length).ToString(),
            ["{{PRODUCER}}"] = settings.ToJsonString(Text.Json),
        };
        var template = kind is null ? "package-readme.md" : $"package-readme-{kind}.md";
        var readme = Slot().Replace(Text.Read(layout.Template(template)), match => slots.TryGetValue(match.Value, out var value) ? value : match.Value);
        Text.Write(Path.Combine(folder, "README.md"), readme);

        // The leak check reads what was built, every file of it: a forbidden name in a notice or
        // in the settings of the producer leaves the folder as surely as one in a prompt. The
        // program of the driver is no text, and nothing of it reaches a model.
        var binaries = Path.Combine(folder, "bin") + Path.DirectorySeparatorChar;
        foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Where(file => !file.StartsWith(binaries, StringComparison.Ordinal)).Order(StringComparer.Ordinal))
        {
            var text = System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(file));
            if (layout.Forbidden().FirstOrDefault(name => text.Contains(name, StringComparison.OrdinalIgnoreCase)) is { } found)
            {
                var where = Text.RelativeTo(folder, file);
                Directory.Delete(folder, recursive: true);
                throw new ExpException($"The package would hold the forbidden name '{found}' in {where}. Nothing was built.");
            }
        }

        var record = new JsonObject
        {
            ["id"] = id,
            ["date"] = context.Date,
            ["run"] = run.Name,
            ["producer"] = kind is null ? producer : null,
            ["open"] = kind,
            ["attempts"] = rows.Count,
            ["prompts"] = new JsonObject(prompts.Select(prompt => KeyValuePair.Create(prompt.Key + ".md", (JsonNode?)prompt.Value.Hash))),
            ["archive"] = null,
            ["recipient"] = string.Empty,
        };

        if (arguments.Flag("zip"))
        {
            var archive = folder + ".zip";
            Zip(folder, archive);
            record["archive"] = new JsonObject { ["file"] = Path.GetFileName(archive), ["sha256"] = Text.Sha256(File.ReadAllBytes(archive)) };
        }

        if (kind is null)
        {
            record.Remove("open");
        }

        Text.WriteJson(Path.Combine(layout.Packages, id + ".json"), record);
        context.Out.WriteLine($"{Path.GetFileName(folder)}: {rows.Count} attempts over {prompts.Count} prompts, recorded in packages/{id}.json.");
        return 0;
    }

    /// <summary>
    /// The rows of an open package: one attempt for every cell of the given variants, named after
    /// the cell, under the hash the ledger of the run holds for the prompt of the cell. Without
    /// variants: every variant of the run whose prompt is one per cell. A derived prompt belongs to
    /// one attempt of one producer, so no open package carries it.
    /// </summary>
    private static Tsv OpenLedger(RunFolder run, string[] variants)
    {
        var cells = run.Cells();
        foreach (var variant in variants)
        {
            if (Renderer.Derived(variant))
            {
                throw new ExpException($"The prompt of the variant {variant} is derived from a first attempt of one producer: an open package does not carry it.");
            }

            if (cells.All(cell => cell.Variant != variant))
            {
                throw new ExpException($"{run.Name} has no cell of the variant {variant}.");
            }
        }

        var hashes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in run.ReadLedger().Rows.Where(row => row["promptSha256"].Length > 0 && Path.GetFileName(run.PromptOf(row)) == row["cell"] + ".md"))
        {
            hashes.TryAdd(row["cell"], row["promptSha256"]);
        }

        var ledger = new Tsv(Ledger.Columns);
        foreach (var cell in cells.Where(cell => !Renderer.Derived(cell.Variant) && (variants.Length == 0 || variants.Contains(cell.Variant, StringComparer.Ordinal))))
        {
            var row = ledger.Add();
            (row["attempt"], row["cell"], row["prompt"], row["n"], row["producer"]) = (cell.Id, cell.Id, cell.Id + ".md", "1", OpenKey);
            row["promptSha256"] = hashes.TryGetValue(cell.Id, out var hash)
                ? hash
                : throw new ExpException($"The ledger of {run.Name} holds no hash of the prompt of the cell {cell.Id}.");
        }

        return ledger;
    }

    /// <summary>The published programs of the driver: `&lt;folder&gt;/&lt;system&gt;/attempt` or `attempt.exe`, one per system the folder holds.</summary>
    private static List<(string System, string File)> Drivers(string folder)
    {
        var found = Directory.Exists(folder)
            ? Directory.GetDirectories(folder).Order(StringComparer.Ordinal)
                .SelectMany(system => new[] { "attempt", "attempt.exe" }.Select(name => (System: Path.GetFileName(system), File: Path.Combine(system, name))))
                .Where(driver => File.Exists(driver.File))
                .ToList()
            : [];
        return found.Count > 0
            ? found
            : throw new ExpException($"{folder} holds no published driver: a folder per system (win-x64, linux-x64, osx-arm64) with the program attempt in it.");
    }

    /// <summary>The folder as an archive, under its own name, with the empty folder `replies/` kept.</summary>
    private static void Zip(string folder, string archive)
    {
        File.Delete(archive);
        var name = Path.GetFileName(folder);
        using var zip = ZipFile.Open(archive, ZipArchiveMode.Create);
        foreach (var directory in Directory.EnumerateDirectories(folder, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            if (!Directory.EnumerateFileSystemEntries(directory).Any())
            {
                zip.CreateEntry($"{name}/{Path.GetRelativePath(folder, directory).Replace('\\', '/')}/");
            }
        }

        foreach (var file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            zip.CreateEntryFromFile(file, $"{name}/{Path.GetRelativePath(folder, file).Replace('\\', '/')}");
        }
    }
}
