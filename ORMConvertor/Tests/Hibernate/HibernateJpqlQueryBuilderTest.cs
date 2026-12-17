using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;
using Tests.Catalog;
using Tests.Combined;

namespace Tests.Hibernate;

/// <summary>
/// JPQL as a target through the real orchestration (decision 077): the same queries the
/// .NET sources state, in the standard form and with the two artifacts of decision 025.
/// </summary>
public class HibernateJpqlQueryBuilderTest
{
    private static ConversionResult Convert(ORMEnum source, string query, ConversionContentType language)
        => ConversionHandler.Convert(source, ORMEnum.Hibernate,
        [
            .. CrossFrameworkInputs.MappingUnits(source),
            new() { Content = query, ContentType = language },
        ]);

    /// <summary>
    /// The Dapper sample beside an Order class, with the keys a Hibernate entity needs and a Dapper
    /// class does not state: without them the target generates neither entity and the query goes
    /// out in native SQL (decision 259). The query branch is what is under test here.
    /// </summary>
    private static ConversionResult FromSql(string sql)
        => ConversionHandler.Convert(ORMEnum.Dapper, ORMEnum.Hibernate,
        [
            .. CrossFrameworkInputs.MappingUnits(ORMEnum.Dapper),
            new() { Content = "namespace Shop;\n\npublic class Order\n{\n    public int OrderId { get; set; }\n    public int CustomerId { get; set; }\n    public decimal Total { get; set; }\n}\n", ContentType = ConversionContentType.CSharp },
            new() { Content = sql, ContentType = ConversionContentType.SqlQuery },
        ],
        KeyOnlyCatalog.Of(("Sales", "Customers", ["CustomerId"]), ("Sales", "Orders", ["OrderId"])));

    private static string Jpql(ConversionResult result)
    {
        // Only the query branch is under test here.
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Artifact?.IsQuery() == true);
        return result.Sources.Single(s => s.ContentType == ConversionContentType.JpqlQuery).Content;
    }

    private static string Method(ConversionResult result)
        => result.Sources.Single(s => s.ContentType == ConversionContentType.JavaQuery).Content;

    [Fact]
    public void AWholeEntityQueryFromLinqIsATypedQuery()
    {
        var result = Convert(ORMEnum.EFCore, """
            public void Query()
            {
                var q = ctx.Customers.Where(c => c.CreditLimit > 2000).OrderBy(c => c.CustomerName).ToList();
            }
            """, ConversionContentType.CSharp);

        var jpql = Jpql(result);
        Assert.Equal("select c\nfrom Customer c\nwhere c.CreditLimit > 2000\norder by c.CustomerName asc", jpql.Replace("\r\n", "\n"));

        var method = Method(result);
        Assert.Contains("public static TypedQuery<Customer> query(EntityManager em) {", method);
        Assert.Contains("em.createQuery(\"\"\"", method);
        Assert.Contains("\"\"\", Customer.class);", method);
    }

    [Fact]
    public void AProjectionFromSqlIsAnUntypedQuery()
    {
        var result = FromSql("""
            SELECT c.CustomerName, COUNT(*) AS n
            FROM Sales.Customers AS c
            GROUP BY c.CustomerName
            HAVING SUM(c.CreditLimit) > 1
            """);

        var jpql = Jpql(result);
        Assert.Contains("select c.CustomerName, count(c) as n", jpql);
        Assert.Contains("group by c.CustomerName", jpql);
        Assert.Contains("having sum(c.CreditLimit) > 1", jpql);
        Assert.Contains("public static Query query(EntityManager em) {", Method(result));
    }

    [Fact]
    public void PaginationLandsOnTheQueryObject()
    {
        var result = Convert(ORMEnum.EFCore, """
            public void Query()
            {
                var q = ctx.Customers.OrderBy(c => c.CustomerName).Skip(20).Take(10).ToList();
            }
            """, ConversionContentType.CSharp);

        Assert.DoesNotContain("limit", Jpql(result));
        Assert.Contains(".setFirstResult(20)", Method(result));
        Assert.Contains(".setMaxResults(10)", Method(result));
    }

    [Fact]
    public void ASetOperationFromSqlIsWrittenInJpql()
    {
        var result = FromSql("""
            SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit > 2000
            UNION ALL
            SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit < 10
            """);

        var jpql = Jpql(result);
        Assert.Contains("union all", jpql);
        Assert.Contains("select c.CustomerName from Customer c where c.CreditLimit > 2000", jpql);
    }

    /// <summary>
    /// A chain is written bare from the left - the readers fold it to the left and Hibernate
    /// 7.4.5 reads a bare chain the same way (the Java suite's
    /// hibernate/SetOperationChainClaimsTest) - and a nested right operand keeps its
    /// parentheses, which Hibernate takes: here the reader's regrouping of
    /// A UNION B INTERSECT C after SQL Server's precedence.
    /// </summary>
    [Fact]
    public void AChainOfSetOperationsIsWrittenBareFromTheLeftAndParenthesizedOnTheRight()
    {
        var chain = FromSql("""
            SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit > 2000
            UNION
            SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit < 10
            EXCEPT
            SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit = 100
            """);

        Assert.Equal(
            "select c.CustomerName from Customer c where c.CreditLimit > 2000\n"
            + "union\n"
            + "select c.CustomerName from Customer c where c.CreditLimit < 10\n"
            + "except\n"
            + "select c.CustomerName from Customer c where c.CreditLimit = 100",
            Jpql(chain).Replace("\r\n", "\n"));

        var rightNested = FromSql("""
            SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit > 2000
            UNION
            SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit < 10
            INTERSECT
            SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit = 100
            """);

        Assert.DoesNotContain(rightNested.Records, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.Equal(
            "select c.CustomerName from Customer c where c.CreditLimit > 2000\n"
            + "union\n"
            + "(select c.CustomerName from Customer c where c.CreditLimit < 10\n"
            + "intersect\n"
            + "select c.CustomerName from Customer c where c.CreditLimit = 100)",
            Jpql(rightNested).Replace("\r\n", "\n"));
    }

    [Fact]
    public void ASubQueryFromSqlIsWrittenInJpql()
    {
        var result = FromSql("""
            SELECT c.CustomerName FROM Sales.Customers AS c
            WHERE c.CustomerId IN (SELECT o.CustomerId FROM Sales.Orders AS o WHERE o.Total > 100)
            """);

        Assert.Contains("where c.CustomerId in (select o.CustomerId from Order o where o.Total > 100)", Jpql(result));
    }

    [Fact]
    public void AFullOuterJoinIsExpressible()
    {
        var result = FromSql("""
            SELECT c.CustomerName FROM Sales.Customers AS c
            FULL JOIN Sales.Orders AS o ON o.CustomerId = c.CustomerId
            """);

        var jpql = Jpql(result);
        Assert.True(jpql.Contains("full join Order o on o.CustomerId = c.CustomerId"), jpql);
        Assert.Equal(FactSupport.Expressible, HibernateWrappers.HibernateDescriptor.Instance.SupportOf(QueryFeature.JoinKind));
    }

    [Fact]
    public void ALikePatternAndAnInListFromSqlAreWrittenAsTheyAre()
    {
        var result = FromSql("""
            SELECT c.CustomerName FROM Sales.Customers AS c
            WHERE c.CustomerName LIKE 'A%' AND c.CreditLimit IN (1000, 2000)
            """);

        Assert.Contains("where c.CustomerName like 'A%' and c.CreditLimit in (1000, 2000)", Jpql(result));
    }

    [Fact]
    public void AnExistsSubQueryIsWrittenInJpql()
    {
        var result = FromSql("""
            SELECT c.CustomerName FROM Sales.Customers AS c
            WHERE EXISTS (SELECT o.CustomerId FROM Sales.Orders AS o WHERE o.CustomerId = c.CustomerId)
            """);

        Assert.Contains("where exists (select o.CustomerId from Order o where o.CustomerId = c.CustomerId)", Jpql(result));
    }

    [Fact]
    public void DistinctIsWrittenInsideTheSelectClause()
    {
        var result = FromSql("SELECT DISTINCT c.CustomerName FROM Sales.Customers AS c");

        Assert.StartsWith("select distinct c.CustomerName", Jpql(result));
    }

    /// <summary>
    /// The refused query is one whose parameter nothing can type: this conversion carries no
    /// mapping, so the scalar does not follow from the comparison and the gate of
    /// decision 083 refuses it. What is asserted here is the artifact the records name, not
    /// the refusal itself.
    /// </summary>
    [Fact]
    public void TheRecordsOfTheQueryBranchNameTheJavaArtifact()
    {
        var result = Convert(ORMEnum.Dapper, "SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit > @limit", ConversionContentType.SqlQuery);

        Assert.DoesNotContain(result.Sources, s => s.ContentType.IsQuery());
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature == QueryFeature.QueryParameter);
    }

    /// <summary>
    /// A CASE in the ELSE of a CASE keeps its nesting for Hibernate, which writes it as it
    /// stands and answers the rows the nesting means (the Java suite's
    /// hibernate/NestedCaseClaimsTest); only EclipseLink's profile folds it (decision 201).
    /// </summary>
    [Fact]
    public void ACaseInTheElseOfACaseStaysNested()
    {
        var result = FromSql("""
            SELECT c.CustomerName, CASE WHEN c.CreditLimit > 2000 THEN 'gold' ELSE CASE WHEN c.CreditLimit > 100 THEN 'silver' ELSE 'none' END END AS Tier
            FROM Sales.Customers AS c
            """);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.Contains(
            "case when c.CreditLimit > 2000 then 'gold' else case when c.CreditLimit > 100 then 'silver' else 'none' end end as Tier",
            Jpql(result));
    }
}
