using System.Text.Json.Nodes;
using Experiments.Drivers;
using Experiments.Drivers.Shared;

namespace Experiments.Drivers.Tests;

/// <summary>The feedback of a verdict, the repair round of `exp repair`, and the variant `tools` as `exp` sees it.</summary>
public class RepairAndToolsTests
{
    private const string Reply = "FILE: A.cs | CSharpEntity\n```csharp\nclass A { }\n```\nREPORT:\n```json\n{ \"model\": \"m\", \"toolsUsed\": [], \"sourcesConsulted\": [], \"contextUsed\": [], \"assumptions\": [] }\n```\n";

    /// <summary>
    /// A verdict in the shape of FORMATS 6.2 whose every field that carries the reference holds a
    /// value no feedback may show: rows, counts, the SQL, the notes and the repairs of the judge.
    /// </summary>
    private static string Verdict(string attempt, int reached, string verdict, string[] errors, params (string Name, string Status, string? Error)[] items) => new JsonObject
    {
        ["attempt"] = attempt,
        ["cell"] = attempt[..11],
        ["input"] = "shop/Filtering-Dapper",
        ["target"] = "EFCore",
        ["normalized"] = true,
        ["files"] = new JsonArray(new JsonObject { ["name"] = "A.cs", ["role"] = "CSharpEntity" }),
        ["reached"] = reached,
        ["verdict"] = verdict,
        ["errors"] = new JsonArray([.. errors.Select(error => (JsonNode)error)]),
        ["notes"] = new JsonArray("a note of the judge"),
        ["repairs"] = new JsonArray("a using directive was added to A.cs"),
        ["items"] = new JsonArray([.. items.Select(item => (JsonNode)new JsonObject
        {
            ["name"] = item.Name,
            ["status"] = item.Status,
            ["expected"] = 7341,
            ["actual"] = 9157,
            ["missingRows"] = new JsonArray(new JsonArray(4711, "Secret reference row")),
            ["extraRows"] = new JsonArray(new JsonArray(4712, "Another row")),
            ["error"] = item.Error,
            ["sql"] = "SELECT 1 /* the text of the query sent */",
            ["seconds"] = 0.25,
            ["notes"] = new JsonArray("Total: the reference gives integer (Int32)"),
        })]),
    }.ToJsonString();

    private static readonly string[] Leaks = ["4711", "4712", "7341", "9157", "Secret reference row", "Another row", "the text of the query", "the reference gives", "a note of the judge", "a using directive was added", "builds", "x_c0"];

    [Fact]
    public void FeedbackShowsWhatTheJudgeFoundAndNothingOfTheReference()
    {
        const string Attempt = "c0123456789-model-a-1";
        var json = Verdict(Attempt, 3, "ran",
            [@"D:\builds\runs\r\work\judge\c0123456789-model-a-1.normalized\Find.cs(3,9): error CS0103: The name 'x_c0123456789_model_a_1_n' does not exist"],
            ("FindA", "agrees", null),
            ("FindB", "differs", null),
            ("FindC", "failed", "Invalid object name 'X_C0123456789_MODEL_A_1_N.Products'.\nat /work/files/c0123456789-model-a-1/Find.java line 4"),
            ("FindD", "missing", null));

        var feedback = Feedback.FromVerdict(json, ["FindA", "FindB", "FindC", "FindD", "findE"]);

        Assert.True(feedback.NeedsRepair);
        Assert.Equal(3, feedback.Reached);
        var text = feedback.Text;
        Assert.StartsWith("The check gave the verdict `ran` and reached level 3 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).\n", text);
        Assert.Contains("\nErrors of the compiler and the framework:\n- Find.cs(3,9): error CS0103: The name '{{schema}}' does not exist\n", text);
        Assert.Contains("\nQueries:\n- `FindA`: agrees. It returned the same rows as the source query.\n", text);
        Assert.Contains("- `FindB`: differs. It returned other rows than the source query returns over the same data.\n", text);
        Assert.Contains("- `FindC`: failed. Invalid object name '{{schema}}.Products'.\n  at Find.java line 4\n", text);
        Assert.Contains("- `FindD`: missing. No query method of that name was found.\n", text);
        Assert.Contains("- `findE`: missing. No query method of that name was found.\n", text);
        foreach (var leak in Leaks)
        {
            Assert.DoesNotContain(leak, text, StringComparison.OrdinalIgnoreCase);
        }

        // Every item agrees at level 3: nothing to repair. Below level 3 there is always something.
        var agreed = Feedback.FromVerdict(Verdict(Attempt, 3, "ran", [], ("FindA", "agrees", null)), ["FindA"]);
        Assert.False(agreed.NeedsRepair);
        Assert.Contains("Errors of the compiler and the framework: none.", agreed.Text);
        Assert.True(Feedback.FromVerdict(Verdict(Attempt, 3, "ran", [], ("FindA", "agrees", null)), ["FindA", "FindB"]).NeedsRepair);
        var unread = Feedback.FromVerdict(Verdict(Attempt, 0, "unreadable", ["A.cs(1,1): error CS1002: ; expected"]));
        Assert.True(unread.NeedsRepair);
        Assert.Contains("Queries: none is run for this task", unread.Text);
        Assert.Throws<InvalidDataException>(() => Feedback.FromVerdict("not json"));
    }

    /// <summary>A run of the fixture with the tool as a second producer, its first round made and partly judged.</summary>
    [Fact]
    public void RepairAddsOneRowPerFirstAttemptWithPromptsPerAttemptAndCarriedRows()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run(producers: "model-a,tool"));
        var cells = run.Cells();
        var dapper = cells.Single(cell => cell is { Input: "shop/Filtering-Dapper", Target: "EFCore", Variant: "schema" });
        var other = cells.First(cell => cell is { Variant: "schema", Population: "external" });
        string Id(Cell cell, string producer, int n) => Ledger.AttemptId(cell.Id, producer, n);
        var (a1, a2, t1, t2, b1, b2) = (Id(dapper, "model-a", 1), Id(dapper, "model-a", 2), Id(dapper, "tool", 1), Id(dapper, "tool", 2), Id(other, "model-a", 1), Id(other, "model-a", 2));

        var ledger = run.ReadLedger();
        void Made(string attempt, string status, string? reply = null)
        {
            var row = ledger.Rows.Single(candidate => candidate["attempt"] == attempt);
            (row["status"], row["channel"], row["model"]) = (status, attempt.Contains("tool") ? "tool" : "web", "first-model");
            (row["seconds"], row["costUsd"], row["costBasis"]) = ("30", "0.25", "list price");
            if (reply is not null)
            {
                Directory.CreateDirectory(run.Attempt(attempt));
                File.WriteAllText(run.Reply(attempt), reply);
            }
        }

        void Judged(string attempt, int reached, params (string Name, string Status, string? Error)[] items)
        {
            Directory.CreateDirectory(run.Verdicts);
            File.WriteAllText(run.Verdict(attempt, normalized: false), Verdict(attempt, reached, "ran", [], items));
            File.WriteAllText(run.Verdict(attempt, normalized: true), Verdict(attempt, reached, "ran", [], items));
        }

        Made(a1, "ok", Reply);
        Judged(a1, 3, ("FindCheapProducts", "agrees", null), ("CountProducts", "differs", null));
        Made(a2, "truncated", Reply + "\n");
        Judged(a2, 3, ("FindCheapProducts", "agrees", null), ("CountProducts", "agrees", null));
        Made(t1, "ok", "FILE: Shop.cs | CSharpEntity\n```csharp\nclass Shop { }\n```\n");
        File.WriteAllText(Path.Combine(run.Attempt(t1), "records.json"), "[]\n");
        Made(t2, "failed");
        Made(b1, "failed");
        Made(b2, "ok", Reply);
        ledger.Write(run.LedgerFile);
        var before = File.ReadAllText(run.LedgerFile);

        Assert.Equal(1, workspace.Exp("repair", run.Folder));
        var output = workspace.Out.ToString();
        Assert.Contains($"{b2}: not judged after normalization yet.", output);
        Assert.Contains($"{Id(other, "tool", 1)}: not made yet.", output);
        Assert.Contains("5 rows of the variant repair added from schema, 1 wait for a second request, 4 carried; 0 were there;", output);

        // The first round stays as it was. The repair rows stand after it.
        ledger = run.ReadLedger();
        Assert.StartsWith(before.TrimEnd('\n'), File.ReadAllText(run.LedgerFile).Replace("\r\n", "\n"));
        var repairCell = Cell.IdOf(dapper.Input, dapper.Target, "repair");
        var otherRepair = Cell.IdOf(other.Input, other.Target, "repair");
        var added = run.Cells().Where(cell => cell.Variant == "repair").ToList();
        Assert.Equal([repairCell, otherRepair], added.Select(cell => cell.Id));
        Assert.Equal((dapper.Population, dapper.Stratum), (added[0].Population, added[0].Stratum));
        Tsv.Row Row(string attempt) => ledger.Rows.Single(row => row["attempt"] == attempt);

        // Something to repair: a prompt of its own, its hash in the ledger, the row waits.
        var waiting = Row($"{repairCell}-model-a-1");
        Assert.Equal(($"{repairCell}-model-a-1.md", "1", "model-a", string.Empty), (waiting["prompt"], waiting["n"], waiting["producer"], waiting["status"]));
        var promptFile = run.PromptOf(waiting);
        Assert.Equal(Text.Sha256OfTextFile(promptFile), waiting["promptSha256"]);
        var prompt = Text.Read(promptFile);
        Assert.StartsWith("Answer the task again.\n\n## Task\n\n" + Renderer.Block("markdown", Text.Read(run.Prompt(dapper.Id))) + "\n", prompt);
        Assert.Contains("## Answer given\n\n" + Renderer.Block("markdown", Reply) + "\n", prompt);
        Assert.Contains("\n````markdown\nFILE: A.cs", prompt);
        Assert.Contains("- `CountProducts`: differs.", prompt);
        foreach (var leak in Leaks)
        {
            Assert.DoesNotContain(leak, prompt, StringComparison.OrdinalIgnoreCase);
        }

        // Nothing to repair, the tool, no reply: carried with the first status and the first reply, no time, no cost.
        var nothing = Row($"{repairCell}-model-a-2");
        Assert.Equal(("truncated", $"carried from {a2}: nothing to repair, every item agrees at level 3 after normalization"), (nothing["status"], nothing["note"]));
        Assert.Equal((string.Empty, string.Empty, string.Empty, string.Empty), (nothing["prompt"], nothing["promptSha256"], nothing["seconds"], nothing["costUsd"]));
        Assert.Equal(("web", "first-model"), (nothing["channel"], nothing["model"]));
        Assert.Equal(File.ReadAllBytes(run.Reply(a2)), File.ReadAllBytes(run.Reply($"{repairCell}-model-a-2")));
        var tool = Row($"{repairCell}-tool-1");
        Assert.Equal(("ok", $"carried from {t1}: the tool has no second round"), (tool["status"], tool["note"]));
        Assert.Equal(File.ReadAllBytes(run.Reply(t1)), File.ReadAllBytes(run.Reply($"{repairCell}-tool-1")));
        Assert.Equal("[]\n", File.ReadAllText(Path.Combine(run.Attempt($"{repairCell}-tool-1"), "records.json")));
        Assert.Equal(("failed", $"carried from {t2}: the first attempt has no reply (status failed)"), (Row($"{repairCell}-tool-2")["status"], Row($"{repairCell}-tool-2")["note"]));
        Assert.False(Directory.Exists(run.Attempt($"{repairCell}-tool-2")));
        Assert.Equal("failed", Row($"{otherRepair}-model-a-1")["status"]);
        Assert.DoesNotContain(ledger.Rows, row => row["attempt"] == $"{otherRepair}-model-a-2");

        var manifest = run.ReadManifest();
        Assert.Equal("repair-1", manifest["templates"]!["repair"]!.GetValue<string>());
        Assert.Equal("schema", manifest["repair"]!["from"]!.GetValue<string>());

        // Again: nothing twice, no row changed. Once the skipped attempt is judged, its row is added.
        var after = File.ReadAllText(run.LedgerFile);
        Assert.Equal(1, workspace.Exp("repair", run.Folder));
        Assert.Contains("0 rows of the variant repair added from schema, 0 wait for a second request, 0 carried; 5 were there;", workspace.Out.ToString());
        Assert.Equal(after, File.ReadAllText(run.LedgerFile));
        Judged(b2, 1);
        Assert.Equal(1, workspace.Exp("repair", run.Folder));
        Assert.Contains("1 rows of the variant repair added from schema, 1 wait for a second request, 0 carried; 5 were there;", workspace.Out.ToString());
        Assert.StartsWith(after.TrimEnd('\n'), File.ReadAllText(run.LedgerFile));
        Assert.Contains("verdict `ran` and reached level 1 of 3", Text.Read(Path.Combine(run.Prompts, $"{otherRepair}-model-a-2.md")));

        // One repair round per run, from a variant of one request.
        Assert.Equal(2, workspace.Exp("repair", run.Folder, "--from", "no-schema"));
        Assert.Contains("A run has one repair round", workspace.Error.ToString());
        Assert.Equal(2, workspace.Exp("repair", run.Folder, "--from", "tools"));
        Assert.Equal(2, workspace.Exp("repair", run.Folder, "--from", "repair"));
        Assert.Equal(2, workspace.Exp("repair", run.Folder, "--producers", "model-z"));

        // `prompts render` renders the cells and verifies the derived prompts, which it never renders.
        Assert.Equal(0, workspace.Exp("prompts", "render", run.Folder));
        Assert.Contains("8 prompts rendered, 0 written, 0 hashes of the ledger updated, the derived prompts of 2 cells verified.", workspace.Out.ToString());
        File.AppendAllText(promptFile, "changed\n");
        Assert.Equal(1, workspace.Exp("prompts", "render", run.Folder));
        Assert.Contains($"{repairCell}-model-a-1: the derived prompt {repairCell}-model-a-1.md does not have the hash the ledger holds for it.", workspace.Out.ToString());
        File.WriteAllText(promptFile, prompt);

        // A package carries the prompt of the attempt under its own name. A carried row is no attempt to make.
        var packages = workspace.PathOf("out");
        Assert.Equal(0, workspace.Exp("package", "build", run.Folder, "--producer", "model-a", "--out", packages));
        var package = Directory.GetDirectories(packages).Single();
        Assert.Equal(prompt, Text.Read(Path.Combine(package, "prompts", $"{repairCell}-model-a-1.md")));
        var packed = Tsv.Read(Path.Combine(package, "attempts.tsv"));
        Assert.Contains(packed.Rows, row => row["attempt"] == $"{repairCell}-model-a-1" && row["prompt"] == $"{repairCell}-model-a-1.md");
        Assert.DoesNotContain(packed.Rows, row => row["attempt"] == $"{repairCell}-model-a-2" || row["attempt"] == $"{otherRepair}-model-a-1");

        // The reply comes back and is imported against the hash of the prompt of the attempt.
        var returned = packed.Rows.Single(row => row["attempt"] == $"{repairCell}-model-a-1");
        (returned["channel"], returned["model"], returned["seconds"], returned["tokensIn"], returned["tokensOut"], returned["costUsd"], returned["costBasis"]) =
            ("web", "second-model", "12", "100", "50", "0.5", "list price");
        packed.Write(Path.Combine(package, "attempts.tsv"));
        File.WriteAllText(Path.Combine(package, "replies", $"{repairCell}-model-a-1.md"), Reply);
        Assert.Equal(0, workspace.Exp("package", "import", package, run.Folder, "--site", "elsewhere"));
        Assert.Equal("ok", run.ReadLedger().Rows.Single(row => row["attempt"] == $"{repairCell}-model-a-1")["status"]);

        // The summary pairs the variant with the one it comes from, and counts only the second requests.
        Judged($"{repairCell}-model-a-1", 3, ("FindCheapProducts", "agrees", null), ("CountProducts", "agrees", null));
        Judged($"{repairCell}-model-a-2", 3, ("FindCheapProducts", "agrees", null), ("CountProducts", "agrees", null));
        Items.Rewrite(run, _ => null);

        // The attempt of the tool and the row carried from it have a reply and no verdict: no summary without --allow-unjudged.
        Assert.Equal(1, workspace.Exp("summary", run.Folder));
        Assert.Contains($"  {t1}: both verdicts", workspace.Out.ToString());
        Assert.False(File.Exists(run.SummaryFile));
        Assert.Equal(0, workspace.Exp("summary", run.Folder, "--allow-unjudged"));
        var summary = File.ReadAllText(run.SummaryFile);
        Assert.Contains("| Attempts with a reply and no verdict | 2 (2 without the verdict as received, 2 without the verdict after normalization), written with `--allow-unjudged`", summary);
        var section = summary[summary.IndexOf("## Population `matrix`, variant `repair`", StringComparison.Ordinal)..];
        section = section[..section.IndexOf("\n## ", 5, StringComparison.Ordinal)];
        Assert.Contains("A repair attempt is a second request, made after the attempt of the same input, target and number under the variant `schema`", section);
        Assert.Contains("The first round's stand in the sections of the variant `schema`.", section);
        Assert.Contains("- `model-a`: 2 rows, 1 second requests, 1 carried (1 nothing to repair, every item agrees at level 3 after normalization).", section);
        Assert.Contains("- `tool`: 2 rows, 0 second requests, 2 carried (1 the first attempt has no reply (status failed); 1 the tool has no second round).", section);
        Assert.Contains("| `model-a` | web | list price | 1 | 0 | 100 (of 1) | 50 (of 1) |", section);
        Assert.Contains("| `model-a` | web | all | 1 | 1 |", section);
        Assert.Contains("| `model-a` | attempts whose every item agrees | 2/2 (100.0 %) |", section);
        Assert.Contains("| `model-a`, `schema` minus `repair` | normalized | attempts whose every item agrees | 1 | 1 | 1/2 (50.0 %) | 2/2 (100.0 %) | -50.0 pp |", summary);
    }

    [Fact]
    public void ToolsIsAVariantOfItsOwnTemplateThatAPackageDoesNotServe()
    {
        using var workspace = new Workspace();
        var cellsFile = workspace.PathOf("cells.tsv");
        Assert.Equal(2, workspace.Exp("sample", "--populations", "matrix", "--targets", "EFCore", "--variants", "schema,repair", "--quota", "1", "--seed", "1", "--out", cellsFile));
        Assert.Contains("The variant repair is not sampled", workspace.Error.ToString());

        Assert.Equal(0, workspace.Exp("sample", "--populations", "matrix", "--targets", "EFCore", "--variants", "schema,tools", "--quota", "1", "--seed", "1", "--out", cellsFile));
        var folder = workspace.PathOf("runs", "tools");
        Assert.Equal(0, workspace.Exp("run", "init", folder, "--cells", cellsFile, "--producers", "model-a,model-b", "--attempts", "1", "--protocol", "test", "--as-rehearsal"));
        var run = new RunFolder(folder);
        Assert.Equal("tools-1", run.ReadManifest()["templates"]!["tools"]!.GetValue<string>());
        var tools = run.Cells().Single(cell => cell.Variant == "tools");

        // A producer whose protocol does not serve the variant (model-a, manual) gets no row of it, and a line says so.
        Assert.Contains("model-a: no rows of the variant tools for 1 cells. Its protocol manual does not serve the variant", workspace.Out.ToString());
        Assert.DoesNotContain(run.ReadLedger().Rows, row => row["cell"] == tools.Id && row["producer"] == "model-a");
        Assert.Single(run.ReadLedger().Rows, row => row["cell"] == tools.Id && row["producer"] == "model-b");
        var prompt = Text.Read(run.Prompt(tools.Id));
        Assert.Contains("## Database\n\n```sql\n", prompt);
        Assert.Contains("## Tools\n\nCall `check`", prompt);

        // A variant is served by the template the run names for it. Only no-schema may not hold the DDL.
        var layout = Layout.Find(new Context(TextWriter.Null, TextWriter.Null) { Root = workspace.Root });
        var frameworks = Frameworks.Load(layout);
        var input = Inputs.Load(layout.Inputs, "shop/Filtering-Dapper", frameworks);
        var renderer = new Renderer(frameworks, []);
        Assert.Contains("## Tools", renderer.Render(Template.Load(layout, "tools-1"), input, "EFCore", "tools"));
        Assert.DoesNotContain("## Database", renderer.Render(Template.Load(layout, "no-schema-1"), input, "EFCore", "tools"));
        Assert.Throws<ExpException>(() => renderer.Render(Template.Load(layout, "tools-1"), input, "EFCore", "no-schema"));
        Assert.Throws<ExpException>(() => renderer.Render(Template.Load(layout, "repair-1"), input, "EFCore", "repair"));

        // A file that says its model takes no tools gets no rows of them, whatever its protocol.
        File.WriteAllText(workspace.PathOf("producers", "model-c.json"), """{ "key": "model-c", "protocol": "openai", "servesTools": false }""");
        Assert.False(ProducerFile.ServesTools(Layout.Find(new Context(TextWriter.Null, TextWriter.Null) { Root = workspace.Root }), "model-c"));

        File.WriteAllText(workspace.PathOf("producers", "model-c.json"), """{ "key": "model-c", "protocol": "anthropic-batch" }""");
        Assert.True(ProducerFile.ServesTools(Layout.Find(new Context(TextWriter.Null, TextWriter.Null) { Root = workspace.Root }), "model-c"));

        // A package leaves the rows of tools out and says so.
        var packages = workspace.PathOf("out");
        Assert.Equal(0, workspace.Exp("package", "build", folder, "--producer", "model-b", "--out", packages));
        Assert.Contains("1 attempts of the variant tools are left out: a package serves no tools", workspace.Out.ToString());
        var packed = Tsv.Read(Path.Combine(Directory.GetDirectories(packages).Single(), "attempts.tsv"));
        Assert.DoesNotContain(packed.Rows, row => row["cell"] == tools.Id);
        Assert.Single(packed.Rows);
    }

    /// <summary>The templates of the folder itself: repair-1 fills its three slots, tools-1 renders like schema-1 with the tools named.</summary>
    [Fact]
    public void TemplatesOfTheFolderForTheFurtherVariants()
    {
        using var workspace = new Workspace();
        var real = Layout.Find(new Context(TextWriter.Null, TextWriter.Null), AppContext.BaseDirectory);
        var frameworks = Frameworks.Load(real);
        var renderer = new Renderer(frameworks, real.Forbidden());
        var input = Inputs.Load(workspace.PathOf("inputs"), "vendor/Paging-Hibernate", frameworks);
        var first = renderer.Render(Template.Load(real, "schema-1"), input, "MyBatis", "schema");
        var tools = renderer.Render(Template.Load(real, "tools-1"), input, "MyBatis", "tools");
        Assert.Contains("## Tools\n\nThis request defines two tools.", tools);
        Assert.Contains("\n- `check`: its one argument `reply`", tools);
        Assert.Contains("\n- `search_documentation`: its one argument `query`", tools);
        Assert.Contains("## The database", tools);
        Assert.DoesNotMatch(new System.Text.RegularExpressions.Regex(@"\{\{[A-Z_]+\}\}"), tools);

        var repair = renderer.RenderRepair(Template.Load(real, "repair-1"), first, Reply, "The check gave the verdict `ran`.", "attempt");
        Assert.DoesNotMatch(new System.Text.RegularExpressions.Regex(@"\{\{[A-Z_]+\}\}"), repair);
        Assert.Contains("## The task", repair);
        Assert.Contains(Renderer.Block("markdown", first), repair);
        Assert.Contains("The check gave the verdict `ran`.", repair);
        Assert.Throws<ExpException>(() => renderer.RenderRepair(Template.Load(real, "schema-1"), first, Reply, "feedback", "attempt"));
    }
}
