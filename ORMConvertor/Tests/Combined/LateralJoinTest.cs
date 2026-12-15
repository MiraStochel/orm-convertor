using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using Model;

namespace Tests.Combined;

/// <summary>
/// CROSS APPLY and OUTER APPLY onto a SELECT correlated by equalities (decision 244): the
/// join onto the applied rows with the correlation as its ON condition, and for a TOP (n) the
/// rows numbered per value of the correlated columns. The rows are held against SQL Server by
/// the category <c>LatestRowPerGroupByApply</c> of the differential matrix; here the reading
/// and what stays refused, by name.
/// </summary>
public class LateralJoinTest
{
    private static DapperSqlQueryBuilder Read(string sql)
    {
        var builder = new DapperSqlQueryBuilder();
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql);
        return builder;
    }

    private static string Sql(DapperSqlQueryBuilder builder)
    {
        var artifacts = builder.Build();
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        return string.Join(' ', artifacts.Single(a => a.ContentType == ConversionContentType.SqlQuery).Content
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(line => line.Trim()));
    }

    [Fact]
    public void OuterApplyOntoTheFirstRowIsALeftJoinOntoTheRowsNumberedPerCorrelatedValue()
    {
        var builder = Read("""
            SELECT c.CustomerId, lo.OrderId
            FROM Customers AS c
            OUTER APPLY (SELECT TOP (1) o.OrderId FROM Orders AS o WHERE o.CustomerId = c.CustomerId AND o.Total > 5 ORDER BY o.PlacedAt DESC, o.OrderId) AS lo
            """);

        Assert.Equal(
            "WITH lo AS ( SELECT o.OrderId AS OrderId, o.CustomerId AS CustomerId, ROW_NUMBER() OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt DESC, o.OrderId ASC) AS RowNumber FROM Orders AS o WHERE o.Total > 5 ) "
            + "SELECT c.CustomerId, lo.OrderId FROM Customers AS c LEFT JOIN lo lo ON lo.CustomerId = c.CustomerId AND lo.RowNumber <= 1",
            Sql(builder));
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Convention && r.Reason.Contains("OUTER APPLY onto the first 1 row(s) of 'lo'", StringComparison.Ordinal));
    }

    [Fact]
    public void CrossApplyWithoutATopIsAnInnerJoinOntoTheAppliedRows()
    {
        var builder = Read("""
            SELECT c.CustomerId, big.Total
            FROM Customers AS c
            CROSS APPLY (SELECT o.Total, o.CustomerId AS Buyer FROM Orders AS o WHERE c.CustomerId = o.CustomerId AND o.Total > 100) AS big
            """);

        Assert.Equal(
            "WITH big AS ( SELECT o.Total AS Total, o.CustomerId AS Buyer FROM Orders AS o WHERE o.Total > 100 ) "
            + "SELECT c.CustomerId, big.Total FROM Customers AS c INNER JOIN big big ON big.Buyer = c.CustomerId",
            Sql(builder));
    }

    /// <summary>What is no join onto rows correlated by equalities stays a lateral join the representation does not carry, refused saying which condition fails.</summary>
    [Theory]
    [InlineData("OUTER APPLY (SELECT TOP (1) o.OrderId FROM Orders AS o WHERE o.CustomerId > c.CustomerId ORDER BY o.OrderId) AS x", "is not correlated with the rows before it by an equality of two columns")]
    [InlineData("OUTER APPLY (SELECT TOP (1) o.OrderId FROM Orders AS o WHERE o.CustomerId = c.CustomerId OR o.Total > c.Credit ORDER BY o.OrderId) AS x", "is not correlated with the rows before it by an equality")]
    [InlineData("OUTER APPLY (SELECT TOP (1) o.OrderId FROM Orders AS o WHERE o.CustomerId = c.CustomerId AND o.Total > c.Credit ORDER BY o.OrderId) AS x", "names a row from outside it elsewhere")]
    [InlineData("OUTER APPLY (SELECT TOP (1) o.OrderId FROM Orders AS o WHERE o.CustomerId = c.CustomerId) AS x", "takes a TOP that is not a count of rows over an ordering")]
    [InlineData("OUTER APPLY (SELECT TOP (1) WITH TIES o.OrderId FROM Orders AS o WHERE o.CustomerId = c.CustomerId ORDER BY o.OrderId) AS x", "takes a TOP that is not a count of rows over an ordering")]
    [InlineData("OUTER APPLY (SELECT COUNT(*) AS Orders FROM Orders AS o WHERE o.CustomerId = c.CustomerId GROUP BY o.CustomerId) AS x", "groups, collapses or offsets its rows")]
    [InlineData("OUTER APPLY (SELECT TOP (1) o.* FROM Orders AS o WHERE o.CustomerId = c.CustomerId ORDER BY o.OrderId) AS x", "projects a star or a value without a name")]
    [InlineData("OUTER APPLY (SELECT TOP (1) o.OrderId AS RowNumber FROM Orders AS o WHERE o.CustomerId = c.CustomerId ORDER BY o.OrderId) AS x", "projects a column named 'RowNumber'")]
    [InlineData("OUTER APPLY (SELECT TOP (1) o.Total AS CustomerId FROM Orders AS o WHERE o.CustomerId = c.CustomerId ORDER BY o.OrderId) AS x", "whose name the applied SELECT gives another value")]
    [InlineData("CROSS APPLY dbo.OrdersOf(c.CustomerId) AS x", "applies something other than one SELECT under an alias")]
    public void AnApplyThatIsNoJoinOverEqualitiesIsRefusedByName(string apply, string reason)
    {
        var builder = Read($"SELECT c.CustomerId FROM Customers AS c {apply}");

        Assert.Empty(builder.Build());
        var refusal = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Equal(QueryFeature.Join, refusal.Feature);
        Assert.Contains(reason, refusal.Reason, StringComparison.Ordinal);
    }

    /// <summary>A star over the alias of the applied SELECT would return the columns the reading adds, so it refuses.</summary>
    [Fact]
    public void AStarOverTheAppliedRowsIsRefused()
    {
        var builder = Read("SELECT c.CustomerId, x.* FROM Customers AS c OUTER APPLY (SELECT TOP (1) o.OrderId FROM Orders AS o WHERE o.CustomerId = c.CustomerId ORDER BY o.OrderId) AS x");

        Assert.Empty(builder.Build());
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure && r.Reason.Contains("stands under a star that takes every column of 'x'", StringComparison.Ordinal));
    }
}
