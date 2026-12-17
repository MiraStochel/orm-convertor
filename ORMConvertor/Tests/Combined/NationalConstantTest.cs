using AbstractWrappers.Descriptors;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Combined;

/// <summary>
/// A string constant with a character outside the code page of the database's collation
/// (decision 239), measured over LocalDB, whose test database has SQL_Latin1_General_CP1_CI_AS
/// (code page 1252, without ť and č). SQL Server reads '…' in that code page, so a character
/// outside it is lost and the constant finds another row than the text says; N'…' keeps it,
/// against an nvarchar column and, converting the column, against a varchar one too. A
/// character the code page holds (é) is found either way. NHibernate 5.7.0 hands an HQL string
/// literal to the server as '…' and its HQL has no national literal; EF Core 10.0.10 writes the
/// constant of a LINQ query as N'…' against a column it maps as Unicode. The second half runs
/// what the tool writes.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class NationalConstantTest(TestSchemaFixture fixture)
{
    private static int assemblies;

    private string Table => $"{fixture.SchemaName}.NationalConstants";

    /// <summary>Row 1 the national text, row 2 its letters without the marks, row 3 plain text.</summary>
    private void CreateTheTable()
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"""
            IF OBJECT_ID('{Table}') IS NOT NULL DROP TABLE {Table};
            CREATE TABLE {Table} (ConstantId int NOT NULL PRIMARY KEY, Label nvarchar(20) NOT NULL, Code varchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL);
            INSERT INTO {Table} VALUES
                (1, N'Žluťoučký', 'café'),
                (2, N'Zlutoucky', 'cafe'),
                (3, N'plain', 'plain');
            """;
        command.ExecuteNonQuery();
    }

    private static readonly ConversionSource Entity = new()
    {
        Name = "NationalConstant.cs",
        ContentType = ConversionContentType.CSharp,
        Content = "namespace Shop;\n\npublic class NationalConstant\n{\n    public int ConstantId { get; set; }\n\n    public string Label { get; set; }\n\n    public string Code { get; set; }\n}\n",
    };

    private ConversionResult Translate(ORMEnum target, string condition)
    {
        var query = new ConversionSource
        {
            Name = "national-constant.sql",
            ContentType = ConversionContentType.SqlQuery,
            Content = $"SELECT * FROM {Table} AS n WHERE {condition}",
        };

        // A reader of its own, not the fixture's caching one: the table stands only while a test
        // runs, and an answer about it kept for the collection - its key, or that there is no
        // such table - would outlive it and decide the conversion of a later test.
        return ConversionHandler.Convert(ORMEnum.Dapper, target, [Entity, query], TestDatabase.ConnectionString);
    }

    /// <summary>The conversion while the table stands, so that the catalog gives the entity its key.</summary>
    private ConversionResult TranslateOverTheTable(ORMEnum target, string condition)
    {
        CreateTheTable();
        try
        {
            return Translate(target, condition);
        }
        finally
        {
            DropTheTable();
        }
    }

    /// <summary>The ids the query returns: the generated method, or the hand-written one in its place.</summary>
    private string Ids(ORMEnum target, string condition, string? method = null, ConversionContentType form = ConversionContentType.CSharpQuery)
    {
        CreateTheTable();
        try
        {
            using var prepared = PreparedQuery.Prepare(
                $"NationalConstant{Interlocked.Increment(ref assemblies)}", target, Translate(target, condition), TestDatabase.ConnectionString!, mutated: method, form: form);
            return string.Join(",", prepared.Run("national-constant", [], ["ConstantId"], projection: false).Select(row => row[0]));
        }
        finally
        {
            DropTheTable();
        }
    }

    /// <summary>The table leaves the schema with the test, which other tests of the collection read as the fixture left it.</summary>
    private void DropTheTable()
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"IF OBJECT_ID('{Table}') IS NOT NULL DROP TABLE {Table};";
        command.ExecuteNonQuery();
    }

    private string Dapper(string condition) => $$""""
        public static List<NationalConstant> Query(IDbConnection connection)
        {
            return connection.Query<NationalConstant>(
                """
                SELECT * FROM {{Table}} AS n WHERE {{condition}}
                """).ToList();
        }
        """";

    private static string Hql(string condition) => $$""""
        public static IQuery Query(ISession session)
        {
            return session.CreateQuery(
                """
                from NationalConstant n where {{condition}}
                """);
        }
        """";

    // ---- the server and the frameworks ---------------------------------------------------

    [Fact]
    public void SqlServerKeepsTheCharacterOnlyInANationalLiteral()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(string.Empty, Ids(ORMEnum.Dapper, "n.Label = N'Žluťoučký'", Dapper("n.Label = 'Žluťoučký'")));
        Assert.Equal("1", Ids(ORMEnum.Dapper, "n.Label = N'Žluťoučký'", Dapper("n.Label = N'Žluťoučký'")));
        Assert.Equal("1", Ids(ORMEnum.Dapper, "n.Code = 'café'", Dapper("n.Code = 'café'")));
        Assert.Equal("1", Ids(ORMEnum.Dapper, "n.Code = 'café'", Dapper("n.Code = N'café'")));
        Assert.Equal("1", Ids(ORMEnum.Dapper, "n.Label = N'Žluťoučký'", Dapper("n.Label LIKE N'Žluť%'")));
        Assert.Equal(string.Empty, Ids(ORMEnum.Dapper, "n.Label = N'Žluťoučký'", Dapper("n.Label LIKE 'Žluť%'")));
    }

    [Fact]
    public void NHibernateHandsAnHqlLiteralOverWithoutN()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(string.Empty, Ids(ORMEnum.NHibernate, "n.Label = N'Žluťoučký'", Hql("n.Label = 'Žluťoučký'")));
        Assert.Equal("3", Ids(ORMEnum.NHibernate, "n.Label = N'plain'", Hql("n.Label = 'plain'")));
        Assert.ThrowsAny<Exception>(() => Ids(ORMEnum.NHibernate, "n.Label = N'Žluťoučký'", Hql("n.Label = N'Žluťoučký'")));
    }

    [Fact]
    public void EfCoreWritesAUnicodeConstantNational()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal("1", Ids(ORMEnum.EFCore, "n.Label = N'Žluťoučký'"));
        Assert.Equal("1", Ids(ORMEnum.EFCore, "n.Code = 'café'"));
    }

    [Fact]
    public void NHibernateLinqBindsTheConstant()
    {
        fixture.SkipIfUnavailable();

        // The LINQ form of a query in ASCII, with the national text put in its place by hand:
        // the tool writes no LINQ form beside the native SQL a national text sends NHibernate to.
        var linq = DotNetQueryRunner.QueryMethod(TranslateOverTheTable(ORMEnum.NHibernate, "n.Label = N'plain'"), form: ConversionContentType.CSharpLinqQuery)
            .Replace("\"plain\"", "\"Žluťoučký\"", StringComparison.Ordinal);
        Assert.Contains("Žluťoučký", linq, StringComparison.Ordinal);
        Assert.Equal("1", Ids(ORMEnum.NHibernate, "n.Label = N'plain'", linq, ConversionContentType.CSharpLinqQuery));
    }

    // ---- what the tool writes ------------------------------------------------------------

    [Theory]
    [InlineData("n.Label = N'Žluťoučký'", "1")]
    [InlineData("n.Label = 'Žluťoučký'", "1")]
    [InlineData("n.Label LIKE N'Žluť%'", "1")]
    [InlineData("n.Code = N'café'", "1")]
    [InlineData("n.Label = N'plain'", "3")]
    public void EveryDotNetTargetFindsTheTextItsConstantSpells(string condition, string ids)
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(ids, Ids(ORMEnum.Dapper, condition));
        Assert.Equal(ids, Ids(ORMEnum.NHibernate, condition));
        Assert.Equal(ids, Ids(ORMEnum.EFCore, condition));
    }

    [Fact]
    public void NHibernateWritesANationalTextInNativeSql()
    {
        fixture.SkipIfUnavailable();

        var national = TranslateOverTheTable(ORMEnum.NHibernate, "n.Label = N'Žluťoučký'");
        Assert.Contains("N'Žluťoučký'", DotNetQueryRunner.QueryMethod(national), StringComparison.Ordinal);
        Assert.False(DotNetQueryRunner.Carries(national, ConversionContentType.CSharpLinqQuery));
        Assert.True(DotNetQueryRunner.Carries(TranslateOverTheTable(ORMEnum.NHibernate, "n.Label = N'plain'"), ConversionContentType.CSharpLinqQuery));
    }
}
