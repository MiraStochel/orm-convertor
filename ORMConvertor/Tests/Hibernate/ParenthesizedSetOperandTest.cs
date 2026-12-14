using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EclipseLinkWrappers;
using HibernateWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;

namespace Tests.Hibernate;

/// <summary>
/// An operand of a set operation in parentheses, in the HQL the tool reads. Hibernate 7.4.5
/// reads one on either side, around one query and around a set operation, with an ordering
/// and a slice inside it, and what stands after the closing parenthesis belongs to what the
/// parentheses enclose; EclipseLink 5.0.0 refuses a parenthesized operand anywhere
/// (SetOperationChainClaimsTest of the Java suite, both packages). The parser reads the
/// shape the builder writes for a nested right operand, so the strongest assertion is again
/// the round trip.
/// </summary>
public class ParenthesizedSetOperandTest
{
    private static EntityMap Customers()
    {
        var name = new Property { Name = "CustomerName", Type = LangType.Scalar(ScalarType.String) };
        var limit = new Property { Name = "CreditLimit", Type = LangType.Scalar(ScalarType.Decimal) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Customer", Properties = [name, limit] },
            Table = "Customers",
            Schema = "Sales",
            PropertyMaps =
            [
                new PropertyMap { Property = name, ColumnName = "CustomerName" },
                new PropertyMap { Property = limit, ColumnName = "CreditLimit" },
            ],
        };
    }

    private const string A = "select c.CustomerName from Customer c where c.CreditLimit > 2000";

    private const string B = "select c.CustomerName from Customer c where c.CreditLimit < 100";

    private const string C = "select c.CustomerName from Customer c where c.CreditLimit < 50";

    private static AbstractQueryBuilder Read(AbstractQueryBuilder builder, string hql, bool eclipseLink = false)
    {
        EntityMap[] maps = [Customers()];
        builder.EntityMaps = maps;
        if (eclipseLink)
        {
            new EclipseLinkJpqlQueryParser(() => builder).Parse(ConversionContentType.JpqlQuery, hql, maps);
        }
        else
        {
            new HibernateJpqlQueryParser(() => builder).Parse(ConversionContentType.JpqlQuery, hql, maps);
        }

        return builder;
    }

    private static string Hql(string hql)
    {
        var builder = Read(new HibernateJpqlQueryBuilder(), hql);
        var artifacts = builder.Build();

        Assert.DoesNotContain(builder.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        return artifacts.Single(s => s.ContentType == ConversionContentType.JpqlQuery).Content.ReplaceLineEndings("\n");
    }

    private static (string Sql, IReadOnlyList<ConversionRecord> Records) Sql(string hql)
    {
        var builder = Read(new DapperSqlQueryBuilder(), hql);
        var artifacts = builder.Build();

        return (artifacts.SingleOrDefault(s => s.ContentType == ConversionContentType.SqlQuery)?.Content.ReplaceLineEndings("\n") ?? string.Empty, builder.Records);
    }

    private static ConversionRecord Refusal(string hql, bool eclipseLink = false)
    {
        var builder = Read(eclipseLink ? new EclipseLinkJpqlQueryBuilder() : new HibernateJpqlQueryBuilder(), hql, eclipseLink);

        Assert.Empty(builder.Build());
        return Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    /* ---- the grouping --------------------------------------------------------------- */

    [Theory]
    [InlineData("union", "intersect")]
    [InlineData("except", "union")]
    [InlineData("except", "except")]
    public void ANestedRightOperandRoundTrips(string outer, string inner)
    {
        var hql = $"{A}\n{outer}\n({B}\n{inner}\n{C})";

        Assert.Equal(hql, Hql(hql));
    }

    [Fact]
    public void ANestedRightOperandKeepsItsGroupingInSql()
    {
        var (sql, records) = Sql($"{A} union ({B} intersect {C})");

        Assert.DoesNotContain(records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Equal("""
            SELECT c.CustomerName
            FROM Sales.Customers AS c
            WHERE c.CreditLimit > 2000

            UNION

            (
            SELECT c.CustomerName
            FROM Sales.Customers AS c
            WHERE c.CreditLimit < 100

            INTERSECT

            SELECT c.CustomerName
            FROM Sales.Customers AS c
            WHERE c.CreditLimit < 50
            )
            """.ReplaceLineEndings("\n"), sql);
    }

    /// <summary>On the left the parentheses group what the fold from the left groups anyway.</summary>
    [Theory]
    [InlineData("(" + A + " union " + B + ") except " + C)]
    [InlineData("((" + A + ") union (" + B + ")) except (" + C + ")")]
    [InlineData("(" + A + " union " + B + " except " + C + ")")]
    [InlineData("((" + A + " union " + B + " except " + C + "))")]
    public void ParenthesesOnTheLeftReadAsTheBareChain(string hql)
        => Assert.Equal($"{A}\nunion\n{B}\nexcept\n{C}", Hql(hql));

    [Fact]
    public void AQueryInParenthesesIsThatQuery()
        => Assert.Equal(Hql(A), Hql($"({A})"));

    [Fact]
    public void AGroupDeeperOnTheRightKeepsItsGrouping()
    {
        var hql = $"{A}\nunion\n({B}\nexcept\n({C}\nintersect\n{A}))";

        Assert.Equal(hql, Hql(hql));
        Assert.Equal(hql, Hql($"{A} union (({B}) except (({C} intersect {A})))"));
    }

    /* ---- subqueries and intermediate results ----------------------------------------- */

    [Fact]
    public void ASubqueryMayBeginWithAParenthesizedOperand()
    {
        var hql = Hql($"select d.CustomerName from Customer d where d.CustomerName in (({A}) except ({B}))");

        Assert.Contains($"in ({A} except {B})", hql, StringComparison.Ordinal);
    }

    [Fact]
    public void ASubqueryKeepsANestedRightOperand()
    {
        var hql = Hql($"select d.CustomerName from Customer d where d.CustomerName in ({A} except ({B} union {C}))");

        Assert.Contains($"in ({A} except ({B} union {C}))", hql, StringComparison.Ordinal);
    }

    /// <summary>A parenthesis before a scalar subquery opens an expression, not a set operation.</summary>
    [Fact]
    public void AParenthesizedExpressionOverASubqueryIsStillAnExpression()
    {
        var hql = Hql("select d.CustomerName from Customer d where d.CreditLimit > ((select max(e.CreditLimit) from Customer e) - 10)");

        Assert.Contains("(select max(e.CreditLimit) from Customer e) - 10", hql, StringComparison.Ordinal);
    }

    [Fact]
    public void ADerivedTableKeepsANestedRightOperand()
    {
        var (sql, records) = Sql($"select d.name from (select c.CustomerName as name from Customer c where c.CreditLimit > 2000 union (select c.CustomerName as name from Customer c where c.CreditLimit < 100 intersect select c.CustomerName as name from Customer c where c.CreditLimit < 50)) d");

        Assert.DoesNotContain(records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains("UNION\n\n    (\n", sql, StringComparison.Ordinal);
        Assert.Contains("INTERSECT", sql, StringComparison.Ordinal);
    }

    /* ---- an ordering and a slice ---------------------------------------------------- */

    [Fact]
    public void ASliceInsideTheParenthesesIsTheOperandsOwn()
    {
        var (sql, records) = Sql($"{A} union ({B} order by c.CreditLimit desc limit 1)");

        Assert.DoesNotContain(records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.EndsWith("""
            UNION

            SELECT sliced.*
            FROM (
                SELECT TOP (1) c.CustomerName
                FROM Sales.Customers AS c
                WHERE c.CreditLimit < 100
                ORDER BY c.CreditLimit DESC
            ) AS sliced
            """.ReplaceLineEndings("\n"), sql, StringComparison.Ordinal);
    }

    [Fact]
    public void ASliceAfterAParenthesizedQueryIsThatQuerysOwn()
    {
        var (sql, records) = Sql($"({A} order by c.CreditLimit desc) limit 3");

        Assert.DoesNotContain(records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.StartsWith("SELECT TOP (3) c.CustomerName", sql, StringComparison.Ordinal);
        Assert.EndsWith("ORDER BY c.CreditLimit DESC", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void AnOrderingAfterAParenthesizedSetOperationIsALoss()
    {
        var (sql, records) = Sql($"({A} union {B}) order by 1 desc");

        Assert.DoesNotContain(records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains(records, r => r.Kind == ConversionRecordKind.Loss
            && r.Feature == QueryFeature.Ordering
            && r.Reason.Contains("An order by over a parenthesized set operation", StringComparison.Ordinal));
        Assert.DoesNotContain("ORDER BY", sql, StringComparison.Ordinal);
        Assert.Contains("UNION", sql, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("(" + A + " union " + B + ") order by 1 desc limit 2")]
    [InlineData("(" + A + " union " + B + ") limit 2")]
    [InlineData(C + " union (" + A + " union " + B + ") order by 1 desc limit 1")]
    public void ASliceAfterAParenthesizedSetOperationRefusesTheQuery(string hql)
    {
        var record = Refusal(hql);

        Assert.Equal(QueryFeature.Pagination, record.Feature);
        Assert.Contains("A slice over a parenthesized set operation cannot be carried", record.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void ASecondOrderingOfOneQueryIsRefused()
    {
        var record = Refusal($"({A} order by c.CreditLimit) order by c.CustomerName");

        Assert.Contains("a second order by of one query", record.Reason, StringComparison.Ordinal);
    }

    /* ---- the other implementation --------------------------------------------------- */

    [Theory]
    [InlineData(A + " union (" + B + " intersect " + C + ")")]
    [InlineData("(" + A + " union " + B + ") intersect " + C)]
    [InlineData("(" + A + ")")]
    public void EclipseLinkReadsNoParenthesizedOperand(string jpql)
    {
        var record = Refusal(jpql, eclipseLink: true);

        Assert.Contains("a parenthesized operand of a set operation, which EclipseLink does not read", record.Reason, StringComparison.Ordinal);
    }
}
