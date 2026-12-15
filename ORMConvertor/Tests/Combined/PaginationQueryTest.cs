using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EFCoreWrappers;
using Model;
using Model.AbstractRepresentation;
using NHibernateWrappers;

namespace Tests.Combined;

/// <summary>
/// Pagination end to end (decision 060): the representation carries offset-then-limit, the
/// SQL parser reads TOP and OFFSET/FETCH, the LINQ parser reads Skip and Take, and each
/// target places the slice where its own surface takes it - TOP inside the SELECT clause,
/// OFFSET/FETCH after the ordering, Skip/Take at the end of the chain, and
/// SetFirstResult/SetMaxResults on the IQuery outside the HQL text. What cannot be carried
/// refuses the artifact, because a query emitted without its pagination returns a different
/// set of rows.
/// </summary>
public class PaginationQueryTest
{
    private static EntityMap Customers() =>
        new() { Entity = new() { Name = "Customer" }, Table = "Customers", Schema = "Sales" };

    private static AbstractQueryBuilder ParseSql(AbstractQueryBuilder builder, string sql)
    {
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql);
        return builder;
    }

    private static AbstractQueryBuilder ParseLinq(AbstractQueryBuilder builder, string linq, params EntityMap[] maps)
    {
        new EFCoreLinqQueryParser(() => builder).Parse(ConversionContentType.CSharpQuery, linq, maps);
        return builder;
    }

    private static string Sql(AbstractQueryBuilder builder)
        => builder.Build().Single(s => s.ContentType == ConversionContentType.SqlQuery).Content;

    private static string Artifact(AbstractQueryBuilder builder, ConversionContentType type)
        => builder.Build().Single(s => s.ContentType == type).Content;

    private static void AssertRefused(
        AbstractQueryBuilder builder,
        QueryFeature feature = QueryFeature.Pagination)
    {
        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure && r.Feature == feature);
    }

    // ---- Carried shapes ------------------------------------------------------------

    [Fact]
    public void LinqSkipAndTakeBecomeOffsetFetch()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Customers.OrderBy(c => c.CustomerName).Skip(10).Take(5).ToList();
        }
        """;

        string expected = """
        SELECT *
        FROM Sales.Customers AS c
        ORDER BY c.CustomerName ASC
        OFFSET 10 ROWS FETCH NEXT 5 ROWS ONLY
        """;

        var builder = ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers());

        Assert.Equal(expected, Sql(builder), ignoreWhiteSpaceDifferences: true, ignoreLineEndingDifferences: true);
    }

    [Fact]
    public void LinqTakeAloneBecomesTop()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Customers.Take(5).ToList();
        }
        """;

        string expected = """
        SELECT TOP (5) *
        FROM Sales.Customers AS c
        """;

        var builder = ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers());

        Assert.Equal(expected, Sql(builder), ignoreWhiteSpaceDifferences: true, ignoreLineEndingDifferences: true);
    }

    /// <summary>
    /// T-SQL does not write OFFSET without an ORDER BY. The carrier orders by nothing, so it
    /// asserts no fact the source did not state - and it is reported as the convention it is.
    /// </summary>
    [Fact]
    public void SkipWithoutOrderingGetsAnOrderNeutralCarrier()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Customers.Skip(10).ToList();
        }
        """;

        var builder = ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers());
        var sql = Sql(builder);

        Assert.Contains("ORDER BY (SELECT NULL)", sql);
        Assert.Contains("OFFSET 10 ROWS", sql);
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Convention && r.Feature == QueryFeature.Pagination);
    }

    /// <summary>
    /// The carrier is read back as what it says: a key that is one literal for every row is no
    /// ordering, so a slice written with it is a slice without an ordering again - the SQL
    /// builder writes the same text with the same convention, and a LINQ target gets no
    /// OrderBy. It used to be read as a subquery without a FROM, which refused the query.
    /// </summary>
    [Theory]
    [InlineData("(SELECT NULL)")]
    [InlineData("(SELECT 1)")]
    public void AnOrderNeutralCarrierIsReadAsNoOrdering(string carrier)
    {
        var source = $"SELECT c.CustomerName FROM Sales.Customers AS c ORDER BY {carrier} OFFSET 10 ROWS FETCH NEXT 5 ROWS ONLY";

        var builder = ParseSql(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, source);

        string expected = """
        SELECT c.CustomerName
        FROM Sales.Customers AS c
        ORDER BY (SELECT NULL)
        OFFSET 10 ROWS FETCH NEXT 5 ROWS ONLY
        """;

        Assert.Equal(expected, Sql(builder), ignoreWhiteSpaceDifferences: true, ignoreLineEndingDifferences: true);
        Assert.DoesNotContain(builder.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Loss or ConversionRecordKind.Incompleteness);
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Convention && r.Feature == QueryFeature.Pagination);

        var linq = Artifact(ParseSql(new EFCoreLinqQueryBuilder { EntityMaps = [Customers()] }, source), ConversionContentType.CSharpQuery);
        Assert.Contains(".Skip(10)", linq);
        Assert.Contains(".Take(5)", linq);
        Assert.DoesNotContain("OrderBy", linq);
    }

    [Fact]
    public void SqlOffsetFetchRoundTripsThroughDapper()
    {
        var builder = ParseSql(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, """
            SELECT c.CustomerName FROM Sales.Customers AS c ORDER BY c.CustomerName OFFSET 10 ROWS FETCH NEXT 5 ROWS ONLY
            """);

        string expected = """
        SELECT c.CustomerName
        FROM Sales.Customers AS c
        ORDER BY c.CustomerName ASC
        OFFSET 10 ROWS FETCH NEXT 5 ROWS ONLY
        """;

        Assert.Equal(expected, Sql(builder), ignoreWhiteSpaceDifferences: true, ignoreLineEndingDifferences: true);
    }

    [Fact]
    public void SqlTopBecomesTake()
    {
        var builder = ParseSql(new EFCoreLinqQueryBuilder { EntityMaps = [Customers()] },
            "SELECT TOP (10) c.CustomerName FROM Sales.Customers AS c");

        Assert.Contains(".Take(10)", Artifact(builder, ConversionContentType.CSharpQuery));
    }

    [Fact]
    public void SqlOffsetFetchBecomesSkipAndTake()
    {
        var builder = ParseSql(new EFCoreLinqQueryBuilder { EntityMaps = [Customers()] }, """
            SELECT c.CustomerName FROM Sales.Customers AS c ORDER BY c.CustomerName OFFSET 10 ROWS FETCH NEXT 5 ROWS ONLY
            """);

        var chain = Artifact(builder, ConversionContentType.CSharpQuery);

        Assert.Contains(".Skip(10)", chain);
        Assert.Contains(".Take(5)", chain);
    }

    /// <summary>
    /// NHibernate 5.7.0 has no limit or offset in HQL: the slice lives on the IQuery the
    /// method returns. The bare HQL artifact not carrying it is a property of the format,
    /// so there is no record about it (the reasoning of decision 028).
    /// </summary>
    [Fact]
    public void SkipAndTakeReachTheNHibernateQueryMethod()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Customers.OrderBy(c => c.CustomerName).Skip(10).Take(5).ToList();
        }
        """;

        var builder = ParseLinq(new NHibernateHqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers());
        var artifacts = builder.Build();

        var method = artifacts.Single(s => s.ContentType == ConversionContentType.CSharpQuery).Content;
        var hql = artifacts.Single(s => s.ContentType == ConversionContentType.HqlQuery).Content;

        Assert.Contains(".SetFirstResult(10)", method);
        Assert.Contains(".SetMaxResults(5)", method);
        Assert.DoesNotContain("SetFirstResult", hql);
        Assert.DoesNotContain("SetMaxResults", hql);
        Assert.DoesNotContain(builder.Records, r => r.Feature == QueryFeature.Pagination);
    }

    // ---- Set operations ------------------------------------------------------------

    /// <summary>TOP is legal inside a set operation operand, so it is carried there.</summary>
    [Fact]
    public void ATopInsideASetOperationOperandIsCarried()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Set<Customer>()
                .Take(5)
                .Union(ctx.Set<Customer>())
                .ToList();
        }
        """;

        var builder = ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers());
        var sql = Sql(builder);

        Assert.Contains("TOP (5)", sql);
        Assert.Contains("UNION", sql);
    }

    /// <summary>
    /// T-SQL writes OFFSET/FETCH inside a set operation operand only in a derived table
    /// (decision 240, measured by SetOperandSliceTest), so that is how the operand goes out.
    /// </summary>
    [Fact]
    public void AnOffsetInsideASetOperationOperandIsWrittenInADerivedTable()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Set<Customer>()
                .Union(ctx.Set<Customer>().Skip(5))
                .ToList();
        }
        """;

        var builder = ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers());
        var sql = Sql(builder);

        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains("SELECT sliced.*", sql);
        Assert.Contains("OFFSET 5 ROWS", sql);
        Assert.Contains(") AS sliced", sql);
    }

    [Fact]
    public void PaginationAfterASetOperationRefusesTheArtifact()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Set<Customer>()
                .Union(ctx.Set<Customer>())
                .Take(5)
                .ToList();
        }
        """;

        AssertRefused(ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers()));
    }

    [Fact]
    public void ATrailingOffsetOverASqlSetOperationRefusesTheArtifact()
    {
        AssertRefused(ParseSql(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, """
            SELECT c.CustomerName FROM Sales.Customers AS c
            UNION
            SELECT p.ContactName FROM Sales.Prospects AS p
            ORDER BY CustomerName OFFSET 10 ROWS
            """));
    }

    // ---- Refused shapes ------------------------------------------------------------

    [Theory]
    [InlineData("SELECT TOP (10) PERCENT c.CustomerName FROM Sales.Customers AS c")]
    [InlineData("SELECT TOP (10) WITH TIES c.CustomerName FROM Sales.Customers AS c")]
    public void SqlPaginationTheRepresentationCannotCarryRefusesTheArtifact(string sql)
        => AssertRefused(ParseSql(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, sql));

    /// <summary>
    /// TOP … WITH TIES is the slice that takes the rows tying with its last one (decision 244):
    /// a T-SQL target writes it as it stood, with a bound count too.
    /// </summary>
    [Theory]
    [InlineData("SELECT TOP (10) WITH TIES c.CustomerName FROM Sales.Customers AS c ORDER BY c.CustomerName", "SELECT TOP (10) WITH TIES c.CustomerName")]
    [InlineData("SELECT TOP (@n) WITH TIES c.CustomerName FROM Sales.Customers AS c ORDER BY c.CustomerName DESC", "SELECT TOP (@n) WITH TIES c.CustomerName")]
    public void ASliceWithTiesIsWrittenAsItStood(string sql, string expected)
    {
        var builder = ParseSql(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, sql);
        var written = builder.Build().Single(s => s.ContentType == ConversionContentType.SqlQuery).Content;

        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.StartsWith(expected, written);
    }

    [Fact]
    public void ANonLiteralTakeRefusesTheArtifact()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Customers.Take(-1).ToList();
        }
        """;

        AssertRefused(ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers()));
    }

    /// <summary>
    /// A row count is a number or a parameter, and nothing else (decision 085): an
    /// expression has no place in either slot of the instruction, and emitting the query
    /// without the slice would return a different set of rows. Where the shapes it does
    /// carry go is <see cref="PaginationParameterTest"/>.
    /// </summary>
    [Theory]
    [InlineData("SELECT TOP (@n + 1) c.CustomerName FROM Sales.Customers AS c")]
    [InlineData("SELECT c.CustomerName FROM Sales.Customers AS c ORDER BY c.CustomerName OFFSET (SELECT 1) ROWS")]
    public void ARowCountThatIsNeitherANumberNorAParameterRefusesTheArtifact(string sql)
        => AssertRefused(ParseSql(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, sql));

    /// <summary>
    /// Take-then-Skip is the slice the two counts compose into (decision 242): the rows 2 to 4
    /// of the first five are the three rows after an offset of two. With a count the caller
    /// binds the composed count would be computed, which the representation does not carry,
    /// and the chain is refused (<c>LinqSingleRowTerminalTest</c>).
    /// </summary>
    [Fact]
    public void SkipAfterTakeIsTheSliceTheTwoCompose()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Customers.OrderBy(c => c.CustomerId).Take(5).Skip(2).ToList();
        }
        """;

        var builder = ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers());
        var sql = builder.Build().Single(s => s.ContentType == ConversionContentType.SqlQuery).Content;

        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains("OFFSET 2 ROWS FETCH NEXT 3 ROWS ONLY", sql);
    }

    /// <summary>
    /// A filter after the slice selects different rows than a filter before it, and the
    /// representation carries pagination only as the last operation.
    /// </summary>
    [Fact]
    public void AFilterAfterTheSliceRefusesTheArtifact()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Customers.Skip(5).Where(c => c.CreditLimit > 100).ToList();
        }
        """;

        AssertRefused(ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers()));
    }

    /// <summary>Projection commutes with the slice, so it may follow it.</summary>
    [Fact]
    public void AProjectionAfterTheSliceIsCarried()
    {
        const string linq = """
        public void Query()
        {
            var q = ctx.Customers.OrderBy(c => c.CustomerName).Skip(10).Take(5).Select(c => c.CustomerName).ToList();
        }
        """;

        var builder = ParseLinq(new DapperSqlQueryBuilder { EntityMaps = [Customers()] }, linq, Customers());
        var sql = Sql(builder);

        Assert.Contains("SELECT c.CustomerName", sql);
        Assert.Contains("OFFSET 10 ROWS FETCH NEXT 5 ROWS ONLY", sql);
    }
}
