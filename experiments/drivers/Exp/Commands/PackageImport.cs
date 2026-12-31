using System.IO.Compression;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Experiments.Drivers;

/// <summary>
/// `exp package import`: takes what came back in a package into the run. Every prompt hash is
/// checked, each reply becomes `attempts/&lt;attempt&gt;/reply.md`, the operator's columns are merged
/// into the ledger, and the status of each attempt is set.
/// An open package names no producer: `--producer` names the producer of the run whose rows its
/// attempts become, cell by cell. Its replies made by hand, in a chat or with a client, are read as those of any package; the rows
/// and replies its driver made over an API are taken as the driver wrote them.
/// </summary>
internal static partial class PackageImport
{
    public static readonly Command Command = new(
        "package import",
        "package import <package folder or zip> <run folder> --site <name> [--producer <key>]",
        ["site", "producer"],
        [],
        Run);

    public const string UnverifiedContext = "unverified context";

    [GeneratedRegex(@"\.refused-(\d+)\.md$")]
    private static partial Regex OperatorRefused();

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(2);
        var source = arguments.PositionalAt(0, "the package folder or archive");
        var run = new RunFolder(arguments.PositionalAt(1, "the run folder"));
        var site = arguments.Required("site");
        var layout = Layout.Find(context, run.Folder);

        string? unpacked = null;
        try
        {
            if (File.Exists(source))
            {
                unpacked = Path.Combine(Path.GetTempPath(), "exp-import-" + Guid.NewGuid().ToString("N"));
                ZipFile.ExtractToDirectory(source, unpacked);
                source = unpacked;
            }
            else if (!Directory.Exists(source))
            {
                throw new ExpException($"{source}: neither a folder nor an archive.");
            }

            return Import(PackageRoot(source), run, layout, site, arguments.Option("producer"), context);
        }
        finally
        {
            if (unpacked is not null && Directory.Exists(unpacked))
            {
                Directory.Delete(unpacked, recursive: true);
            }
        }
    }

    /// <summary>The folder that holds `attempts.tsv`: the given one, or the one folder inside it.</summary>
    private static string PackageRoot(string folder)
    {
        if (File.Exists(Path.Combine(folder, "attempts.tsv")))
        {
            return folder;
        }

        var inner = Directory.GetDirectories(folder).Where(candidate => File.Exists(Path.Combine(candidate, "attempts.tsv"))).ToList();
        return inner.Count == 1 ? inner[0] : throw new ExpException($"{folder}: no attempts.tsv, so this is no package.");
    }

    /// <summary>The fields of the settings of a model that do not define its request: a returned `model.json` may differ in them from the producer file of the run.</summary>
    private static readonly string[] NotOfTheRequest = ["key", "note", "prices", "machine", "apiKeyVariable", "version", "trainingCutoff", "servesTools", "maxPromptCharacters"];

    /// <summary>The settings of the driver in `extra` that are not sent.</summary>
    private static readonly string[] NotSent = ["timeoutSeconds"];

    /// <summary>
    /// The fields in which the settings an open package of the API came back with define another
    /// request than the settings the run holds for the producer.
    /// </summary>
    internal static List<string> RequestDifferences(JsonObject returned, JsonObject recorded)
    {
        static JsonNode? Value(JsonObject settings, string name) =>
            name == "url" && settings[name]?.ToString() is { } url ? url.TrimEnd('/') : settings[name];

        var differences = new List<string>();
        foreach (var name in returned.Select(pair => pair.Key).Union(recorded.Select(pair => pair.Key)).Where(name => name != "extra" && !NotOfTheRequest.Contains(name)).Order(StringComparer.Ordinal))
        {
            if (!JsonNode.DeepEquals(Value(returned, name), Value(recorded, name)))
            {
                differences.Add(name);
            }
        }

        var returnedExtra = returned["extra"] as JsonObject ?? [];
        var recordedExtra = recorded["extra"] as JsonObject ?? [];
        foreach (var name in returnedExtra.Select(pair => pair.Key).Union(recordedExtra.Select(pair => pair.Key)).Where(name => !NotSent.Contains(name)).Order(StringComparer.Ordinal))
        {
            if (!JsonNode.DeepEquals(returnedExtra[name], recordedExtra[name]))
            {
                differences.Add("extra." + name);
            }
        }

        return differences;
    }

    private static int Import(string package, RunFolder run, Layout layout, string site, string? named, Context context)
    {
        var returned = Tsv.Read(Path.Combine(package, "attempts.tsv"));
        var ledger = run.ReadLedger();
        var forbidden = layout.Forbidden();
        var packageFile = Path.Combine(package, "package.json");
        var manifestOfPackage = File.Exists(packageFile) ? Text.ReadJsonObject(packageFile) : null;
        var packageId = manifestOfPackage?["package"]?.ToString() ?? string.Empty;
        var declared = new Dictionary<string, string>(StringComparer.Ordinal);
        if (manifestOfPackage?["prompts"] is JsonArray prompts)
        {
            foreach (var prompt in prompts.OfType<JsonObject>())
            {
                declared[prompt["file"]?.ToString() ?? string.Empty] = prompt["sha256"]?.ToString() ?? string.Empty;
            }
        }

        if (packageId.Length > 0 && !File.Exists(Path.Combine(layout.Packages, packageId + ".json")))
        {
            context.Out.WriteLine($"package {packageId}: not recorded in packages/. It was built elsewhere or its record is missing.");
        }

        // An open package names no producer: the command line names the producer of the run its attempts belong to.
        var open = manifestOfPackage?["open"]?.ToString() is { Length: > 0 } kind ? kind : null;
        if (open is null && named is not null)
        {
            throw new ExpException($"--producer names the producer of an open package. This package was built for {(manifestOfPackage?["producer"]?.ToString() is { Length: > 0 } built ? built : "the producers of its ledger")}.");
        }

        if (open is not null && named is null)
        {
            throw new ExpException("The package is open: it names no producer. --producer <key> names the producer of the run its attempts belong to.");
        }

        // The channel of a row is the channel of its producer: the settings the package carries, or the producer file.
        var producerKey = named ?? manifestOfPackage?["producer"]?.ToString();
        var channel = manifestOfPackage?["settings"]?["channel"]?.ToString() is { Length: > 0 } carried
            ? carried
            : producerKey is { Length: > 0 } ? ProducerFile.Channel(layout, producerKey) ?? string.Empty : string.Empty;
        JsonObject? environment = null;
        JsonObject? returnedSettings = null;
        if (open is not null)
        {
            if (ledger.Rows.All(row => row["producer"] != named))
            {
                throw new ExpException($"The ledger of {run.Name} has no row of the producer '{named}'. `exp run add-producer` gives it the cells of the run.");
            }

            if (open is PackageBuild.Manual or PackageBuild.Web)
            {
                // Made by a person or an agent, in a chat or with a client: its rows are those of a producer a person operates, in the channel of that producer.
                if (ProducerFile.Protocol(layout, named!) is { } protocol && protocol != "manual")
                {
                    throw new ExpException($"The package was made by hand: the producer '{named}' is of the protocol {protocol}, not manual.");
                }

                if (ProducerFile.Channel(layout, named!) is { Length: > 0 } own)
                {
                    channel = own;
                }

                // The operator fills one form for all attempts.
                var environmentFile = Path.Combine(package, "environment.json");
                environment = File.Exists(environmentFile) ? Text.ReadJsonObject(environmentFile) : null;
                if (environment?["model"]?.ToString() is not { Length: > 0 })
                {
                    throw new ExpException("environment.json names no model: the operator writes the model the site or the client showed into its field `model`. Nothing was imported.");
                }

                // A chat is of the channel web, a command-line client of another one.
                var way = environment["way"]?.ToString() ?? string.Empty;
                if (way is not ("" or "chat" or "client"))
                {
                    throw new ExpException($"environment.json: `way` is chat or client, not '{way}'. Nothing was imported.");
                }

                if ((way == "chat" && channel != "web") || (way == "client" && channel == "web"))
                {
                    throw new ExpException($"environment.json names the way {way}, the producer '{named}' is of the channel {channel}. Nothing was imported.");
                }
            }
            else
            {
                if (ProducerFile.Channel(layout, named!) is { } own && own != channel)
                {
                    throw new ExpException($"The package is of the channel {channel}, the producer '{named}' of the channel {own}.");
                }

                // The requests were made with the settings that came back. They are the settings of the producer, or the rows are not its rows.
                var settingsFile = Path.Combine(package, PackageBuild.OpenKey + ".json");
                returnedSettings = File.Exists(settingsFile)
                    ? Text.ReadJsonObject(settingsFile)
                    : throw new ExpException($"The package holds no {PackageBuild.OpenKey}.json: the settings its requests were made with. Nothing was imported.");
                var recorded = run.ReadManifest()["producerSettings"]?[named!] as JsonObject ?? ProducerFile.Read(layout, named!)
                    ?? throw new ExpException($"producers/{named}.json was not found, and {run.Name} holds no settings of the producer.");
                if (RequestDifferences(returnedSettings, recorded) is { Count: > 0 } differences)
                {
                    throw new ExpException($"{PackageBuild.OpenKey}.json of the package defines another request than the settings of '{named}' ({string.Join(", ", differences)}). The producer file is written from the settings that came back. Nothing was imported.");
                }
            }
        }

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        void Count(string what) => counts[what] = counts.GetValueOrDefault(what) + 1;
        var problems = 0;

        foreach (var row in returned.Rows)
        {
            // The name of the attempt in the package, and in the run: one name, but for an open package, whose attempts are named after their cells.
            var source = row["attempt"];
            var target = open is null
                ? ledger.Rows.FirstOrDefault(candidate => candidate["attempt"] == source)
                : ledger.Rows.FirstOrDefault(candidate => candidate["producer"] == named && candidate["cell"] == row["cell"] && candidate["n"] == (row["n"].Length > 0 ? row["n"] : "1"));
            if (target is null)
            {
                context.Out.WriteLine(open is null
                    ? $"{source}: not in the ledger of the run. Not imported."
                    : $"{source}: the producer '{named}' has no attempt {(row["n"].Length > 0 ? row["n"] : "1")} of the cell {row["cell"]} in the ledger of the run. Not imported.");
                problems++;
                continue;
            }

            var attempt = target["attempt"];

            // An attempt that brought nothing back is not made yet, whatever its prompt.
            var replyFile = open == PackageBuild.Api ? Path.Combine(package, "attempts", source, "reply.md") : Path.Combine(package, "replies", source + ".md");
            var hasReply = File.Exists(replyFile);
            var setAside = Directory.Exists(Path.Combine(package, "replies"))
                && Directory.EnumerateFiles(Path.Combine(package, "replies"), source + ".refused-*.md").Any();
            if (open == PackageBuild.Api ? row["status"].Length == 0 : !hasReply && !setAside && row["status"] != Ledger.Failed)
            {
                Count("not made");
                continue;
            }

            // The prompt of the attempt must be the prompt of the run, by every hash at hand.
            var promptFile = Ledger.PromptFile(row["prompt"].Length > 0 ? row["prompt"] : target["prompt"]);
            var expected = target["promptSha256"];
            var returnedPrompt = Path.Combine(package, "prompts", promptFile);
            var mismatch =
                (row["promptSha256"].Length > 0 && row["promptSha256"] != expected) ? "the hash in the returned ledger"
                : (declared.TryGetValue(promptFile, out var declaredHash) && declaredHash != expected) ? "the hash in package.json"
                : (File.Exists(returnedPrompt) && Text.Sha256OfTextFile(returnedPrompt) != expected) ? "the returned prompt file"
                : (File.Exists(run.PromptOf(target)) && Text.Sha256OfTextFile(run.PromptOf(target)) != expected) ? "the prompt file of the run"
                : null;
            if (mismatch is not null)
            {
                context.Out.WriteLine($"{attempt}: {mismatch} differs from the hash of the run. The reply is refused and not imported.");
                problems++;
                continue;
            }

            if (channel.Length > 0 && row["channel"].Trim().Length > 0 && row["channel"].Trim() != channel)
            {
                context.Out.WriteLine($"{attempt}: the returned row names the channel {row["channel"].Trim()}, its producer's is {channel}. The reply is refused and not imported.");
                problems++;
                continue;
            }

            if (open == PackageBuild.Api)
            {
                // The driver made the request, checked the reply and set the status: its row and its files are taken as they are.
                if (Ledger.HasReply(row["status"]) && !hasReply)
                {
                    context.Out.WriteLine($"{source}: its row says {row["status"]}, and the package holds no attempts/{source}/reply.md. Not imported.");
                    problems++;
                    continue;
                }

                if (Ledger.HasReply(target["status"]) || (target["status"] == row["status"] && target["startedUtc"] == row["startedUtc"]))
                {
                    Count("already imported");
                    continue;
                }

                foreach (var column in Ledger.OperatorSide.Where(returned.Has))
                {
                    target[column] = row[column];
                }

                (target["site"], target["status"]) = (site, row["status"]);
                if (channel.Length > 0)
                {
                    target["channel"] = channel;
                }

                var made = Path.Combine(package, "attempts", source);
                foreach (var file in Directory.Exists(made) ? Directory.GetFiles(made, "refused-*").Order(StringComparer.Ordinal).ToArray() : [])
                {
                    Text.WriteBytes(Path.Combine(run.Attempt(attempt), Path.GetFileName(file)), File.ReadAllBytes(file));
                }

                if (Ledger.HasReply(row["status"]))
                {
                    Text.WriteBytes(run.Reply(attempt), File.ReadAllBytes(replyFile));
                }

                Count(row["status"]);
                continue;
            }

            CopyOperatorRefusals(package, run, source, attempt, row["note"]);
            if (!hasReply && row["status"] != Ledger.Failed)
            {
                Count("not made");
                continue;
            }

            if (target["status"] is Ledger.Ok or Ledger.Truncated or Ledger.Failed)
            {
                Count("already imported");
                continue;
            }

            var bytes = hasReply ? File.ReadAllBytes(replyFile) : [];
            if (hasReply && target["status"] == Ledger.Refused && AlreadyRefused(run, attempt, bytes))
            {
                Count("already imported");
                continue;
            }

            // A refused request that is made again stays in the sums: what its row recorded moves into the head of the note.
            var earlier = target["status"] == Ledger.Refused ? Earlier.WithRefused(target) : null;
            if (earlier is not null)
            {
                foreach (var column in Ledger.OperatorSide.Append("site"))
                {
                    target[column] = string.Empty;
                }
            }

            foreach (var column in Ledger.OperatorSide.Where(returned.Has))
            {
                target[column] = Ledger.Numeric.Contains(column) && Text.Number(row[column]) is not null ? row[column].Trim().Replace(',', '.') : row[column];
            }

            if (earlier is not null)
            {
                target["note"] = target["note"].Length == 0 ? earlier.ToString() : $"{earlier}; {target["note"]}";
            }

            // The form of an open package made by hand stands for the columns its operator fills once.
            if (environment is not null)
            {
                if (environment["effort"]?.ToString() is { Length: > 0 } effort)
                {
                    Note(target, "effort " + Tsv.Clean(effort));
                }

                var days = environment["dates"] is JsonArray dates ? dates.Select(date => date?.ToString() ?? string.Empty).Where(date => date.Length > 0).ToList() : [];
                foreach (var (column, value) in new[] { ("model", environment["model"]?.ToString()), ("frontend", environment["client"]?.ToString()), ("version", days.Count == 1 ? days[0] : null) })
                {
                    if (target[column].Trim().Length == 0 && value is { Length: > 0 })
                    {
                        target[column] = Tsv.Clean(value);
                    }
                }
            }

            target["site"] = site;
            if (channel.Length > 0)
            {
                target["channel"] = channel;
            }

            // Nothing captured what reached the model: a frontend, or a client a person ran by hand (protocol manual).
            if (target["channel"] == "web" || manifestOfPackage?["settings"]?["protocol"]?.ToString() == "manual")
            {
                Note(target, UnverifiedContext);
            }

            if (!hasReply)
            {
                target["status"] = Ledger.Failed;
                Count(Ledger.Failed);
                continue;
            }

            var text = Text.Normalize(new System.Text.UTF8Encoding(false).GetString(bytes));
            var reply = Reply.Parse(text);
            var reasons = new List<string>();
            foreach (var name in forbidden.Where(name => text.Contains(name, StringComparison.OrdinalIgnoreCase)))
            {
                reasons.Add($"The reply holds the forbidden name '{name}'.");
            }

            if (reply.ReportList("toolsUsed") is { Count: > 0 } tools)
            {
                reasons.Add("The report lists tools used: " + string.Join("; ", tools));
            }

            if (reply.ReportList("sourcesConsulted") is { Count: > 0 } sources)
            {
                reasons.Add("The report lists sources consulted: " + string.Join("; ", sources));
            }

            var folder = run.Attempt(attempt);
            if (reasons.Count > 0)
            {
                var number = run.NextRefused(attempt);
                Text.WriteBytes(Path.Combine(folder, $"refused-{number}.md"), bytes);
                Text.Write(Path.Combine(folder, $"refused-{number}.txt"), string.Join("\n", reasons) + "\n");
                File.Delete(run.Reply(attempt));
                target["status"] = Ledger.Refused;
                Count(Ledger.Refused);
                continue;
            }

            Text.WriteBytes(run.Reply(attempt), bytes);
            target["status"] = reply.EndsInsideFence || !reply.HasReportLine || reply.ReportText is null ? Ledger.Truncated : Ledger.Ok;
            if (reply.ReportText is not null && reply.Report is null)
            {
                Note(target, "report unreadable");
            }

            if (reply.ReportList("contextUsed").Count > 0)
            {
                Note(target, "report lists context");
            }

            Count(target["status"]);
        }

        ledger.Write(run.LedgerFile);
        RecordSite(run, package, site, packageId, context.Date, producerKey, returnedSettings, context.Out);

        context.Out.WriteLine($"{run.Name}, site {site}: " + (counts.Count == 0
            ? "nothing imported"
            : string.Join(", ", counts.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => $"{pair.Value} {pair.Key}")))
            + (problems > 0 ? $", {problems} not imported" : string.Empty) + ".");
        return problems > 0 ? 1 : 0;
    }

    private static void Note(Tsv.Row row, string note)
    {
        if (!row["note"].Contains(note, StringComparison.Ordinal))
        {
            row["note"] = row["note"].Length == 0 ? note : row["note"] + "; " + note;
        }
    }

    /// <summary>The same bytes are already kept as a refused reply of the attempt.</summary>
    private static bool AlreadyRefused(RunFolder run, string attempt, byte[] bytes) =>
        Directory.Exists(run.Attempt(attempt))
        && Directory.EnumerateFiles(run.Attempt(attempt), "refused-*.md").Any(file => File.ReadAllBytes(file).AsSpan().SequenceEqual(bytes));

    /// <summary>Replies the operator set aside as `replies/&lt;attempt&gt;.refused-&lt;k&gt;.md` are kept beside the attempt.</summary>
    private static void CopyOperatorRefusals(string package, RunFolder run, string source, string attempt, string note)
    {
        var replies = Path.Combine(package, "replies");
        if (!Directory.Exists(replies))
        {
            return;
        }

        foreach (var file in Directory.EnumerateFiles(replies, source + ".refused-*.md").Where(file => OperatorRefused().IsMatch(file)).Order(StringComparer.Ordinal))
        {
            var bytes = File.ReadAllBytes(file);
            if (AlreadyRefused(run, attempt, bytes))
            {
                continue;
            }

            var number = run.NextRefused(attempt);
            Text.WriteBytes(Path.Combine(run.Attempt(attempt), $"refused-{number}.md"), bytes);
            Text.Write(Path.Combine(run.Attempt(attempt), $"refused-{number}.txt"),
                "Set aside by the operator as an attempt that broke a rule." + (note.Length > 0 ? " Note of the row: " + note : string.Empty) + "\n");
        }
    }

    /// <summary>The filled form of the package becomes an entry of `sites` in the manifest of the run.</summary>
    private static void RecordSite(RunFolder run, string package, string site, string packageId, string date, string? producer, JsonObject? settings, TextWriter output)
    {
        var manifest = run.ReadManifest();
        if (manifest["sites"] is not JsonArray sites)
        {
            manifest["sites"] = sites = [];
        }

        var environmentFile = Path.Combine(package, "environment.json");
        var entry = new JsonObject
        {
            ["site"] = site,
            ["package"] = packageId.Length > 0 ? packageId : null,
            ["imported"] = date,
            ["environment"] = File.Exists(environmentFile) ? Text.ReadJsonObject(environmentFile) : null,
        };

        // An open package of the API brings back the settings its requests were made with.
        if (settings is not null)
        {
            entry["settings"] = settings.DeepClone();
        }

        var known = sites.OfType<JsonObject>().FirstOrDefault(candidate => candidate["site"]?.ToString() == site && (candidate["package"]?.ToString() ?? string.Empty) == packageId);
        if (known is not null)
        {
            sites[sites.IndexOf(known)] = entry;
        }
        else
        {
            sites.Add(entry);
        }

        // The operator states the training cutoff of the model the frontend or the client named, where its vendor states one.
        if (producer is { Length: > 0 } && entry["environment"]?["trainingCutoff"]?.ToString() is { Length: > 0 } cutoff)
        {
            if (!ProducerFile.IsCutoff(cutoff))
            {
                output.WriteLine($"environment.json: the training cutoff '{cutoff}' is no month (2026-06) or day (2026-06-30). Not recorded.");
            }
            else
            {
                if (manifest["trainingCutoffs"] is not JsonObject cutoffs)
                {
                    manifest["trainingCutoffs"] = cutoffs = [];
                }

                if (cutoffs[producer]?.ToString() is { Length: > 0 } recorded && recorded != cutoff)
                {
                    output.WriteLine($"environment.json: the training cutoff {cutoff} differs from the {recorded} run.json records for {producer}. The recorded one is kept.");
                }
                else
                {
                    cutoffs[producer] = cutoff;
                }
            }
        }

        run.WriteManifest(manifest);
    }
}
