using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Experiments.Drivers;
using Experiments.Drivers.Shared;

namespace Experiments.Drivers.Tests;

/// <summary>The corpus of the documentation: passages, tokens, ranking, budget, the commands `exp corpus`, and the variant `docs`.</summary>
public class CorpusTests
{
    private static CorpusSource Source(string path, string format) => new("EFCore", path, "https://example.org/" + path, new string('0', 64), 0, format, "CC-BY-4.0", "the test");

    private static List<Passage> CutTest(string path, string format, string text, Func<string, string?>? include = null) =>
        CorpusPassages.Cut(Source(path, format), CorpusText.Normalize(text), include ?? (_ => null));

    [Fact]
    public void MarkdownIsReducedToTextWithItsCodeAndCutBySection()
    {
        var passages = CutTest("docs/querying.md", CorpusPassages.Markdown, TestCorpus.Guide, path => path == "samples/Filter.cs" ? CorpusText.Normalize(TestCorpus.Sample) : null);

        // The front matter, the comment and the setext underline are gone; the heading path names the sections.
        Assert.Equal(["Querying data", "Querying data > Filtering by a parameter", "Querying data > Hidden", "Querying data > Decimal columns"], passages.Select(passage => passage.Heading));
        Assert.Equal([0, 1, 2, 3], passages.Select(passage => passage.Order));
        Assert.All(passages, passage => Assert.Equal("docs/querying.md", passage.Source));
        Assert.Equal("Read rows with `Where` and a comparison, as a SQL `select` with `where` does. See the filter page and `Microsoft.EntityFrameworkCore.DbSet`. A query is translated to SQL when it is enumerated, and its parameters are sent apart.", passages[0].Text);
        Assert.DoesNotContain("comment", string.Concat(passages.Select(passage => passage.Text)));

        // The note keeps its word, and the include is the region of the sample, dedented, in a fenced block.
        Assert.Equal(
            "Note:\nA parameter such as `maxPrice` becomes a SQL parameter.\n\n```csharp\npublic static IQueryable<Product> Cheap(DbContext ctx, decimal maxPrice)\n    => ctx.Set<Product>().Where(p => p.Price <= maxPrice);\n```",
            passages[1].Text);
        Assert.Contains("unless HasPrecision sets", passages[3].Text);

        // An include that is not in the corpus is left out.
        Assert.DoesNotContain("```", string.Concat(CutTest("docs/querying.md", CorpusPassages.Markdown, TestCorpus.Guide).Select(passage => passage.Text)));
    }

    [Fact]
    public void AsciiDocIsReducedToTextWithItsCode()
    {
        var passages = CutTest("guide/Query.adoc", CorpusPassages.AsciiDoc, TestCorpus.Query);

        Assert.Equal(["Queries", "Queries > Ordering and paging"], passages.Select(passage => passage.Heading));
        Assert.Equal(
            "A query in HQL reads `select p from Product p`. See the paging and the guide and `Query`. A query names entities and their attributes, never tables and columns.\n\n```hql\nselect p from Product p order by p.productId\n```",
            passages[0].Text);
        Assert.StartsWith("Ordering a page\nUse `order by` with setMaxResults to read", passages[1].Text);
        Assert.DoesNotContain("comment block", passages[0].Text + passages[1].Text);
        Assert.DoesNotContain("include::", passages[0].Text);
    }

    [Fact]
    public void ALongSectionIsCutBetweenItsBlocksAndAShortOneIsJoinedToTheNext()
    {
        var paragraph = string.Join(' ', Enumerable.Repeat("The mapping of a column.", 20));
        var code = "```sql\n" + string.Join('\n', Enumerable.Range(1, 120).Select(line => $"select {line} as value_of_line;")) + "\n```";
        var text = $"# Guide\n\n## Long\n\n{paragraph}\n\n{paragraph}\n\n{paragraph}\n\n{code}\n\n## Short\n\nA line.\n\n## Next\n\nThe text that follows the short section.\n";

        var passages = CutTest("guide.md", CorpusPassages.Markdown, text);

        var longs = passages.Where(passage => passage.Heading == "Guide > Long").ToList();
        Assert.True(longs.Count >= 4);
        Assert.All(passages, passage => Assert.True(passage.Text.Length <= CorpusPassages.MaxCharacters, $"{passage.Text.Length} characters"));
        Assert.Equal(paragraph, longs[0].Text.Split("\n\n")[0]);

        // Every part of the cut code block is fenced again.
        Assert.All(longs.Where(passage => passage.Text.Contains("select ")), passage =>
        {
            Assert.StartsWith("```sql\n", passage.Text[passage.Text.IndexOf("```sql", StringComparison.Ordinal)..]);
            Assert.EndsWith("\n```", passage.Text);
        });
        Assert.Equal(Enumerable.Range(1, 120).Select(line => $"select {line} as value_of_line;"), string.Join('\n', longs.Select(passage => passage.Text)).Split('\n').Where(line => line.StartsWith("select ", StringComparison.Ordinal)));

        var joined = passages[^1];
        Assert.Equal("Guide", joined.Heading);
        Assert.Equal("A line.\n\nNext:\n\nThe text that follows the short section.", joined.Text);
    }

    [Fact]
    public void TheTokenizerSplitsCaseDotsAndAnnotations()
    {
        Assert.Equal(["onetomany", "one", "many"], CorpusTokenizer.Tokens("@OneToMany"));
        Assert.Equal(["jakarta", "persistence", "id"], CorpusTokenizer.Tokens("jakarta.persistence.Id"));
        Assert.Equal(["hasforeignkey", "foreign", "key"], CorpusTokenizer.Tokens("HasForeignKey("));
        Assert.Equal(["htmlparser2", "html", "parser"], CorpusTokenizer.Tokens("HTMLParser2"));
        Assert.Equal(["snake", "case", "int32", "int"], CorpusTokenizer.Tokens("snake_case Int32 42 a"));
        Assert.Equal(["group", "having", "sum"], CorpusTokenizer.Tokens("The GROUP BY with a HAVING of the sum, in public static void"));
        Assert.Equal(["HTML", "Parser", "2"], CorpusTokenizer.Parts("HTMLParser2"));
    }

    private static CorpusIndex Index(params (string Heading, string Text)[] passages) =>
        new(new CorpusFramework("EFCore", "10.0.10", "test", null, []), [.. passages.Select((passage, order) => new Passage(order, "doc.md", passage.Heading, passage.Text))]);

    [Fact]
    public void Bm25RanksByTheStatedFormulaAndBreaksTiesByTheOrderOfTheCorpus()
    {
        var index = Index(("A", "join join on"), ("B", "join where"), ("C", "where order"), ("D", "where order"), ("E", "nothing here"));

        var ranked = index.Rank(CorpusQuery.Text("join order"));

        // N = 5; a heading of one letter gives no token, "on" is a stop word, so every passage has two tokens: avgdl = 2, df(join) = df(order) = 2.
        double Idf(int df) => Math.Log(1 + ((5 - df + 0.5) / (df + 0.5)));
        double Term(int tf, int length) => tf * (CorpusIndex.K1 + 1) / (tf + (CorpusIndex.K1 * (1 - CorpusIndex.B + (CorpusIndex.B * length / 2.0))));
        Assert.Equal(["A", "B", "C", "D"], ranked.Select(entry => entry.Passage.Heading));
        Assert.Equal(Math.Round(Idf(2) * Term(2, 2), 6), ranked[0].Score);
        Assert.Equal(Math.Round(Idf(2) * Term(1, 2), 6), ranked[1].Score);
        Assert.Equal(ranked[1].Score, ranked[2].Score);
        Assert.Equal(ranked[1].Score, ranked[3].Score);

        // The same query gives the same ranking every time.
        Assert.Equal(ranked, index.Rank(CorpusQuery.Text("order join")));
        Assert.Empty(index.Rank(CorpusQuery.Text("missing")));
    }

    [Fact]
    public void AQueryOfSeveralPartsTakesTheBestOfEveryPartFirst()
    {
        var index = Index(("A", "join join join"), ("B", "join"), ("C", "having having"), ("D", "having"), ("E", "join having"));

        var ranked = index.Rank(new CorpusQuery(["join", "having"], new HashSet<string>()));

        // A and C are the best of their parts (1.0 each, in the order of the corpus), then the rest by the higher of their divided scores: shorter passages score higher.
        Assert.Equal(["A", "C"], ranked.Take(2).Select(entry => entry.Passage.Heading));
        Assert.Equal([1.0, 1.0], ranked.Take(2).Select(entry => entry.Score));
        Assert.Equal(["D", "B", "E"], ranked.Skip(2).Select(entry => entry.Passage.Heading));
        Assert.All(ranked, entry => Assert.InRange(entry.Score, 0, 1));

        // Tokens left out of the query count nowhere.
        Assert.Equal(["C", "D", "E"], index.Rank(new CorpusQuery(["join having"], new HashSet<string> { "join" })).Select(entry => entry.Passage.Heading).Order());
    }

    [Fact]
    public void RetrievalKeepsTheBudgetSkipsForbiddenNamesAndTakesOnePassageOfASection()
    {
        var index = new CorpusIndex(new CorpusFramework("EFCore", "10.0.10", "test", null, []),
        [
            new Passage(0, "a.md", "Joins", "join " + new string('x', 300)),
            new Passage(1, "a.md", "Joins", "join join " + new string('y', 300)),
            new Passage(2, "a.md", "Secret", "join join join and ORMConvertor"),
            new Passage(3, "b.md", "Other joins", "join " + new string('z', 300)),
        ]);

        var all = index.Retrieve(CorpusQuery.Text("join"), 10_000, ["ormconvertor"]);
        Assert.Equal(1, all.Skipped);
        Assert.Equal([1, 3], all.Taken.Select(entry => entry.Passage.Order));
        Assert.StartsWith("### Excerpt 1: a.md - Joins\n\njoin join yyy", all.Text);
        Assert.Contains("\n\n### Excerpt 2: b.md - Other joins\n\njoin zzz", all.Text);

        // The first passage that does not fit ends the list.
        var top = index.Rank(CorpusQuery.Text("join"))[0].Passage;
        var first = CorpusIndex.Excerpt(1, top);
        var small = index.Retrieve(CorpusQuery.Text("join"), first.Length + 10, []);
        Assert.Equal(0, small.Skipped);
        Assert.Equal(first, small.Text);
        Assert.Equal(top, Assert.Single(small.Taken).Passage);
        Assert.Empty(index.Retrieve(CorpusQuery.Text("join"), 10, []).Taken);
    }

    [Fact]
    public void TheNamesOfTheSchemaAreLeftOutOfTheQueryButNotTheKeywordsOfSql()
    {
        const string Ddl = """
            -- CREATE TABLE NotATable (Ignored int)
            CREATE TABLE [{{schema}}].[ShopOrders] (
                [OrderId]   INT NOT NULL,
                [UnitPrice] DECIMAL(18, 4) NOT NULL,
                CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([OrderId])
            );
            GO
            CREATE TABLE {{schema}}.alert_history (alert_id BIGINT NOT NULL, label_text NVARCHAR(10) NULL, PRIMARY KEY (alert_id));
            """;

        var names = CorpusQuery.SchemaNames(Ddl);

        Assert.Equal(["alert", "history", "id", "label", "orderid", "orders", "price", "shop", "shoporders", "text", "unit", "unitprice"], names.Order(StringComparer.Ordinal));
        Assert.DoesNotContain("order", names);
        Assert.DoesNotContain("ignored", names);
    }

    [Fact]
    public void CorpusCheckVerifiesTheFilesAgainstTheManifest()
    {
        using var workspace = new Workspace();
        Assert.Equal(0, workspace.Exp("corpus", "check"));
        var output = workspace.Out.ToString();
        Assert.Contains("EFCore: 2 files, ", output);
        Assert.Contains("NHibernate: no documentation. NHibernate has no documentation in the test corpus.", output);
        Assert.Contains("prompts/corpus.json: SHA-256 ", output);

        var guide = workspace.PathOf("corpus", "EFCore", "entity-framework", "querying.md");
        File.AppendAllText(guide, "changed\n");
        File.Delete(workspace.PathOf("corpus", "Hibernate", "guide", "Query.adoc"));
        Assert.Equal(1, workspace.Exp("corpus", "check"));
        output = workspace.Out.ToString();
        Assert.Contains($"corpus/EFCore/entity-framework/querying.md: its SHA-256 is {TestCorpus.Sha(File.ReadAllText(guide))}, the manifest holds {TestCorpus.Sha(TestCorpus.Guide)}.", output);
        Assert.Contains("corpus/Hibernate/guide/Query.adoc: missing.", output);

        // The versions of the manifest are those of frameworks.json.
        var manifest = File.ReadAllText(workspace.PathOf("prompts", "corpus.json")).Replace("\"5.0.0\"", "\"4.0.0\"");
        File.WriteAllText(workspace.PathOf("prompts", "corpus.json"), manifest);
        Assert.Equal(1, workspace.Exp("corpus", "check", "--frameworks", "Dapper"));
        Assert.Contains("EclipseLink: the corpus is of the version 4.0.0, prompts/frameworks.json pins 5.0.0.", workspace.Out.ToString());
    }

    [Fact]
    public void CorpusFetchWritesOnlyWhatHasTheHashOfTheManifest()
    {
        using var workspace = new Workspace();
        var guide = workspace.PathOf("corpus", "EFCore", "entity-framework", "querying.md");
        var sample = workspace.PathOf("corpus", "EFCore", "samples", "Filter.cs");
        File.Delete(guide);
        File.WriteAllText(sample, "stale\n");
        var asked = new List<string>();
        workspace.Download = url =>
        {
            asked.Add(url);
            return Encoding.UTF8.GetBytes(url.EndsWith("querying.md", StringComparison.Ordinal) ? TestCorpus.Guide : "not the sample");
        };

        Assert.Equal(1, workspace.Exp("corpus", "fetch"));

        Assert.Equal(["https://example.org/EFCore/entity-framework/querying.md", "https://example.org/EFCore/samples/Filter.cs"], asked);
        Assert.Equal(TestCorpus.Guide, File.ReadAllText(guide));
        Assert.Equal("stale\n", File.ReadAllText(sample));
        var output = workspace.Out.ToString();
        Assert.Contains("EFCore: 2 files, 0 were there, 1 downloaded.", output);
        Assert.Contains("Hibernate: 1 files, 1 were there, 0 downloaded.", output);
        Assert.Contains($"EFCore samples/Filter.cs: the download has the SHA-256 {TestCorpus.Sha("not the sample")}, the manifest holds {TestCorpus.Sha(TestCorpus.Sample)}. Not written.", output);
        Assert.False(File.Exists(sample + ".download"));
    }

    /// <summary>The line about a target without documentation stands only where a drawn pair has that target.</summary>
    [Fact]
    public void SampleNamesATargetWithoutDocumentationOnlyWhereADrawnPairHasIt()
    {
        using var workspace = new Workspace();
        var cellsFile = workspace.PathOf("cells.tsv");
        var seen = new HashSet<bool>();
        for (var seed = 1; seed <= 40 && seen.Count < 2; seed++)
        {
            // The one input of the population has two pairs in one stratum; the quota takes one of them.
            Assert.Equal(0, workspace.Exp("sample", "--populations", "matrix", "--targets", "EFCore,NHibernate", "--variants", "schema,docs", "--quota", "1", "--seed", seed.ToString(), "--out", cellsFile));
            var drawnNHibernate = Cell.Read(cellsFile).Any(cell => cell.Target == "NHibernate");
            Assert.Equal(drawnNHibernate, workspace.Out.ToString().Contains("No cell of the variant docs for NHibernate", StringComparison.Ordinal));
            seen.Add(drawnNHibernate);
        }

        Assert.Equal(2, seen.Count);
    }

    [Fact]
    public void DocsPromptsHoldTheExcerptsOfTheTargetAndARunRecordsItsCorpus()
    {
        using var workspace = new Workspace();
        var cellsFile = workspace.PathOf("cells.tsv");
        Assert.Equal(0, workspace.Exp("sample", "--populations", "matrix,external", "--targets", "EFCore,NHibernate,Hibernate", "--variants", "schema,docs", "--quota", "5", "--seed", "1", "--out", cellsFile));
        Assert.Contains("No cell of the variant docs for NHibernate: prompts/corpus.json holds no documentation of it.", workspace.Out.ToString());
        var cells = Cell.Read(cellsFile);
        Assert.Contains(cells, cell => cell is { Target: "NHibernate", Variant: "schema" });
        Assert.DoesNotContain(cells, cell => cell is { Target: "NHibernate", Variant: "docs" });

        var folder = workspace.PathOf("runs", "docs");
        Assert.Equal(0, workspace.Exp("run", "init", folder, "--cells", cellsFile, "--producers", "model-a", "--attempts", "2", "--protocol", "test", "--as-rehearsal"));
        Assert.Contains("2 passages of the documentation were skipped because they hold a name of prompts/forbidden.txt.", workspace.Out.ToString());
        var run = new RunFolder(folder);
        var manifest = run.ReadManifest();
        Assert.Equal("docs-1", manifest["templates"]!["docs"]!.GetValue<string>());
        Assert.Equal(Experiments.Drivers.Text.Sha256OfTextFile(workspace.PathOf("prompts", "corpus.json")), manifest["corpus"]!["sha256"]!.GetValue<string>());
        Assert.Equal(["EFCore", "Hibernate"], manifest["corpus"]!["frameworks"]!.AsArray().Select(node => node!.GetValue<string>()));

        // The prompt of the cell of Filtering-Dapper for EF Core: the excerpts of its documentation, with their sources and headings.
        var docs = cells.Single(cell => cell is { Input: "shop/Filtering-Dapper", Target: "EFCore", Variant: "docs" });
        var prompt = Experiments.Drivers.Text.Read(run.Prompt(docs.Id));
        var documentation = prompt[(prompt.IndexOf("## Documentation\n\n", StringComparison.Ordinal) + 18)..prompt.IndexOf("\n\n## Input", StringComparison.Ordinal)];
        Assert.StartsWith("### Excerpt 1: entity-framework/querying.md - Querying data", documentation);
        Assert.Contains("### Excerpt 2: entity-framework/querying.md - Querying data > ", documentation);
        Assert.Contains("ctx.Set<Product>().Where(p => p.Price <= maxPrice);", documentation);
        Assert.DoesNotContain("ORMConvertor", prompt);
        Assert.DoesNotMatch(new Regex(@"\{\{[A-Z_]+\}\}"), documentation);

        // The attempts of a cell share one prompt, and rendering again gives the same bytes.
        var ledger = run.ReadLedger();
        Assert.Single(ledger.Rows.Where(row => row["cell"] == docs.Id).Select(row => row["promptSha256"]).Distinct());
        Assert.Equal(0, workspace.Exp("prompts", "render", run.Folder));
        Assert.Contains(", 0 written, 0 hashes of the ledger updated", workspace.Out.ToString());

        // A run keeps the corpus it was made with.
        File.WriteAllText(workspace.PathOf("prompts", "corpus.json"), File.ReadAllText(workspace.PathOf("prompts", "corpus.json")).Replace("the test", "another test"));
        Assert.Equal(2, workspace.Exp("prompts", "render", run.Folder));
        Assert.Contains("A run keeps the corpus it was initialized with.", workspace.Error.ToString());
        TestCorpus.Write(workspace.Root);
        Assert.Equal(0, workspace.Exp("prompts", "render", run.Folder));

        // A package carries the rows of docs, with the notices of the corpus.
        var packages = workspace.PathOf("out");
        Assert.Equal(0, workspace.Exp("package", "build", run.Folder, "--producer", "model-a", "--out", packages));
        var package = Directory.GetDirectories(packages).Single();
        Assert.Equal(prompt, Experiments.Drivers.Text.Read(Path.Combine(package, "prompts", docs.Id + ".md")));
        Assert.Equal("# Notices of the test corpus\n\nWritten for the tests.\n", File.ReadAllText(Path.Combine(package, "NOTICES", "documentation.md")));
        Assert.Equal("NOTICES/documentation.md", JsonNode.Parse(File.ReadAllText(Path.Combine(package, "package.json")))!["documentationNotices"]!.GetValue<string>());
    }

    [Fact]
    public void RunInitOfDocsNeedsTheCorpusOnDisk()
    {
        using var workspace = new Workspace();
        var cellsFile = workspace.PathOf("cells.tsv");
        Assert.Equal(0, workspace.Exp("sample", "--populations", "matrix", "--targets", "EFCore", "--variants", "docs", "--quota", "1", "--seed", "1", "--out", cellsFile));
        Directory.Delete(workspace.PathOf("corpus"), recursive: true);

        Assert.Equal(2, workspace.Exp("run", "init", workspace.PathOf("runs", "docs"), "--cells", cellsFile, "--producers", "model-a", "--attempts", "1", "--protocol", "test", "--as-rehearsal"));
        Assert.Contains("The corpus of EFCore is not complete on disk (2 files): corpus/EFCore/entity-framework/querying.md: missing. `exp corpus fetch` downloads it.", workspace.Error.ToString());
        Assert.False(Directory.Exists(workspace.PathOf("runs", "docs")));

        // Without a manifest, neither docs nor tools can be sampled or initialized.
        File.Delete(workspace.PathOf("prompts", "corpus.json"));
        Assert.Equal(2, workspace.Exp("sample", "--populations", "matrix", "--targets", "EFCore", "--variants", "docs", "--quota", "1", "--seed", "1", "--out", cellsFile));
        Assert.Contains("prompts/corpus.json was not found under the folder of the experiments.", workspace.Error.ToString().Replace('\\', '/'));
    }

    [Fact]
    public void TheVariantsDocsAndOthersNeedTheirSlots()
    {
        using var workspace = new Workspace();
        var layout = Layout.Find(new Context(TextWriter.Null, TextWriter.Null) { Root = workspace.Root });
        var frameworks = Frameworks.Load(layout);
        var input = Inputs.Load(layout.Inputs, "shop/Filtering-Dapper", frameworks);
        var withCorpus = new Renderer(frameworks, layout.Forbidden(), layout.Corpus);

        Assert.Contains("### Excerpt 1:", withCorpus.Render(Template.Load(layout, "docs-1"), input, "EFCore", "docs"));
        Assert.Equal(1, withCorpus.SkippedPassages);
        Assert.Throws<ExpException>(() => withCorpus.Render(Template.Load(layout, "docs-1"), input, "EFCore", "schema"));
        Assert.Throws<ExpException>(() => withCorpus.Render(Template.Load(layout, "schema-1"), input, "EFCore", "docs"));
        var refused = Assert.Throws<ExpException>(() => withCorpus.Render(Template.Load(layout, "docs-1"), input, "NHibernate", "docs"));
        Assert.Contains("The variant docs has no documentation of NHibernate: NHibernate has no documentation in the test corpus.", refused.Message);
        Assert.Throws<ExpException>(() => new Renderer(frameworks, []).Render(Template.Load(layout, "docs-1"), input, "EFCore", "docs"));

        // The template of the folder itself renders with the corpus.
        var real = Layout.Find(new Context(TextWriter.Null, TextWriter.Null), AppContext.BaseDirectory);
        var prompt = new Renderer(Frameworks.Load(real), real.Forbidden(), layout.Corpus).Render(Template.Load(real, "docs-1"), Inputs.Load(layout.Inputs, "vendor/Paging-Hibernate", frameworks), "EFCore", "docs");
        Assert.DoesNotMatch(new Regex(@"\{\{[A-Z_]+\}\}"), prompt);
        Assert.Contains("## Documentation of the target\n\nThe excerpts below are taken from the documentation of Entity Framework Core 10.0.10.", prompt);
        Assert.Contains("\n\n### Excerpt 1: entity-framework/querying.md", prompt);
        Assert.Contains("The excerpts of the documentation are part of this message and no source you consulted.", prompt);
    }

    /// <summary>The manifest of the folder itself: every framework named at its pinned version, every source with an address and a hash.</summary>
    [Fact]
    public void TheManifestOfTheFolderNamesEveryFrameworkAtItsPinnedVersion()
    {
        var real = Layout.Find(new Context(TextWriter.Null, TextWriter.Null), AppContext.BaseDirectory);
        var manifest = CorpusManifest.Load(real.Root);
        var frameworks = Frameworks.Load(real);

        Assert.Equal(frameworks.All.Select(framework => framework.Id), manifest.Frameworks.Select(framework => framework.Id));
        Assert.Equal(frameworks.All.Select(framework => framework.Version), manifest.Frameworks.Select(framework => framework.Version));
        Assert.All(manifest.Frameworks.SelectMany(framework => framework.Sources), source =>
        {
            Assert.Matches("^[0-9a-f]{64}$", source.Sha256);
            Assert.StartsWith("https://raw.githubusercontent.com/", source.Url);
            Assert.EndsWith("/" + source.Path, source.Url);
            Assert.NotEqual(string.Empty, source.Licence);
            Assert.NotEqual(string.Empty, source.Attribution);
        });
        Assert.All(manifest.Frameworks, framework => Assert.True(framework.HasDocuments || framework.Excluded is { Length: > 0 }, framework.Id));
        Assert.False(manifest.For("NHibernate")!.HasDocuments);
        Assert.True(File.Exists(Path.Combine(real.Prompts, "CORPUS-NOTICES.md")));
    }
}
