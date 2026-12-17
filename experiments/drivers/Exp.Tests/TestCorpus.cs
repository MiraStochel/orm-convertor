using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

namespace Experiments.Drivers.Tests;

/// <summary>
/// A tiny corpus of documentation, written into a folder of the experiments as `exp corpus fetch`
/// leaves it: the manifest in prompts/, the files under corpus/. The files are written by the test
/// and not taken from the fixture, so that a checkout with CRLF does not change their hashes.
/// </summary>
internal static class TestCorpus
{
    public const string Guide = """
        ---
        title: Querying
        uid: test
        ---
        Querying data
        =============

        Read rows with `Where` and a comparison, as a SQL `select` with `where` does. See [the filter page](filters.md) and <xref:Microsoft.EntityFrameworkCore.DbSet%601?displayProperty=nameWithType>. A query is translated to SQL when it is enumerated, and its parameters are sent apart.

        <!-- a comment
        over two lines -->

        ## Filtering by a parameter

        > [!NOTE]
        > A parameter such as `maxPrice` becomes a SQL parameter.

        [!code-csharp[Main](../samples/Filter.cs?name=Filter)]

        ## Hidden

        This passage holds ORMConvertor and select and where and decimal and maxPrice, so it is never shown, whatever the query asks for; a passage that names a forbidden name is skipped and counted, and the next passage of the ranking takes its place.

        ## Decimal columns

        A `decimal` property maps to `decimal(18,2)` unless **HasPrecision** sets another precision and scale for the column, for every property of that type and for every provider that stores a decimal as a fixed-point number of the database.

        """;

    public const string Sample = """
        namespace Samples;

        public static class Filter
        {
            #region Filter
            public static IQueryable<Product> Cheap(DbContext ctx, decimal maxPrice)
                => ctx.Set<Product>().Where(p => p.Price <= maxPrice);
            #endregion
        }

        """;

    public const string Query = """
        ////
        A comment block that is left out.
        ////
        :attribute: value

        [[queries]]
        == Queries

        A query in HQL reads `+select p from Product p+`. See <<paging,the paging>> and link:https://example.org/guide[the guide] and link:{javadoc}Query.html[`Query`]. A query names entities and their attributes, never tables and columns.

        [source,hql]
        ----
        select p from Product p order by p.productId // <1>
        include::{extrasdir}/bnf.txt[]
        ----

        [[paging]]
        === Ordering and paging

        .Ordering a page
        Use `order by` with *setMaxResults* to read the first rows of the ordered result, and `setFirstResult` to skip rows before the page, so that a page of products is read in the order of its key.

        """;

    public static readonly (string Framework, string Path, string Format, string Text)[] Files =
    [
        ("EFCore", "entity-framework/querying.md", "markdown", Guide),
        ("EFCore", "samples/Filter.cs", "code", Sample),
        ("Hibernate", "guide/Query.adoc", "asciidoc", Query),
    ];

    public static string Sha(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    /// <summary>Writes the corpus and its manifest, and returns the manifest's file.</summary>
    public static string Write(string root)
    {
        var frameworks = new JsonObject();
        foreach (var (id, version) in new[] { ("Dapper", "2.1.79"), ("EFCore", "10.0.10"), ("NHibernate", "5.7.0"), ("Hibernate", "7.4.5.Final"), ("EclipseLink", "5.0.0"), ("MyBatis", "3.5.19") })
        {
            var sources = new JsonArray();
            foreach (var (framework, path, format, text) in Files.Where(file => file.Framework == id))
            {
                var file = Path.Combine(root, "corpus", framework, path.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllText(file, text, new UTF8Encoding(false));
                sources.Add(new JsonObject { ["path"] = path, ["format"] = format, ["url"] = $"https://example.org/{framework}/{path}", ["sha256"] = Sha(text), ["bytes"] = Encoding.UTF8.GetByteCount(text) });
            }

            var entry = new JsonObject { ["version"] = version, ["title"] = $"{id} test documentation", ["licence"] = "CC-BY-4.0", ["attribution"] = "the test" };
            if (sources.Count == 0)
            {
                entry["excluded"] = $"{id} has no documentation in the test corpus.";
            }

            entry["sources"] = sources;
            frameworks[id] = entry;
        }

        var manifest = Path.Combine(root, "prompts", "corpus.json");
        File.WriteAllText(manifest, new JsonObject { ["note"] = "test corpus", ["frameworks"] = frameworks }.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(root, "prompts", "CORPUS-NOTICES.md"), "# Notices of the test corpus\n\nWritten for the tests.\n");
        return manifest;
    }
}
