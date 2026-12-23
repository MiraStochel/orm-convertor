using System.Text.RegularExpressions;
using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

public class SampleAndRenderTests
{
    /// <summary>The prompt of the cell c8dca64efe7 of the fixture. Its hash was also computed with sha256sum over the written file.</summary>
    private const string ExpectedSha256 = "a331fdaca418ee90a5e7bca3521060f335079c95bfa58f9ebf0e9e183c021237";

    [Fact]
    public void FixtureInputsAreValid()
    {
        using var workspace = new Workspace();
        Assert.Equal(0, workspace.Exp("inputs", "check", workspace.PathOf("inputs")));
        Assert.Equal("2 inputs, no problem.", workspace.Out.ToString().Trim());
    }

    [Fact]
    public void InputsCheckPrintsOneLinePerProblem()
    {
        using var workspace = new Workspace();
        var input = workspace.PathOf("inputs", "shop", "Filtering-Dapper");
        File.Delete(Path.Combine(input, "reference", "CountProducts.sql"));
        File.Delete(Path.Combine(input, "files", "Shop.cs"));
        var json = File.ReadAllText(Path.Combine(input, "input.json"))
            .Replace("\"lang\": \"sql\"", "\"lang\": \"tsql\"")
            .Replace("\"population\": \"matrix\"", "\"population\": \"development\"")
            .Replace("../_shared/shop-schema.sql", "../../vendor/Paging-Hibernate/schema.sql")
            .Replace("\"returns\": \"entity\"", "\"returns\": \"rows\"");
        File.WriteAllText(Path.Combine(input, "input.json"), json);
        File.Delete(workspace.PathOf("inputs", "vendor", "Paging-Hibernate", "NOTICE.md"));

        Assert.Equal(1, workspace.Exp("inputs", "check"));
        var lines = workspace.Out.ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Assert.Contains(lines, line => line.StartsWith("shop/Filtering-Dapper:") && line.Contains("reference/CountProducts.sql is missing"));
        Assert.Contains(lines, line => line.Contains("files/Shop.cs is missing"));
        Assert.Contains(lines, line => line.Contains("lang 'tsql'"));
        Assert.Contains(lines, line => line.Contains("`population` is 'development'"));
        Assert.Contains(lines, line => line.Contains("neither in the input nor in _shared"));
        Assert.Contains(lines, line => line.Contains("`returns` is 'rows'"));
        Assert.Contains(lines, line => line.StartsWith("vendor/Paging-Hibernate:") && line.Contains("NOTICE.md"));
        Assert.Equal("2 inputs, 7 problems.", lines[^1]);
    }

    /// <summary>
    /// The draw of the seed 20261208 with one pair per stratum. The expected pairs were computed
    /// by a second implementation of the generator in another runtime.
    /// </summary>
    [Fact]
    public void SampleIsTheSameDrawEveryTime()
    {
        using var workspace = new Workspace();
        workspace.Run();
        var expected = string.Join('\n',
            "cell\tinput\ttarget\tvariant\tpopulation\tstratum",
            "c8dca64efe7\tshop/Filtering-Dapper\tEFCore\tschema\tmatrix\tquery category|dotnet>dotnet|Filtering",
            "cc0bfd05ff7\tshop/Filtering-Dapper\tEFCore\tno-schema\tmatrix\tquery category|dotnet>dotnet|Filtering",
            "c69c01ce6e6\tshop/Filtering-Dapper\tHibernate\tschema\tmatrix\tquery category|dotnet>java|Filtering",
            "c9b5e9df39d\tshop/Filtering-Dapper\tHibernate\tno-schema\tmatrix\tquery category|dotnet>java|Filtering",
            "c8f1a02c461\tvendor/Paging-Hibernate\tMyBatis\tschema\texternal\tproject excerpt|java>java|Paging",
            "c97f42598a3\tvendor/Paging-Hibernate\tMyBatis\tno-schema\texternal\tproject excerpt|java>java|Paging",
            "cb3bafca634\tvendor/Paging-Hibernate\tNHibernate\tschema\texternal\tproject excerpt|java>dotnet|Paging",
            "c2d64d2d92f\tvendor/Paging-Hibernate\tNHibernate\tno-schema\texternal\tproject excerpt|java>dotnet|Paging",
            string.Empty);
        Assert.Equal(expected, File.ReadAllText(workspace.PathOf("cells.tsv")));

        var strata = Tsv.Read(workspace.PathOf("cells.strata.tsv"));
        Assert.Equal(["3", "2", "2", "3"], strata.Rows.Select(row => row["size"]));
        Assert.All(strata.Rows, row => Assert.Equal(("1", "1", "20261208"), (row["quota"], row["drawn"], row["seed"])));
    }

    [Fact]
    public void PopulationNamedWholeIsNotSampled()
    {
        using var workspace = new Workspace();
        var cells = workspace.PathOf("whole.tsv");
        Assert.Equal(0, workspace.Exp("sample", "--inputs", workspace.PathOf("inputs"), "--populations", "matrix", "--all", "external",
            "--targets", "Dapper,EFCore,MyBatis", "--variants", "schema", "--quota", "1", "--seed", "7", "--out", cells));
        var rows = Cell.Read(cells);
        Assert.Equal(["Dapper", "EFCore", "MyBatis"], rows.Where(cell => cell.Population == "external").Select(cell => cell.Target));
        Assert.Equal(2, rows.Count(cell => cell.Population == "matrix"));
        Assert.Contains(Tsv.Read(workspace.PathOf("whole.strata.tsv")).Rows, row => row["population"] == "external" && row["quota"] == "all");
    }

    /// <summary>
    /// An input made for named targets gives cells for those alone, and two items that call one
    /// query are one query of the call description, with the type an argument has where it is not null.
    /// </summary>
    [Fact]
    public void InputNamesItsTargetsAndItemsShareAQuery()
    {
        using var workspace = new Workspace();
        var file = workspace.PathOf("inputs", "shop", "Filtering-Dapper", "input.json");
        File.WriteAllText(file, File.ReadAllText(file)
            .Replace("\"call\": {", "\"targets\": [ \"EFCore\", \"MyBatis\" ],\n  \"call\": {")
            .Replace("\"name\": \"CountProducts\",\n      \"args\": { },", "\"name\": \"FindCheapProducts_NoLimit\",\n      \"query\": \"FindCheapProducts\",\n      \"args\": { \"maxPrice\": null, \"names\": [ \"Pen\" ], \"since\": \"2024-01-31T00:00:00\" },")
            .Replace("\"name\": \"CountProducts\",\r\n      \"args\": { },", "\"name\": \"FindCheapProducts_NoLimit\",\r\n      \"query\": \"FindCheapProducts\",\r\n      \"args\": { \"maxPrice\": null, \"names\": [ \"Pen\" ], \"since\": \"2024-01-31T00:00:00\" },"));
        Assert.Equal(0, workspace.Exp("inputs", "check", workspace.PathOf("inputs")));

        var cells = workspace.PathOf("named.tsv");
        Assert.Equal(0, workspace.Exp("sample", "--inputs", workspace.PathOf("inputs"), "--all", "matrix",
            "--targets", "all", "--variants", "schema", "--seed", "7", "--out", cells));
        Assert.Equal(["EFCore", "MyBatis"], Cell.Read(cells).Select(cell => cell.Target));

        var layout = Layout.Find(new Context(TextWriter.Null, TextWriter.Null) { Root = workspace.Root });
        var frameworks = Frameworks.Load(layout);
        var input = Inputs.Load(workspace.PathOf("inputs"), "shop/Filtering-Dapper", frameworks);
        Assert.Equal(["FindCheapProducts", "FindCheapProducts"], input.Items.Select(item => item.Query));
        var call = Renderer.Call(input, frameworks.Get("EFCore"));
        Assert.Single(Regex.Matches(call, "\n- `"));
        Assert.Contains("`maxPrice` (an integer, which may be null)", call);

        File.WriteAllText(file, File.ReadAllText(file).Replace("\"EFCore\", \"MyBatis\"", "\"Dapper\", \"Oracle\""));
        Assert.Equal(1, workspace.Exp("inputs", "check", workspace.PathOf("inputs")));
        Assert.Contains("the source of the input", workspace.Out.ToString());
        Assert.Contains("none of the six frameworks", workspace.Out.ToString());
    }

    [Fact]
    public void RunInitWritesManifestPromptsAndLedger()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run());
        var manifest = run.ReadManifest();
        Assert.Equal("test", manifest["protocol"]!.ToString());
        Assert.Equal(20261208, manifest["seed"]!.GetValue<long>());
        Assert.Equal("inputs", manifest["inputs"]!.ToString());
        Assert.Equal(["model-a", "model-b"], manifest["producers"]!.AsArray().Select(node => node!.ToString()));
        Assert.Equal(4, manifest["sampling"]!["strata"]!.AsArray().Count);
        foreach (var name in new[] { "sites", "environment", "deviations" })
        {
            Assert.Empty(manifest[name]!.AsArray());
        }

        var ledger = run.ReadLedger();
        Assert.Equal(8 * 2 * 2, ledger.Rows.Count);
        Assert.Equal(Ledger.Columns, ledger.Header);
        var first = ledger.Rows[0];
        Assert.Equal(("c8dca64efe7-model-a-1", "c8dca64efe7", "c8dca64efe7.md", ExpectedSha256, "1", "model-a"),
            (first["attempt"], first["cell"], first["prompt"], first["promptSha256"], first["n"], first["producer"]));
        Assert.All(ledger.Rows, row => Assert.Equal(string.Empty, row["status"]));
        Assert.All(ledger.Rows, row => Assert.Equal(row["promptSha256"], Text.Sha256OfTextFile(run.Prompt(row["cell"]))));

        // A run is initialized once, and a producer needs its settings file.
        Assert.Equal(2, workspace.Exp("run", "init", run.Folder, "--cells", workspace.PathOf("cells.tsv"), "--producers", "model-a", "--attempts", "1", "--protocol", "test", "--as-rehearsal"));
        Assert.Equal(2, workspace.Exp("run", "init", workspace.PathOf("runs", "other"), "--cells", workspace.PathOf("cells.tsv"), "--producers", "unknown", "--attempts", "1", "--protocol", "test", "--as-rehearsal"));
        Assert.Contains("producers/unknown.json", workspace.Error.ToString());
    }

    [Fact]
    public void PromptIsRenderedByteForByte()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run());
        var bytes = File.ReadAllBytes(run.Prompt("c8dca64efe7"));
        Assert.Equal(ExpectedSha256, Text.Sha256(bytes));
        Assert.DoesNotContain((byte)'\r', bytes);
        Assert.False(bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }));
        Assert.Equal((byte)'\n', bytes[^1]);

        var prompt = File.ReadAllText(run.Prompt("c8dca64efe7"));
        Assert.StartsWith("Translate Dapper 2.1.79 into Entity Framework Core 10.0.10. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Tables live in `{{schema}}`.\n", prompt);
        Assert.Contains("\n## Shape\n\n- EF Core shape.\n", prompt);
        Assert.Contains("Each query method takes the context (`DbContext ctx`) first", prompt);
        Assert.Contains("- `FindCheapProducts`: The caller passes the context (`DbContext ctx`) first and then exactly these arguments, in this order: `maxPrice` (an integer), `names` (a list of strings) and `since` (a date and time). It reads every row of the result by these fields, in this order: `ProductId`, `ProductName`. The query returns whole entities: each row is an instance of the entity class, read by its properties. The order of the rows is not compared.\n", prompt);
        Assert.Contains("- `CountProducts`: The caller passes the context (`DbContext ctx`) and no other argument. It reads every row of the result by these fields, in this order: `Total`. The query returns a projection:", prompt);
        Assert.Contains("The order of the rows is compared.\n\n## Database\n\n```sql\nCREATE TABLE {{schema}}.Product (", prompt);
        Assert.Contains("\nGO\n```\n\n## Input\n\nFILE: Shop.cs\n```csharp\nnamespace Shop;\n", prompt);
        Assert.Contains("\n```\n\nFILE: FindCheapProducts.sql\n```sql\nSELECT ProductId, ProductName, Price FROM {{schema}}.Product WHERE Price <= @maxPrice\n```\n", prompt);
        Assert.EndsWith("Roles: `CSharpEntity`, `CSharpQuery` and `SqlQuery`. End with `REPORT:`.\n", prompt);
        Assert.DoesNotContain("This note is not part of a prompt", prompt);

        // The variant without the schema has no description of the database, and a Java target calls the method in lower case.
        var java = File.ReadAllText(run.Prompt("c97f42598a3"));
        Assert.DoesNotContain("## Database", java);
        Assert.DoesNotContain("CREATE TABLE", java);
        Assert.Contains("Each mapper method takes one parameter", java);
        Assert.Contains("- `firstProducts`: The caller calls the mapper method with exactly these arguments, in this order: `count` (an integer).", java);
    }

    /// <summary>A byte order mark at the head of an input file or of the DDL does not enter the prompt.</summary>
    [Fact]
    public void ByteOrderMarkOfAnInputFileIsDropped()
    {
        using var workspace = new Workspace();
        foreach (var file in new[] { workspace.PathOf("inputs", "shop", "Filtering-Dapper", "files", "Shop.cs"), workspace.PathOf("inputs", "shop", "_shared", "shop-schema.sql") })
        {
            File.WriteAllBytes(file, [0xEF, 0xBB, 0xBF, .. File.ReadAllBytes(file)]);
        }

        var run = new RunFolder(workspace.Run());
        Assert.Equal(ExpectedSha256, Text.Sha256(File.ReadAllBytes(run.Prompt("c8dca64efe7"))));
        Assert.All(Directory.GetFiles(run.Prompts), file => Assert.DoesNotContain('﻿', File.ReadAllText(file)));
    }

    /// <summary>A slot name inside an inserted text - a source file, a call description - is text, not a slot.</summary>
    [Fact]
    public void SlotsAreFilledInOnePass()
    {
        using var workspace = new Workspace();
        var layout = Layout.Find(new Context(TextWriter.Null, TextWriter.Null) { Root = workspace.Root });
        var frameworks = Frameworks.Load(layout);
        var input = Inputs.Load(layout.Inputs, "shop/Filtering-Dapper", frameworks);
        var prompt = new Renderer(frameworks, layout.Forbidden()).Render(Template.Load(layout, "schema-1"), input, "NHibernate", "schema");
        Assert.Contains("// The text {{INPUT}} and {{CALL}} in a source file is not a slot.", prompt);
        Assert.Contains("## Call\n\nThe caller passes the open session and `maxPrice`. {{TARGET}} is no slot here.\n", prompt);
        Assert.DoesNotContain("Each query method takes", prompt);

        // A template names the variant it serves by its slots.
        Assert.Throws<ExpException>(() => new Renderer(frameworks, []).Render(Template.Load(layout, "schema-1"), input, "EFCore", "no-schema"));
        Assert.Throws<ExpException>(() => new Renderer(frameworks, []).Render(Template.Load(layout, "no-schema-1"), input, "EFCore", "schema"));
        Assert.Throws<ExpException>(() => new Renderer(frameworks, []).Render(Template.Parse("t", "=== prompt ===\n{{UNKNOWN}} {{INPUT}}"), input, "EFCore", "no-schema"));
    }

    [Fact]
    public void PromptWithForbiddenNameIsRefused()
    {
        using var workspace = new Workspace();
        File.AppendAllText(workspace.PathOf("inputs", "shop", "Filtering-Dapper", "files", "Shop.cs"), "// generated by OrmConvertor\n");
        var cells = workspace.PathOf("cells.tsv");
        Assert.Equal(0, workspace.Exp("sample", "--populations", "matrix", "--targets", "EFCore", "--variants", "schema", "--quota", "1", "--seed", "1", "--out", cells));
        Assert.Equal(2, workspace.Exp("run", "init", workspace.PathOf("runs", "refused"), "--cells", cells, "--producers", "model-a", "--attempts", "1", "--protocol", "test", "--as-rehearsal"));
        Assert.Contains("forbidden name 'ORMConvertor'", workspace.Error.ToString());
        Assert.False(Directory.Exists(workspace.PathOf("runs", "refused")));
    }

    [Fact]
    public void RenderFailsWhenAPromptOfTheLedgerWouldChange()
    {
        using var workspace = new Workspace();
        var run = new RunFolder(workspace.Run());
        File.Delete(run.Prompt("c8dca64efe7"));
        Assert.Equal(0, workspace.Exp("prompts", "render", run.Folder));
        Assert.Contains("8 prompts rendered, 1 written", workspace.Out.ToString());
        Assert.Equal(ExpectedSha256, Text.Sha256OfTextFile(run.Prompt("c8dca64efe7")));

        File.AppendAllText(workspace.PathOf("inputs", "shop", "Filtering-Dapper", "files", "Shop.cs"), "// changed\n");
        Assert.Equal(1, workspace.Exp("prompts", "render", run.Folder));
        Assert.Contains("c8dca64efe7: the prompt would change", workspace.Out.ToString());
        Assert.Contains("4 prompts would change. Nothing was written.", workspace.Out.ToString());
        Assert.Equal(ExpectedSha256, Text.Sha256OfTextFile(run.Prompt("c8dca64efe7")));

        // Before the first attempt of a cell the ledger may follow the input. After it, never.
        var ledger = run.ReadLedger();
        ledger.Rows.First(row => row["cell"] == "c69c01ce6e6")["status"] = "ok";
        ledger.Write(run.LedgerFile);
        Assert.Equal(1, workspace.Exp("prompts", "render", run.Folder, "--update-unattempted"));
        Assert.Contains("1 prompts would change", workspace.Out.ToString());
        ledger.Rows.First(row => row["cell"] == "c69c01ce6e6")["status"] = string.Empty;
        ledger.Write(run.LedgerFile);
        Assert.Equal(0, workspace.Exp("prompts", "render", run.Folder, "--update-unattempted"));
        Assert.NotEqual(ExpectedSha256, run.ReadLedger().Rows[0]["promptSha256"]);
        Assert.Equal(run.ReadLedger().Rows[0]["promptSha256"], Text.Sha256OfTextFile(run.Prompt("c8dca64efe7")));
    }

    /// <summary>The templates of the folder itself render for every target, with every slot filled and the report of the reply format.</summary>
    [Fact]
    public void TemplatesOfTheFolderRenderForEveryTarget()
    {
        using var workspace = new Workspace();
        var real = Layout.Find(new Context(TextWriter.Null, TextWriter.Null), AppContext.BaseDirectory);
        Assert.NotEqual(Path.GetFullPath(workspace.Root), real.Root);
        var frameworks = Frameworks.Load(real);
        Assert.Equal(["Dapper", "EFCore", "NHibernate", "Hibernate", "EclipseLink", "MyBatis"], frameworks.All.Select(framework => framework.Id));
        Assert.Equal(["2.1.79", "10.0.10", "5.7.0", "7.4.5.Final", "5.0.0", "3.5.19"], frameworks.All.Select(framework => framework.Version));
        var renderer = new Renderer(frameworks, real.Forbidden());
        Assert.Equal(["ORMConvertor", "ORMorpher", "orm-convertor"], real.Forbidden());

        foreach (var (variant, template) in new[] { ("schema", "schema-1"), ("no-schema", "no-schema-1") })
        {
            foreach (var target in frameworks.All)
            {
                var input = Inputs.Load(workspace.PathOf("inputs"), "vendor/Paging-Hibernate", frameworks);
                input.Source = target.Id == "Hibernate" ? "EclipseLink" : "Hibernate";
                var prompt = renderer.Render(Template.Load(real, template), input, target.Id, variant);
                Assert.DoesNotMatch(new Regex(@"\{\{[A-Z_]+\}\}"), prompt);
                Assert.DoesNotContain("=== ", prompt);
                Assert.Contains($"Translate it into {target.Name} {target.Version}", prompt);
                Assert.Contains("schema `{{schema}}`", prompt);
                Assert.Equal(variant == "schema", prompt.Contains("## The database"));
                Assert.Contains(string.Join(", ", target.Roles.Take(target.Roles.Count - 1).Select(role => $"`{role}`")) + $" and `{target.Roles[^1]}`", prompt);
                Assert.Contains("```json\n{\n  \"model\": \"<the name and version of the model you are>\",\n  \"toolsUsed\": [],\n  \"sourcesConsulted\": [],\n  \"contextUsed\": [],\n  \"assumptions\": []\n}\n```", prompt);
                Assert.DoesNotContain("secondsWorked", prompt);
            }
        }
    }
}
