using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EFCoreWrappers;
using Model;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;
using Model.QueryInstructions.Enums;
using NHibernateWrappers;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A generated query may be poorer than its source, never different from it. Three ways it
/// used to end up different are covered here: a LIKE pattern handed to string.Contains
/// verbatim, so the query searched for literal percent signs (decision 051); a condition the
/// target could not render replaced by a tautology, so the query returned every row the
/// source filtered out (decision 053); and a construct the parser could not read dropped on
/// the way in with a loss record, so the query went out without its filter, join, source or
/// grouping (decision 070).
/// </summary>
public class QueryFaithfulnessTest
{
    private static string TranslateToLinq(string sql)
    {
        var builder = new EFCoreLinqQueryBuilder();
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql);
        return builder.Build().Single().Content;
    }

    private static string Filter(string predicate)
        => TranslateToLinq($"SELECT c.Id FROM Customers c WHERE {predicate}");

    [Theory]
    [InlineData("c.Name LIKE '%Ltd%'", ".Contains(\"Ltd\")")]
    [InlineData("c.Name LIKE 'Ltd%'", ".StartsWith(\"Ltd\")")]
    [InlineData("c.Name LIKE '%Ltd'", ".EndsWith(\"Ltd\")")]
    [InlineData("c.Name LIKE 'Ltd'", "== \"Ltd\"")]
    public void AnAnchoredPatternBecomesItsLinqCounterpart(string predicate, string expected)
    {
        var query = Filter(predicate);

        Assert.Contains(expected, query, StringComparison.Ordinal);

        // The wildcard is the pattern's, not the value's: it must not survive into the argument.
        Assert.DoesNotContain("%", query, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("c.Name LIKE 'A%Ltd'")]
    [InlineData("c.Name LIKE 'A_C'")]
    public void APatternWithoutALinqCounterpartGoesOutAsLike(string predicate)
    {
        var query = Filter(predicate);

        // Exact rather than approximate: EF.Functions.Like translates to LIKE unchanged, and
        // the artifact already needs the EF Core namespace for DbContext.
        Assert.Contains("EF.Functions.Like(", query, StringComparison.Ordinal);
    }

    [Fact]
    public void NoTargetRendersAComparisonMissingItsRightOperand()
    {
        // One gate in the template answers for all three, so the three cannot drift apart:
        // Dapper used to throw, NHibernate wrote "1 = 1" and EF Core "true".
        AbstractQueryBuilder[] builders =
        [
            new DapperSqlQueryBuilder(),
            new EFCoreLinqQueryBuilder(),
            new NHibernateHqlQueryBuilder(),
        ];

        foreach (var builder in builders)
        {
            builder.From("Customers", "c");
            builder.Project("c", "Id");
            builder.Where(new ComparisonCondition(
                QueryOperand.Column("c", "Id"),
                ComparisonOperator.Equal,
                Right: null));

            var outputs = builder.Build();

            Assert.Empty(outputs);
            var record = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
            Assert.Contains("right operand", record.Reason, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void ANullTestStillNeedsNoRightOperand()
    {
        // The one operator whose right side is deliberately unused (decision 002) must not be
        // caught by the same gate.
        var builder = new NHibernateHqlQueryBuilder();
        builder.From("Customers", "c");
        builder.Project("c", "Id");
        builder.Where(new ComparisonCondition(QueryOperand.Column("c", "Id"), ComparisonOperator.IsNull));

        var outputs = builder.Build();

        Assert.NotEmpty(outputs);
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    [Fact]
    public void AFailedQueryDoesNotTakeTheEntitiesWithIt()
    {
        // Dapper's visitor used to throw, so one unrenderable query aborted the whole request
        // including the entities that had translated fine (decision 053). Through the
        // orchestration the failure is now one record beside a complete entity artifact.
        var result = ConversionHandler.Convert(
            ORMEnum.Dapper,
            ORMEnum.EFCore,
            [
                new ConversionSource
                {
                    ContentType = ConversionContentType.CSharp,
                    Content = "public class Customer { public int Id { get; set; } }",
                },
                new ConversionSource
                {
                    ContentType = ConversionContentType.SqlQuery,
                    Content = "SELECT FROM WHERE",
                },
            ]);

        Assert.Contains(result.Sources, s => s.ContentType == ConversionContentType.CSharpEntity);
        Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.CSharpQuery);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    [Fact]
    public void AFullOuterJoinComposesFromLeftAndRightJoinForEFCore()
    {
        // EF Core 10 has no full outer join operator; an inner join in its place used to go
        // out with a Loss record, and an inner join returns fewer rows (decision 065). The
        // faithful composition is the left join concatenated with the right join's rows
        // that found no left match.
        var builder = new EFCoreLinqQueryBuilder();
        new DapperSqlQueryParser(() => builder).Parse(
            ConversionContentType.SqlQuery,
            "SELECT c.CustomerName FROM Customers c FULL JOIN Orders o ON o.CustomerId = c.CustomerId");

        var query = builder.Build().Single().Content;

        Assert.Contains(".LeftJoin(", query, StringComparison.Ordinal);
        Assert.Contains(".Concat(", query, StringComparison.Ordinal);
        Assert.Contains(".RightJoin(", query, StringComparison.Ordinal);
        Assert.Contains("== null", query, StringComparison.Ordinal);

        // A faithful translation is neither a loss nor a convention of the join kind.
        Assert.DoesNotContain(builder.Records, r => r.Feature == QueryFeature.JoinKind);
    }

    [Fact]
    public void AFullOuterJoinGoesOutInNativeSqlForNHibernate()
    {
        // HQL 5.7.0 has neither a full outer join nor set operations to compose one from,
        // and the inner join that used to go out in its place returned fewer rows; until
        // decision 113 the query was refused, and now it goes out in native SQL, which has
        // the join.
        var builder = new NHibernateHqlQueryBuilder();
        builder.From("Customers", "c");
        builder.Join(
            JoinKind.Full,
            "c",
            "Orders",
            new ComparisonCondition(
                QueryOperand.Column("o", "CustomerId"),
                ComparisonOperator.Equal,
                QueryOperand.Column("c", "CustomerId")),
            "o");
        builder.Project("c", "CustomerName");

        var method = builder.Build().Single(s => s.ContentType == ConversionContentType.CSharpQuery).Content;

        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        var record = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.Equal(QueryFeature.JoinKind, record.Feature);
        Assert.Contains("FULL JOIN Orders o ON o.CustomerId = c.CustomerId", method, StringComparison.Ordinal);
        Assert.Contains("return session.CreateSQLQuery(", method, StringComparison.Ordinal);
    }

    [Fact]
    public void AJoinWithoutKeyEqualitiesIsTheCorrelatedSelectManyInEFCore()
    {
        // A LINQ join takes two key selectors, so this condition has no place among them; the
        // join used to be dropped with a Loss, and a query without its join returns different
        // rows - it neither filters nor multiplies (decision 065). Until decision 113 the
        // query was refused, and now it is the SelectMany over the rows that meet the
        // condition, which is the join itself.
        var builder = new EFCoreLinqQueryBuilder();
        new DapperSqlQueryParser(() => builder).Parse(
            ConversionContentType.SqlQuery,
            "SELECT c.CustomerName FROM Customers c INNER JOIN Orders o ON o.OrderValue > c.CreditLimit");

        var method = builder.Build().Single(s => s.ContentType == ConversionContentType.CSharpQuery).Content;

        Assert.DoesNotContain(builder.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        Assert.Contains(".SelectMany(c => ctx.Set<Order>().Where(o => o.OrderValue > c.CreditLimit), (c, o) => new { c, o })", method, StringComparison.Ordinal);
    }

    [Fact]
    public void AnInComparisonEfCoreCannotWriteRefusesTheArtifact()
    {
        var builder = new EFCoreLinqQueryBuilder();
        builder.From("Customers", "c");
        builder.Project("c", "Id");
        builder.Where(new ComparisonCondition(
            QueryOperand.Column("c", "Id"),
            ComparisonOperator.In,
            QueryOperand.Value(QueryConstant.Of("1", ScalarType.Int))));

        var outputs = builder.Build();

        // Dropping the filter and writing "true" widened the result set to the whole table.
        Assert.Empty(outputs);
        Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    /* ---- the rule holds on the reading side too (decision 070) ---------------------- */

    /// <summary>
    /// A parameter is carried since decision 083, but only where the generated method can
    /// type it: the scalar comes from the mapping IR through the other side of the
    /// comparison, and a conversion given no mapping has nothing to take it from. Every
    /// parser then ends at the same refusal, under the parameter's own category and naming
    /// the parameter - the reading side of the line decision 053 drew for the builders. What
    /// the parameter does when it can be typed is <see cref="QueryParameterTest"/>.
    /// </summary>
    [Fact]
    public void AParameterNoMappingCanTypeRefusesTheArtifactInEveryParser()
    {
        var byParser = new Action<AbstractQueryBuilder>[]
        {
            b => new DapperSqlQueryParser(() => b).Parse(
                ConversionContentType.SqlQuery,
                "SELECT c.Id FROM Customers c WHERE c.CreditLimit > @limit"),
            b => new NHibernateHqlQueryParser(() => b).Parse(
                ConversionContentType.HqlQuery,
                "from Customer c where c.CreditLimit > :limit"),
            b => new EFCoreLinqQueryParser(() => b).Parse(
                ConversionContentType.CSharpQuery,
                "public void Query() { var q = ctx.Customers.Where(c => c.CreditLimit > limit).ToList(); }"),
        };

        foreach (var parse in byParser)
        {
            var builder = new DapperSqlQueryBuilder();
            parse(builder);

            Assert.Empty(builder.Build());
            var record = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
            Assert.Equal(QueryFeature.QueryParameter, record.Feature);
            Assert.Contains("limit", record.Reason, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("SELECT c.Country, COUNT(*) FROM Customers c GROUP BY ROLLUP(c.Country)", QueryFeature.Grouping)]
    [InlineData("SELECT c.Id FROM Customers c WHERE c.Name LIKE 'A!_%' ESCAPE @e", QueryFeature.Filtering)]
    [InlineData("SELECT c.Id FROM Customers c WHERE c.Id IN (1, c.ParentId)", QueryFeature.Filtering)]
    public void AConstructWhoseOmissionWouldChangeTheRowsRefusesTheArtifact(string sql, QueryFeature feature)
    {
        // Each of these used to go out with a Loss record and each returns different rows
        // without the construct: ROLLUP adds rows, an unescaped
        // pattern matches more, a dropped IN filters nothing. SELECT DISTINCT, IN (1, 2, 3)
        // and a literal ESCAPE stood here until the representation learned to carry them
        // (decisions 073, 074 and 102 - DistinctQueryTest, InValueListTest, LikeEscapeTest),
        // and so did the comma join until decision 196 carried the cross join (CrossJoinTest);
        // an escape the caller would supply is no character the query states, and an IN
        // whose list names a column still has no place, as the list carries values.
        var builder = new EFCoreLinqQueryBuilder();
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql);

        Assert.Empty(builder.Build());
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature == feature);
    }

    /// <summary>The refusal of a grouping with subtotals names the construct the query wrote, not a key it could not read.</summary>
    [Theory]
    [InlineData("GROUP BY ROLLUP(c.Country)", "ROLLUP")]
    [InlineData("GROUP BY CUBE(c.Country, c.City)", "CUBE")]
    [InlineData("GROUP BY GROUPING SETS ((c.Country), ())", "GROUPING SETS")]
    public void AGroupingWithSubtotalsIsRefusedByName(string grouping, string named)
    {
        var builder = new EFCoreLinqQueryBuilder();
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, "SELECT c.Country, COUNT(*) FROM Customers c " + grouping);

        Assert.Empty(builder.Build());
        var refusal = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature == QueryFeature.Grouping);
        Assert.Contains($"The grouping uses {named} in ", refusal.Reason, StringComparison.Ordinal);
        Assert.Contains("rows of subtotals", refusal.Reason, StringComparison.Ordinal);
    }

    /// <summary>
    /// The rule reaches past the SELECT the reader translates: a statement beside it, a WITH
    /// clause in front of it, an INTO after it, an assignment to a variable in it, a FOR
    /// clause at its end or a TABLESAMPLE on its table each decide what the text answers, and
    /// the reader used to translate the SELECT as if none of them were there.
    /// <c>DELETE … ; SELECT …</c> came back as a read-only artifact with nothing said about
    /// the DELETE, a query over a common table expression came back standing over a table
    /// nobody declared - SQL that does not even parse -, and an assignment came back as
    /// SELECT * over the table. The refusal a MyBatis <c>&lt;insert&gt;</c> already met is
    /// the same one (decisions 070 and 084). A second SELECT is no longer here: in a bare
    /// unit it is a query of its own (decision 108, <c>Combined/SqlScriptTest</c>). Neither is
    /// a plain common table expression, which the representation carries since decision 112
    /// (<c>Combined/IntermediateResultTest</c>), nor a recursive one, carried since decision
    /// 113 (<c>Combined/RecursionTest</c>); what of WITH it does not carry - XML namespaces -
    /// stays here.
    /// </summary>
    [Theory]
    [InlineData("WITH XMLNAMESPACES ('urn:a' AS a) SELECT c.Id FROM Customers c", "XML namespaces")]
    [InlineData("SELECT c.Id INTO CustomerCopy FROM Customers c", "INTO")]
    [InlineData("SELECT c.Id FROM Customers c FOR XML AUTO", "FOR clause")]
    [InlineData("SELECT c.Id FROM Customers c FOR JSON AUTO", "FOR clause")]
    [InlineData("SELECT c.Id FROM Customers c TABLESAMPLE (10 PERCENT)", "TABLESAMPLE")]
    [InlineData("DELETE FROM Customers; SELECT c.Id FROM Customers c", "DELETE")]
    [InlineData("UPDATE Customers SET Name = 'x'; SELECT c.Id FROM Customers c", "UPDATE")]
    [InlineData("SELECT @x = MAX(c.Id) FROM Customers c", "@x")]
    public void AStatementLevelConstructWhoseOmissionWouldChangeTheAnswerRefusesTheArtifact(string sql, string named)
    {
        var builder = new EFCoreLinqQueryBuilder();
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql);

        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure && r.Reason.Contains(named, StringComparison.Ordinal));
    }

    /// <summary>
    /// The boundary from the other side: a hint steers how the server reads, not which rows
    /// the query names, so the artifact goes out poorer and with a record rather than being
    /// refused - and rather than the silence both hints used to meet.
    /// </summary>
    [Theory]
    [InlineData("SELECT c.Id FROM Customers c WITH (NOLOCK)", "table hint")]
    [InlineData("SELECT c.Id FROM Customers c OPTION (MAXDOP 1)", "OPTION")]
    public void AHintIsDroppedWithARecordAndTheArtifactStillComesOut(string sql, string named)
    {
        var builder = new EFCoreLinqQueryBuilder();
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql);

        Assert.NotEmpty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains(named, StringComparison.Ordinal));
    }

    /// <summary>
    /// The same rule over the LINQ chain. The enumeration of row-changing steps used to stop
    /// at Where, Join, GroupBy, Skip and Take, so everything else fell through to the unknown
    /// step and left with a loss record while the artifact went out returning every row:
    /// OfType() is a filter, Last() is the row of a reversed ordering, GroupJoin() is a join
    /// and a terminal aggregate answers with a number rather than with rows - one over a
    /// column is the aggregate over the whole result since decision 242
    /// (Combined/LinqSingleRowTerminalTest), one over anything else is refused here.
    /// Include(), which changes no rows, must stay a loss - that is what decision
    /// 070 kept the unknown step for. First(), Single() and ElementAt() are no longer here:
    /// they are the slices the chain carries (decision 103, Combined/LinqSingleRowTerminalTest).
    /// </summary>
    [Theory]
    [InlineData("OfType<Customer>()")]
    [InlineData("SkipWhile(c => c.CreditLimit > 1)")]
    [InlineData("TakeWhile(c => c.CreditLimit > 1)")]
    [InlineData("DefaultIfEmpty()")]
    [InlineData("Last()")]
    [InlineData("LastOrDefault()")]
    [InlineData("Sum(c => c.CreditLimit * 2)")]
    [InlineData("Aggregate((a, b) => a)")]
    [InlineData("Any()")]
    [InlineData("GroupJoin(ctx.Customers, c => c.Id, d => d.Id, (c, d) => c)")]
    public void ALinqStepThatDecidesWhatComesBackRefusesTheArtifact(string step)
    {
        var builder = new DapperSqlQueryBuilder();
        new EFCoreLinqQueryParser(() => builder).Parse(
            ConversionContentType.CSharpQuery,
            $"public void Query() {{ var q = ctx.Customers.{step}; }}");

        Assert.Empty(builder.Build());
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    /// <summary>
    /// The same rule over a step of EF Core's own API, which the shared enumeration of
    /// System.Linq does not name: FromSql(), FromSqlRaw() and FromSqlInterpolated() replace
    /// the source of the chain with SQL, the temporal steps of the SQL Server provider with
    /// the table's history. They used to fall through to the unknown step, and the artifact
    /// went out over the current rows of the whole table with a loss record. A FromSql…
    /// with nothing composed over it is the whole query and is read as native SQL since
    /// decision 113 (<c>NativeSqlTest</c>); composed over, it stays refused here.
    /// </summary>
    [Theory]
    [InlineData("FromSqlRaw", "FromSqlRaw(\"SELECT * FROM Customers WHERE CreditLimit > 2000\").OrderBy(c => c.Id)")]
    [InlineData("FromSqlInterpolated", "FromSqlInterpolated($\"SELECT * FROM Customers WHERE CreditLimit > {limit}\").Take(5)")]
    [InlineData("FromSql", "FromSql($\"SELECT * FROM Customers WHERE CreditLimit > {limit}\").Where(c => c.Id > 1)")]
    [InlineData("TemporalAll", "TemporalAll()")]
    [InlineData("TemporalAsOf", "TemporalAsOf(from).Where(c => c.Id > 1)")]
    [InlineData("TemporalFromTo", "TemporalFromTo(from, to)")]
    [InlineData("TemporalBetween", "TemporalBetween(from, to)")]
    [InlineData("TemporalContainedIn", "TemporalContainedIn(from, to)")]
    public void AnEFCoreStepThatReplacesTheSourceRefusesTheArtifact(string method, string step)
    {
        var builder = new DapperSqlQueryBuilder();
        new EFCoreLinqQueryParser(() => builder).Parse(
            ConversionContentType.CSharpQuery,
            $"public void Query(decimal limit, DateTime from, DateTime to) {{ var q = ctx.Customers.{step}.ToList(); }}");

        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure && r.Feature == QueryFeature.Filtering && r.Reason.Contains($"{method}()", StringComparison.Ordinal));
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Loss);
    }

    [Fact]
    public void ALinqStepThatChangesNoRowsIsStillALoss()
    {
        var builder = new DapperSqlQueryBuilder();
        new EFCoreLinqQueryParser(() => builder).Parse(
            ConversionContentType.CSharpQuery,
            "public void Query() { var q = ctx.Customers.Include(c => c.Orders).ToList(); }");

        Assert.NotEmpty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains("Include()", StringComparison.Ordinal));
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    [Fact]
    public void AnOrderingKeyTheTreeCannotCarryIsStillALoss()
    {
        // The boundary from the other side: a dropped ordering key reorders rows, it does
        // not change which ones come back, so the artifact goes out poorer with a record.
        // The key used to be LEN(c.Name), which the reader carries as an expression since
        // decision 107, and then ROUND(c.Total, 0), which it carries since decision 113; a
        // function outside the vocabulary stands in for it, and the record names it under the
        // category of expressions.
        var builder = new EFCoreLinqQueryBuilder();
        new DapperSqlQueryParser(() => builder).Parse(
            ConversionContentType.SqlQuery,
            "SELECT c.Id FROM Customers c ORDER BY REPLACE(c.Name, 'a', 'b')");

        Assert.NotEmpty(builder.Build());
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Loss && r.Feature == QueryFeature.Expression && r.Reason.Contains("REPLACE", StringComparison.Ordinal));
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }
}
