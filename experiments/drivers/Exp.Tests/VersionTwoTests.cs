using System.Text.RegularExpressions;
using System.Text.Json.Nodes;
using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

/// <summary>What protocol 2 adds: templates by number, the variant few-shot, the outcomes, the clusters, the causes, the rehearsal gate and the raters.</summary>
public class VersionTwoTests
{
    private const string Reply = "FILE: A.cs | CSharpEntity\n```csharp\nclass A { }\n```\nREPORT:\n```json\n{ \"model\": \"model-a of a vendor\", \"assumptions\": [\"Names are trimmed by model-a.\"] }\n```\n";

    private static Layout OfRepository() => Layout.Find(new Context(TextWriter.Null, TextWriter.Null), AppContext.BaseDirectory);

    // ---- templates and the variant few-shot

    [Fact]
    public void AVariantTakesItsNewestTemplateAndANamedOneWins()
    {
        using var workspace = new Workspace();
        File.WriteAllText(workspace.PathOf("prompts", "schema-2.md"), File.ReadAllText(workspace.PathOf("prompts", "schema-1.md")));
        File.WriteAllText(workspace.PathOf("prompts", "schema-10.md"), File.ReadAllText(workspace.PathOf("prompts", "schema-1.md")));
        File.WriteAllText(workspace.PathOf("prompts", "schema-10-draft.md"), "no template");
        var run = new RunFolder(workspace.Run());
        Assert.Equal(("schema-10", "no-schema-1"), (run.ReadManifest()["templates"]!["schema"]!.ToString(), run.ReadManifest()["templates"]!["no-schema"]!.ToString()));

        var named = workspace.PathOf("runs", "named");
        Assert.Equal(0, workspace.Exp("run", "init", named, "--cells", workspace.PathOf("cells.tsv"), "--producers", "model-a", "--attempts", "1", "--protocol", "test", "--as-rehearsal", "--templates", "schema=schema-1"));
        Assert.Equal("schema-1", new RunFolder(named).ReadManifest()["templates"]!["schema"]!.ToString());
    }

    /// <summary>Every template of the repository renders for every target, and says the environment of that target and of no other.</summary>
    [Fact]
    public void TheTemplatesOfTheRepositoryRenderForEveryTarget()
    {
        var layout = OfRepository();
        var frameworks = Frameworks.Load(layout);
        var renderer = new Renderer(frameworks, layout.Forbidden(), null, () => FewShot.Load(layout));
        foreach (var variant in new[] { Renderer.Schema, Renderer.NoSchema, Renderer.Examples, Renderer.Tools, Renderer.Caution })
        {
            var template = Template.Load(layout, Template.Newest(layout, variant));
            foreach (var target in frameworks.All)
            {
                var input = Inputs.Load(layout.Inputs, target.Id == "Dapper" ? "matrix/Projection-EFCore" : "matrix/Projection-Dapper", frameworks);
                var prompt = renderer.Render(template, input, target.Id, variant);
                var section = prompt[prompt.IndexOf("## The environment of the caller", StringComparison.Ordinal)..];
                section = section[..section.IndexOf("\n## ", 5, StringComparison.Ordinal)];
                Assert.Contains("compatibility level 160", section);
                Assert.Equal(target.Id == "NHibernate", section.Contains("hbm2ddl.keywords", StringComparison.Ordinal));
                Assert.Equal(target.Id == "MyBatis", section.Contains("mapUnderscoreToCamelCase", StringComparison.Ordinal));
                Assert.Equal(target.Id == "EclipseLink", section.Contains("eclipselink.weaving", StringComparison.Ordinal));
                Assert.Equal(variant != Renderer.NoSchema, prompt.Contains("CREATE TABLE [{{schema}}].[ShopOrders]", StringComparison.Ordinal));
                Assert.DoesNotContain("override", section);
            }
        }
    }

    /// <summary>No input of the repository shares a table, a class or a query with the examples.</summary>
    [Fact]
    public void TheExamplesShareNoNameWithAnyInput()
    {
        var layout = OfRepository();
        var examples = FewShot.Load(layout);
        var inputs = Inputs.LoadAll(layout.Inputs, Frameworks.Load(layout), []).Where(input => input.Files.Count > 0).ToList();
        Assert.NotEmpty(inputs);
        Assert.All(inputs, input => Assert.Empty(examples.SharedNames(input)));
    }

    [Theory]
    [InlineData("Projection", "ListContainerContents")]
    [InlineData("Filtering", "ListHeavyContainers")]
    [InlineData("JoinOverTwoColumns", "ListShippedContents")]
    [InlineData("AggregationGroupingAndHaving", "CountContainersOfCargoes")]
    [InlineData("ScalarSubquery", "CountContainersOfCargoes")]
    public void AnExampleOfTheFormOfTheMeasuredQueryIsLeftOut(string category, string hidden)
    {
        var layout = OfRepository();
        var frameworks = Frameworks.Load(layout);
        var examples = FewShot.Load(layout);
        foreach (var source in frameworks.All)
        {
            var input = Inputs.Load(layout.Inputs, $"matrix/{category}-{source.Id}", frameworks);
            var shown = examples.QueriesFor(input);
            Assert.Equal(FewShot.Shown, shown.Count);
            Assert.DoesNotContain(hidden, shown);
            var target = frameworks.All.First(framework => framework.Id != source.Id);
            Assert.DoesNotContain(hidden, examples.Render(input, source, target), StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void ASharedNameRefusesThePrompt()
    {
        using var workspace = new Workspace();
        var layout = OfRepository();
        var frameworks = Frameworks.Load(layout);
        File.AppendAllText(workspace.PathOf("inputs", "shop", "Filtering-Dapper", "files", "Shop.cs"), "// see Voyage\n");
        var input = Inputs.Load(workspace.PathOf("inputs"), "shop/Filtering-Dapper", frameworks);
        var examples = FewShot.Load(layout);
        Assert.Equal(["Voyage"], examples.SharedNames(input));
        Assert.Throws<ExpException>(() => examples.Render(input, frameworks.Get("Dapper"), frameworks.Get("EFCore")));
    }

    [Fact]
    public void TheSkeletonOfAQueryKeepsItsFormAndDropsItsNames()
    {
        var one = FewShot.Skeleton("SELECT a.X AS One, a.Y FROM {{schema}}.T AS a WHERE a.X > 5 -- note\n");
        Assert.Equal("SELECT I FROM I WHERE I > V", one);
        Assert.Equal(one, FewShot.Skeleton("select * from [dbo].[Other] o where o.[Name] > 'z';"));
        Assert.NotEqual(one, FewShot.Skeleton("SELECT a.X FROM T AS a WHERE a.X >= 5"));
        Assert.NotEqual(one, FewShot.Skeleton("SELECT SUM(a.X) AS One FROM T AS a WHERE a.X > 5"));
    }

    // ---- roles

    [Fact]
    public void ARoleBelongsToTheItemsOfThePopulationsThatHaveIt()
    {
        using var workspace = new Workspace();
        var file = workspace.PathOf("inputs", "shop", "Filtering-Dapper", "input.json");
        var text = File.ReadAllText(file);
        File.WriteAllText(file, text.Replace("\"name\": \"CountProducts\",", "\"name\": \"CountProducts\", \"role\": \"trap\",", StringComparison.Ordinal));
        Assert.Equal(1, workspace.Exp("inputs", "check"));
        Assert.Contains("shop/Filtering-Dapper: item CountProducts states a `role`, which the population matrix does not have.", workspace.Out.ToString());

        // An item without a role is a problem of the check in a population that has roles, and the input is still read.
        File.WriteAllText(file, text.Replace("\"population\": \"matrix\"", "\"population\": \"adversarial-model\"", StringComparison.Ordinal));
        Assert.Equal(1, workspace.Exp("inputs", "check"));
        Assert.Contains("item CountProducts states no `role`", workspace.Out.ToString());
        var layout = Layout.Find(new Context(TextWriter.Null, TextWriter.Null) { Root = workspace.Root });
        Assert.Equal(2, Inputs.Load(layout.Inputs, "shop/Filtering-Dapper", Frameworks.Load(layout)).Items.Count);
    }

    // ---- outcomes and causes

    [Fact]
    public void AReplyWithoutAFileIsNotDeliveredAndProtocolOneKeepsItsWord()
    {
        Assert.Equal(Items.NotDelivered, Items.Outcome("failed", [], withoutFile: true));
        Assert.Equal(Items.Rejected, Items.Outcome("failed", []));
        Assert.Equal(Items.LoudFailure, Items.Outcome("failed", [], withoutFile: true, oneWord: true));
        Assert.Equal(Items.LoudFailure, Items.Outcome("missing", [], oneWord: true));

        using var workspace = new Workspace();
        var run = Judged(workspace, """{ "reached": 0, "files": [], "errors": ["the reply holds no FILE line followed by a code block"], "items": [ { "name": "FindCheapProducts", "status": "failed" }, { "name": "CountProducts", "status": "failed" } ] }""");
        Assert.All(Items.ApplyOutcomes(run).Rows, row => Assert.Equal(Items.NotDelivered, row["outcome"]));
        var manifest = run.ReadManifest();
        manifest["protocol"] = "1";
        run.WriteManifest(manifest);
        Assert.All(Items.ApplyOutcomes(run).Rows, row => Assert.Equal(Items.LoudFailure, row["outcome"]));
    }

    [Theory]
    [InlineData("Shop.cs(136,1): error CS0116: A namespace cannot directly contain members", "error CS0116: A namespace cannot directly contain members")]
    [InlineData("X.java(8,38): error: cannot find symbol   symbol: class Y   location: class Z", "error: cannot find symbol symbol: class")]
    [InlineData("SqlException: Invalid object name 'x_c1.Orders'.", "SqlException: Invalid object name …")]
    [InlineData("QueryException: could not resolve property: CompanyId of: Shop.ShopOrder [from ShopOrder o where (o.X = 1)]", "QueryException: could not resolve property: … of: …")]
    [InlineData("a: AException: one ---> BException: two ---> CException: item 7 of 12", "a: AException: one ---> CException: item N of N")]
    [InlineData("", "(the verdict states no error)")]
    [InlineData(null, "(the verdict states no error)")]
    public void ASignatureHoldsTheMessageWithoutWhatNamesOneInput(string? error, string signature) => Assert.Equal(signature, Causes.Signature(error));

    [Fact]
    public void TheSummaryGroupsWrongAttemptsByCause()
    {
        using var workspace = new Workspace();
        var run = Judged(workspace, """{ "reached": 3, "files": [ { "name": "A.cs" } ], "errors": [], "items": [ { "name": "FindCheapProducts", "status": "failed", "error": "SqlException: Invalid object name 'a'." }, { "name": "CountProducts", "status": "differs" } ] }""");
        Assert.Equal(0, workspace.Exp("summary", run.Folder, "--allow-unjudged"));
        var summary = File.ReadAllText(run.SummaryFile);
        Assert.Contains("| SqlException: Invalid object name … | 3 | 2 | 1 | EFCore 2 | `model-a` 2 | `c8dca64efe7-model-a-1` |", summary);
        Assert.Contains("| the query ran and returned other rows | 3 | 2 | 1 | EFCore 2 | `model-a` 2 | `c8dca64efe7-model-a-1` |", summary);
        Assert.Contains("2 wrong attempts, 2 causes.", summary);
        Assert.Contains("| `matrix` | `schema` | `model-a` | 1 | 1 | 0/2 (0.0 %) [none] | 0/2 (0.0 %) [none] | 0/4 (0.0 %) | 0/4 (0.0 %) |", summary);
        Assert.Contains("| `model-a` | EFCore | 1 | 0/2 (0.0 %) | 0/2 (0.0 %) | 0/4 (0.0 %) | 0/4 (0.0 %) |", summary);
        Assert.Contains("| Producer | correct | not delivered | rejected | flagged error |", RatedSummary(workspace, run));
    }

    private static string RatedSummary(Workspace workspace, RunFolder run)
    {
        Items.ApplyOutcomes(run);
        Assert.Equal(0, workspace.Exp("summary", run.Folder, "--allow-unjudged"));
        return File.ReadAllText(run.SummaryFile);
    }

    // ---- clusters and kappa

    /// <summary>Cells of one cluster are resampled together: with two clusters of opposite results the interval spans everything, however many cells they hold.</summary>
    [Fact]
    public void TheIntervalIsOverClustersAndNotOverCells()
    {
        using var workspace = new Workspace();
        var folder = workspace.PathOf("runs", "clusters");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "run.json"), """{ "protocol": "2", "seed": 5, "producers": ["model-a"] }""");
        var run = new RunFolder(folder);
        var cells = new List<Cell>();
        var ledger = new Tsv(Ledger.Columns);
        var items = new Tsv(Items.Columns);
        foreach (var (category, status) in new[] { ("Good", "agrees"), ("Bad", "differs") })
        {
            for (var n = 0; n < 6; n++)
            {
                var cell = new Cell(Cell.IdOf($"s/{category}{n}", "EFCore", "schema"), $"s/{category}{n}", "EFCore", "schema", "matrix", $"q|dotnet>dotnet|{category}");
                cells.Add(cell);
                var row = ledger.Add();
                (row["attempt"], row["cell"], row["n"], row["producer"], row["status"]) = (Ledger.AttemptId(cell.Id, "model-a", 1), cell.Id, "1", "model-a", "ok");
                var item = items.Add();
                (item["attempt"], item["cell"], item["item"], item["reached"], item["status"], item["reachedNormalized"], item["statusNormalized"]) = (row["attempt"], cell.Id, "X", "3", status, "3", status);
            }
        }

        Cell.Table(cells).Write(run.CellsFile);
        ledger.Write(run.LedgerFile);
        items.Write(run.ItemsFile);
        Assert.Equal(0, workspace.Exp("summary", run.Folder));
        Assert.Contains("| `model-a` | items that agree, per attempt | 6/12 (50.0 %) | 0.0 to 100.0 % | 12 | 2 |", File.ReadAllText(run.SummaryFile));
    }

    [Fact]
    public void KappaIsTheAgreementBeyondChance()
    {
        // Observed 0.7; yes shares 0.5 and 0.6; chance 0.5.
        Assert.Equal(0.4, Stats.Kappa(20, 15, 5, 10)!.Value, 9);
        Assert.Equal(1, Stats.Kappa(3, 4, 0, 0)!.Value, 9);
        Assert.Null(Stats.Kappa(5, 0, 0, 0));
        Assert.Null(Stats.Kappa(0, 0, 0, 0));
    }

    // ---- the rehearsal gate

    [Fact]
    public void AReportedRunNeedsAFinishedRehearsalOrStatesThatItHadNone()
    {
        using var workspace = new Workspace();
        var rehearsal = new RunFolder(workspace.Run("rehearsal", "model-a", 1));
        Assert.Equal("true", rehearsal.ReadManifest()["isRehearsal"]!.ToString());
        Assert.Contains("| Decision | (fill in) |", File.ReadAllText(Path.Combine(rehearsal.Folder, "rehearsal.md")));

        var cells = workspace.PathOf("cells.tsv");
        int Init(string name, params string[] options) =>
            workspace.Exp(["run", "init", workspace.PathOf("runs", name), "--cells", cells, "--producers", "model-a,model-b", "--attempts", "1", "--protocol", "test", .. options]);

        // None of the three, two of them, or an empty reason: refused.
        Assert.Equal(2, Init("bare"));
        Assert.Contains("--no-rehearsal", workspace.Error.ToString());
        Assert.Equal(2, Init("both", "--as-rehearsal", "--no-rehearsal", "x"));
        Assert.Equal(2, Init("empty", "--no-rehearsal", " "));

        // A rehearsal that waits, lacks its verdicts, its summary and its report.
        Assert.Equal(2, Init("early", "--rehearsal", rehearsal.Folder));
        var error = workspace.Error.ToString();
        Assert.Contains("rows have no reply", error);
        Assert.Contains("it has no summary.md", error);
        Assert.Contains("the section 'What was found' of rehearsal.md is not filled", error);
        Assert.False(Directory.Exists(workspace.PathOf("runs", "early")));

        // Made, judged, summarized and read.
        var ledger = rehearsal.ReadLedger();
        var items = new Tsv(Items.Columns);
        foreach (var row in ledger.Rows)
        {
            row["status"] = "ok";
            var item = items.Add();
            (item["attempt"], item["cell"], item["item"], item["reached"], item["reachedNormalized"]) = (row["attempt"], row["cell"], "X", "3", "3");
        }

        ledger.Write(rehearsal.LedgerFile);
        items.Write(rehearsal.ItemsFile);
        Assert.Equal(0, workspace.Exp("summary", rehearsal.Folder));
        Assert.Contains("this run is a rehearsal", File.ReadAllText(rehearsal.SummaryFile));
        string Report(string decision) => $"# Rehearsal\n\n| | |\n|---|---|\n| Decision | {decision} |\n| Date | 2026-12-24 |\n\n## What was read\n\nAll replies.\n\n## What was found\n\nNothing.\n\n## What was changed\n\nNothing.\n";
        File.WriteAllText(Path.Combine(rehearsal.Folder, "rehearsal.md"), Report("no-go"));
        Assert.Equal(2, Init("nogo", "--rehearsal", rehearsal.Folder));
        Assert.Contains("the decision in rehearsal.md is 'no-go'", workspace.Error.ToString());
        File.WriteAllText(Path.Combine(rehearsal.Folder, "rehearsal.md"), Report("go").Replace("\n", "\r\n", StringComparison.Ordinal));
        Assert.Equal(0, Init("reported", "--rehearsal", rehearsal.Folder));
        Assert.Contains("Not in the rehearsal rehearsal: producer model-b.", workspace.Out.ToString());
        var entry = new RunFolder(workspace.PathOf("runs", "reported")).ReadManifest()["rehearsal"]!;
        Assert.Equal(("runs/rehearsal", "go", "2026-12-24", "producer model-b"), (entry["run"]!.ToString(), entry["decision"]!.ToString(), entry["date"]!.ToString(), entry["notRehearsed"]![0]!.ToString()));

        // Without a rehearsal the reason is a deviation.
        Assert.Equal(0, Init("without", "--no-rehearsal", "the same set-up ran the day before"));
        Assert.Contains("had no rehearsal (METHODOLOGY 11): the same set-up", new RunFolder(workspace.PathOf("runs", "without")).ReadManifest()["deviations"]![0]!.ToString());
    }

    [Fact]
    public void ABuildOfTheWorkingTreeTakesPartOnlyInARehearsal()
    {
        using var workspace = new Workspace();
        File.WriteAllText(workspace.PathOf("producers", "model-b.json"), """{ "key": "model-b", "protocol": "openai", "check": true }""");
        var init = new[] { "--cells", workspace.PathOf("cells.tsv"), "--producers", "model-b", "--attempts", "1", "--protocol", "test" };
        workspace.Run("first", "model-a", 1);
        Assert.Equal(2, workspace.Exp(["run", "init", workspace.PathOf("runs", "reported"), .. init, "--no-rehearsal", "x"]));
        Assert.Contains("model-b is a check of a build that is no released version", workspace.Error.ToString());
        Assert.Equal(0, workspace.Exp(["run", "init", workspace.PathOf("runs", "check"), .. init, "--as-rehearsal"]));
    }

    // ---- the sheet of a person

    [Fact]
    public void ASheetHidesTheProducerAndItsAnswersAreImportedByTheKey()
    {
        using var workspace = new Workspace();
        var run = Judged(workspace, """{ "reached": 3, "files": [ { "name": "A.cs" } ], "items": [ { "name": "FindCheapProducts", "status": "agrees" }, { "name": "CountProducts", "status": "differs", "expected": 1, "actual": 2, "missingRows": [], "extraRows": [[7, "<b>"]], "sql": "SELECT 1 FROM x_c8dca64efe7_model_a_1_n.T" } ] }""");
        Assert.Equal(2, workspace.Exp("rate", "sheet", run.Folder, "--rater", "Jane Roe"));
        Assert.Equal(0, workspace.Exp("rate", "sheet", run.Folder, "--rater", "p1", "--inputs", workspace.PathOf("inputs")));
        var folder = Path.Combine(run.Work, "rate-p1");
        var sheet = File.ReadAllText(Path.Combine(folder, "sheet.html"));
        Assert.DoesNotContain("model-a", sheet);
        Assert.DoesNotContain("model_a", sheet);
        Assert.Contains("Names are trimmed by (hidden).", sheet);
        Assert.Contains("[7,&quot;&lt;b&gt;&quot;]", sheet);
        Assert.Contains("SELECT 1 FROM {{schema}}.T", sheet);
        Assert.DoesNotContain("%%", sheet);
        var key = Tsv.Read(Path.Combine(folder, "key.tsv"));
        Assert.Equal(["1", "2"], key.Rows.Select(row => row["id"]));
        Assert.All(key.Rows, row => Assert.Equal("CountProducts", row["item"]));
        Assert.Equal(("2", "2"), (run.ReadManifest()["ratingSamples"]![0]!["of"]!.ToString(), run.ReadManifest()["ratingSamples"]![0]!["strata"]![0]!["drawn"]!.ToString()));

        var answers = workspace.PathOf("answers.tsv");
        File.WriteAllText(answers, "id\trater\tnamed\tquote\n1\tp1\tyes\tNames are trimmed.\n2\tp1\tno\t\n");
        Assert.Equal(1, workspace.Exp("rate", "import", run.Folder, answers));
        Assert.Contains("run.json does not say who p1 is", workspace.Out.ToString());
        Assert.False(File.Exists(run.RatingsFile));
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, answers, "--rater-is", "person"));
        Assert.Equal("person", run.ReadManifest()["raters"]!["p1"]!["kind"]!.ToString());
        var ratings = Tsv.Read(run.RatingsFile);
        Assert.Equal(key.Rows.Select(row => row["attempt"]), ratings.Rows.Select(row => row["attempt"]));

        // A model that rates the same items: the summary says who is who and how far they agree.
        var form = new Tsv(RateExport.Columns);
        foreach (var row in key.Rows)
        {
            var rating = form.Add();
            (rating["attempt"], rating["item"], rating["rater"], rating["named"]) = (row["attempt"], row["item"], "m1", "no");
        }

        form.Write(workspace.PathOf("m1.tsv"));
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, workspace.PathOf("m1.tsv"), "--rater-is", "model:rater-model"));
        Assert.Equal(0, workspace.Exp("summary", run.Folder, "--allow-unjudged"));
        var summary = File.ReadAllText(run.SummaryFile);
        Assert.Contains("| `p1` | a person | 2 | 1 | 1 | 2 of 2 items, seed 20261208 |", summary);
        Assert.Contains("| `m1` | a model, rater-model | 2 | 0 | 2 | not recorded as a sample |", summary);
        Assert.Contains("| `m1`, `p1` | 2 | 0 | 1 | 0 | 1 | 1/2 (50.0 %) | 0.00 |", summary);
        Assert.DoesNotContain("No rater is recorded as a person", summary);

        // The item the two read differently goes on a sheet for a third reading: no sample, and not to a rater who read it.
        Assert.Equal(("unresolved", "silent error"), (Outcome("1"), Outcome("2")));
        Assert.Equal(0, workspace.Exp("rate", "sheet", run.Folder, "--rater", "p1", "--unresolved", "--inputs", workspace.PathOf("inputs")));
        Assert.Contains("No item is unresolved and not read by p1", workspace.Out.ToString());
        Assert.Equal(0, workspace.Exp("rate", "sheet", run.Folder, "--rater", "p2", "--unresolved", "--inputs", workspace.PathOf("inputs")));
        var third = Tsv.Read(Path.Combine(run.Work, "rate-p2-unresolved", "key.tsv"));
        Assert.Equal([key.Rows[0]["attempt"]], third.Rows.Select(row => row["attempt"]));
        Assert.StartsWith("Rating sheet of p2, 1 items\n", File.ReadAllText(Path.Combine(run.Work, "rate-p2-unresolved", "sheet.txt")));
        Assert.DoesNotContain(run.ReadManifest()["ratingSamples"]!.AsArray(), sample => sample!["rater"]!.ToString() == "p2");
        File.WriteAllText(answers, "id\trater\tnamed\tquote\n1\tp2\tno\t\n");
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, answers, "--rater-is", "person", "--key", Path.Combine(run.Work, "rate-p2-unresolved", "key.tsv")));
        Assert.Equal("silent error", Outcome("1"));

        string Outcome(string id) => Tsv.Read(run.ItemsFile).Rows.Single(row => row["attempt"] == key.Rows.Single(entry => entry["id"] == id)["attempt"] && row["item"] == "CountProducts")["outcome"];
    }

    [Fact]
    public void TheTextSheetHoldsTheSameItemsAndIsAnsweredInTheFile()
    {
        using var workspace = new Workspace();
        var run = Judged(workspace, """{ "reached": 3, "files": [ { "name": "A.cs" } ], "items": [ { "name": "FindCheapProducts", "status": "agrees" }, { "name": "CountProducts", "status": "differs", "expected": 1, "actual": 2, "missingRows": [], "extraRows": [[7, "<b>"]], "sql": "SELECT 1 FROM x_c8dca64efe7_model_a_1_n.T" } ] }""");
        Assert.Equal(0, workspace.Exp("rate", "sheet", run.Folder, "--rater", "p1", "--inputs", workspace.PathOf("inputs")));
        var folder = Path.Combine(run.Work, "rate-p1");
        var file = Path.Combine(folder, "sheet.txt");
        var sheet = File.ReadAllText(file);
        Assert.StartsWith("Rating sheet of p1, 2 items\n", sheet);
        Assert.DoesNotContain("model-a", sheet);
        Assert.DoesNotContain("model_a", sheet);
        Assert.DoesNotContain("%%", sheet);
        Assert.Contains("ITEM 2 of 2\n", sheet);
        Assert.Contains("\n--- What the reply says: its report ---\n REPORT:\n", sheet);
        Assert.Contains("Names are trimmed by (hidden).", sheet);
        Assert.Contains("\n   [7,\"<b>\"]\n", sheet);
        Assert.Contains("\n SELECT 1 FROM {{schema}}.T\n", sheet);

        // What the page shows closed stands once: the second item of the same input and reply names the first.
        var second = sheet[sheet.IndexOf("ITEM 2 of 2\n", StringComparison.Ordinal)..];
        Assert.Contains("\n--- What the reply says: its report ---\n REPORT:\n", second);
        Assert.Contains("\n--- The input ---\n (the same as under ITEM 1)\n", second);
        Assert.Contains("\n--- The tables ---\n (the same as under ITEM 1)\n", second);
        Assert.Contains("\n--- The files of the reply ---\n (the same as under ITEM 1)\n", second);
        Assert.Equal(3, Regex.Matches(sheet, "the same as under ITEM").Count);

        // Every part of the page is a part of the text, in the order of the page.
        var page = File.ReadAllText(Path.Combine(folder, "sheet.html"));
        var titles = Regex.Matches(page, "<summary>(.*?)</summary>").Select(match => match.Groups[1].Value).ToList();
        Assert.Equal(12, titles.Count);
        Assert.Equal(titles, Regex.Matches(sheet, "(?m)^--- (.*) ---$").Select(match => match.Groups[1].Value));

        // An empty sheet answers nothing. A filled one is taken like the answers of the page, by the key.
        Assert.DoesNotContain(RateSheet.TextAnswers(file)!.Rows, row => row["named"].Length > 0);
        Assert.Null(RateSheet.TextAnswers(Path.Combine(folder, "key.tsv")));
        var filled = workspace.PathOf("filled.txt");
        File.WriteAllText(filled, sheet
            .Replace("ANSWER 1 (yes or no):", "ANSWER 1 (yes or no): Yes", StringComparison.Ordinal)
            .Replace("for yes):\n\n" + new string('=', 80) + "\nITEM 2", "for yes):\r\nNames are trimmed\r\nby (hidden).\r\n\r\n" + new string('=', 80) + "\r\nITEM 2", StringComparison.Ordinal)
            .Replace("ANSWER 2 (yes or no):", "ANSWER 2 (yes or no):\nno", StringComparison.Ordinal));
        Assert.Equal(0, workspace.Exp("rate", "import", run.Folder, filled, "--rater-is", "person"));
        var key = Tsv.Read(Path.Combine(folder, "key.tsv"));
        var ratings = Tsv.Read(run.RatingsFile);
        Assert.Equal(key.Rows.Select(row => (row["attempt"], "p1")), ratings.Rows.Select(row => (row["attempt"], row["rater"])));
        Assert.Equal([("yes", "Names are trimmed by (hidden)."), ("no", "")], ratings.Rows.Select(row => (row["named"], row["quote"])));

        // An answer that is neither yes nor no is a problem of the import, and nothing is written.
        File.WriteAllText(filled, sheet.Replace("ANSWER 1 (yes or no):", "ANSWER 1 (yes or no): maybe", StringComparison.Ordinal));
        Assert.Equal(1, workspace.Exp("rate", "import", run.Folder, filled));
        Assert.Contains("filled.txt, row 1: `named` is yes or no.", workspace.Out.ToString());
    }

    /// <summary>The page and the text sheet state one rubric: every paragraph of the page stands in the text, but for the sentence on the browser.</summary>
    [Fact]
    public void BothSheetsStateTheSameRubric()
    {
        var layout = OfRepository();
        var page = Text.Read(layout.Template("rate-sheet.html"));
        var text = Text.Read(layout.Template("rate-sheet.txt"));
        var rubric = page[page.IndexOf("</h1>", StringComparison.Ordinal)..page.IndexOf("%%ITEMS%%", StringComparison.Ordinal)];
        var paragraphs = Regex.Matches(rubric, "<(p|li)>(.*?)</(p|li)>").Select(match =>
            (match.Groups[1].Value == "li" ? "- " : string.Empty) + System.Net.WebUtility.HtmlDecode(Regex.Replace(match.Groups[2].Value, "<[^>]+>", string.Empty))
                .Replace(" The answers stay in this browser until you save them, so you can stop and go on later.", string.Empty, StringComparison.Ordinal)).ToList();
        Assert.Equal(4, paragraphs.Count);
        Assert.All(paragraphs, paragraph => Assert.Contains("\n" + paragraph + "\n", text));
    }

    [Fact]
    public void ASampleOfRatingsTakesTheStrataInTurn()
    {
        var items = new Tsv(Items.Columns);
        void Add(string producer, string population, int count)
        {
            for (var n = 0; n < count; n++)
            {
                var row = items.Add();
                (row["attempt"], row["producer"], row["population"], row["item"]) = ($"{producer}-{population}-{n}", producer, population, "X");
            }
        }

        Add("a", "matrix", 50);
        Add("a", "external", 2);
        Add("b", "matrix", 9);
        var (drawn, strata) = RateSheet.Draw(items.Rows, 12, "7");
        Assert.Equal([2, 5, 5], strata.Select(stratum => stratum.Drawn));
        Assert.Equal(12, drawn.Select(row => row["attempt"]).Distinct().Count());
        Assert.Equal(drawn.Select(row => row["attempt"]), RateSheet.Draw(items.Rows, 12, "7").Drawn.Select(row => row["attempt"]));
        Assert.Equal(61, RateSheet.Draw(items.Rows, 100, "7").Drawn.Count);
    }

    [Fact]
    public void ARehearsalHasEveryPopulationVariantAndTarget()
    {
        using var workspace = new Workspace();
        var list = workspace.PathOf("work", "r.tsv");
        Directory.CreateDirectory(workspace.PathOf("work"));
        var cells = new List<Cell>();
        foreach (var population in new[] { "matrix", "external" })
        {
            foreach (var variant in new[] { "schema", "no-schema" })
            {
                foreach (var target in new[] { "EFCore", "Dapper", "MyBatis", "Hibernate", "NHibernate" })
                {
                    cells.Add(new Cell(Cell.IdOf(population, target, variant), population, target, variant, population, "s"));
                }
            }
        }

        Cell.Table(cells).Write(list);
        Assert.Equal(0, workspace.Exp("sample", "--rehearsal-of", list, "--out", workspace.PathOf("work", "chosen.tsv")));
        var chosen = Cell.Read(workspace.PathOf("work", "chosen.tsv"));
        Assert.Equal(5, chosen.Count);
        Assert.Equal(4, chosen.Select(cell => (cell.Population, cell.Variant)).Distinct().Count());
        Assert.Equal(5, chosen.Select(cell => cell.Target).Distinct().Count());
        Assert.Equal(2, workspace.Exp("sample", "--rehearsal-of", list, "--quota", "1", "--out", list));
    }

    /// <summary>A run with two judged attempts of `model-a` over shop/Filtering-Dapper to EFCore, both with the given verdict.</summary>
    private static RunFolder Judged(Workspace workspace, string verdict)
    {
        var run = new RunFolder(workspace.Run());
        var ledger = run.ReadLedger();
        Directory.CreateDirectory(run.Verdicts);
        foreach (var attempt in new[] { "c8dca64efe7-model-a-1", "c8dca64efe7-model-a-2" })
        {
            Directory.CreateDirectory(run.Attempt(attempt));
            File.WriteAllText(run.Reply(attempt), Reply);
            ledger.Rows.Single(row => row["attempt"] == attempt)["status"] = "ok";
            File.WriteAllText(run.Verdict(attempt, normalized: false), verdict);
            File.WriteAllText(run.Verdict(attempt, normalized: true), verdict);
        }

        ledger.Write(run.LedgerFile);
        var layout = Layout.Find(new Context(TextWriter.Null, TextWriter.Null) { Root = workspace.Root });
        Items.Rewrite(run, Items.FromInputs(layout, layout.Inputs));
        return run;
    }
}
