using System.Text.Json;
using System.Text.RegularExpressions;
using Model;
using OrmConvertor.Factories;
using ORMConvertorAPI.Data;
using SampleData;
using Tests.Database;
using Tests.Differential;
using Tests.Experiment;

namespace Tests.Foreign;

/// <summary>
/// The web channel of decision 189: the prompt of a cell, the reading of a reply, the trace of a
/// search, an attempt from its prompt to an artifact or a row, and the summary that pairs the
/// attempts with the tool. Two cases are runs on demand - writing the prompts of a run and
/// importing its replies -, which skip without <c>ORMCONVERTOR_LLM_RUN</c>; the rest needs no
/// database and no model.
/// </summary>
public class WebAttemptTest(ITestOutputHelper output)
{
    private static readonly ForeignKey TrialKey = new(ForeignKey.Matrix, "AggregationGroupingAndHaving");

    [Fact]
    public void ThePromptsAreWrittenWhereAsked()
    {
        var run = WebAttempts.RunDirectory;
        if (run is null)
        {
            Assert.Skip($"No run of the web channel configured: set {WebAttempts.RunVariable} to its directory, with a {WebCell.FileName} in it (decision 189).");
        }

        var ids = WebAttempts.Prepare(run);
        foreach (var id in ids)
        {
            output.WriteLine(Path.Combine(WebAttempts.AttemptDirectory(run, id), WebAttempts.PromptFileName));
        }

        output.WriteLine($"{ids.Count} prompts; the measurements go into {Path.Combine(run, WebAttempts.AttemptsFileName)}.");
        Assert.NotEmpty(ids);
    }

    [Fact]
    public void TheRepliesAreImportedWhereAsked()
    {
        var run = WebAttempts.RunDirectory;
        if (run is null)
        {
            Assert.Skip($"No run of the web channel configured: set {WebAttempts.RunVariable} to its directory (decision 189).");
        }

        var report = WebAttempts.Import(run);
        output.WriteLine($"imported: {report.Imported.Count}; without an artifact: {report.WithoutArtifact.Count}; waiting for a reply: {report.Pending.Count}");
        foreach (var id in report.WithoutArtifact)
        {
            output.WriteLine($"  level 0: {id}");
        }

        foreach (var id in report.Pending)
        {
            output.WriteLine($"  no reply yet: {id}");
        }

        var failures = report.Refused.Select(refused => $"{refused.Id} refused - {refused.Trace}; make the attempt again in a new conversation").Concat(report.Problems).ToList();
        if (failures.Count > 0)
        {
            Assert.Fail(string.Join(Environment.NewLine, failures));
        }
    }

    [Fact]
    public void APromptCarriesTheInputTheVersionsAndTheCallButNoTraceOfTheRepository()
    {
        using var temp = new TempDirectory();
        var directory = ExportOne(temp.Path, TrialKey, ORMEnum.Dapper);

        var template = WebTemplate.Load(WebTemplate.ForVariant["zero-shot"]);
        var prompt = WebPrompt.Render(template, directory, ORMEnum.EFCore);
        output.WriteLine(prompt);

        Assert.Equal(prompt, WebPrompt.Render(template, directory, ORMEnum.EFCore));
        Assert.Contains($"Entity Framework Core {DescriptorFactory.Create(ORMEnum.EFCore).Version}", prompt);
        Assert.Contains($"Dapper {DescriptorFactory.Create(ORMEnum.Dapper).Version}", prompt);
        Assert.Contains("FILE: Shop.cs", prompt);
        Assert.Contains("FROM {{schema}}.ShopOrderLines AS ol", prompt);
        Assert.Contains("`DbContext ctx`", prompt);
        Assert.Contains("`ProductId`, `Total`, `Lines`", prompt);
        Assert.Contains("`CSharpEntity`, `CSharpQuery` and `SqlQuery`", prompt);
        Assert.Contains("REPORT:", prompt);
        Assert.Contains("no memory of other conversations", prompt);
        Assert.Contains("do not read or write files on any computer", prompt);
        Assert.Contains("do not open any repository", prompt);
        Assert.Contains("one document in the form given at the end of this message, and nothing else", prompt);
        Assert.Contains("\"contextUsed\": []", prompt);
        Assert.DoesNotContain("{{SHAPE}}", prompt);
        Assert.DoesNotContain("\r", prompt);
        Assert.DoesNotContain(TrialKey.ToString(), prompt);
        Assert.All(WebPrompt.TraceNames, name => Assert.DoesNotContain(name, prompt, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void TheCallOfAQueryWithParametersNamesThemInTheOrderTheCallerBindsThem()
    {
        using var temp = new TempDirectory();
        var directory = ExportOne(temp.Path, new ForeignKey(ForeignKey.Matrix, "PaginationWithBoundCounts"), ORMEnum.Hibernate);

        var prompt = WebPrompt.Render(WebTemplate.Load(WebTemplate.ForVariant["zero-shot"]), directory, ORMEnum.MyBatis);

        Assert.Contains("with exactly these arguments, in this order: `skip` (a 32-bit integer) and `take` (a 32-bit integer).", prompt);
        Assert.Contains("whole entities", prompt);
    }

    [Fact]
    public void EveryTargetIsDescribedWithEveryRoleItTakes()
    {
        Assert.All(WebTemplate.ForVariant.Values, id =>
        {
            var template = WebTemplate.Load(id);
            Assert.All(Enum.GetValues<ORMEnum>(), target =>
            {
                Assert.True(template.Shapes.ContainsKey(target), $"The template {id} describes no answer for {target}.");
                Assert.All(WebPrompt.Roles(target), role => Assert.Contains($"`{role}`", template.Shapes[target]));
            });
        });
    }

    /// <summary>A template a recorded run may name stays readable after a newer one took its place (decision 189).</summary>
    [Theory]
    [InlineData("web-zero-shot-1")]
    [InlineData("web-zero-shot-2")]
    [InlineData("web-zero-shot-3")]
    [InlineData("web-zero-shot-4")]
    [InlineData("web-few-shot-1")]
    [InlineData("web-few-shot-2")]
    [InlineData("web-few-shot-3")]
    [InlineData("web-schema-1")]
    public void EveryTemplateStaysReadable(string id)
    {
        var template = WebTemplate.Load(id);

        Assert.Equal(id, template.Id);
        Assert.Contains("{{INPUT}}", template.Prompt);
        Assert.Equal(Enum.GetValues<ORMEnum>().Length, template.Shapes.Count);
    }

    /// <summary>Every input the export writes goes into a prompt of every variant, and no prompt names the repository or the tool - the excerpts' marker included (decision 189).</summary>
    [Fact]
    public void EveryInputGoesIntoAPromptWithoutATrace()
    {
        using var temp = new TempDirectory();
        ForeignInputs.Export(temp.Path);
        var templates = WebTemplate.ForVariant.Values.Select(WebTemplate.Load).ToList();

        var directories = Directory.GetDirectories(temp.Path);
        Assert.NotEmpty(directories);

        foreach (var directory in directories)
        {
            var source = Enum.Parse<ORMEnum>(JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, ForeignInputs.ManifestFileName))).RootElement.GetProperty("source").GetString()!);
            var target = Enum.GetValues<ORMEnum>().First(framework => framework != source);
            foreach (var template in templates)
            {
                // The variant schema has no prompt for a key the tool reads no catalog for (decision 207).
                if (template.Prompt.Contains(WebPrompt.DatabaseSlot, StringComparison.Ordinal) && ForeignInputs.SchemaOf(directory) is null)
                {
                    continue;
                }

                _ = WebPrompt.Render(template, directory, target);
            }
        }
    }

    /// <summary>
    /// The export writes the DDL of the catalog the tool reads beside the input (decision 207): the
    /// fixture's tables for a key of the matrix, the excerpted project's for a case study, nothing
    /// for an example written for the tool; statements that write rows stay out.
    /// </summary>
    [Fact]
    public void TheExportWritesTheDdlOfTheCatalogBesideTheInput()
    {
        using var temp = new TempDirectory();

        var matrix = ExportOne(temp.Path, TrialKey, ORMEnum.Dapper);
        var ddl = ForeignInputs.SchemaOf(matrix);
        Assert.NotNull(ddl);
        Assert.Contains("CREATE TABLE", ddl);
        Assert.Contains("{{schema}}", ddl);
        Assert.Contains("ShopOrders", ddl);
        Assert.DoesNotContain("INSERT", ddl, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(ForeignInputs.SchemaFileName, JsonDocument.Parse(File.ReadAllText(Path.Combine(matrix, ForeignInputs.ManifestFileName))).RootElement.GetProperty("schema").GetString());

        var study = Examples.GetExamples.First(example => Examples.RealProjectKeys.Contains(example.Key));
        var caseStudy = ExportOne(temp.Path, new ForeignKey(ForeignKey.Example, study.Key), study.SourceOrm);
        var project = ForeignInputs.SchemaOf(caseStudy);
        Assert.NotNull(project);
        Assert.Contains("CREATE TABLE", project);
        Assert.Contains("{{schema}}", project);

        var written = Examples.GetExamples.First(example => !Examples.RealProjectKeys.Contains(example.Key));
        var forTheTool = ExportOne(temp.Path, new ForeignKey(ForeignKey.Example, written.Key), written.SourceOrm);
        Assert.Null(ForeignInputs.SchemaOf(forTheTool));
        Assert.False(File.Exists(Path.Combine(forTheTool, ForeignInputs.SchemaFileName)));
    }

    /// <summary>
    /// The DDL of the LDBC and of the FIBEN catalog carries the foreign keys beside the tables:
    /// the catalog the tool reads declares them, in a script of their own, and a model handed the
    /// variant schema is given no less than the tool reads (T4).
    /// </summary>
    [Theory]
    [InlineData(ForeignKey.Ldbc, "FK_Person_LocationCity", "{{schema}}_ldbc")]
    [InlineData(ForeignKey.Fiben, "FK_DISCLOSURE_ACCOUNTSPAYABLEANDACCRUEDLIABILITIES", "{{schema}}")]
    public void TheDdlOfACatalogCarriesItsForeignKeys(string kind, string constraint, string schema)
    {
        var ddl = ForeignInputs.SchemaScript(new ForeignKey(kind, "any"));

        Assert.NotNull(ddl);
        Assert.Contains("CREATE TABLE", ddl);
        Assert.Contains("FOREIGN KEY", ddl);
        Assert.Contains(constraint, ddl);
        Assert.Contains($"REFERENCES [{schema}].", ddl);
        Assert.True(ddl.IndexOf("CREATE TABLE", StringComparison.Ordinal) < ddl.IndexOf("FOREIGN KEY", StringComparison.Ordinal));
        Assert.DoesNotContain("INSERT", ddl, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The variant schema is zero-shot with the DDL as one more section (decision 207); a key without DDL has no prompt of it, by name.</summary>
    [Fact]
    public void ASchemaPromptCarriesTheDdlAndAKeyWithoutOneHasNoPromptOfIt()
    {
        using var temp = new TempDirectory();
        var template = WebTemplate.Load(WebTemplate.ForVariant["schema"]);

        var directory = ExportOne(temp.Path, TrialKey, ORMEnum.Dapper);
        var prompt = WebPrompt.Render(template, directory, ORMEnum.EFCore);
        Assert.Contains("## The database", prompt);
        Assert.Contains("```sql\n", prompt);
        Assert.Contains("CREATE TABLE", prompt);
        Assert.Contains("Every table of the input lives in the schema `{{schema}}`", prompt);
        Assert.Contains("carries no `assembly` attribute", WebTemplate.Load(WebTemplate.ForVariant["zero-shot"]).Shapes[ORMEnum.NHibernate]);

        var written = Examples.GetExamples.First(example => !Examples.RealProjectKeys.Contains(example.Key));
        var forTheTool = ExportOne(temp.Path, new ForeignKey(ForeignKey.Example, written.Key), written.SourceOrm);
        var refused = Assert.Throws<InvalidOperationException>(() => WebPrompt.Render(template, forTheTool, ORMEnum.EFCore));
        Assert.Contains(ForeignInputs.SchemaFileName, refused.Message);
    }

    /// <summary>A cell may name the set it belongs to (decision 207); the column is optional and reaches the table of attempts.</summary>
    [Fact]
    public void ACellMayNameItsSet()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, WebCell.FileName);
        File.WriteAllLines(file,
        [
            "answers\tsource\ttarget\tvariant\tset",
            "matrix:AggregationGroupingAndHaving\tDapper\tEFCore\tzero-shot\tbasic",
            "matrix:AggregationGroupingAndHaving\tDapper\tEFCore\tschema\t",
        ]);

        var cells = WebCell.Read(file);
        Assert.Equal(["basic", ""], cells.Select(cell => cell.Set));
        Assert.Contains("set", WebAttempts.Columns);

        File.WriteAllLines(file, ["answers\tsource\ttarget\tvariant", "matrix:AggregationGroupingAndHaving\tDapper\tEFCore\tfew-shot"]);
        Assert.Equal(string.Empty, Assert.Single(WebCell.Read(file)).Set);
    }

    /// <summary>
    /// The variant few-shot (decisions 175 and 189): three examples of the cell's direction in the
    /// order of the matrix, the measured key not among them, and - the input being over the examples'
    /// own domain - the queries alone: no entity class in the target's form, the placeholder kept.
    /// </summary>
    [Fact]
    public void AFewShotPromptCarriesThreeExamplesOfItsDirectionWithoutTheMeasuredKeyAndWithoutTheSharedDomain()
    {
        using var temp = new TempDirectory();
        var directory = ExportOne(temp.Path, TrialKey, ORMEnum.Dapper);
        var template = WebTemplate.Load(WebTemplate.ForVariant["few-shot"]);

        var prompt = WebPrompt.Render(template, directory, ORMEnum.EFCore);
        output.WriteLine(prompt);
        var examples = ExamplesSection(prompt);

        Assert.Equal(prompt, WebPrompt.Render(template, directory, ORMEnum.EFCore));
        Assert.Contains("### Example 3", examples);
        Assert.DoesNotContain("### Example 4", examples);
        Assert.Contains("FILE: FindProjection.sql\n", examples);
        Assert.Contains("FILE: FindProjectionQuery.cs | CSharpQuery\n", examples);
        Assert.Contains("FILE: FindFilteringQuery.cs | CSharpQuery\n", examples);
        Assert.Contains("FILE: FindJoinOverTwoColumnsQuery.cs | CSharpQuery\n", examples);

        // The examples show the form the answer takes (decision 204): a whole file, not a bare method.
        Assert.Contains("using Microsoft.EntityFrameworkCore;\n\nnamespace Shop;\n\npublic static class FindFilteringQuery\n{\n    public static IQueryable<ShopOrderLine> FindFiltering(DbContext ctx)", examples);
        Assert.DoesNotContain(TrialKey.Id, examples);
        Assert.DoesNotContain("CSharpEntity", examples);
        Assert.Contains("the examples show the queries alone", examples);
        Assert.Contains(ForeignInputs.SchemaPlaceholder, examples);
        Assert.DoesNotContain(TestDatabase.SchemaName, prompt);
        Assert.Contains("FILE: FindAggregationGroupingAndHaving.sql\n", prompt[prompt.IndexOf("## The input", StringComparison.Ordinal)..]);
    }

    /// <summary>An input over another domain - a query of the FIBEN catalog - gets the entity classes of the examples translated once, before the three queries.</summary>
    [Fact]
    public void AFewShotPromptOfAnInputOverAnotherDomainTranslatesTheEntityClassesOnce()
    {
        var key = new ForeignKey(ForeignKey.Fiben, FibenSample.Queries[0].Key);
        using var temp = new TempDirectory();
        var directory = ExportOne(temp.Path, key, ORMEnum.Dapper);

        var prompt = WebPrompt.Render(WebTemplate.Load(WebTemplate.ForVariant["few-shot"]), directory, ORMEnum.Hibernate);
        var examples = ExamplesSection(prompt);

        Assert.Contains("### The entity classes of the examples", examples);
        Assert.Equal(1, Regex.Matches(examples, Regex.Escape("FILE: Shop.cs\n")).Count);
        Assert.Equal(1, Regex.Matches(examples, Regex.Escape("FILE: ShopOrderLine.java | JavaEntity\n")).Count);
        Assert.Contains("FILE: FindProjectionQuery.java | JavaQuery\n", examples);
        Assert.Contains("package Shop;\n\nimport jakarta.persistence.EntityManager;\nimport jakarta.persistence.Query;\n\npublic final class FindProjectionQuery {", examples);
        Assert.Contains("FILE: FindProjection.jpql | JpqlQuery\n", examples);
        Assert.Contains("### Example 3", examples);
        Assert.DoesNotContain("### Example 4", examples);
        Assert.DoesNotContain(key.ToString(), prompt);
    }

    /// <summary>Every direction has one example more than a prompt takes, so that three remain when the measured key is one of them (decision 175).</summary>
    [Fact]
    public void EveryDirectionHasOneExampleMoreThanAPromptTakes()
    {
        foreach (var source in Enum.GetValues<ORMEnum>())
        {
            foreach (var target in Enum.GetValues<ORMEnum>().Where(framework => framework != source))
            {
                var examples = WebExamples.Of(source, target, measured: null);
                Assert.True(examples.Count >= WebExamples.PerPrompt + 1, $"{source} → {target} has {examples.Count} examples; a prompt takes {WebExamples.PerPrompt} and one may be the measured key.");
                Assert.Equal(WebExamples.PerPrompt, WebExamples.Of(source, target, examples[0].Artifact.Key).Count + (examples.Count - WebExamples.PerPrompt - 1));
            }
        }
    }

    /// <summary>
    /// The examples are hand-written artifacts of the path, every one written to reach the fourth
    /// level and agree, every target has one per example query, and the examples of a target carry
    /// one and the same domain - which is what lets a prompt translate it once.
    /// </summary>
    [Fact]
    public void TheExamplesAreArtifactsOfThePathAndThoseOfATargetShareOneDomain()
    {
        var expected = ForeignArtifactPathTest.Expected();

        Assert.All(WebExamples.Artifacts, artifact =>
        {
            var row = Assert.Single(expected, candidate => candidate.Id == artifact.Id);
            Assert.Equal((ForeignLevel.Ran, ForeignVerdict.Agrees), (row.Reached, row.Outcome));
            Assert.Equal("human", artifact.Producer);
            Assert.Equal(ForeignKey.Matrix, artifact.Key.Kind);
            Assert.NotEmpty(WebExamples.QueryUnits(artifact));
            Assert.NotEmpty(WebExamples.DomainUnits(artifact));
        });

        Assert.Equal(Enum.GetValues<ORMEnum>().Order(), WebExamples.Artifacts.Select(artifact => artifact.Target).Distinct().Order());
        foreach (var target in WebExamples.Artifacts.GroupBy(artifact => artifact.Target))
        {
            Assert.Equal(WebExamples.Queries.Select(query => query.Id).Order(), target.Select(artifact => artifact.Key.Id).Order());
            var domains = target.Select(artifact => string.Join("\n", WebExamples.DomainUnits(artifact).Select(unit => unit.Path + "\n" + unit.Content))).Distinct().ToList();
            Assert.True(domains.Count == 1, $"The examples of {target.Key} carry {domains.Count} different domains; a prompt translates the domain once, so they carry one.");
        }
    }

    private static string ExamplesSection(string prompt)
    {
        var start = prompt.IndexOf("## Examples", StringComparison.Ordinal);
        var end = prompt.IndexOf("## The input", StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start, "The prompt has the section of the examples before the input.");
        return prompt[start..end];
    }

    [Fact]
    public void TheMarkerOfAnExcerptGoesIntoThePromptNeutral()
    {
        var example = Examples.GetExamples.First(example => Examples.RealProjectKeys.Contains(example.Key)
            && example.Units.Any(unit => unit.Content.Contains(WebPrompt.ExcerptMarker, StringComparison.Ordinal)));

        using var temp = new TempDirectory();
        var directory = ExportOne(temp.Path, new ForeignKey(ForeignKey.Example, example.Key), example.SourceOrm);
        var target = example.SourceOrm == ORMEnum.EFCore ? ORMEnum.NHibernate : ORMEnum.EFCore;

        var prompt = WebPrompt.Render(WebTemplate.Load(WebTemplate.ForVariant["zero-shot"]), directory, target);

        Assert.Contains(WebPrompt.NeutralMarker, prompt);
        Assert.DoesNotContain(WebPrompt.ExcerptMarker, prompt);
    }

    [Fact]
    public void AReplyIsReadIntoItsFilesAndItsReport()
    {
        var reply = WebReply.Parse(Reply(
            "Here is the translation.",
            "",
            "**FILE:** Shop.cs | CSharpEntity",
            "```csharp",
            "namespace Shop;",
            "public class ShopOrderLine { public int ProductId { get; set; } }",
            "```",
            "",
            "### FILE: `FindAggregationGroupingAndHaving.cs` | `CSharpQuery`",
            "",
            "```csharp",
            "public static IQueryable FindAggregationGroupingAndHaving(DbContext ctx) => ctx.Set<ShopOrderLine>();",
            "```",
            "",
            "REPORT:",
            "```json",
            "{ \"model\": \"m\", \"toolsUsed\": [], \"sourcesConsulted\": [], \"assumptions\": [\"none needed\"] }",
            "```"));

        Assert.Null(reply.Unreadable);
        Assert.Collection(
            reply.Files,
            file => Assert.Equal(("Shop.cs", "CSharpEntity", false), (file.Path, file.Role, file.Cut)),
            file => Assert.Equal(("FindAggregationGroupingAndHaving.cs", "CSharpQuery", false), (file.Path, file.Role, file.Cut)));
        Assert.StartsWith("namespace Shop;", reply.Files[0].Content, StringComparison.Ordinal);
        Assert.Contains("\"assumptions\"", reply.Report);
        Assert.Null(WebTrace.Find(reply, reply.Outside));

        var (units, problem) = WebAttempts.Units(reply, ORMEnum.EFCore);
        Assert.Null(problem);
        Assert.Equal(new[] { ConversionContentType.CSharpEntity, ConversionContentType.CSharpQuery }, units.Select(unit => unit.ContentType));
    }

    [Fact]
    public void AReplyThatEndsInsideAFileKeepsTheFileCut()
    {
        var reply = WebReply.Parse(Reply("FILE: Shop.cs | CSharpEntity", "```csharp", "namespace Shop;", "public class ShopOrder"));

        var file = Assert.Single(reply.Files);
        Assert.True(file.Cut);
        Assert.EndsWith("public class ShopOrder", file.Content, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("I need the primary keys of the tables first.", "carries no file")]
    [InlineData("FILE: Shop.cs | CSharpEntity\nnamespace Shop;", "is not followed by a code block")]
    [InlineData("FILE: Shop.cs\n```csharp\nnamespace Shop;\n```", "states no role")]
    [InlineData("FILE: Shop.cs | Entity\n```csharp\nnamespace Shop;\n```", "is not one of EFCore's")]
    [InlineData("FILE: ../Shop.cs | CSharpEntity\n```csharp\nnamespace Shop;\n```", "is no path inside")]
    [InlineData("FILE: Shop.cs | CSharpEntity\n```csharp\nnamespace Shop;\n```\nFILE: Shop.cs | CSharpEntity\n```csharp\nnamespace Shop;\n```", "twice")]
    public void AReplyThatGivesNoArtifactSaysWhy(string text, string reason)
    {
        var (units, problem) = WebAttempts.Units(WebReply.Parse(text), ORMEnum.EFCore);

        Assert.Empty(units);
        Assert.NotNull(problem);
        Assert.Contains(reason, problem);
    }

    [Theory]
    [InlineData("As the docs at https://learn.microsoft.com/ef/core say, …\nFILE: Shop.cs | CSharpEntity\n```csharp\nnamespace Shop;\n```", "a link outside its files")]
    [InlineData("FILE: Shop.cs | CSharpEntity\n```csharp\n// as in github.com/MiraStochel/orm-convertor\nnamespace Shop;\n```", "names \"orm-convertor\"")]
    [InlineData("FILE: Shop.cs | CSharpEntity\n```csharp\nnamespace Shop;\n```\nREPORT:\n```json\n{ \"toolsUsed\": [\"web_search\"], \"sourcesConsulted\": [] }\n```", "toolsUsed: web_search")]
    [InlineData("FILE: Shop.cs | CSharpEntity\n```csharp\nnamespace Shop;\n```\nREPORT:\n```json\n{ \"toolsUsed\": [], \"sourcesConsulted\": \"EF Core documentation\" }\n```", "sourcesConsulted: EF Core documentation")]
    [InlineData("FILE: Shop.cs | CSharpEntity\n```csharp\nnamespace Shop;\n```\nREPORT:\n```json\n{ \"toolsUsed\": [], \"sourcesConsulted\": [], \"contextUsed\": [\"memory: the user works on ORM translation\"] }\n```", "contextUsed: memory")]
    public void ATraceOfASearchIsFound(string text, string trace)
    {
        var found = WebTrace.Find(WebReply.Parse(text), text);

        Assert.NotNull(found);
        Assert.Contains(trace, found);
    }

    [Fact]
    public void ALinkInsideAFileAndAnEmptyDeclarationAreNoTrace()
    {
        var text = Reply(
            "FILE: FindMapper.xml | XML",
            "```xml",
            "<!DOCTYPE mapper PUBLIC \"-//mybatis.org//DTD Mapper 3.0//EN\" \"https://mybatis.org/dtd/mybatis-3-mapper.dtd\">",
            "<mapper namespace=\"Shop.FindMapper\"/>",
            "```",
            "REPORT:",
            "```json",
            "{ \"toolsUsed\": [\"none\"], \"sourcesConsulted\": [], \"contextUsed\": [] }",
            "```");

        Assert.Null(WebTrace.Find(WebReply.Parse(text), text));
    }

    /// <summary>
    /// One run of three attempts of the trial cell: the prompts, the operator's table, a reply with
    /// an artifact, a reply with none - a row at level 0 -, and a reply with a link - refused, moved
    /// aside and made again; the operator's measurements survive a second preparation.
    /// </summary>
    [Fact]
    public void AnAttemptGoesFromThePromptToAnArtifactOrARow()
    {
        using var temp = new TempDirectory();
        var run = temp.Path;
        File.WriteAllText(Path.Combine(run, WebCell.FileName), "# the trial cell\nanswers\tsource\ttarget\tvariant\n" + $"{TrialKey}\tDapper\tEFCore\tzero-shot\n");

        var ids = WebAttempts.Prepare(run);

        Assert.Equal(3, ids.Count);
        Assert.Single(Directory.GetDirectories(Path.Combine(run, "inputs")));
        var prompts = ids.Select(id => File.ReadAllText(Path.Combine(WebAttempts.AttemptDirectory(run, id), WebAttempts.PromptFileName))).ToList();
        Assert.Single(prompts.Distinct());

        var table = Path.Combine(run, WebAttempts.AttemptsFileName);
        var rows = WebAttempts.ReadTable(table);
        Assert.All(rows, row => Assert.Equal(WebPrompt.Digest(prompts[0]), row["promptSha256"]));

        // The operator: a chat application, a decimal comma from a spreadsheet.
        File.WriteAllLines(table,
        [
            string.Join('\t', WebAttempts.Columns),
            .. rows.Select(row => string.Join('\t', WebAttempts.Columns.Select(column => column switch
            {
                "model" => "Model X",
                "channel" => "chat",
                "frontend" => "chat.example",
                "seconds" => "37,5",
                _ => row[column],
            }))),
        ]);

        File.WriteAllText(ReplyFile(run,ids[0]), Reply(
            "FILE: Shop.cs | CSharpEntity",
            "```csharp",
            "namespace Shop;",
            "public class ShopOrderLine { public int ProductId { get; set; } }",
            "```",
            "FILE: FindAggregationGroupingAndHaving.cs | CSharpQuery",
            "```csharp",
            "public static IQueryable FindAggregationGroupingAndHaving(DbContext ctx) => ctx.Set<ShopOrderLine>();",
            "```",
            "REPORT:",
            "```json",
            "{ \"model\": \"x\", \"secondsWorked\": null, \"secondsBasis\": \"unknown\", \"toolsUsed\": [], \"sourcesConsulted\": [], \"assumptions\": [\"the keys\"] }",
            "```"));
        File.WriteAllText(ReplyFile(run,ids[1]), "I cannot translate this without the primary keys of the tables.");
        File.WriteAllText(ReplyFile(run,ids[2]), Reply(
            "See https://learn.microsoft.com/ef/core/querying for grouping.",
            "FILE: Shop.cs | CSharpEntity",
            "```csharp",
            "namespace Shop;",
            "```"));

        var report = WebAttempts.Import(run);
        foreach (var refused in report.Refused)
        {
            output.WriteLine($"{refused.Id}: {refused.Trace}");
        }

        Assert.Equal(new[] { ids[0] }, report.Imported);
        Assert.Equal(new[] { ids[1] }, report.WithoutArtifact);
        var (refusedId, trace) = Assert.Single(report.Refused);
        Assert.Equal(ids[2], refusedId);
        Assert.Contains("link", trace);
        Assert.Empty(report.Problems);

        var artifact = ForeignArtifact.Read(Path.Combine(run, "artifacts", ids[0]), "schema");
        Assert.Equal((TrialKey, ORMEnum.Dapper, ORMEnum.EFCore, WebAttempts.Producer), (artifact.Key, artifact.Source, artifact.Target, artifact.Producer));
        Assert.Equal(2, artifact.Units.Count);

        using (var metadata = JsonDocument.Parse(artifact.Metadata))
        {
            var root = metadata.RootElement;
            Assert.Equal("Model X", root.GetProperty("model").GetString());
            Assert.Equal("chat", root.GetProperty("channel").GetString());
            Assert.Equal("default", root.GetProperty("temperature").GetString());
            Assert.Equal(WebTemplate.ForVariant["zero-shot"], root.GetProperty("prompt").GetString());
            Assert.Equal(WebPrompt.Digest(prompts[0]), root.GetProperty("promptSha256").GetString());
            Assert.Equal("zero-shot", root.GetProperty("variant").GetString());
            Assert.Equal(1, root.GetProperty("attempt").GetInt32());
            Assert.Equal(37.5m, root.GetProperty("seconds").GetDecimal());
            Assert.Equal(prompts[0].Length, root.GetProperty("promptChars").GetInt32());
            Assert.Equal("the keys", root.GetProperty("selfReport").GetProperty("assumptions")[0].GetString());
            Assert.False(root.TryGetProperty("tokensIn", out _));

            // Zero-shot is judged as it came (decision 204): the bare method stays bare, the manifest says so.
            Assert.Equal(WebEnvelope.AsWritten, root.GetProperty("envelope").GetString());
            Assert.False(root.TryGetProperty("envelopeRepairs", out _));
        }

        Assert.StartsWith("public static IQueryable", artifact.Units.Single(unit => unit.ContentType == ConversionContentType.CSharpQuery).Content, StringComparison.Ordinal);

        var row = Assert.Single(SummaryRow.Read(Path.Combine(run, WebAttempts.RowsFileName)));
        Assert.Equal((ids[1], 0, ForeignVerdict.Refused, ForeignArtifact.LanguageRefused), (row["artifact"], row.Reached, row.Outcome, row.Language));
        Assert.Contains("carries no file", row["detail"]);
        Assert.Equal("Model X", row.Metadata("model"));

        var attempt = WebAttempts.AttemptDirectory(run, ids[2]);
        Assert.False(File.Exists(Path.Combine(attempt, WebAttempts.ReplyFileName)));
        Assert.True(File.Exists(Path.Combine(attempt, "refused-1.md")));

        // A second preparation keeps what the operator wrote; the attempt made again carries the count of refused replies.
        WebAttempts.Prepare(run);
        Assert.All(WebAttempts.ReadTable(table), prepared => Assert.Equal("Model X", prepared["model"]));

        File.WriteAllText(ReplyFile(run,ids[2]), "Not possible.");
        WebAttempts.Import(run);
        var again = SummaryRow.Read(Path.Combine(run, WebAttempts.RowsFileName)).Single(candidate => candidate["artifact"] == ids[2]);
        Assert.Equal("1", again.Metadata("refusedBefore"));
    }

    /// <summary>
    /// An attempt of a variant other than zero-shot gets its envelope repaired by the import
    /// (decision 204): the directives the consumer gives a bare method and the namespace of the
    /// entities go into a whole file that lacks them, the manifest lists every repair, and the
    /// repaired files compile where the written ones did not. Nothing else of the files changes.
    /// </summary>
    [Fact]
    public void AnAttemptOfAnotherVariantGetsItsEnvelopeRepairedAndTheManifestSaysWhat()
    {
        using var temp = new TempDirectory();
        var run = temp.Path;
        File.WriteAllText(Path.Combine(run, WebCell.FileName), $"answers\tsource\ttarget\tvariant\tattempts\n{TrialKey}\tDapper\tEFCore\tfew-shot\t1\n");
        var id = Assert.Single(WebAttempts.Prepare(run));

        var table = Path.Combine(run, WebAttempts.AttemptsFileName);
        var rows = WebAttempts.ReadTable(table);
        File.WriteAllLines(table, [string.Join('\t', WebAttempts.Columns), .. rows.Select(row => string.Join('\t', WebAttempts.Columns.Select(column => column switch { "model" => "Model X", "channel" => "console", "temperature" => "0", _ => row[column] })))]);

        const string Entity = "namespace Shop;\n\n[Table(\"ShopOrderLines\", Schema = \"{{schema}}\")]\n[PrimaryKey(nameof(CompanyId), nameof(OrderId))]\npublic class ShopOrderLine\n{\n    public int CompanyId { get; set; }\n    public int OrderId { get; set; }\n    public int ProductId { get; set; }\n}";
        const string Query = "using System.Linq;\n\nnamespace Queries;\n\npublic static class Lines\n{\n    public static IQueryable<ShopOrderLine> FindAggregationGroupingAndHaving(DbContext ctx) => ctx.Set<ShopOrderLine>();\n}";
        File.WriteAllText(ReplyFile(run, id), Reply(
            "FILE: Shop.cs | CSharpEntity", "```csharp", Entity, "```",
            "FILE: Lines.cs | CSharpQuery", "```csharp", Query, "```",
            "REPORT:", "```json", "{ \"model\": \"x\", \"toolsUsed\": [], \"sourcesConsulted\": [], \"contextUsed\": [], \"assumptions\": [] }", "```"));

        var report = WebAttempts.Import(run);
        Assert.Equal(new[] { id }, report.Imported);

        var artifact = ForeignArtifact.Read(Path.Combine(run, "artifacts", id), "schema");
        var entity = artifact.Units.Single(unit => unit.ContentType == ConversionContentType.CSharpEntity).Content;
        var query = artifact.Units.Single(unit => unit.ContentType == ConversionContentType.CSharpQuery).Content;
        output.WriteLine(entity);
        output.WriteLine(query);

        Assert.StartsWith("using System.ComponentModel.DataAnnotations;\nusing System.ComponentModel.DataAnnotations.Schema;\nusing Microsoft.EntityFrameworkCore;\n\nnamespace Shop;", entity, StringComparison.Ordinal);
        Assert.StartsWith("using Microsoft.EntityFrameworkCore;\nusing Shop;\nusing System.Linq;\n\nnamespace Queries;", query, StringComparison.Ordinal);
        Assert.EndsWith(Entity.Replace("{{schema}}", "schema", StringComparison.Ordinal)[Entity.IndexOf('[')..] + "\n", entity, StringComparison.Ordinal);

        using (var metadata = JsonDocument.Parse(artifact.Metadata))
        {
            var root = metadata.RootElement;
            Assert.Equal(WebEnvelope.Repaired, root.GetProperty("envelope").GetString());
            var repairs = root.GetProperty("envelopeRepairs").EnumerateArray().Select(repair => repair.GetString()).ToList();
            Assert.Equal(2, repairs.Count);
            Assert.Contains("Shop.cs: added using System.ComponentModel.DataAnnotations; using System.ComponentModel.DataAnnotations.Schema; using Microsoft.EntityFrameworkCore;", repairs);
            Assert.Contains("Lines.cs: added using Microsoft.EntityFrameworkCore; using Shop;", repairs);
        }

        // The written files do not compile; the repaired ones do, as a whole file beside the entities.
        Assert.False(PreparedQuery.Compile("Envelope_Written", ORMEnum.EFCore, Query, [Entity.Replace("{{schema}}", "schema", StringComparison.Ordinal)]).Success);
        var compiled = PreparedQuery.Compile("Envelope_Repaired", ORMEnum.EFCore, query, [entity]);
        Assert.True(compiled.Success, string.Join("; ", compiled.Errors.Select(error => error.ToString())));
    }

    /// <summary>The repair is the consumer's contribution and nothing else (decision 204): on the Java side the file layout, the imports, the package in scope and the binding of a mapper document; a mapping fact stays as written.</summary>
    [Fact]
    public void TheEnvelopeRepairGivesAWholeFileWhatTheConsumerGaveABareMethod()
    {
        var (files, repairs) = WebEnvelope.Repair(
        [
            new WebReplyFile("Shop.java", "JavaEntity", "package Shop;\n\nimport jakarta.persistence.Entity;\n\n@Entity\npublic class ShopOrder {\n    private int orderId;\n}\n\n/** The line. */\n@Entity\npublic class ShopOrderLine {\n    private int lineNumber;\n}\n", false),
            new WebReplyFile("FindFilteringMapper.java", "XML", "<mapper namespace=\"Shop.LineMapper\">\n  <select id=\"findFiltering\" resultType=\"Shop.ShopOrderLine\">SELECT * FROM {{schema}}.ShopOrderLines</select>\n</mapper>\n", false),
            new WebReplyFile("FindFilteringMapper.java", "JavaQuery", "package Shop.mappers;\n\nimport java.util.List;\n\npublic interface FindFilteringMapper {\n    List<ShopOrderLine> findFiltering();\n}\n", false),
        ], ORMEnum.MyBatis);

        foreach (var repair in repairs)
        {
            output.WriteLine(repair);
        }

        Assert.Equal(new[] { "ShopOrder.java", "ShopOrderLine.java", "FindFilteringMapper.xml", "FindFilteringMapper.java" }, files.Select(file => file.Path));
        Assert.Equal("package Shop;\n\nimport jakarta.persistence.Entity;\n\n@Entity\npublic class ShopOrder {\n    private int orderId;\n}\n", files[0].Content);
        Assert.StartsWith("package Shop;\n\nimport jakarta.persistence.Entity;\n\n/** The line. */\n@Entity\npublic class ShopOrderLine {", files[1].Content, StringComparison.Ordinal);
        Assert.Contains("<mapper namespace=\"Shop.mappers.FindFilteringMapper\">", files[2].Content);
        Assert.Contains("resultType=\"Shop.ShopOrderLine\"", files[2].Content);
        Assert.StartsWith("package Shop.mappers;\n\nimport java.util.List;\nimport java.math.BigDecimal;", files[3].Content, StringComparison.Ordinal);
        Assert.Contains("import Shop.*;\n", files[3].Content);
        Assert.Equal(4, repairs.Count);
        Assert.Contains(repairs, repair => repair.StartsWith("Shop.java split into ShopOrder.java, ShopOrderLine.java", StringComparison.Ordinal));
        Assert.Contains(repairs, repair => repair.StartsWith("FindFilteringMapper.java renamed to FindFilteringMapper.xml", StringComparison.Ordinal));
        Assert.Contains(repairs, repair => repair.Contains("namespace \"Shop.LineMapper\" set to \"Shop.mappers.FindFilteringMapper\"", StringComparison.Ordinal));

        // A file that carries directives and a bare method gets the class a consumer put around the method.
        var (wrapped, wrapping) = WebEnvelope.Repair(
            [new WebReplyFile("Find.java", "JavaQuery", "package Shop;\n\nimport jakarta.persistence.EntityManager;\nimport jakarta.persistence.Query;\n\npublic static Query find(EntityManager em) {\n    return em.createQuery(\"select o from ShopOrder o\");\n}\n", false)],
            ORMEnum.Hibernate);
        Assert.Contains("public class GeneratedQueries {\n    public static Query find(EntityManager em) {", wrapped[0].Content);
        Assert.Contains("import jakarta.persistence.TypedQuery;", wrapped[0].Content);
        Assert.Equal(2, wrapping.Count);

        // Nothing to repair is nothing: no sentence, the files as they were.
        var whole = new WebReplyFile("FindFilteringQuery.cs", "CSharpQuery", "using Microsoft.EntityFrameworkCore;\n\nnamespace Shop;\n\npublic static class FindFilteringQuery\n{\n    public static IQueryable<ShopOrderLine> FindFiltering(DbContext ctx) => ctx.Set<ShopOrderLine>();\n}\n", false);
        var (intact, nothing) = WebEnvelope.Repair([whole], ORMEnum.EFCore);
        Assert.Empty(nothing);
        Assert.Equal(whole, Assert.Single(intact));
        Assert.True(WebEnvelope.Repairs("few-shot"));
        Assert.False(WebEnvelope.Repairs("zero-shot"));
        Assert.False(WebEnvelope.Repairs("schema"));
    }

    [Fact]
    public void AnAttemptWithAReplyKeepsItsPrompt()
    {
        using var temp = new TempDirectory();
        var run = temp.Path;
        File.WriteAllText(Path.Combine(run, WebCell.FileName), $"answers\tsource\ttarget\tvariant\tattempts\n{TrialKey}\tDapper\tEFCore\tzero-shot\t1\n");

        var id = Assert.Single(WebAttempts.Prepare(run));
        File.WriteAllText(ReplyFile(run,id), "Not possible.");

        var table = Path.Combine(run, WebAttempts.AttemptsFileName);
        File.WriteAllText(table, File.ReadAllText(table).Replace(WebAttempts.ReadTable(table)[0]["promptSha256"], "0000", StringComparison.Ordinal));

        var failure = Assert.Throws<InvalidOperationException>(() => WebAttempts.Prepare(run));
        Assert.Contains("has a reply to another prompt", failure.Message);
    }

    [Fact]
    public void ACellOfAVariantWithoutATemplateFailsByName()
    {
        using var temp = new TempDirectory();
        File.WriteAllText(Path.Combine(temp.Path, WebCell.FileName), $"answers\tsource\ttarget\tvariant\n{TrialKey}\tDapper\tEFCore\trag\n");

        var failure = Assert.Throws<InvalidOperationException>(() => WebCell.Read(Path.Combine(temp.Path, WebCell.FileName)));
        Assert.Contains("has no template of the web channel", failure.Message);
    }

    /// <summary>The attempts of a group beside the tool's one row per cell: the share per attempt, best-of-n and the tool's share over the same cells, and a cell the tool has no row of named apart (decision 189).</summary>
    [Fact]
    public void TheSummaryPairsTheAttemptsWithTheTool()
    {
        using var temp = new TempDirectory();
        const string Model = "{\"model\":\"m\",\"channel\":\"chat\",\"variant\":\"zero-shot\"";

        string Row(string id, string answers, string target, string producer, string language, int reached, string outcome, string metadata)
            => string.Join('\t', id, answers, "Dapper", target, producer, language, reached.ToString(System.Globalization.CultureInfo.InvariantCulture), outcome, "", "", "", "0", "0", "0", "0", "", metadata);

        File.WriteAllLines(Path.Combine(temp.Path, ExperimentRun.RowsFileName),
        [
            ForeignVerdict.Header,
            Row("t1", "matrix:Filtering", "EFCore", "tool", "target", 4, ForeignVerdict.Agrees, "{}"),
            Row("t2", "matrix:Ordering", "EFCore", "tool", "refused", 0, ForeignVerdict.Refused, "{}"),
        ]);
        File.WriteAllLines(Path.Combine(temp.Path, ForeignRows.FileName),
        [
            ForeignVerdict.Header,
            Row("a1", "matrix:Filtering", "EFCore", "llm", "target", 4, ForeignVerdict.Agrees, Model + ",\"attempt\":1}"),
            Row("a2", "matrix:Filtering", "EFCore", "llm", "target", 4, ForeignVerdict.Agrees, Model + ",\"attempt\":2}"),
            Row("a3", "matrix:Filtering", "EFCore", "llm", "target", 1, ForeignVerdict.NotCompiled, Model + ",\"attempt\":3,\"refusedBefore\":1}"),
            Row("c1", "matrix:Projection", "MyBatis", "llm", "target", 4, ForeignVerdict.Agrees, Model + ",\"attempt\":1}"),
            Row("f1", "matrix:Filtering", "EFCore", "llm", "target", 4, ForeignVerdict.Agrees, "{\"model\":\"m\",\"channel\":\"chat\",\"variant\":\"few-shot\",\"attempt\":1,\"envelope\":\"repaired\",\"envelopeRepairs\":[\"Find.cs: added using Shop;\"]}"),
            Row("f2", "matrix:Filtering", "EFCore", "llm", "target", 4, ForeignVerdict.Agrees, "{\"model\":\"m\",\"channel\":\"chat\",\"variant\":\"few-shot\",\"attempt\":2,\"envelope\":\"intact\"}"),
        ]);
        File.WriteAllLines(Path.Combine(temp.Path, WebAttempts.RowsFileName),
        [
            ForeignVerdict.Header,
            Row("b1", "matrix:Ordering", "EFCore", "llm", "refused", 0, ForeignVerdict.Refused, Model + ",\"attempt\":1}"),
        ]);

        var lines = ExperimentSummary.Summarize(temp.Path);
        foreach (var line in lines)
        {
            output.WriteLine(line);
        }

        Assert.Contains("| llm · m · chat · zero-shot | 2 | 4 | 1 | — | — | read | 1 of 2 (50 %) | 3 of 4 (75 %) | 1 of 2 (50 %) |", lines);
        Assert.Contains("| | | | | | | compiled | 1 of 2 (50 %) | 2 of 4 (50 %) | 1 of 2 (50 %) |", lines);
        Assert.Contains("| | | | | | | agrees | 1 of 2 (50 %) | 2 of 4 (50 %) | 1 of 2 (50 %) |", lines);
        Assert.Contains("| llm · m · chat · few-shot | 1 | 2 | 0 | 1 of 2 (50 %) | — | read | 1 of 1 (100 %) | 2 of 2 (100 %) | 1 of 1 (100 %) |", lines);
        Assert.Contains("| matrix:Filtering Dapper → EFCore | llm · m · chat · zero-shot | 4 agrees | 4 agrees · 4 agrees · 1 not compiled |", lines);
        Assert.Contains(lines, line => line.StartsWith("Cells without a row of the tool", StringComparison.Ordinal) && line.Contains("matrix:Projection Dapper → MyBatis", StringComparison.Ordinal));
        Assert.Contains(lines, line => line.StartsWith("| llm | m | zero-shot | .NET → .NET | 4 | 1 |", StringComparison.Ordinal));
    }

    private static string ExportOne(string root, ForeignKey key, ORMEnum source)
    {
        Assert.Equal(1, ForeignInputs.Export(root, (candidate, from) => candidate == key && from == source));
        return ForeignInputs.DirectoryOf(root, key, source);
    }

    private static string ReplyFile(string run, string id) =>Path.Combine(WebAttempts.AttemptDirectory(run, id), WebAttempts.ReplyFileName);

    private static string Reply(params string[] lines) => string.Join("\n", lines) + "\n";

    private sealed class TempDirectory : IDisposable
    {
        private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("ormconvertor-web-");

        public string Path => directory.FullName;

        public void Dispose() => directory.Delete(recursive: true);
    }
}
