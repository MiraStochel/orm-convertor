using System.Text.Json.Nodes;
using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

/// <summary>`exp run add-producer`: a producer joins a run that exists, over its cells, prompts and hashes.</summary>
public class AddProducerTests
{
    [Fact]
    public void AnAddedProducerGetsTheCellsAndPromptsOfTheRunAndTheSummaryMarksIt()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run(producers: "model-a", attempts: 2));
        var cells = run.Cells();
        var before = File.ReadAllText(run.LedgerFile);
        var manifestBefore = File.ReadAllText(run.Manifest);

        // A producer of the run, a producer without a file, a prompt that changed: refused, nothing written.
        Assert.Equal(2, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-a"));
        Assert.Contains("model-a is a producer of the run already", workspace.Error.ToString());
        Assert.Equal(2, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-z"));
        Assert.Contains("producers/model-z.json was not found", workspace.Error.ToString());
        var prompt = run.Prompt(cells[0].Id);
        var text = File.ReadAllText(prompt);
        File.AppendAllText(prompt, "changed\n");
        Assert.Equal(2, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-b"));
        Assert.Contains($"the prompt of the cell {cells[0].Id} does not have the hash its rows record", workspace.Error.ToString());
        File.WriteAllText(prompt, text);
        Assert.Equal(before, File.ReadAllText(run.LedgerFile));
        Assert.Equal(manifestBefore, File.ReadAllText(run.Manifest));

        // Added: every cell, the number of attempts given, the prompt and the hash the rows of the run record.
        Assert.Equal(0, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-b", "--attempts", "3"));
        Assert.Contains($"model-b added on {Workspace.Date}, {cells.Count * 3} rows in the ledger, 3 attempts per cell.", workspace.Out.ToString());
        var ledger = run.ReadLedger();
        Assert.StartsWith(before.TrimEnd('\n'), File.ReadAllText(run.LedgerFile).Replace("\r\n", "\n"));
        foreach (var cell in cells)
        {
            var first = ledger.Rows.First(row => row["cell"] == cell.Id && row["producer"] == "model-a");
            var added = ledger.Rows.Where(row => row["cell"] == cell.Id && row["producer"] == "model-b").ToList();
            Assert.Equal(["1", "2", "3"], added.Select(row => row["n"]));
            Assert.All(added, row => Assert.Equal((first["prompt"], first["promptSha256"], string.Empty), (row["prompt"], row["promptSha256"], row["status"])));
            Assert.Equal(Ledger.AttemptId(cell.Id, "model-b", 1), added[0]["attempt"]);
        }

        var manifest = run.ReadManifest();
        Assert.Equal(["model-a", "model-b"], manifest["producers"]!.AsArray().Select(node => node!.ToString()));
        var entry = manifest["addedProducers"]!.AsArray().Single()!.AsObject();
        Assert.Equal(("model-b", Workspace.Date, 3), (entry["producer"]!.ToString(), entry["date"]!.ToString(), entry["attempts"]!.GetValue<int>()));
        Assert.True(entry.ContainsKey("commit") && entry.ContainsKey("treeClean"));
        Assert.Equal(2, manifest["attemptsPerCell"]!.GetValue<int>());

        // The settings of both producers are copied whole into the run: model-a at the freeze, model-b at its addition.
        var layout = workspace.PathOf("producers");
        foreach (var key in new[] { "model-a", "model-b" })
        {
            Assert.True(JsonNode.DeepEquals(JsonNode.Parse(File.ReadAllText(Path.Combine(layout, key + ".json"))), manifest["producerSettings"]![key]), key);
        }

        // Once only.
        Assert.Equal(2, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-b"));

        // The package of the added producer holds its prompts, and the summary tells it from the frozen one.
        Assert.Equal(0, workspace.Exp("package", "build", run.Folder, "--producer", "model-b", "--out", workspace.PathOf("out")));
        Assert.Equal(0, workspace.Exp("summary", run.Folder));
        var summary = File.ReadAllText(run.SummaryFile);
        Assert.Contains($"| Producers | `model-a`, `model-b` (added {Workspace.Date}", summary);
        Assert.Contains(", 3 attempts per cell) |", summary);
        Assert.Contains("- A producer marked `added` joined the run after its freeze", summary);

        // The manifest says that the tool and the judges were written with the help of a measured vendor's models (METHODOLOGY 10).
        Assert.Equal(RunInit.Assistance, manifest["assistance"]!.AsArray().Single()!.ToString());
        Assert.Contains("## Help of a model in what measures the run\n\nAs `assistance` of `run.json` states it (METHODOLOGY 10).\n\n- The tool, the judges, the drivers and the inputs of this folder were written with the help of models of Anthropic", summary);
    }

    [Fact]
    public void TheAdditionRecordsACleanTreeAsClean()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run(producers: "model-a", attempts: 1));
        AuditRulesTests.Git(workspace.Root, "init", "-q");
        AuditRulesTests.Git(workspace.Root, "add", "-A");
        AuditRulesTests.Git(workspace.Root, "commit", "-q", "-m", "run");
        var commit = AuditRulesTests.Git(workspace.Root, "rev-parse", "HEAD");

        // The lock of the ledger stands in the run folder while the command works: it is no change of the tree.
        Assert.Equal(0, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-b"));
        var entry = run.ReadManifest()["addedProducers"]!.AsArray().Single()!;
        Assert.Equal((commit, true), (entry["commit"]!.GetValue<string>(), entry["treeClean"]!.GetValue<bool>()));

        // git keeps its objects read-only, which the removal of the workspace does not expect.
        foreach (var path in Directory.EnumerateFiles(workspace.PathOf(".git"), "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(path, FileAttributes.Normal);
        }
    }

    [Fact]
    public void AProtocolThatDoesNotServeToolsGetsNoRowsOfItAndRepairComesThroughExpRepair()
    {
        using var workspace = new Workspace();
        File.WriteAllText(workspace.PathOf("producers", "model-c.json"),
            """{ "key": "model-c", "kind": "model", "channel": "subscription", "protocol": "client", "model": "example-client-model" }""");
        var cellsFile = workspace.PathOf("cells.tsv");
        Assert.Equal(0, workspace.Exp("sample", "--populations", "matrix", "--targets", "EFCore", "--variants", "schema,tools", "--quota", "1", "--seed", "1", "--out", cellsFile));
        var folder = workspace.PathOf("runs", "tools");
        Assert.Equal(0, workspace.Exp("run", "init", folder, "--cells", cellsFile, "--producers", "model-b", "--attempts", "2", "--protocol", "test", "--as-rehearsal"));
        var run = new RunFolder(folder);

        // A cell of repair, as `exp repair` adds it after the first round.
        var schema = run.Cells().Single(cell => cell.Variant == "schema");
        var tools = run.Cells().Single(cell => cell.Variant == "tools");
        var repair = schema with { Id = Cell.IdOf(schema.Input, schema.Target, "repair"), Variant = "repair" };
        Cell.Table([.. run.Cells(), repair]).Write(run.CellsFile);

        Assert.Equal(0, workspace.Exp("run", "add-producer", folder, "--producers", "model-c"));
        var output = workspace.Out.ToString();
        Assert.Contains("model-c: no rows of the variant tools for 1 cells. Its protocol client does not serve the variant", output);
        Assert.Contains("1 cells of the variant repair got no rows: `exp repair` adds them", output);
        var own = run.ReadLedger().Rows.Where(row => row["producer"] == "model-c").ToList();
        Assert.Equal(2, own.Count);
        Assert.All(own, row => Assert.Equal(schema.Id, row["cell"]));
        Assert.Equal(2, run.ReadLedger().Rows.Count(row => row["cell"] == tools.Id && row["producer"] == "model-b"));
    }

    [Fact]
    public void RunInitTakesAnotherNumberOfAttemptsForANamedProducer()
    {
        using var workspace = new Workspace();
        var cells = workspace.PathOf("cells.tsv");
        Assert.Equal(0, workspace.Exp("sample", "--inputs", workspace.PathOf("inputs"), "--populations", "matrix,external", "--targets", "all",
            "--variants", "schema", "--quota", "1", "--seed", "20261208", "--out", cells));
        var folder = workspace.PathOf("runs", "channels");
        Assert.Equal(2, workspace.Exp("run", "init", folder, "--cells", cells, "--producers", "model-a,model-b", "--attempts", "3", "--attempts-of", "model-z=1", "--protocol", "test", "--as-rehearsal"));
        Assert.Equal(2, workspace.Exp("run", "init", folder, "--cells", cells, "--producers", "model-a,model-b", "--attempts", "3", "--attempts-of", "model-a=0", "--protocol", "test", "--as-rehearsal"));
        Assert.Equal(0, workspace.Exp("run", "init", folder, "--cells", cells, "--producers", "model-a,model-b", "--attempts", "3", "--attempts-of", "model-a=1", "--protocol", "test", "--as-rehearsal"));

        var run = new RunFolder(folder);
        var count = run.Cells().Count;
        var ledger = run.ReadLedger();
        Assert.Equal(count, ledger.Rows.Count(row => row["producer"] == "model-a"));
        Assert.Equal(count * 3, ledger.Rows.Count(row => row["producer"] == "model-b"));
        var manifest = run.ReadManifest();
        Assert.Equal(3, manifest["attemptsPerCell"]!.GetValue<int>());
        Assert.Equal(1, manifest["attemptsOf"]!["model-a"]!.GetValue<int>());

        Assert.Equal(0, workspace.Exp("summary", folder));
        Assert.Contains("| Attempts per cell | 3, and `model-a` 1 |", File.ReadAllText(run.SummaryFile));
    }
}
