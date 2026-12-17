using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Combined;

/// <summary>
/// The decimal SQL Server computes from a T-SQL source, as the HQL of NHibernate 5.7.0 hands
/// it over (decision 256). The provider hands arithmetic over a decimal literal, an average and
/// a round over it as a Double, and arithmetic over a decimal of stated precision and a whole
/// number as the whole number (<c>NHibernate/NHibernateHqlProviderTest</c>), so the HQL writer
/// converts the value into decimal where it is handed over - the projection, a side compared
/// with a parameter - and nowhere inside it: a conversion inside changes what the server
/// computes, the scale of an average first. The first half measures that over the SQL Server
/// of the suite; the second holds what the tool writes; the third runs the shapes of the SEDE
/// queries that came back with another value.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class HqlDecimalHandOverTest(TestSchemaFixture fixture)
{
    private static int assemblies;

    // ---- the server ----------------------------------------------------------------------

    /// <summary>
    /// AVG over a decimal of scale s answers in scale max(s, 6) with the quotient cut off, so a
    /// conversion of the argument into DECIMAL(29,10) gives another value at the sixth place,
    /// and the same conversion of the average keeps it.
    /// </summary>
    [Theory]
    [InlineData("AVG(v + 0.0)", "0.666666")]
    [InlineData("AVG(CAST(v + 0.0 AS DECIMAL(29,10)))", "0.6666666666")]
    [InlineData("CAST(AVG(v + 0.0) AS DECIMAL(29,10))", "0.6666660000")]
    public void AnAverageTakesTheScaleOfItsArgument(string average, string value)
    {
        fixture.SkipIfUnavailable();

        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT CONVERT(varchar(50), {average}) FROM (VALUES (0), (1), (1)) AS t(v);";

        Assert.Equal(value, command.ExecuteScalar());
    }

    // ---- what the tool writes ------------------------------------------------------------

    private string Table => $"{fixture.SchemaName}.DecimalHandOvers";

    private static readonly ConversionSource Entity = new()
    {
        Name = "DecimalHandOver.cs",
        ContentType = ConversionContentType.CSharp,
        Content = "namespace Shop;\n\npublic class DecimalHandOver\n{\n    public int Id { get; set; }\n\n    public int OwnerId { get; set; }\n\n    public int? Score { get; set; }\n\n    public int Up { get; set; }\n\n    public int Down { get; set; }\n\n    public int? Comments { get; set; }\n}\n",
    };

    private string Average => $"SELECT AVG(d.Score + 0.0) AS A FROM {Table} d WHERE d.OwnerId = 1";

    private string Ratio => $"SELECT d.OwnerId AS OwnerId, SUM(d.Comments) * 1.0 / COUNT(d.Id) AS R FROM {Table} d GROUP BY d.OwnerId";

    private string Percentage => $"SELECT d.Id AS Id, ROUND(d.Up * 1.0 / (d.Down + d.Up) * 100.0, 1) AS P FROM {Table} d WHERE d.Up + d.Down > 0 ORDER BY ROUND(d.Up * 1.0 / (d.Down + d.Up) * 100.0, 1)";

    private string Compared => $"SELECT d.Id AS Id FROM {Table} d WHERE d.Up * 1.0 / (d.Down + d.Up) > @share";

    private ConversionResult Translate(ORMEnum target, string sql)
        => ConversionHandler.Convert(
            ORMEnum.Dapper,
            target,
            [Entity, new ConversionSource { Name = "decimal-hand-over.sql", ContentType = ConversionContentType.SqlQuery, Content = sql }],
            fixture.CatalogReader);

    /// <summary>The conversion stands around the value handed over, the arithmetic and the aggregate inside it as the source wrote them, the ordering unconverted.</summary>
    [Fact]
    public void TheConversionStandsWhereTheValueIsHandedOver()
    {
        fixture.SkipIfUnavailable();
        CreateTheTable();
        try
        {
            foreach (var (sql, written) in new[]
            {
                (Average, "select cast(avg(d.Score + 0.0) as decimal) as A"),
                (Ratio, "cast(sum(d.Comments) * 1.0 / count(d.Id) as decimal) as R"),
                (Percentage, "cast(round(d.Up * 1.0 / (d.Down + d.Up) * 100.0, 1) as decimal) as P"),
                (Percentage, "order by round(d.Up * 1.0 / (d.Down + d.Up) * 100.0, 1) asc"),
                (Compared, "where cast(d.Up * 1.0 / (d.Down + d.Up) as decimal) > :share"),
            })
            {
                var result = Translate(ORMEnum.NHibernate, sql);
                var hql = DotNetQueryRunner.QueryMethod(result);

                Assert.Contains(written, hql, StringComparison.Ordinal);
                Assert.DoesNotContain("(cast(", hql, StringComparison.Ordinal);
                Assert.DoesNotContain("/ cast(", hql, StringComparison.Ordinal);

                // The average keeps the conversion that restores SQL's average (decision 161).
                if (sql != Average)
                {
                    Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Convention && r.Feature == QueryFeature.Expression && r.Reason.Contains("DECIMAL(29,10)", StringComparison.Ordinal));
                }
            }
        }
        finally
        {
            DropTheTable();
        }
    }

    // ---- the fourth level ----------------------------------------------------------------

    /// <summary>
    /// The value and the type of the source: the average cut off at its sixth place, the ratio
    /// and the round a decimal - the canonical form of decision 089 renders a Double otherwise -,
    /// the parameter bound as the decimal it is compared with.
    /// </summary>
    [Fact]
    public void NHibernateHandsOverTheDecimalTheSourceComputes()
    {
        fixture.SkipIfUnavailable();
        CreateTheTable();
        try
        {
            Assert.Equal(["0.666666"], Rows(ORMEnum.Dapper, Average, ["A"]));
            Assert.Equal(Rows(ORMEnum.Dapper, Average, ["A"]), Rows(ORMEnum.NHibernate, Average, ["A"]));

            Assert.Equal(["1\t1.666667", "2\t1.000000"], Rows(ORMEnum.Dapper, Ratio, ["OwnerId", "R"]));
            Assert.Equal(Rows(ORMEnum.Dapper, Ratio, ["OwnerId", "R"]), Rows(ORMEnum.NHibernate, Ratio, ["OwnerId", "R"]));

            Assert.Contains("2\t0.000000", Rows(ORMEnum.Dapper, Percentage, ["Id", "P"]));
            Assert.Equal(Rows(ORMEnum.Dapper, Percentage, ["Id", "P"]), Rows(ORMEnum.NHibernate, Percentage, ["Id", "P"]));

            Assert.Equal(["3", "5"], Rows(ORMEnum.Dapper, Compared, ["Id"], 0.5m));
            Assert.Equal(Rows(ORMEnum.Dapper, Compared, ["Id"], 0.5m), Rows(ORMEnum.NHibernate, Compared, ["Id"], 0.5m));
        }
        finally
        {
            DropTheTable();
        }
    }

    /// <summary>The rows of the target's artifact in the canonical form, every decimal checked to be handed over as one.</summary>
    private List<string> Rows(ORMEnum target, string sql, IReadOnlyList<string> fields, params object?[] arguments)
    {
        using var prepared = PreparedQuery.Prepare(
            $"DecimalHandOver{Interlocked.Increment(ref assemblies)}", target, Translate(target, sql), TestDatabase.ConnectionString!);
        var rows = prepared.Run("decimal-hand-over", arguments, fields, projection: true);

        Assert.DoesNotContain(rows.SelectMany(row => row), value => value is double or float);
        return ResultRow.Sorted(rows.Select(row => ResultRow.Render(row, new ResultRow.RenderSettings())));
    }

    private void CreateTheTable()
        => Execute($"""
            IF OBJECT_ID('{Table}') IS NOT NULL DROP TABLE {Table};
            CREATE TABLE {Table} (Id int NOT NULL PRIMARY KEY, OwnerId int NOT NULL, Score int NULL, Up int NOT NULL, Down int NOT NULL, Comments int NULL);
            INSERT INTO {Table} VALUES (1, 1, 0, 1, 2, 3), (2, 1, 1, 0, 3, 1), (3, 1, 1, 2, 0, 1), (4, 2, NULL, 1, 1, NULL), (5, 2, 2, 5, 2, 2);
            """);

    /// <summary>The table leaves the schema with the test, which other tests of the collection read as the fixture left it.</summary>
    private void DropTheTable() => Execute($"IF OBJECT_ID('{Table}') IS NOT NULL DROP TABLE {Table};");

    private void Execute(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
