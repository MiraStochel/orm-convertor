using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using HibernateWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;

namespace Tests.Hibernate;

/// <summary>
/// The standard fetch clause of HQL (decision 076, the dialect hook): <c>fetch first|next n
/// row|rows only</c> is the count <c>limit n</c> states, after an optional <c>offset n
/// [row|rows]</c>, with a number or a parameter - what Hibernate itself takes, measured by
/// <c>SliceSpellingClaimsTest</c> of the Java suite. It is also the spelling the JPQL builder
/// gives the slice of an intermediate result, so the tool reads what it writes. The forms that
/// take other rows than a count - <c>with ties</c>, a percentage - refuse the artifact by name.
/// </summary>
public class HqlFetchClauseTest
{
    private static EntityMap Map(string entity, string table, params (string Name, ScalarType Type)[] columns)
    {
        var map = new EntityMap { Entity = new Entity { Name = entity }, Table = table };
        foreach (var (name, type) in columns)
        {
            var property = new Property { Name = name, Type = LangType.Scalar(type) };
            map.Entity.Properties.Add(property);
            map.PropertyMaps.Add(new PropertyMap { Property = property, ColumnName = name });
        }

        return map;
    }

    private static List<EntityMap> Maps() =>
    [
        Map("Order", "Orders", ("OrderId", ScalarType.Int), ("CustomerId", ScalarType.Int), ("Total", ScalarType.Decimal)),
    ];

    private static T FromHql<T>(T builder, string hql) where T : AbstractQueryBuilder
    {
        builder.EntityMaps = Maps();
        new HibernateJpqlQueryParser(() => builder).Parse(ConversionContentType.JpqlQuery, hql, Maps());
        return builder;
    }

    private static T FromSql<T>(T builder, string sql) where T : AbstractQueryBuilder
    {
        builder.EntityMaps = Maps();
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql);
        return builder;
    }

    private static string Artifact(AbstractQueryBuilder builder, ConversionContentType type)
    {
        var built = builder.Build();
        Assert.True(
            built.Count > 0,
            "No artifact:\n" + string.Join("\n", builder.Records.Select(r => $"[{r.Kind}/{r.Feature}] {r.Reason}")));
        return built.Single(s => s.ContentType == type).Content;
    }

    private static string Sql(string hql) => OneLine(Artifact(FromHql(new DapperSqlQueryBuilder(), hql), ConversionContentType.SqlQuery));

    private static string OneLine(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private const string Ordered = "select o.OrderId from Order o order by o.Total desc";

    [Theory]
    [InlineData(" fetch first 3 rows only")]
    [InlineData(" fetch next 3 rows only")]
    [InlineData(" fetch first 3 row only")]
    [InlineData(" FETCH NEXT 3 ROW ONLY")]
    public void TheFetchClauseIsTheCountOfALimit(string clause)
    {
        Assert.Equal(Sql(Ordered + " limit 3"), Sql(Ordered + clause));
        Assert.Contains("SELECT TOP (3)", Sql(Ordered + clause));
    }

    [Theory]
    [InlineData(" offset 10 rows fetch first 5 rows only")]
    [InlineData(" offset 10 row fetch next 5 rows only")]
    [InlineData(" offset 10 fetch first 5 rows only")]
    public void TheFetchClauseFollowsAnOffset(string clause)
    {
        Assert.Contains("ORDER BY o.Total DESC OFFSET 10 ROWS FETCH NEXT 5 ROWS ONLY", Sql(Ordered + clause));
    }

    [Fact]
    public void AnOffsetAloneTakesTheSingularToo()
    {
        Assert.Equal(Sql(Ordered + " offset 10 rows"), Sql(Ordered + " offset 10 row"));
    }

    [Fact]
    public void TheFetchClauseTakesAParameter()
    {
        var builder = FromHql(new DapperSqlQueryBuilder(), Ordered + " offset :skip rows fetch first :take rows only");

        Assert.Contains("OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY", OneLine(Artifact(builder, ConversionContentType.SqlQuery)));
        Assert.Contains("(IDbConnection connection, int skip, int take)", Artifact(builder, ConversionContentType.CSharpQuery));
    }

    [Fact]
    public void TheFetchClauseWithoutAnOrderingIsRead()
    {
        Assert.Contains("SELECT TOP (3)", Sql("select o.OrderId from Order o fetch first 3 rows only"));
    }

    /// <summary>The slice of an intermediate result, a derived table and a subquery is read in the same spelling.</summary>
    [Theory]
    [InlineData("with t as (select o.CustomerId as CustomerId from Order o order by o.Total desc fetch first 3 rows only) select t.CustomerId from t t")]
    [InlineData("select t.CustomerId from (select o.CustomerId as CustomerId from Order o order by o.Total desc fetch first 3 rows only) t")]
    [InlineData("select p.OrderId from Order p where p.CustomerId in (select o.CustomerId from Order o order by o.Total desc fetch first 3 rows only)")]
    public void TheFetchClauseIsReadInsideANestedQuery(string hql)
    {
        Assert.Contains("SELECT TOP (3) o.CustomerId", Sql(hql));
    }

    /// <summary>What the JPQL builder writes for the slice of an intermediate result is read back to the SQL it came from.</summary>
    [Theory]
    [InlineData("WITH t AS (SELECT TOP (3) o.CustomerId AS CustomerId, o.Total AS Total FROM Orders AS o ORDER BY o.Total DESC) SELECT t.CustomerId FROM t")]
    [InlineData("WITH t AS (SELECT o.CustomerId AS CustomerId, o.Total AS Total FROM Orders AS o ORDER BY o.Total DESC OFFSET 2 ROWS FETCH NEXT 3 ROWS ONLY) SELECT t.CustomerId FROM t")]
    [InlineData("WITH t AS (SELECT TOP (@take) o.CustomerId AS CustomerId, o.Total AS Total FROM Orders AS o ORDER BY o.Total DESC) SELECT t.CustomerId FROM t")]
    public void TheToolReadsTheSliceItWritesIntoADefinition(string sql)
    {
        var hql = Artifact(FromSql(new HibernateJpqlQueryBuilder(), sql), ConversionContentType.JpqlQuery);
        Assert.Contains("rows only", hql);

        Assert.Equal(
            OneLine(Artifact(FromSql(new DapperSqlQueryBuilder(), sql), ConversionContentType.SqlQuery)),
            Sql(hql));
    }

    [Theory]
    [InlineData(" fetch first 50 percent rows only", "a percentage")]
    [InlineData(" fetch first 12.5 percent rows only", "a percentage")]
    [InlineData(" fetch first :share percent rows only", "a percentage")]
    [InlineData(" fetch first 50 percent rows with ties", "a percentage")]
    [InlineData(" offset 2 rows fetch first 3 rows with ties", "without an offset")]
    public void AFetchClauseThatTakesOtherRowsThanACountRefusesTheArtifact(string clause, string named)
    {
        var builder = FromHql(new DapperSqlQueryBuilder(), Ordered + clause);

        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure && r.Feature == QueryFeature.Pagination && r.Reason.Contains(named, StringComparison.Ordinal));
        Assert.DoesNotContain(builder.Records, r => r.Reason.Contains("could not be parsed", StringComparison.Ordinal));
    }

    /// <summary>
    /// With ties is the slice that takes the rows tying with its last one (decision 244,
    /// measured by <c>hibernate/SliceSpellingClaimsTest</c>): T-SQL writes it as TOP … WITH TIES.
    /// </summary>
    [Theory]
    [InlineData(" fetch first 3 rows with ties", "SELECT TOP (3) WITH TIES o.OrderId")]
    [InlineData(" fetch next 3 row with ties", "SELECT TOP (3) WITH TIES o.OrderId")]
    [InlineData(" fetch first :n rows with ties", "SELECT TOP (@n) WITH TIES o.OrderId")]
    public void AFetchClauseWithTiesIsTheSliceWithTies(string clause, string expected)
        => Assert.StartsWith(expected, Sql(Ordered + clause));

    /// <summary>What Hibernate refuses is not read: a second limit of the rows, and a clause cut short.</summary>
    [Theory]
    [InlineData(" limit 2 fetch first 1 rows only")]
    [InlineData(" limit 2 offset 1 fetch first 1 rows only")]
    [InlineData(" fetch first 2 rows only fetch first 1 rows only")]
    [InlineData(" fetch first 1 rows only limit 2")]
    [InlineData(" fetch first 2 rows")]
    [InlineData(" fetch first 2")]
    [InlineData(" fetch 2 rows only")]
    [InlineData(" fetch first rows only")]
    [InlineData(" fetch first 2.0 rows only")]
    public void AFetchClauseHibernateRefusesIsAParseError(string clause)
    {
        var builder = FromHql(new DapperSqlQueryBuilder(), Ordered + clause);

        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure && r.Reason.Contains("could not be parsed", StringComparison.Ordinal));
    }
}
