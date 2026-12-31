using System.IO.Compression;
using System.Text.Json.Nodes;
using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

public class PackageTests
{
    private const string Good = """
        FILE: Product.cs | CSharpEntity
        ```csharp
        namespace Shop;
        public class Product { public int ProductId { get; set; } }
        ```

        REPORT:
        ```json
        { "model": "example-model", "toolsUsed": [], "sourcesConsulted": [], "contextUsed": [], "assumptions": ["Price is a decimal."] }
        ```
        """;

    private static string Build(Workspace workspace, string run, string producer = "model-a", bool zip = false)
    {
        var args = new List<string> { "package", "build", run, "--producer", producer, "--out", workspace.PathOf("out") };
        if (zip)
        {
            args.Add("--zip");
        }

        Assert.Equal(0, workspace.Exp([.. args]));
        var id = workspace.Out.ToString().Split(':')[0];
        return workspace.PathOf("out", id);
    }

    private static List<string> FilesOf(string folder) =>
        [.. Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Select(file => Path.GetRelativePath(folder, file).Replace('\\', '/')).Order(StringComparer.Ordinal)];

    [Fact]
    public void PackageHoldsPromptsLedgerAndNoticesAndNothingElseOfTheInputs()
    {
        using var workspace = new Workspace();
        var run = workspace.Run();
        var package = Build(workspace, run, zip: true);
        var id = Path.GetFileName(package)["package-".Length..];
        Assert.Matches("^p[0-9a-f]{10}$", id);

        Assert.Equal(
            new[]
            {
                "NOTICES/c2d64d2d92f/LICENSE.txt", "NOTICES/c2d64d2d92f/NOTICE.md", "README.md", "attempts.tsv", "environment.json", "package.json",
                "prompts/c2d64d2d92f.md", "prompts/c69c01ce6e6.md", "prompts/c8dca64efe7.md", "prompts/c8f1a02c461.md", "prompts/c97f42598a3.md",
                "prompts/c9b5e9df39d.md", "prompts/cb3bafca634.md", "prompts/cc0bfd05ff7.md",
            },
            FilesOf(package));
        Assert.True(Directory.Exists(Path.Combine(package, "replies")));
        Assert.Empty(Directory.EnumerateFileSystemEntries(Path.Combine(package, "replies")));

        // No name of an input, a population or a stratum, no reference, no fixture row, no name of the run.
        var forbidden = new[]
        {
            "Filtering-Dapper", "Paging-Hibernate", "shop/", "vendor/", "matrix", "external", "query category", "project excerpt", "stratum",
            "INSERT INTO", "COUNT(*)", "TOP (@count)", "reference/", "fixture", "2026-12-08-test", "unverified", "source-run", "canonical",
        };
        foreach (var file in Directory.EnumerateFiles(package, "*", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);
            Assert.All(forbidden, name => Assert.False(text.Contains(name, StringComparison.OrdinalIgnoreCase), $"{Path.GetFileName(file)} holds '{name}'."));
            Assert.DoesNotContain(workspace.Root, text);
        }

        // The prompts are the prompts of the run, byte for byte, under their hashes.
        var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(package, "package.json")))!;
        Assert.Equal((id, "test", Workspace.Date, "model-a", 16),
            (manifest["package"]!.ToString(), manifest["protocol"]!.ToString(), manifest["date"]!.ToString(), manifest["producer"]!.ToString(), manifest["attempts"]!.GetValue<int>()));
        Assert.Equal(8, manifest["prompts"]!.AsArray().Count);
        foreach (var prompt in manifest["prompts"]!.AsArray())
        {
            var bytes = File.ReadAllBytes(Path.Combine(package, "prompts", prompt!["file"]!.ToString()));
            Assert.Equal(prompt["sha256"]!.ToString(), Text.Sha256(bytes));
            Assert.Equal(File.ReadAllBytes(Path.Combine(run, "prompts", prompt["file"]!.ToString())), bytes);
        }

        Assert.Equal("example-model", manifest["settings"]!["model"]!.ToString());

        var ledger = Tsv.Read(Path.Combine(package, "attempts.tsv"));
        Assert.Equal(16, ledger.Rows.Count);
        Assert.All(ledger.Rows, row =>
        {
            Assert.Equal("model-a", row["producer"]);
            Assert.Equal($"{row["cell"]}-model-a-{row["n"]}", row["attempt"]);
            Assert.Equal(row["cell"] + ".md", row["prompt"]);
            Assert.Equal(64, row["promptSha256"].Length);
            Assert.All(Ledger.OperatorSide.Append("site").Append("status"), column => Assert.Equal(string.Empty, row[column]));
        });

        var readme = File.ReadAllText(Path.Combine(package, "README.md"));
        Assert.Contains($"# Attempt package {id}", readme);
        Assert.Contains("make 16 attempts over 8 prompts", readme);
        Assert.Contains("No follow-up message", readme);
        Assert.DoesNotContain("{{", readme);

        // The archive holds the same files under the name of the package, and the empty folder of the replies.
        using (var zip = ZipFile.OpenRead(package + ".zip"))
        {
            var names = zip.Entries.Select(entry => entry.FullName).ToList();
            Assert.Contains($"package-{id}/replies/", names);
            Assert.Equal(FilesOf(package).Select(file => $"package-{id}/{file}"), names.Where(name => !name.EndsWith('/')).Order(StringComparer.Ordinal));
        }

        // The package is recorded, with its hashes and an empty recipient.
        var record = JsonNode.Parse(File.ReadAllText(workspace.PathOf("packages", id + ".json")))!;
        Assert.Equal((id, "2026-12-08-test", "model-a", 16, string.Empty),
            (record["id"]!.ToString(), record["run"]!.ToString(), record["producer"]!.ToString(), record["attempts"]!.GetValue<int>(), record["recipient"]!.ToString()));
        Assert.Equal(8, record["prompts"]!.AsObject().Count);
        Assert.Equal(Text.Sha256(File.ReadAllBytes(package + ".zip")), record["archive"]!["sha256"]!.ToString());

        // A package that may hold replies is not overwritten.
        Assert.Equal(2, workspace.Exp("package", "build", run, "--producer", "model-a", "--out", workspace.PathOf("out")));
    }

    /// <summary>The leak check reads the built package, not only the prompts: a forbidden name in a notice stops the build.</summary>
    [Fact]
    public void PackageWithAForbiddenNameIsNotBuilt()
    {
        using var workspace = new Workspace();
        var run = workspace.Run();
        File.AppendAllText(workspace.PathOf("inputs", "vendor", "Paging-Hibernate", "NOTICE.md"), "Taken over by ORMorpher.\n");
        Assert.Equal(2, workspace.Exp("package", "build", run, "--producer", "model-a", "--out", workspace.PathOf("out")));
        Assert.Contains("the forbidden name 'ORMorpher' in NOTICES/c2d64d2d92f/NOTICE.md", workspace.Error.ToString());
        Assert.Empty(Directory.GetDirectories(workspace.PathOf("out")));
        Assert.False(Directory.Exists(workspace.PathOf("packages")));
    }

    [Fact]
    public void ImportSetsStatusMergesColumnsAndRecordsTheSite()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run());
        var package = Build(workspace, run.Folder);
        var ledger = Tsv.Read(Path.Combine(package, "attempts.tsv"));
        Tsv.Row Row(string attempt) => ledger.Rows.Single(row => row["attempt"] == attempt);
        void Reply(string attempt, string text, string seconds = "12,5")
        {
            File.WriteAllText(Path.Combine(package, "replies", attempt + ".md"), text.Replace("\n", "\r\n"));
            var row = Row(attempt);
            (row["model"], row["version"], row["channel"], row["frontend"], row["startedUtc"], row["seconds"], row["note"]) =
                ("example-model", "2026-01-01", "web", "example chat 1.0", "2026-12-08T10:00:00Z", seconds, string.Empty);
        }

        Reply("c8dca64efe7-model-a-1", Good);
        Reply("c8dca64efe7-model-a-2", "FILE: Product.cs | CSharpEntity\n```csharp\nnamespace Shop;\npublic class Product {");
        Reply("cc0bfd05ff7-model-a-1", "FILE: Product.cs | CSharpEntity\n```csharp\nnamespace Shop;\n```\n");
        Reply("cc0bfd05ff7-model-a-2", Good.Replace("\"toolsUsed\": []", "\"toolsUsed\": [\"web search\"]"));
        var searched = Row("cc0bfd05ff7-model-a-2");
        (searched["tokensIn"], searched["tokensOut"], searched["costUsd"], searched["costBasis"]) = ("1200", "300", "0,015", "list price");
        Reply("c69c01ce6e6-model-a-1", Good.Replace("namespace Shop;", "namespace Shop; // as ORMorpher writes it"));
        Row("c69c01ce6e6-model-a-2")["status"] = "failed";
        Row("c69c01ce6e6-model-a-2")["note"] = "the frontend gave an error";
        Reply("c9b5e9df39d-model-a-1", Good);
        File.AppendAllText(Path.Combine(package, "prompts", "c9b5e9df39d.md"), "Please answer briefly.\n");
        File.WriteAllText(Path.Combine(package, "replies", "c8dca64efe7-model-a-1.refused-1.md"), "An answer after a follow-up message.");
        ledger.Write(Path.Combine(package, "attempts.tsv"));
        File.WriteAllText(Path.Combine(package, "environment.json"), """{ "machine": "a laptop", "operatingSystem": "an OS", "client": "example chat", "clientVersion": "1.0", "account": "free", "network": "home", "dates": ["2026-12-08"] }""");

        // One reply belongs to a changed prompt: it is refused, the rest is imported, and the exit code says so.
        Assert.Equal(1, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b"));
        Assert.Contains("c9b5e9df39d-model-a-1: the returned prompt file differs from the hash of the run. The reply is refused and not imported.", workspace.Out.ToString());
        Assert.Contains("1 failed, 9 not made, 1 ok, 2 refused, 2 truncated, 1 not imported.", workspace.Out.ToString());

        var imported = run.ReadLedger();
        Tsv.Row Imported(string attempt) => imported.Rows.Single(row => row["attempt"] == attempt);
        var ok = Imported("c8dca64efe7-model-a-1");
        Assert.Equal(("ok", "site-b", "example-model", "web", "12.5", "unverified context"), (ok["status"], ok["site"], ok["model"], ok["channel"], ok["seconds"], ok["note"]));
        Assert.Equal(File.ReadAllBytes(Path.Combine(package, "replies", "c8dca64efe7-model-a-1.md")), File.ReadAllBytes(run.Reply("c8dca64efe7-model-a-1")));
        Assert.Equal("An answer after a follow-up message.", File.ReadAllText(Path.Combine(run.Attempt("c8dca64efe7-model-a-1"), "refused-1.md")));
        Assert.Contains("Set aside by the operator", File.ReadAllText(Path.Combine(run.Attempt("c8dca64efe7-model-a-1"), "refused-1.txt")));

        Assert.Equal("truncated", Imported("c8dca64efe7-model-a-2")["status"]);
        Assert.True(File.Exists(run.Reply("c8dca64efe7-model-a-2")));
        Assert.Equal("truncated", Imported("cc0bfd05ff7-model-a-1")["status"]);

        foreach (var (attempt, reason) in new[] { ("cc0bfd05ff7-model-a-2", "The report lists tools used: web search"), ("c69c01ce6e6-model-a-1", "The reply holds the forbidden name 'ORMorpher'.") })
        {
            Assert.Equal("refused", Imported(attempt)["status"]);
            Assert.False(File.Exists(run.Reply(attempt)));
            Assert.True(File.Exists(Path.Combine(run.Attempt(attempt), "refused-1.md")));
            Assert.Equal(reason + "\n", File.ReadAllText(Path.Combine(run.Attempt(attempt), "refused-1.txt")));
        }

        var failed = Imported("c69c01ce6e6-model-a-2");
        // model-a is of the protocol manual: whatever its channel, nothing captured what reached the model.
        Assert.Equal(("failed", "site-b", "the frontend gave an error; unverified context"), (failed["status"], failed["site"], failed["note"]));
        Assert.Equal((string.Empty, string.Empty), (Imported("c9b5e9df39d-model-a-1")["status"], Imported("c9b5e9df39d-model-a-1")["site"]));
        Assert.False(Directory.Exists(run.Attempt("c9b5e9df39d-model-a-1")));
        Assert.All(imported.Rows.Where(row => row["producer"] == "model-b"), row => Assert.Equal(string.Empty, row["status"]));

        var site = Assert.Single(run.ReadManifest()["sites"]!.AsArray())!;
        Assert.Equal(("site-b", Path.GetFileName(package)["package-".Length..], Workspace.Date, "a laptop"),
            (site["site"]!.ToString(), site["package"]!.ToString(), site["imported"]!.ToString(), site["environment"]!["machine"]!.ToString()));

        // A second import of the same package changes nothing.
        var before = File.ReadAllText(run.LedgerFile);
        Assert.Equal(1, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b"));
        Assert.Contains("6 already imported", workspace.Out.ToString());
        Assert.Equal(before, File.ReadAllText(run.LedgerFile));
        Assert.Single(run.ReadManifest()["sites"]!.AsArray());
        Assert.False(File.Exists(Path.Combine(run.Attempt("cc0bfd05ff7-model-a-2"), "refused-2.md")));

        // A refused attempt is made again by the next package. What its first request cost stays in the row, at the head of the note.
        var second = Build(workspace, run.Folder);
        Assert.NotEqual(package, second);
        var again = Tsv.Read(Path.Combine(second, "attempts.tsv"));
        Assert.Equal(9 + 1 + 2, again.Rows.Count);
        Assert.Contains(again.Rows, row => row["attempt"] == "cc0bfd05ff7-model-a-2");
        Assert.DoesNotContain(again.Rows, row => row["attempt"] == "c8dca64efe7-model-a-1");
        File.WriteAllText(Path.Combine(second, "replies", "cc0bfd05ff7-model-a-2.md"), Good);
        var repeated = again.Rows.Single(row => row["attempt"] == "cc0bfd05ff7-model-a-2");
        (repeated["channel"], repeated["seconds"], repeated["costUsd"], repeated["costBasis"]) = ("web", "3.5", "0.02", "list price");
        again.Write(Path.Combine(second, "attempts.tsv"));
        var archive = workspace.PathOf("returned.zip");
        ZipFile.CreateFromDirectory(second, archive, CompressionLevel.Optimal, includeBaseDirectory: true);
        Assert.Equal(0, workspace.Exp("package", "import", archive, run.Folder, "--site", "site-c"));

        imported = run.ReadLedger();
        var now = Imported("cc0bfd05ff7-model-a-2");
        Assert.Equal(("ok", "site-c", "web", "3.5", "0.02"), (now["status"], now["site"], now["channel"], now["seconds"], now["costUsd"]));
        Assert.Equal((string.Empty, "earlier requests: 0 failed, 1 refused, 0 interrupted, tokensIn 1200, tokensOut 300, costUsd 0.015; unverified context"), (now["tokensIn"], now["note"]));
        Assert.Equal(32, imported.Rows.Count);
        Assert.True(File.Exists(run.Reply("cc0bfd05ff7-model-a-2")));
        Assert.True(File.Exists(Path.Combine(run.Attempt("cc0bfd05ff7-model-a-2"), "refused-1.md")));
        Assert.Equal(2, run.ReadManifest()["sites"]!.AsArray().Count);
    }

    private static List<string> SchemaCells(RunFolder run) =>
        [.. run.Cells().Where(cell => cell.Variant == "schema").Select(cell => cell.Id).Order(StringComparer.Ordinal)];

    private static string BuildOpen(Workspace workspace, string run, params string[] options)
    {
        Assert.Equal(0, workspace.Exp(["package", "build", run, "--variants", "schema", "--out", workspace.PathOf("out"), .. options]));
        return workspace.PathOf("out", workspace.Out.ToString().Split(':')[0]);
    }

    /// <summary>An open package names no model: a person brings one, and the import names the producer of the run the replies belong to.</summary>
    [Fact]
    public void OpenPackageMadeByHandNamesNoProducerAndComesBackUnderOne()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run());
        var cells = SchemaCells(run);
        Assert.Equal(4, cells.Count);
        var package = BuildOpen(workspace, run.Folder, "--open", "manual");
        var id = Path.GetFileName(package)["package-".Length..^"-manual".Length];
        Assert.Matches("^p[0-9a-f]{10}$", id);

        Assert.Equal(
            new[] { "README.md", "attempts.tsv", "environment.json", "package.json" }.Concat(cells.Select(cell => $"prompts/{cell}.md")),
            FilesOf(package).Where(file => !file.StartsWith("NOTICES/", StringComparison.Ordinal)));
        Assert.Empty(Directory.EnumerateFileSystemEntries(Path.Combine(package, "replies")));

        var hashes = run.ReadLedger().Rows.GroupBy(row => row["cell"]).ToDictionary(group => group.Key, group => group.First()["promptSha256"]);
        var ledger = Tsv.Read(Path.Combine(package, "attempts.tsv"));
        Assert.Equal(cells, ledger.Rows.Select(row => row["attempt"]).Order(StringComparer.Ordinal));
        Assert.All(ledger.Rows, row =>
        {
            Assert.Equal((row["cell"], row["cell"] + ".md", "1", "model", hashes[row["cell"]]), (row["attempt"], row["prompt"], row["n"], row["producer"], row["promptSha256"]));
            Assert.Equal(row["promptSha256"], Text.Sha256(File.ReadAllBytes(Path.Combine(package, "prompts", row["prompt"]))));
        });

        var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(package, "package.json")))!;
        // The channel is that of the way the attempts are made: the package names none.
        Assert.Equal(("manual", (JsonNode?)null, 4, (JsonNode?)null, "manual"),
            (manifest["open"]!.ToString(), manifest["producer"], manifest["attempts"]!.GetValue<int>(), manifest["settings"]!["channel"], manifest["settings"]!["protocol"]!.ToString()));
        Assert.Equal(
            new[] { "way", "model", "effort", "client", "command", "account", "dates", "trainingCutoff", "operator", "notes" },
            JsonNode.Parse(File.ReadAllText(Path.Combine(package, "environment.json")))!.AsObject().Select(field => field.Key));
        var readme = File.ReadAllText(Path.Combine(package, "README.md"));
        Assert.Contains("# Attempts with a model you bring", readme);
        Assert.Contains("replies/` has 4 files", readme);
        Assert.Contains("holds 4 prompts", readme);
        Assert.DoesNotContain("{{", readme);
        var record = JsonNode.Parse(File.ReadAllText(workspace.PathOf("packages", id + ".json")))!;
        Assert.Equal(("manual", (JsonNode?)null, 4), (record["open"]!.ToString(), record["producer"], record["attempts"]!.GetValue<int>()));

        // A derived prompt belongs to one attempt of one producer, and an open package names none.
        Assert.Equal(2, workspace.Exp("package", "build", run.Folder, "--open", "manual", "--variants", "repair", "--out", workspace.PathOf("out")));
        Assert.Equal(2, workspace.Exp("package", "build", run.Folder, "--open", "manual", "--producer", "model-a", "--out", workspace.PathOf("out")));

        // The operator saves replies under the names of the prompts and fills one form.
        File.WriteAllText(Path.Combine(package, "replies", cells[0] + ".md"), Good);
        File.WriteAllText(Path.Combine(package, "replies", cells[1] + ".md"), "FILE: Product.cs | CSharpEntity\n```csharp\nnamespace Shop;\npublic class Product {");
        var before = File.ReadAllText(run.LedgerFile);
        Assert.Equal(2, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b"));
        Assert.Contains("The package is open", workspace.Error.ToString());
        Assert.Equal(2, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b", "--producer", "model-b"));
        Assert.Contains("The package was made by hand: the producer 'model-b' is of the protocol openai, not manual.", workspace.Error.ToString());
        Assert.Equal(2, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b", "--producer", "model-a"));
        Assert.Contains("environment.json names no model", workspace.Error.ToString());
        // The way the form names is the channel of the producer: model-a is a chat.
        File.WriteAllText(Path.Combine(package, "environment.json"), """{ "way": "client", "model": "Example Chat 5 Thinking", "client": "chat.example", "dates": ["2026-12-09"] }""");
        Assert.Equal(2, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b", "--producer", "model-a"));
        Assert.Contains("environment.json names the way client, the producer 'model-a' is of the channel web.", workspace.Error.ToString());
        Assert.Equal(before, File.ReadAllText(run.LedgerFile));

        File.WriteAllText(Path.Combine(package, "environment.json"), """{ "way": "chat", "model": "Example Chat 5 Thinking", "effort": "", "client": "chat.example", "command": "", "account": "free", "dates": ["2026-12-09"], "trainingCutoff": "2026-06", "operator": "person", "notes": "" }""");
        Assert.Equal(0, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b", "--producer", "model-a"));
        Assert.Contains("2 not made, 1 ok, 1 truncated.", workspace.Out.ToString());

        var imported = run.ReadLedger();
        var ok = imported.Rows.Single(row => row["attempt"] == cells[0] + "-model-a-1");
        Assert.Equal(("ok", "site-b", "Example Chat 5 Thinking", "2026-12-09", "web", "chat.example", "unverified context"),
            (ok["status"], ok["site"], ok["model"], ok["version"], ok["channel"], ok["frontend"], ok["note"]));
        Assert.Equal(File.ReadAllBytes(Path.Combine(package, "replies", cells[0] + ".md")), File.ReadAllBytes(run.Reply(cells[0] + "-model-a-1")));
        Assert.Equal("truncated", imported.Rows.Single(row => row["attempt"] == cells[1] + "-model-a-1")["status"]);
        Assert.All(imported.Rows.Where(row => row["n"] == "2" || row["producer"] == "model-b"), row => Assert.Equal(string.Empty, row["status"]));

        var site = Assert.Single(run.ReadManifest()["sites"]!.AsArray())!;
        Assert.Equal(("site-b", id, "chat.example"), (site["site"]!.ToString(), site["package"]!.ToString(), site["environment"]!["client"]!.ToString()));
        Assert.Equal("2026-06", run.ReadManifest()["trainingCutoffs"]!["model-a"]!.ToString());

        // The same folder filled with a command-line client comes back under a producer of that client, in its channel, with the values the client printed.
        File.WriteAllText(workspace.PathOf("producers", "model-c.json"), """{ "key": "model-c", "kind": "model", "channel": "subscription", "protocol": "manual" }""");
        Assert.Equal(0, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-c", "--attempts", "1"));
        File.WriteAllText(Path.Combine(package, "environment.json"), """{ "way": "client", "model": "example-model-1", "effort": "xhigh", "client": "example-cli 1.2.3", "command": "example-cli run --no-tools < PROMPT > REPLY", "account": "Pro", "dates": ["2026-12-09"], "trainingCutoff": "", "operator": "agent: example-model-1", "notes": "" }""");
        var filled = Tsv.Read(Path.Combine(package, "attempts.tsv"));
        var measured = filled.Rows.Single(row => row["attempt"] == cells[0]);
        (measured["startedUtc"], measured["seconds"], measured["tokensIn"], measured["tokensOut"]) = ("2026-12-09T10:00:00Z", "83,5", "1200", "3400");
        filled.Write(Path.Combine(package, "attempts.tsv"));
        Assert.Equal(0, workspace.Exp("package", "import", package, run.Folder, "--site", "site-c", "--producer", "model-c"));
        var byHand = run.ReadLedger().Rows.Single(row => row["attempt"] == cells[0] + "-model-c-1");
        Assert.Equal(("ok", "site-c", "subscription", "example-model-1", "example-cli 1.2.3", "83.5", "1200", "3400", "effort xhigh; unverified context"),
            (byHand["status"], byHand["site"], byHand["channel"], byHand["model"], byHand["frontend"], byHand["seconds"], byHand["tokensIn"], byHand["tokensOut"], byHand["note"]));
        Assert.Equal("example-cli run --no-tools < PROMPT > REPLY", run.ReadManifest()["sites"]!.AsArray().Single(site => site!["site"]!.ToString() == "site-c")!["environment"]!["command"]!.ToString());

        // A package built for a producer takes no other.
        var closed = Build(workspace, run.Folder);
        Assert.Equal(2, workspace.Exp("package", "import", closed, run.Folder, "--site", "site-b", "--producer", "model-a"));
    }

    /// <summary>The open package of the API is a folder the driver works in, with the driver in it. What the driver wrote is taken as it stands.</summary>
    [Fact]
    public void OpenPackageOfTheApiCarriesTheDriverAndItsRowsComeBackAsWritten()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run());
        var cells = SchemaCells(run);
        var published = workspace.PathOf("published");
        foreach (var (system, name) in new[] { ("win-x64", "attempt.exe"), ("linux-x64", "attempt") })
        {
            Directory.CreateDirectory(Path.Combine(published, system));
            // The program is no text of the package: a name the leak check looks for does not stop the build.
            File.WriteAllText(Path.Combine(published, system, name), $"the program for {system}, with the protocol orm-convertor-http");
        }

        Assert.Equal(2, workspace.Exp("package", "build", run.Folder, "--open", "api", "--variants", "schema", "--out", workspace.PathOf("out")));
        Assert.Equal(2, workspace.Exp("package", "build", run.Folder, "--open", "api", "--variants", "schema", "--driver", workspace.PathOf("nothing"), "--out", workspace.PathOf("out")));
        var package = BuildOpen(workspace, run.Folder, "--open", "api", "--driver", published);
        Assert.EndsWith("-api", package);

        Assert.Equal(
            new[] { "README.md", "attempts.tsv", "bin/linux-x64/attempt", "bin/win-x64/attempt.exe", "model.json", "package.json" }
                .Concat(cells.Select(cell => $"prompts/{cell}.md")).Concat(["run.cmd", "run.json", "run.sh"]),
            FilesOf(package).Where(file => !file.StartsWith("NOTICES/", StringComparison.Ordinal)));
        Assert.False(Directory.Exists(Path.Combine(package, "replies")));

        var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(package, "package.json")))!;
        Assert.Equal("api", manifest["open"]!.ToString());
        Assert.Equal(new[] { "bin/linux-x64/attempt", "bin/win-x64/attempt.exe" }, manifest["driver"]!.AsArray().Select(driver => driver!["file"]!.ToString()));
        Assert.All(manifest["driver"]!.AsArray(), driver => Assert.Equal(driver!["sha256"]!.ToString(), Text.Sha256(File.ReadAllBytes(Path.Combine(package, driver["file"]!.ToString())))));

        // The folder is one the driver takes as the folder of a run, with the settings of the model beside it.
        var settings = JsonNode.Parse(File.ReadAllText(Path.Combine(package, "model.json")))!.AsObject();
        Assert.Equal(("model", "api", "openai", "API_KEY"), (settings["key"]!.ToString(), settings["channel"]!.ToString(), settings["protocol"]!.ToString(), settings["apiKeyVariable"]!.ToString()));
        Assert.True(JsonNode.Parse(File.ReadAllText(Path.Combine(package, "run.json")))!["seed"]!.GetValue<long>() > 0);
        Assert.Contains("--producer model --producers", File.ReadAllText(Path.Combine(package, "run.cmd")));
        Assert.Contains("\r\n", File.ReadAllText(Path.Combine(package, "run.cmd")));
        Assert.DoesNotContain("\r", File.ReadAllText(Path.Combine(package, "run.sh")));
        var readme = File.ReadAllText(Path.Combine(package, "README.md"));
        Assert.Contains("# Attempts over an API", readme);
        Assert.DoesNotContain("{{", readme);

        // What the driver leaves: a row and a folder per attempt.
        var ledger = Tsv.Read(Path.Combine(package, "attempts.tsv"));
        void Made(string cell, string status, string started, string note = "", string? reply = null)
        {
            var row = ledger.Rows.Single(candidate => candidate["attempt"] == cell);
            (row["model"], row["version"], row["channel"], row["frontend"], row["site"], row["startedUtc"], row["seconds"], row["tokensIn"], row["tokensOut"], row["status"], row["note"]) =
                ("example-local", "1", "api", "attempt 1.0.0", "outside", started, "3.5", "100", "50", status, note);
            if (reply is not null)
            {
                Directory.CreateDirectory(Path.Combine(package, "attempts", cell));
                File.WriteAllText(Path.Combine(package, "attempts", cell, "reply.md"), reply);
            }
        }

        // The driver read the stop reason of the channel: a reply without a report is ok where the channel says so.
        Made(cells[0], "ok", "2026-12-09T10:00:00.000Z", reply: "FILE: Product.cs | CSharpEntity\n```csharp\nnamespace Shop;\n```\n");
        Made(cells[1], "truncated", "2026-12-09T10:01:00.000Z", reply: Good);
        Made(cells[2], "failed", "2026-12-09T10:02:00.000Z", note: "cause: HTTP error before any output; 500");
        Made(cells[3], "refused", "2026-12-09T10:03:00.000Z", note: "a forbidden name");
        Directory.CreateDirectory(Path.Combine(package, "attempts", cells[3]));
        File.WriteAllText(Path.Combine(package, "attempts", cells[3], "refused-1.md"), "a reply with a name");
        File.WriteAllText(Path.Combine(package, "attempts", cells[3], "refused-1.txt"), "The reply holds a forbidden name.\n");
        ledger.Write(Path.Combine(package, "attempts.tsv"));

        // The settings that came back define the requests. The producer of the run has the same, or the rows are not its rows.
        void Settings(string model)
        {
            (settings["url"], settings["model"], settings["maxTokens"], settings["temperature"]) = ("http://localhost:8080/v1/", model, 4096, 0);
            settings.Remove("effort");
            File.WriteAllText(Path.Combine(package, "model.json"), settings.ToJsonString());
        }

        Settings("another-model");
        var before = File.ReadAllText(run.LedgerFile);
        Assert.Equal(2, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b", "--producer", "model-b"));
        Assert.Contains("model.json of the package defines another request than the settings of 'model-b' (model).", workspace.Error.ToString());
        Assert.Equal(before, File.ReadAllText(run.LedgerFile));

        Settings("example-local");
        Assert.Equal(0, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b", "--producer", "model-b"));
        Assert.Contains("1 failed, 1 ok, 1 refused, 1 truncated.", workspace.Out.ToString());

        var imported = run.ReadLedger();
        Tsv.Row Imported(int cell) => imported.Rows.Single(row => row["attempt"] == cells[cell] + "-model-b-1");
        Assert.Equal(("ok", "site-b", "example-local", "api", "attempt 1.0.0", "100", string.Empty), (Imported(0)["status"], Imported(0)["site"], Imported(0)["model"], Imported(0)["channel"], Imported(0)["frontend"], Imported(0)["tokensIn"], Imported(0)["note"]));
        Assert.Equal("truncated", Imported(1)["status"]);
        Assert.Equal(("failed", "cause: HTTP error before any output; 500"), (Imported(2)["status"], Imported(2)["note"]));
        Assert.Equal("refused", Imported(3)["status"]);
        Assert.True(File.Exists(run.Reply(cells[0] + "-model-b-1")));
        Assert.True(File.Exists(run.Reply(cells[1] + "-model-b-1")));
        Assert.False(Directory.Exists(run.Attempt(cells[2] + "-model-b-1")));
        Assert.Equal(new[] { "refused-1.md", "refused-1.txt" }, FilesOf(run.Attempt(cells[3] + "-model-b-1")));
        Assert.All(imported.Rows.Where(row => row["n"] == "2" || row["producer"] == "model-a"), row => Assert.Equal(string.Empty, row["status"]));

        var site = Assert.Single(run.ReadManifest()["sites"]!.AsArray())!;
        Assert.Equal(("site-b", "example-local", (JsonNode?)null), (site["site"]!.ToString(), site["settings"]!["model"]!.ToString(), site["environment"]));

        // A second import changes nothing. A failed request the driver made again at its site replaces the failed row.
        before = File.ReadAllText(run.LedgerFile);
        Assert.Equal(0, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b", "--producer", "model-b"));
        Assert.Contains("4 already imported.", workspace.Out.ToString());
        Assert.Equal(before, File.ReadAllText(run.LedgerFile));

        Made(cells[2], "ok", "2026-12-09T11:00:00.000Z", note: "earlier requests: 1 failed, 0 refused, 0 interrupted, tokensIn , tokensOut , costUsd , unknown 1", reply: Good);
        ledger.Write(Path.Combine(package, "attempts.tsv"));
        Assert.Equal(0, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b", "--producer", "model-b"));
        Assert.Contains("3 already imported, 1 ok.", workspace.Out.ToString());
        imported = run.ReadLedger();
        Assert.Equal(("ok", "earlier requests: 1 failed, 0 refused, 0 interrupted, tokensIn , tokensOut , costUsd , unknown 1"), (Imported(2)["status"], Imported(2)["note"]));

        // A row that says a reply exists, without one, is not taken.
        File.Delete(Path.Combine(package, "attempts", cells[1], "reply.md"));
        Assert.Equal(1, workspace.Exp("package", "import", package, run.Folder, "--site", "site-b", "--producer", "model-b"));
        Assert.Contains($"{cells[1]}: its row says truncated, and the package holds no attempts/{cells[1]}/reply.md. Not imported.", workspace.Out.ToString());
    }
}
