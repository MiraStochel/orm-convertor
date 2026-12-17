using System.Text.RegularExpressions;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Combined;

/// <summary>
/// A query names in the target only what the output of the conversion declares (decision
/// 259). An entity the target refused - here a Dapper class over a table without a primary
/// key, which NHibernate, Hibernate and EclipseLink require - and a table no entity of the
/// conversion maps have no type in the output: HQL, JPQL and LINQ cannot name them, so the
/// query goes out in native SQL, which names tables, and a query that would hand over the
/// whole row of one is refused in every target, naming the entity or the table and why. Each
/// of them used to go out naming a type nobody declares, for the compiler or the framework to
/// refuse. The first half holds every target to that without a database; the second runs
/// what the .NET targets write over tables of the test schema.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public partial class UndeclaredEntityQueryTest(TestSchemaFixture fixture)
{
    private static readonly ORMEnum[] Targets = [ORMEnum.Dapper, ORMEnum.EFCore, ORMEnum.NHibernate, ORMEnum.Hibernate, ORMEnum.EclipseLink, ORMEnum.MyBatis];

    private static ConversionSource Classes() => new()
    {
        Name = "Classes.cs",
        ContentType = ConversionContentType.CSharp,
        Content = "namespace Shop;\n\npublic class Jotting\n{\n    public int JottingNumber { get; set; }\n\n    public string Body { get; set; }\n\n    public int Level { get; set; }\n}\n\npublic class Scribe\n{\n    public int ScribeId { get; set; }\n\n    public string Name { get; set; }\n}\n",
    };

    private static ConversionSource Query(string name, string sql)
        => new() { Name = name, ContentType = ConversionContentType.SqlQuery, Content = sql };

    private static IEnumerable<ConversionSource> QueryArtifacts(ConversionResult result)
        => result.Sources.Where(s => s.ContentType.IsQuery());

    /// <summary>The names of the classes the entity artifacts declare.</summary>
    private static HashSet<string> Declared(ConversionResult result)
        => [.. result.Sources
            .Where(s => s.ContentType is ConversionContentType.CSharpEntity or ConversionContentType.JavaEntity)
            .SelectMany(s => ClassDeclaration().Matches(s.Content).Select(m => m.Groups[1].Value))];

    /// <summary>No query artifact names one of the types, which the output does not declare.</summary>
    private static void NamesNone(ConversionResult result, params string[] types)
    {
        var declared = Declared(result);
        foreach (var type in types)
        {
            Assert.DoesNotContain(type, declared);
            foreach (var artifact in QueryArtifacts(result))
            {
                Assert.False(Regex.IsMatch(artifact.Content, $@"\b{type}\b"), $"The {artifact.ContentType} artifact names {type}, which the output does not declare:{Environment.NewLine}{artifact.Content}");
            }
        }
    }

    private static bool FallsBackOver(ConversionRecord record, string table, string why)
        => record.Kind == ConversionRecordKind.Fallback
           && record.Feature == QueryFeature.Projection
           && record.Reason.Contains($"and the query reads the table '{table}', for which the output declares none: {why}", StringComparison.Ordinal)
           && record.Reason.Contains("so the whole query was written in the native SQL of", StringComparison.Ordinal);

    private static bool RefusesTheWholeRowOf(ConversionRecord record, string table, string? entity)
        => record.Kind == ConversionRecordKind.Failure
           && record.Feature == QueryFeature.Projection
           && record.Entity == entity
           && record.Reason.StartsWith($"The query hands over the whole row of '{table}', which ", StringComparison.Ordinal);

    /* ---- every target, without a catalog ------------------------------------------- */

    /// <summary>Without a catalog the key of a Dapper class comes from nowhere: the targets that require one refuse it.</summary>
    private static bool RequiresAKey(ORMEnum target) => target is ORMEnum.NHibernate or ORMEnum.Hibernate or ORMEnum.EclipseLink;

    private static ConversionResult Dry(ORMEnum target, string sql)
        => ConversionHandler.Convert(ORMEnum.Dapper, target, [Classes(), Query("Query.sql", sql)]);

    [Theory]
    [MemberData(nameof(AllTargets))]
    public void AProjectionOverARefusedEntityGoesOutInNativeSqlAndTheEntityStandsWhereItIsGenerated(ORMEnum target)
    {
        var result = Dry(target, "SELECT j.Body, j.Level FROM Jottings AS j WHERE j.Level > 1");

        if (!RequiresAKey(target))
        {
            Assert.Contains("Jotting", Declared(result));
            Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Fallback);
            Assert.NotEmpty(QueryArtifacts(result));
            return;
        }

        Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Entity == "Jotting" && r.Category is not null);
        Assert.Single(result.Records, r => FallsBackOver(r, "Jottings", "the target did not generate the entity 'Jotting' the table 'Jottings' is mapped to: The target requires PrimaryKey"));
        var native = Assert.Single(QueryArtifacts(result), s => s.ContentType is ConversionContentType.CSharpQuery or ConversionContentType.JavaQuery);
        Assert.Contains(target == ORMEnum.NHibernate ? "session.CreateSQLQuery(" : "em.createNativeQuery(", native.Content, StringComparison.Ordinal);
        Assert.Contains("FROM Jottings AS j", native.Content, StringComparison.Ordinal);
        Assert.DoesNotContain(QueryArtifacts(result), s => s.ContentType is ConversionContentType.HqlQuery or ConversionContentType.JpqlQuery or ConversionContentType.CSharpLinqQuery);
        NamesNone(result, "Jotting");
    }

    [Theory]
    [MemberData(nameof(AllTargets))]
    public void AWholeRowOfARefusedEntityIsRefusedByName(ORMEnum target)
    {
        var result = Dry(target, "SELECT * FROM Jottings AS j WHERE j.Level > 1");

        if (!RequiresAKey(target))
        {
            Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
            Assert.NotEmpty(QueryArtifacts(result));
            return;
        }

        var refusal = Assert.Single(result.Records, r => RefusesTheWholeRowOf(r, "Jottings", "Jotting"));
        Assert.Contains("the target did not generate the entity 'Jotting' the table 'Jottings' is mapped to", refusal.Reason, StringComparison.Ordinal);
        Assert.Empty(QueryArtifacts(result));
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Fallback);
    }

    [Theory]
    [MemberData(nameof(AllTargets))]
    public void AJoinOfATableNoEntityMapsGoesOutInSqlInEveryTargetThatCanTypeItsRow(ORMEnum target)
    {
        var result = Dry(target, "SELECT s.Name, k.Label FROM Scribes AS s INNER JOIN Stickers AS k ON k.StickerId = s.ScribeId");

        NamesNone(result, "Sticker");

        switch (target)
        {
            case ORMEnum.Dapper or ORMEnum.MyBatis:
                // SQL names tables: the query stands as it is, its row untyped (decision 104).
                Assert.Contains("INNER JOIN Stickers k", string.Join("\n", result.Sources.Select(s => s.Content)), StringComparison.Ordinal);
                Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Fallback or ConversionRecordKind.Failure && r.Feature is not null);
                break;

            case ORMEnum.EFCore:
                // SqlQuery fills a row class whose properties the gate types, and nothing types
                // a column of a table no entity maps.
                Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure
                    && r.Reason.Contains("The column 'Label' of the result is typed by nothing the mapping states", StringComparison.Ordinal));
                Assert.Empty(QueryArtifacts(result));
                break;

            default:
                Assert.Single(result.Records, r => FallsBackOver(r, "Stickers", "no entity of the conversion maps the table 'Stickers'"));
                Assert.Contains("INNER JOIN Stickers k", Assert.Single(QueryArtifacts(result), s => s.ContentType is ConversionContentType.CSharpQuery or ConversionContentType.JavaQuery).Content, StringComparison.Ordinal);
                break;
        }
    }

    [Theory]
    [MemberData(nameof(AllTargets))]
    public void AWholeRowOfATableNoEntityMapsIsRefusedByName(ORMEnum target)
    {
        var result = Dry(target, "SELECT * FROM Stickers");

        var refusal = Assert.Single(result.Records, r => RefusesTheWholeRowOf(r, "Stickers", null));
        Assert.Contains("no entity of the conversion maps the table 'Stickers'", refusal.Reason, StringComparison.Ordinal);
        Assert.Empty(QueryArtifacts(result));
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Convention && r.Reason.Contains("derived", StringComparison.Ordinal));
    }

    private static bool FallsBackOverTheColumn(ConversionRecord record, ORMEnum target)
        => record.Kind == ConversionRecordKind.Fallback
           && record.Feature == QueryFeature.Expression
           && record.Reason.StartsWith($"The query language of {target} names members, and the query reads the column 'Rank' of the entity 'Scribe', which no member of the entity maps", StringComparison.Ordinal);

    [Fact]
    public void AColumnNoMemberOfADeclaredEntityMapsGoesOutInNativeSql()
    {
        // The class declares no property for Rank: SQL reads the column, a language over
        // entities has no member to name it by. Without a catalog EF Core is the one target
        // that generates the class, keyless.
        var result = Dry(ORMEnum.EFCore, "SELECT s.Name FROM Scribes AS s WHERE s.Rank = 2");

        Assert.Contains("Scribe", Declared(result));
        Assert.Single(result.Records, r => FallsBackOverTheColumn(r, ORMEnum.EFCore));
        var native = Assert.Single(QueryArtifacts(result), s => s.ContentType == ConversionContentType.CSharpQuery);
        Assert.Contains("ctx.Database.SqlQuery<", native.Content, StringComparison.Ordinal);
        Assert.Contains("s.Rank = 2", native.Content, StringComparison.Ordinal);
    }

    public static TheoryData<ORMEnum> AllTargets() => [.. Targets];

    /* ---- the .NET targets, run over the test schema -------------------------------- */

    private static int assemblies;

    private string Schema => fixture.SchemaName;

    private void CreateTheTables()
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"""
            {DropStatements()}
            CREATE TABLE {Schema}.Jottings (JottingNumber int NOT NULL, Body nvarchar(40) NOT NULL, Level int NOT NULL);
            CREATE TABLE {Schema}.Scribes (ScribeId int NOT NULL PRIMARY KEY, Name nvarchar(40) NOT NULL, Rank int NOT NULL);
            CREATE TABLE {Schema}.Stickers (StickerId int NOT NULL PRIMARY KEY, Label nvarchar(20) NOT NULL);
            INSERT INTO {Schema}.Jottings VALUES (1, N'first', 1), (2, N'second', 2), (3, N'third', 3);
            INSERT INTO {Schema}.Scribes VALUES (1, N'Ann', 1), (2, N'Bob', 2);
            INSERT INTO {Schema}.Stickers VALUES (1, N'red'), (2, N'blue');
            """;
        command.ExecuteNonQuery();
    }

    private string DropStatements()
        => string.Concat(new[] { "Jottings", "Scribes", "Stickers" }.Select(table => $"IF OBJECT_ID('{Schema}.{table}') IS NOT NULL DROP TABLE {Schema}.{table};\n"));

    /// <summary>The tables leave the schema with the test, which other tests of the collection read as the fixture left it.</summary>
    private void DropTheTables()
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = DropStatements();
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// The conversion over the catalog of the test database while the tables stand, and the
    /// rows its method returns. A reader of its own, not the fixture's caching one: the
    /// tables exist only for this test, and an answer about them kept for the collection would
    /// outlive them.
    /// </summary>
    private (ConversionResult Result, List<string> Rows) Run(ORMEnum target, string sql, params string[] fields)
    {
        CreateTheTables();
        try
        {
            var result = ConversionHandler.Convert(ORMEnum.Dapper, target, [Classes(), Query("Query.sql", sql)], TestDatabase.ConnectionString);
            if (!QueryArtifacts(result).Any())
            {
                return (result, []);
            }

            using var prepared = PreparedQuery.Prepare($"UndeclaredEntity{Interlocked.Increment(ref assemblies)}", target, result, TestDatabase.ConnectionString!);
            var rows = prepared.Run("undeclared-entity", [], fields, projection: true)
                .Select(row => string.Join("|", row))
                .Order(StringComparer.Ordinal)
                .ToList();
            return (result, rows);
        }
        finally
        {
            DropTheTables();
        }
    }

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    public void AProjectionOverAnEntityWithoutAKeyReturnsTheRowsOfTheSourceInEveryDotNetTarget(ORMEnum target)
    {
        fixture.SkipIfUnavailable();

        var (result, rows) = Run(target, $"SELECT j.Body, j.Level FROM {Schema}.Jottings AS j WHERE j.Level > 1", "Body", "Level");

        Assert.Equal(["second|2", "third|3"], rows);
        Assert.Equal(target == ORMEnum.NHibernate, result.Records.Any(r => FallsBackOver(r, $"{Schema}.Jottings", "the target did not generate the entity 'Jotting'")));
        if (target == ORMEnum.NHibernate)
        {
            NamesNone(result, "Jotting");
        }
    }

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.NHibernate)]
    public void AJoinOfATableNoEntityMapsReturnsTheRowsOfTheSource(ORMEnum target)
    {
        fixture.SkipIfUnavailable();

        var (result, rows) = Run(target, $"SELECT s.Name, k.Label FROM {Schema}.Scribes AS s INNER JOIN {Schema}.Stickers AS k ON k.StickerId = s.ScribeId", "Name", "Label");

        Assert.Equal(["Ann|red", "Bob|blue"], rows);
        Assert.Contains("Scribe", Declared(result));
        NamesNone(result, "Sticker");
    }

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    public void AWholeRowOfATableNoEntityMapsIsRefusedWithTheCatalogToo(ORMEnum target)
    {
        fixture.SkipIfUnavailable();

        var (result, rows) = Run(target, $"SELECT * FROM {Schema}.Stickers AS k");

        Assert.Empty(rows);
        Assert.Single(result.Records, r => RefusesTheWholeRowOf(r, $"{Schema}.Stickers", null));
    }

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    public void AColumnNoMemberMapsReturnsTheRowsOfTheSource(ORMEnum target)
    {
        fixture.SkipIfUnavailable();

        var (result, rows) = Run(target, $"SELECT s.Name FROM {Schema}.Scribes AS s WHERE s.Rank = 2", "Name");

        Assert.Equal(["Bob"], rows);
        Assert.Equal(target != ORMEnum.Dapper, result.Records.Any(r => FallsBackOverTheColumn(r, target)));
    }

    [GeneratedRegex(@"\b(?:class|record)\s+([A-Za-z_][A-Za-z0-9_]*)")]
    private static partial Regex ClassDeclaration();
}
