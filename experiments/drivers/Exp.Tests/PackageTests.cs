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
}
