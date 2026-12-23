using System.Text.Json.Nodes;
using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

/// <summary>
/// What a producer file says beyond its channel: the longest prompt it takes (`maxPromptCharacters`),
/// and the training cutoff of its model, which the summary splits correctness by. And the channel a
/// package import takes from the producer.
/// </summary>
public class CutoffAndLimitTests
{
    private static void WriteProducer(Workspace workspace, string key, string fields) =>
        File.WriteAllText(workspace.PathOf("producers", key + ".json"),
            $$"""{ "key": "{{key}}", "kind": "model", "channel": "local", "protocol": "openai", "url": "http://localhost:8080/v1", "model": "example-local"{{fields}} }""");

    [Fact]
    public void AProducerGetsNoRowOfACellWhosePromptIsLongerThanItTakes()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run(producers: "model-a", attempts: 1));
        var lengths = run.Cells().ToDictionary(cell => cell.Id, cell => (long)Text.Read(run.Prompt(cell.Id)).Length);
        var bound = lengths.Values.Min();
        var longer = lengths.Where(pair => pair.Value > bound).Select(pair => pair.Key).Order(StringComparer.Ordinal).ToList();
        Assert.NotEmpty(longer);
        WriteProducer(workspace, "model-c", $$""", "maxPromptCharacters": {{bound}}""");

        // Added to a run that exists: the cells beyond the bound get no row, are listed, and a line says so.
        Assert.Equal(0, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-c"));
        Assert.Contains($"model-c: no rows for {longer.Count} cells whose prompt is longer than its maxPromptCharacters {bound}.", workspace.Out.ToString());
        var own = run.ReadLedger().Rows.Where(row => row["producer"] == "model-c").Select(row => row["cell"]).ToList();
        Assert.Equal(lengths.Count - longer.Count, own.Count);
        Assert.DoesNotContain(own, longer.Contains);
        var excluded = run.ReadManifest()["excludedCells"]!["model-c"]!;
        Assert.Equal(bound, excluded["maxPromptCharacters"]!.GetValue<long>());
        Assert.Equal(longer, excluded["cells"]!.AsArray().Select(node => node!.ToString()).Order(StringComparer.Ordinal));

        // The same rule in `run init`, and the summary names the exclusion.
        var folder = workspace.PathOf("runs", "limited");
        Assert.Equal(0, workspace.Exp("run", "init", folder, "--cells", workspace.PathOf("cells.tsv"), "--producers", "model-a,model-c", "--attempts", "1", "--protocol", "test", "--as-rehearsal"));
        Assert.Contains($"model-c: no rows for {longer.Count} cells", workspace.Out.ToString());
        Assert.Equal(0, workspace.Exp("summary", folder));
        Assert.Contains($"| Cells a producer could not take | `model-c` {longer.Count} cells with a prompt longer than {bound} characters |", File.ReadAllText(Path.Combine(folder, "summary.md")));

        WriteProducer(workspace, "model-d", """, "maxPromptCharacters": 0""");
        Assert.Equal(2, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-d"));
        Assert.Contains("\"maxPromptCharacters\" is a whole number above 0", workspace.Error.ToString());
    }

    [Fact]
    public void TheSummarySplitsCorrectnessByTheTrainingCutoffOfTheModel()
    {
        using var workspace = new Workspace();

        // The fixture's inputs were first public on 2026-12-08 (shop) and 2026-01-15 (vendor).
        WriteProducer(workspace, "model-c", """, "trainingCutoff": "2026-06" """);
        WriteProducer(workspace, "model-d", """, "trainingCutoff": "June 2026" """);
        var cellsFile = workspace.PathOf("cells.tsv");
        Assert.Equal(0, workspace.Exp("sample", "--inputs", workspace.PathOf("inputs"), "--populations", "matrix,external", "--targets", "all",
            "--variants", "schema", "--quota", "1", "--seed", "20261208", "--out", cellsFile));
        Assert.Equal(2, workspace.Exp("run", "init", workspace.PathOf("runs", "bad"), "--cells", cellsFile, "--producers", "model-d", "--attempts", "1", "--protocol", "test", "--as-rehearsal"));
        Assert.Contains("not a month (2026-06) or a day (2026-06-30)", workspace.Error.ToString());

        var folder = workspace.PathOf("runs", "cutoff");
        Assert.Equal(0, workspace.Exp("run", "init", folder, "--cells", cellsFile, "--producers", "model-a,model-c", "--attempts", "1", "--protocol", "test", "--as-rehearsal"));
        var run = new RunFolder(folder);
        var cutoffs = run.ReadManifest()["trainingCutoffs"]!.AsObject();
        Assert.Null(cutoffs["model-a"]);
        Assert.Equal("2026-06", cutoffs["model-c"]!.ToString());

        // Every attempt judged: the cells of the shop agree on every item, those of the vendor on none.
        Directory.CreateDirectory(run.Verdicts);
        var cells = run.Cells().ToDictionary(cell => cell.Id, StringComparer.Ordinal);
        foreach (var row in run.ReadLedger().Rows)
        {
            var cell = cells[row["cell"]];
            var shop = cell.Input.StartsWith("shop/", StringComparison.Ordinal);
            var items = shop ? new[] { "FindCheapProducts", "CountProducts" } : ["FirstProducts"];
            foreach (var normalized in new[] { false, true })
            {
                File.WriteAllText(run.Verdict(row["attempt"], normalized), new JsonObject
                {
                    ["attempt"] = row["attempt"], ["cell"] = cell.Id, ["input"] = cell.Input, ["target"] = cell.Target, ["normalized"] = normalized,
                    ["files"] = new JsonArray(), ["reached"] = 3, ["verdict"] = "ran", ["errors"] = new JsonArray(), ["notes"] = new JsonArray(), ["repairs"] = new JsonArray(),
                    ["items"] = new JsonArray([.. items.Select(item => (JsonNode)new JsonObject { ["name"] = item, ["status"] = shop ? "agrees" : "differs" })]),
                }.ToJsonString());
            }
        }

        Items.Rewrite(run, _ => null);
        Assert.Equal(0, workspace.Exp("summary", folder));
        var summary = File.ReadAllText(run.SummaryFile);
        Assert.Contains("### Correctness by the training cutoff", summary);
        Assert.Contains("| `model-a` | not stated | | | | |", summary);

        // Matrix holds the shop, after the cutoff; external the vendor, public by it.
        var matrix = summary[summary.IndexOf("## Population `matrix`", StringComparison.Ordinal)..];
        matrix = matrix[..matrix.IndexOf("### Paired", StringComparison.Ordinal)];
        var matrixCells = cells.Values.Count(cell => cell.Population == "matrix");
        Assert.Contains($"| `model-c` | 2026-06 | 0 | 0/0 | {matrixCells} | {matrixCells * 2}/{matrixCells * 2} (100.0 %) | 0 |", matrix);
        var external = summary[summary.IndexOf("## Population `external`", StringComparison.Ordinal)..];
        var externalCells = cells.Values.Count(cell => cell.Population == "external");
        Assert.Contains($"| `model-c` | 2026-06 | {externalCells} | 0/{externalCells} (0.0 %) | 0 | 0/0 | 0 |", external);

        Assert.True(ProducerFile.PublicByCutoff("2026-06-30", "2026-06"));
        Assert.False(ProducerFile.PublicByCutoff("2026-07-01", "2026-06"));
        Assert.True(ProducerFile.PublicByCutoff("2026-06-15", "2026-06-15"));
        Assert.False(ProducerFile.PublicByCutoff("2026-06-16", "2026-06-15"));
    }

    [Fact]
    public void AnImportTakesTheChannelOfTheProducerAndTheCutoffTheOperatorStates()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run(producers: "model-a", attempts: 1));
        var packages = workspace.PathOf("out");
        Assert.Equal(0, workspace.Exp("package", "build", run.Folder, "--producer", "model-a", "--out", packages));
        var package = Directory.GetDirectories(packages).Single();
        var environment = Text.ReadJsonObject(Path.Combine(package, "environment.json"));
        Assert.True(environment.ContainsKey("trainingCutoff"));
        environment["trainingCutoff"] = "2025-10";
        File.WriteAllText(Path.Combine(package, "environment.json"), environment.ToJsonString());

        const string Reply = "FILE: A.cs | CSharpEntity\n```csharp\nclass A { }\n```\nREPORT:\n```json\n{ \"model\": \"m\", \"toolsUsed\": [], \"sourcesConsulted\": [], \"contextUsed\": [], \"assumptions\": [] }\n```\n";
        var ledger = Tsv.Read(Path.Combine(package, "attempts.tsv"));
        var (wrong, empty) = (ledger.Rows[0], ledger.Rows[1]);
        (wrong["channel"], empty["channel"]) = ("api", string.Empty);
        ledger.Write(Path.Combine(package, "attempts.tsv"));
        File.WriteAllText(Path.Combine(package, "replies", wrong["attempt"] + ".md"), Reply);
        File.WriteAllText(Path.Combine(package, "replies", empty["attempt"] + ".md"), Reply);

        // A row that names another channel than its producer's is refused; a row that names none gets the producer's.
        Assert.Equal(1, workspace.Exp("package", "import", package, run.Folder, "--site", "elsewhere"));
        Assert.Contains($"{wrong["attempt"]}: the returned row names the channel api, its producer's is web. The reply is refused and not imported.", workspace.Out.ToString());
        var rows = run.ReadLedger().Rows;
        Assert.Equal(string.Empty, rows.Single(row => row["attempt"] == wrong["attempt"])["status"]);
        var imported = rows.Single(row => row["attempt"] == empty["attempt"]);
        Assert.Equal(("ok", "web"), (imported["status"], imported["channel"]));

        // The training cutoff the operator stated for the model the frontend named goes into the manifest.
        Assert.Equal("2025-10", run.ReadManifest()["trainingCutoffs"]!["model-a"]!.ToString());
    }
}
