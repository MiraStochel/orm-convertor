using System.Text.Json.Nodes;
using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

/// <summary>The variant `after-tool`: what a user sees of the tool's translation, which cells a model gets, and what the others keep.</summary>
public class AfterToolTests
{
    private static string Reply(params string[] records) =>
        "FILE: Shop.cs | CSharpEntity\n```csharp\nclass Shop { }\n```\n\nREPORT:\n```json\n"
        + new JsonObject { ["model"] = "tool 1", ["assumptions"] = new JsonArray([.. records.Select(record => (JsonNode)record)]) }.ToJsonString() + "\n```\n";

    private static string Verdict(string attempt, int reached, string[] errors, params (string Name, string Status, string? Error)[] items) => new JsonObject
    {
        ["attempt"] = attempt,
        ["reached"] = reached,
        ["verdict"] = "ran",
        ["errors"] = new JsonArray([.. errors.Select(error => (JsonNode)error)]),
        ["notes"] = new JsonArray("a note of the judge"),
        ["items"] = new JsonArray([.. items.Select(item => (JsonNode)new JsonObject
        {
            ["name"] = item.Name,
            ["status"] = item.Status,
            ["expected"] = 7341,
            ["actual"] = 9157,
            ["missingRows"] = new JsonArray(new JsonArray(4711)),
            ["extraRows"] = new JsonArray(new JsonArray(4712)),
            ["error"] = item.Error,
            ["notes"] = new JsonArray("the reference gives integer"),
        })]),
    }.ToJsonString();

    private const string Attempt = "c0123456789-tool-1";

    private static readonly (string, string)[] Items = [("FindA", "FindA"), ("FindB_1", "FindB"), ("FindB_2", "FindB")];

    [Fact]
    public void AQueryWithOtherRowsLooksToTheUserLikeOneThatAgrees()
    {
        ToolFindings Of(string status) => ToolFindings.Of(Verdict(Attempt, 3, [], ("FindA", status, null), ("FindB_1", "agrees", null), ("FindB_2", "agrees", null)), Reply("Supplied (Shop): a fact"), Items);

        Assert.False(Of("agrees").NeedsModel);
        Assert.False(Of("differs").NeedsModel);
        Assert.Equal(Of("agrees").Text, Of("differs").Text);
        Assert.Contains("the program has no reservation about: `FindA`, `FindB`.", Of("differs").Text);
        foreach (var leak in new[] { "4711", "4712", "7341", "9157", "the reference gives", "a note of the judge", "differs" })
        {
            Assert.DoesNotContain(leak, Of("differs").Text);
        }
    }

    [Theory]
    [InlineData("Failure (Shop): no key", true)]
    [InlineData("Failure (query FindA, unit A.cs): no artifact", true)]
    [InlineData("Incompleteness (query findA, unit A.xml, artifact XML): a fact is missing", true)]
    [InlineData("Incompleteness (Shop.Name): a length is missing", false)]
    [InlineData("Loss (query FindA): an option was dropped", false)]
    [InlineData("Fallback (query FindA): written in SQL", false)]
    [InlineData("Convention: a name", false)]
    public void ARecordAsksForTheModelByItsKind(string record, bool needed)
    {
        var agreed = Verdict(Attempt, 3, [], ("FindA", "agrees", null), ("FindB_1", "agrees", null), ("FindB_2", "agrees", null));
        var findings = ToolFindings.Of(agreed, Reply(record), Items);

        Assert.Equal(needed, findings.NeedsModel);
        // A loss of a query sends no cell to the model, and the model that gets the cell for another reason reads it.
        Assert.Equal(record.Contains("(query") && !record.StartsWith("Fallback", StringComparison.Ordinal), findings.Text.Contains("with a reservation, with its records:\n\n- `FindA`\n  - " + record));
    }

    [Fact]
    public void MissingAndFailingQueriesAndATranslationThatDoesNotCompileAreNamed()
    {
        var findings = ToolFindings.Of(
            Verdict(Attempt, 3, [], ("FindB_1", "agrees", null), ("FindB_2", "failed", "Invalid object name 'x_c0123456789_tool_1_n.Shops'.")),
            Reply("Failure (query FindA, unit A.cs): no artifact"), Items);
        Assert.True(findings.NeedsModel);
        Assert.Contains("does not hold, with what the program says of them:\n\n- `FindA`\n  - Failure (query FindA, unit A.cs): no artifact\n", findings.Text);
        Assert.Contains("- `FindB`: Invalid object name '{{schema}}.Shops'.\n", findings.Text);

        // Below level 3 no query was called: none is said to be missing.
        var broken = ToolFindings.Of(Verdict(Attempt, 1, ["Shop.cs(1,1): error CS1002: ; expected"]), Reply(), Items);
        Assert.True(broken.NeedsModel);
        Assert.Contains("reaches level 1 of 3", broken.Text);
        Assert.Contains("- Shop.cs(1,1): error CS1002: ; expected\n", broken.Text);
        Assert.DoesNotContain("does not hold", broken.Text);

        Assert.Throws<InvalidDataException>(() => ToolFindings.Of(Verdict(Attempt, 3, []), "no report", Items));
    }

    [Fact]
    public void TheModelGetsTheCellsThatNeedItAndTheOthersKeepTheTranslationOfTheTool()
    {
        using var workspace = new Workspace();
        var cellsFile = workspace.PathOf("cells.tsv");
        Assert.Equal(2, workspace.Exp("sample", "--populations", "matrix", "--targets", "all", "--variants", "after-tool", "--quota", "1", "--seed", "1", "--out", cellsFile));
        Assert.Contains("The variant after-tool is not sampled: `exp after-tool` adds its cells", workspace.Error.ToString());
        Assert.Equal(0, workspace.Exp("sample", "--populations", "matrix,external", "--targets", "all", "--variants", "schema", "--quota", "1", "--seed", "20261208", "--out", cellsFile));

        int Init(string name, params string[] more) => workspace.Exp(["run", "init", workspace.PathOf("runs", name), "--cells", cellsFile, "--attempts", "2", "--attempts-of", "tool=1", "--protocol", "test", "--as-rehearsal", .. more]);
        Assert.Equal(2, Init("wrong", "--producers", "tool,model-b", "--after-tool", "model-a"));
        Assert.Contains("--producers then names the tool alone", workspace.Error.ToString());
        Assert.Equal(0, Init("after", "--producers", "tool", "--after-tool", "model-a"));

        // The model, its number of attempts, the template and the rule are fixed before the first attempt.
        var run = new RunFolder(workspace.PathOf("runs", "after"));
        var manifest = run.ReadManifest();
        Assert.Equal("after-tool-1", manifest["templates"]!["after-tool"]!.GetValue<string>());
        Assert.Equal(ToolFindings.Rule, manifest["afterTool"]!["rule"]!.GetValue<string>());
        Assert.Equal(2, manifest["afterTool"]!["models"]!["model-a"]!.GetValue<int>());
        Assert.Equal(["tool", "model-a"], manifest["producers"]!.AsArray().Select(node => node!.GetValue<string>()));
        Assert.NotNull(manifest["producerSettings"]!["model-a"]);
        var schema = run.Cells();
        var ledger = run.ReadLedger();
        Assert.All(ledger.Rows, row => Assert.Equal("tool", row["producer"]));

        var needs = schema.Single(cell => cell is { Input: "shop/Filtering-Dapper", Target: "EFCore" });
        foreach (var cell in schema.Take(schema.Count - 1))
        {
            Made(cell);
        }

        void Made(Cell cell)
        {
            var attempt = Ledger.AttemptId(cell.Id, "tool", 1);
            var row = ledger.Rows.Single(candidate => candidate["attempt"] == attempt);
            (row["status"], row["channel"], row["model"], row["seconds"]) = ("ok", "tool", "tool", "0.1");
            Directory.CreateDirectory(run.Attempt(attempt));
            Directory.CreateDirectory(run.Verdicts);
            File.WriteAllText(run.Reply(attempt), Reply(cell == needs ? ["Failure (query FindCheapProducts): no artifact"] : []));
            File.WriteAllText(Path.Combine(run.Attempt(attempt), "records.json"), "[]\n");
            var items = Inputs.Load(workspace.PathOf("inputs"), cell.Input, Frameworks.Load(Layout.Find(new Context(TextWriter.Null, TextWriter.Null), workspace.Root))).Items;
            var verdict = Verdict(attempt, 3, [], [.. items.Where(item => cell != needs || item.Name != "FindCheapProducts").Select(item => (item.Name, "differs", (string?)null))]);
            File.WriteAllText(run.Verdict(attempt, normalized: true), verdict);
            File.WriteAllText(run.Verdict(attempt, normalized: false), verdict);
            ledger.Write(run.LedgerFile);
        }

        Assert.Equal(1, workspace.Exp("after-tool", run.Folder));
        Assert.Contains($"{Ledger.AttemptId(schema[^1].Id, "tool", 1)}: not made yet.", workspace.Out.ToString());
        Assert.Contains($"{schema.Count - 1} cells of the variant after-tool added, 1 with a request,", workspace.Out.ToString());
        ledger = run.ReadLedger();
        Made(schema[^1]);
        Assert.Equal(0, workspace.Exp("after-tool", run.Folder));
        Assert.Contains($"1 cells of the variant after-tool added, 0 with a request, 1 that keep the translation of tool; 0 rows wait, 2 carried; {schema.Count - 1} cells were there.", workspace.Out.ToString());

        ledger = run.ReadLedger();
        var id = Cell.IdOf(needs.Input, needs.Target, "after-tool");
        var waiting = ledger.Rows.Where(row => row["producer"] == "model-a" && row["status"].Length == 0).ToList();
        Assert.Equal([$"{id}-model-a-1", $"{id}-model-a-2"], waiting.Select(row => row["attempt"]));
        var prompt = Text.Read(run.Prompt(id));
        Assert.All(waiting, row => Assert.Equal((id + ".md", Text.Sha256(prompt)), (row["prompt"], row["promptSha256"])));
        Assert.StartsWith("Complete the translation.\n\n## Task\n\n" + Renderer.Block("markdown", Text.Read(run.Prompt(needs.Id))), prompt);
        Assert.Contains("- `FindCheapProducts`\n  - Failure (query FindCheapProducts): no artifact", prompt);

        var carried = ledger.Rows.Where(row => row["producer"] == "model-a" && row["status"].Length > 0).ToList();
        Assert.Equal(2 * (schema.Count - 1), carried.Count);
        Assert.All(carried, row =>
        {
            Assert.True(Ledger.Carried(row));
            Assert.Equal((string.Empty, string.Empty, "ok", "tool"), (row["prompt"], row["seconds"], row["status"], row["channel"]));
            Assert.StartsWith("FILE: Shop.cs", File.ReadAllText(run.Reply(row["attempt"])));
        });

        // The derived prompt is verified, never rendered. The summary says what a row stands for.
        Assert.Equal(0, workspace.Exp("prompts", "render", run.Folder));
        Assert.Contains($"the derived prompts of {schema.Count} cells verified.", workspace.Out.ToString());
        Assert.Equal(0, workspace.Exp("summary", run.Folder, "--allow-unjudged"));
        Assert.Contains("completes the translation `tool` made of the same input and target under `schema`", File.ReadAllText(run.SummaryFile));

        // A model added later: refused for a tool and in a run without the variant, then no row of the cells sampled.
        Assert.Equal(0, Init("plain", "--producers", "tool,model-a"));
        Assert.Equal(2, workspace.Exp("run", "add-producer", workspace.PathOf("runs", "plain"), "--producers", "model-b", "--after-tool"));
        Assert.Contains("plain has no variant after-tool", workspace.Error.ToString());
        Assert.Equal(2, workspace.Exp("run", "add-producer", run.Folder, "--producers", "tool", "--after-tool"));
        Assert.Contains("--after-tool takes models, and tool is a tool.", workspace.Error.ToString());
        var cellsBefore = File.ReadAllText(run.CellsFile);
        Assert.Equal(0, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-b", "--attempts", "1", "--after-tool"));
        Assert.Contains("model-b: no rows yet. `exp after-tool` adds them", workspace.Out.ToString());
        Assert.DoesNotContain(run.ReadLedger().Rows, row => row["producer"] == "model-b");
        manifest = run.ReadManifest();
        Assert.Equal((2, 1), (manifest["afterTool"]!["models"]!["model-a"]!.GetValue<int>(), manifest["afterTool"]!["models"]!["model-b"]!.GetValue<int>()));
        Assert.Equal("model-b", manifest["addedProducers"]!.AsArray().Single()!["producer"]!.GetValue<string>());

        // It gets the cells that are there: the prompt the run holds, or the translation of the tool. Nothing else changes.
        Assert.Equal(0, workspace.Exp("after-tool", run.Folder));
        Assert.Contains($"0 cells of the variant after-tool added, 0 with a request, 0 that keep the translation of tool; 1 rows wait, {schema.Count - 1} carried; {schema.Count} cells were there, {schema.Count} of them got the rows of a model added later.", workspace.Out.ToString());
        Assert.Equal(cellsBefore, File.ReadAllText(run.CellsFile));
        Assert.Equal(prompt, Text.Read(run.Prompt(id)));
        var joined = run.ReadLedger().Rows.Where(row => row["producer"] == "model-b").ToList();
        Assert.Equal(schema.Count, joined.Count);
        var asked = Assert.Single(joined, row => row["status"].Length == 0);
        Assert.Equal(($"{id}-model-b-1", id + ".md", Text.Sha256(prompt)), (asked["attempt"], asked["prompt"], asked["promptSha256"]));
        Assert.All(joined.Where(row => row != asked), row =>
        {
            Assert.True(Ledger.Carried(row));
            Assert.StartsWith("FILE: Shop.cs", File.ReadAllText(run.Reply(row["attempt"])));
        });

        // A prompt that changed since: the cell gets no rows. A further call adds nothing.
        var rows = run.ReadLedger().Rows.Count;
        Assert.Equal(0, workspace.Exp("after-tool", run.Folder));
        Assert.Equal(rows, run.ReadLedger().Rows.Count);
        File.WriteAllText(workspace.PathOf("producers", "model-d.json"), File.ReadAllText(workspace.PathOf("producers", "model-b.json")).Replace("model-b", "model-d"));
        Assert.Equal(0, workspace.Exp("run", "add-producer", run.Folder, "--producers", "model-d", "--attempts", "1", "--after-tool"));
        File.AppendAllText(run.Prompt(id), "changed\n");
        Assert.Equal(1, workspace.Exp("after-tool", run.Folder));
        Assert.Contains($"{id}: its prompt does not have the hash its rows record. The cell got no rows.", workspace.Out.ToString());
        Assert.Equal(schema.Count - 1, run.ReadLedger().Rows.Count(row => row["producer"] == "model-d"));
    }
}
