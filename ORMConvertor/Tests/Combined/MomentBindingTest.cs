using AbstractWrappers.Descriptors;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Combined;

/// <summary>
/// How the .NET frameworks bind a moment against SQL Server's datetime2 and datetime
/// (decision 238), measured over LocalDB: a column datetime2(7) holding a fraction of seven
/// digits and a column datetime holding three hundredths of a second off the millisecond grid.
/// Dapper 2.1 binds a DateTime as a datetime, so against the datetime2 it rounds the value and
/// does not find it, and finds it bound as DbType.DateTime2 through DynamicParameters; against
/// the datetime its default binding finds the value. NHibernate 5.7.0 binds a DateTime as a
/// datetime2, so against the datetime it does not find the value - whatever type SetParameter
/// names and whatever conversion HQL writes -, and native SQL that converts the parameter into
/// a datetime finds it. EF Core 10.0.10 binds by the column's type and finds both. The second
/// half runs what the tool writes from a Dapper source the catalog completes.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class MomentBindingTest(TestSchemaFixture fixture)
{
    private static readonly DateTime Fine = new DateTime(2025, 3, 31, 10, 20, 30).AddTicks(1_234_567);

    private static readonly DateTime Legacy = new DateTime(2025, 3, 31, 10, 20, 30).AddMilliseconds(127);

    private static readonly DateTime Whole = new(2025, 3, 31, 10, 20, 30);

    private static int assemblies;

    private string Table => $"{fixture.SchemaName}.MomentBindings";

    /// <summary>Row 1 the fine fraction and the datetime off the grid, row 2 their rounded neighbours, row 3 a whole second.</summary>
    private void CreateTheTable()
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"""
            IF OBJECT_ID('{Table}') IS NOT NULL DROP TABLE {Table};
            CREATE TABLE {Table} (MomentId int NOT NULL PRIMARY KEY, PlacedAt datetime2(7) NOT NULL, LoggedAt datetime NOT NULL);
            INSERT INTO {Table} VALUES
                (1, '2025-03-31T10:20:30.1234567', '2025-03-31T10:20:30.127'),
                (2, '2025-03-31T10:20:30.1233333', '2025-03-31T10:20:30.123'),
                (3, '2025-03-31T10:20:30', '2025-03-31T10:20:30');
            """;
        command.ExecuteNonQuery();
    }

    private static readonly ConversionSource Entity = new()
    {
        Name = "MomentBinding.cs",
        ContentType = ConversionContentType.CSharp,
        Content = "namespace Shop;\n\npublic class MomentBinding\n{\n    public int MomentId { get; set; }\n\n    public DateTime PlacedAt { get; set; }\n\n    public DateTime LoggedAt { get; set; }\n}\n",
    };

    private ConversionResult Translate(ORMEnum target, string column)
    {
        var query = new ConversionSource
        {
            Name = "moment-binding.sql",
            ContentType = ConversionContentType.SqlQuery,
            Content = $"SELECT * FROM {Table} AS p WHERE p.{column} = @at",
        };

        return ConversionHandler.Convert(ORMEnum.Dapper, target, [Entity, query], fixture.CatalogReader);
    }

    /// <summary>The ids the query returns for the value: the generated method, or the hand-written one in its place.</summary>
    private string Ids(ORMEnum target, string column, object value, string? method = null, ConversionContentType form = ConversionContentType.CSharpQuery)
    {
        CreateTheTable();
        try
        {
            using var prepared = PreparedQuery.Prepare(
                $"MomentBinding{Interlocked.Increment(ref assemblies)}", target, Translate(target, column), TestDatabase.ConnectionString!, mutated: method, form: form);
            return string.Join(",", prepared.Run("moment-binding", [value], ["MomentId"], projection: false).Select(row => row[0]));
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

    private string Dapper(string condition, string arguments) => $$""""
        public static List<MomentBinding> Query(IDbConnection connection, DateTime at)
        {
            {{arguments}}
            return connection.Query<MomentBinding>(
                """
                SELECT * FROM {{Table}} AS p WHERE {{condition}}
                """, parameters).ToList();
        }
        """";

    private static string Hql(string condition, string binding) => $$""""
        public static IQuery Query(ISession session, DateTime at)
        {
            return session.CreateQuery(
                """
                from MomentBinding p where {{condition}}
                """){{binding}};
        }
        """";

    // ---- the frameworks ----------------------------------------------------------------

    [Fact]
    public void DapperRoundsAMomentAgainstADatetime2UnlessItIsBoundAsDateTime2()
    {
        fixture.SkipIfUnavailable();

        const string Exact = "var parameters = new DynamicParameters(); parameters.Add(\"at\", at, DbType.DateTime2);";
        Assert.Equal(string.Empty, Ids(ORMEnum.Dapper, "PlacedAt", Fine, Dapper("p.PlacedAt = @at", "var parameters = new { at };")));
        Assert.Equal("1", Ids(ORMEnum.Dapper, "PlacedAt", Fine, Dapper("p.PlacedAt = @at", Exact)));
        Assert.Equal("3", Ids(ORMEnum.Dapper, "PlacedAt", Whole, Dapper("p.PlacedAt = @at", Exact)));
        Assert.Equal("1", Ids(ORMEnum.Dapper, "LoggedAt", Legacy, Dapper("p.LoggedAt = @at", "var parameters = new { at };")));
    }

    [Fact]
    public void NHibernateFindsADatetimeOnlyInNativeSqlThatConvertsTheParameter()
    {
        fixture.SkipIfUnavailable();

        foreach (var hql in new[]
        {
            Hql("p.LoggedAt = :at", ".SetParameter(\"at\", at)"),
            Hql("p.LoggedAt = :at", ".SetParameter(\"at\", at, NHibernateUtil.DateTime)"),
            Hql("p.LoggedAt = :at", ".SetParameter(\"at\", at, NHibernateUtil.DbTimestamp)"),
            Hql("p.LoggedAt = :at", ".SetParameter(\"at\", at, NHibernateUtil.Timestamp)"),
            Hql("p.LoggedAt = cast(:at as DateTime)", ".SetParameter(\"at\", at)"),
            Hql("p.LoggedAt = cast(:at as datetime)", ".SetParameter(\"at\", at)"),
        })
        {
            Assert.Equal(string.Empty, Ids(ORMEnum.NHibernate, "LoggedAt", Legacy, hql));
        }

        Assert.Equal("1", Ids(ORMEnum.NHibernate, "PlacedAt", Fine, Hql("p.PlacedAt = :at", ".SetParameter(\"at\", at)")));
    }

    // ---- what the tool writes ------------------------------------------------------------

    [Fact]
    public void NHibernateAndEfCoreFindBothColumns()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal("1", Ids(ORMEnum.NHibernate, "PlacedAt", Fine));
        Assert.Equal("1", Ids(ORMEnum.NHibernate, "PlacedAt", Fine, form: ConversionContentType.CSharpLinqQuery));
        Assert.Equal("1", Ids(ORMEnum.NHibernate, "LoggedAt", Legacy));
        Assert.Contains("CAST(:at AS datetime)", DotNetQueryRunner.QueryMethod(Translate(ORMEnum.NHibernate, "LoggedAt")), StringComparison.Ordinal);
        Assert.False(DotNetQueryRunner.Carries(Translate(ORMEnum.NHibernate, "LoggedAt"), ConversionContentType.CSharpLinqQuery));
        Assert.Equal("1", Ids(ORMEnum.EFCore, "PlacedAt", Fine));
        Assert.Equal("1", Ids(ORMEnum.EFCore, "LoggedAt", Legacy));
    }

    /// <summary>
    /// EF Core's native SQL binds an interpolated DateTime as a datetime2 whatever the column, so
    /// against the datetime it does not find the value unless the text converts the parameter into
    /// a datetime (decision 253).
    /// </summary>
    [Fact]
    public void EfCoreNativeSqlFindsADatetimeOnlyWhenItConvertsTheParameter()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(string.Empty, Ids(ORMEnum.EFCore, "LoggedAt", Legacy, EfCoreNative("p.LoggedAt = {at}")));
        Assert.Equal("1", Ids(ORMEnum.EFCore, "LoggedAt", Legacy, EfCoreNative("p.LoggedAt = CAST({at} AS datetime)")));
        Assert.Equal("1", Ids(ORMEnum.EFCore, "PlacedAt", Fine, EfCoreNative("p.PlacedAt = {at}")));
    }

    private string EfCoreNative(string condition) => $$""""
        public static IQueryable<MomentBinding> Query(DbContext ctx, DateTime at)
        {
            return ctx.Set<MomentBinding>().FromSql(
                $"""
                SELECT * FROM {{Table}} AS p WHERE {{condition}}
                """);
        }
        """";

    /// <summary>
    /// A Hibernate source whose mapping states no column type binds a moment whole, as a datetime2
    /// (decision 237): it finds the fine fraction and does not find the value a datetime holds. The
    /// translation binds as it does (decision 253) - Dapper as a DateTime2, EF Core by its mapping,
    /// which states no type either and so binds a datetime2 -, and finds the same rows.
    /// </summary>
    [Fact]
    public void AJpaSourceWithoutAColumnTypeIsBoundWholeByTheTranslation()
    {
        fixture.SkipIfUnavailable();

        foreach (var target in new[] { ORMEnum.Dapper, ORMEnum.EFCore })
        {
            Assert.Equal("1", FromJpa(target, "PlacedAt", Fine));
            Assert.Equal(string.Empty, FromJpa(target, "LoggedAt", Legacy));
        }

        Assert.Contains("DbType.DateTime2", DotNetQueryRunner.QueryMethod(TranslateJpa(ORMEnum.Dapper, "PlacedAt")), StringComparison.Ordinal);
    }

    private ConversionResult TranslateJpa(ORMEnum target, string column)
    {
        var entity = new ConversionSource
        {
            Name = "MomentBinding.java",
            ContentType = ConversionContentType.Java,
            Content = $$"""
                package Shop;

                import jakarta.persistence.Column;
                import jakarta.persistence.Entity;
                import jakarta.persistence.Id;
                import jakarta.persistence.Table;
                import java.time.LocalDateTime;

                @Entity
                @Table(name = "MomentBindings", schema = "{{fixture.SchemaName}}")
                public class MomentBinding {
                    @Id
                    @Column(name = "MomentId")
                    private Integer MomentId;

                    @Column(name = "PlacedAt", nullable = false)
                    private LocalDateTime PlacedAt;

                    @Column(name = "LoggedAt", nullable = false)
                    private LocalDateTime LoggedAt;
                }
                """,
        };
        var query = new ConversionSource
        {
            Name = "moment-binding.jpql",
            ContentType = ConversionContentType.JpqlQuery,
            Content = $"select p from MomentBinding p where p.{column} = :at",
        };

        return ConversionHandler.Convert(ORMEnum.Hibernate, target, [entity, query]);
    }

    private string FromJpa(ORMEnum target, string column, object value)
    {
        CreateTheTable();
        try
        {
            using var prepared = PreparedQuery.Prepare(
                $"MomentBinding{Interlocked.Increment(ref assemblies)}", target, TranslateJpa(target, column), TestDatabase.ConnectionString!);
            return string.Join(",", prepared.Run("moment-binding", [value], ["MomentId"], projection: false).Select(row => row[0]));
        }
        finally
        {
            DropTheTable();
        }
    }

    /// <summary>A Dapper source states no type and the catalog completes none for Dapper (decision 015): the target binds as the source did, a stated limit.</summary>
    [Fact]
    public void DapperIntoDapperBindsAsTheSourceDid()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal("1", Ids(ORMEnum.Dapper, "LoggedAt", Legacy));
        Assert.Equal(string.Empty, Ids(ORMEnum.Dapper, "PlacedAt", Fine));
        Assert.DoesNotContain("DynamicParameters", DotNetQueryRunner.QueryMethod(Translate(ORMEnum.Dapper, "PlacedAt")), StringComparison.Ordinal);
    }
}
