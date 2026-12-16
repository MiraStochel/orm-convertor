using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EclipseLinkWrappers;
using EFCoreWrappers;
using HibernateWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;
using MyBatisWrappers;
using NHibernateWrappers;
using Tests.Database;
using Tests.Verification;

namespace Tests.Combined;

/// <summary>
/// The four extensions of the expression vocabulary of decision 113: a grouping by an
/// expression, the functions DATEADD, DATEDIFF, ROUND, SQRT and CAST, the ranking functions
/// over a window, and the aggregate into a list. Each is read where its language has it,
/// written where its target's language has it - by a spelling verified against the pinned
/// release - and written in native SQL with a record of kind Fallback everywhere else; what
/// no target writes, the rule of grouping and the place of a window among them, is refused
/// once, by the builder template. The categories of T2 carry the shapes through every
/// direction and the fourth level (<c>QueryShapeMatrixTest</c>, the differential matrix);
/// this class names the rules and the spellings.
/// </summary>
public class ExpressionVocabularyTest
{
    private static EntityMap Sales()
    {
        var id = new Property { Name = "SaleId", Type = LangType.Scalar(ScalarType.Int) };
        var customer = new Property { Name = "CustomerId", Type = LangType.Scalar(ScalarType.Int) };
        var soldAt = new Property { Name = "SoldAt", Type = LangType.Scalar(ScalarType.DateTime) };
        var total = new Property { Name = "Total", Type = LangType.Scalar(ScalarType.Decimal) };
        var quantity = new Property { Name = "Quantity", Type = LangType.Scalar(ScalarType.Int) };
        var code = new Property { Name = "Code", Type = LangType.Scalar(ScalarType.String) };
        var notes = new Property { Name = "Notes", Type = LangType.Scalar(ScalarType.String, isNullable: true) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Sale", Properties = [id, customer, soldAt, total, quantity, code, notes] },
            Table = "Sales",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "SaleId" },
                new PropertyMap { Property = customer, ColumnName = "CustomerId" },
                new PropertyMap { Property = soldAt, ColumnName = "SoldAt" },
                new PropertyMap { Property = total, ColumnName = "Total" },
                new PropertyMap { Property = quantity, ColumnName = "Quantity" },
                new PropertyMap { Property = code, ColumnName = "Code" },
                new PropertyMap { Property = notes, ColumnName = "Notes" },
            ],
        };
    }

    private static AbstractQueryBuilder Builder(ORMEnum target) => target switch
    {
        ORMEnum.Dapper => new DapperSqlQueryBuilder(),
        ORMEnum.MyBatis => new MyBatisSqlQueryBuilder(),
        ORMEnum.EFCore => new EFCoreLinqQueryBuilder(),
        ORMEnum.NHibernate => new NHibernateHqlQueryBuilder(),
        ORMEnum.Hibernate => new HibernateJpqlQueryBuilder(),
        ORMEnum.EclipseLink => new EclipseLinkJpqlQueryBuilder(),
        _ => throw new ArgumentOutOfRangeException(nameof(target), target, null),
    };

    private static AbstractQueryBuilder Sql(ORMEnum target, string sql)
    {
        var builder = Builder(target);
        builder.EntityMaps = [Sales()];
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql, [Sales()]);
        return builder;
    }

    private static AbstractQueryBuilder Linq(ORMEnum target, string chain)
    {
        var builder = Builder(target);
        builder.EntityMaps = [Sales()];
        var source = $$"""
            public void Query()
            {
                var q = ctx.Sales.{{chain}}.ToList();
            }
            """;
        new EFCoreLinqQueryParser(() => builder).Parse(ConversionContentType.CSharpQuery, source, [Sales()]);
        return builder;
    }

    private static AbstractQueryBuilder Hql(ORMEnum target, string hql)
    {
        var builder = Builder(target);
        builder.EntityMaps = [Sales()];
        new NHibernateHqlQueryParser(() => builder).Parse(ConversionContentType.HqlQuery, hql, [Sales()]);
        return builder;
    }

    private static AbstractQueryBuilder Jpql(ORMEnum target, string jpql, bool hibernate = true)
    {
        var builder = Builder(target);
        builder.EntityMaps = [Sales()];
        JakartaPersistence.JpqlQueryParser parser = hibernate
            ? new HibernateJpqlQueryParser(() => builder)
            : new EclipseLinkJpqlQueryParser(() => builder);
        parser.Parse(ConversionContentType.JpqlQuery, jpql, [Sales()]);
        return builder;
    }

    private static string Text(AbstractQueryBuilder builder)
    {
        var built = builder.Build();
        Assert.True(
            built.Count > 0,
            "No artifact:\n" + string.Join("\n", builder.Records.Select(r => $"[{r.Kind}/{r.Feature}] {r.Reason}")));
        Assert.DoesNotContain(builder.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);

        var query = built.FirstOrDefault(s => s.ContentType is ConversionContentType.SqlQuery or ConversionContentType.HqlQuery or ConversionContentType.JpqlQuery)
            ?? built.First();
        return OneLine(query.Content);
    }

    /// <summary>The query a target wrote in native SQL with a record of kind Fallback naming the feature (decision 113); the text is the bare SQL beside the method.</summary>
    private static string FellBack(AbstractQueryBuilder builder, QueryFeature feature)
    {
        var built = builder.Build();
        Assert.True(
            built.Count > 0,
            "No artifact:\n" + string.Join("\n", builder.Records.Select(r => $"[{r.Kind}/{r.Feature}] {r.Reason}")));
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Fallback && r.Feature == feature);
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        return OneLine(built.Single(s => s.ContentType == ConversionContentType.SqlQuery).Content);
    }

    private static ConversionRecord Refused(AbstractQueryBuilder builder, QueryFeature feature)
    {
        Assert.Empty(builder.Build());
        var record = builder.Records.FirstOrDefault(r => r.Kind == ConversionRecordKind.Failure && r.Feature == feature);
        Assert.True(record is not null, "No Failure under " + feature + ":\n" + string.Join("\n", builder.Records.Select(r => $"[{r.Kind}/{r.Feature}] {r.Reason}")));
        return record!;
    }

    private static string OneLine(string text) => string.Join(" ", text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()));

    // ---- grouping by an expression --------------------------------------------------------

    private const string ByYear = "SELECT YEAR(s.SoldAt) AS SoldYear, COUNT(*) AS Sold FROM Sales AS s GROUP BY YEAR(s.SoldAt)";

    private const string ByYearAndCustomer =
        "SELECT YEAR(s.SoldAt) AS SoldYear, s.CustomerId AS CustomerId, SUM(s.Total) AS Total FROM Sales AS s GROUP BY YEAR(s.SoldAt), s.CustomerId";

    /// <summary>T-SQL reads the key as the expression it is and writes it back in the projection and the grouping alike.</summary>
    [Fact]
    public void AGroupingByAnExpressionRoundTripsInTSql()
    {
        Assert.Equal("SELECT YEAR(s.SoldAt) AS SoldYear, COUNT(*) AS Sold FROM Sales AS s GROUP BY YEAR(s.SoldAt)", Text(Sql(ORMEnum.Dapper, ByYear)));
    }

    /// <summary>
    /// Every target writes the grouping in its own language: HQL 5.7 and 7.4 and EclipseLink's
    /// JPQL group by the expression as written (verified), LINQ groups by the expression and
    /// reads the projected value off g.Key.
    /// </summary>
    [Theory]
    [InlineData(ORMEnum.NHibernate, "select year(s.SoldAt) as SoldYear, count(*) as Sold from Sale s group by year(s.SoldAt)")]
    [InlineData(ORMEnum.Hibernate, "select extract(year from s.SoldAt) as SoldYear, count(s) as Sold from Sale s group by extract(year from s.SoldAt)")]
    [InlineData(ORMEnum.EclipseLink, "select extract(year from s.SoldAt) as SoldYear, count(s) as Sold from Sale s group by extract(year from s.SoldAt)")]
    [InlineData(ORMEnum.EFCore, ".GroupBy(s => s.SoldAt.Year) .Select(g => new { SoldYear = g.Key, Sold = g.Count() })")]
    public void EveryTargetGroupsByTheExpression(ORMEnum target, string expected)
    {
        Assert.Contains(expected, Text(Sql(target, ByYear)), StringComparison.Ordinal);
    }

    /// <summary>A LINQ key of several parts names each: a column by its property, an expression by the alias of the projection that projects it.</summary>
    [Fact]
    public void ALinqKeyOfSeveralPartsNamesTheExpressionByItsProjection()
    {
        var linq = Text(Sql(ORMEnum.EFCore, ByYearAndCustomer));

        Assert.Contains(".GroupBy(s => new { SoldYear = s.SoldAt.Year, s.CustomerId })", linq, StringComparison.Ordinal);
        Assert.Contains("SoldYear = g.Key.SoldYear, CustomerId = g.Key.CustomerId, Total = g.Sum(s => s.Total)", linq, StringComparison.Ordinal);
    }

    /// <summary>An expression of a key of several parts that no projection names has no name LINQ could give it (decision 028), so EF Core writes the query in native SQL.</summary>
    [Fact]
    public void AnUnnamedExpressionInAKeyOfSeveralPartsFallsBackInEFCore()
    {
        var sql = FellBack(
            Sql(ORMEnum.EFCore, "SELECT s.CustomerId AS CustomerId, COUNT(*) AS Sold FROM Sales AS s GROUP BY YEAR(s.SoldAt), s.CustomerId"),
            QueryFeature.ComputedGrouping);

        Assert.Contains("GROUP BY YEAR(s.SoldAt), s.CustomerId", sql, StringComparison.Ordinal);
    }

    private const string PairsOfSales =
        "SELECT s.SaleId AS FirstSale, o.SaleId AS SecondSale, COUNT(*) AS Pairs FROM Sales AS s INNER JOIN Sales AS o ON o.CustomerId = s.CustomerId GROUP BY s.SaleId, o.SaleId";

    /// <summary>
    /// Two key columns whose properties share a name - the key of two tables, here one table
    /// twice - would infer one member of the key object twice, which C# refuses (CS0833); each
    /// goes under the alias of the projection that projects it, and the projection reads it there.
    /// </summary>
    [Fact]
    public void TwoKeyColumnsOfOneNameGoUnderTheirProjections()
    {
        var linq = Text(Sql(ORMEnum.EFCore, PairsOfSales));

        Assert.Contains(".GroupBy(t => new { FirstSale = t.s.SaleId, SecondSale = t.o.SaleId })", linq, StringComparison.Ordinal);
        Assert.Contains("FirstSale = g.Key.FirstSale, SecondSale = g.Key.SecondSale, Pairs = g.Count()", linq, StringComparison.Ordinal);
    }

    /// <summary>Two such columns that no projection names have no names LINQ could give them (decision 028), so EF Core writes the query in native SQL.</summary>
    [Fact]
    public void TwoUnnamedKeyColumnsOfOneNameFallBackInEFCore()
    {
        var sql = FellBack(
            Sql(ORMEnum.EFCore, "SELECT COUNT(*) AS Pairs FROM Sales AS s INNER JOIN Sales AS o ON o.CustomerId = s.CustomerId GROUP BY s.SaleId, o.SaleId"),
            QueryFeature.Grouping);

        Assert.Contains("GROUP BY s.SaleId, o.SaleId", sql, StringComparison.Ordinal);
    }

    /// <summary>
    /// COALESCE over a value C# types as non-nullable - MIN over an int, a member on the optional
    /// side of an outer join - is lifted to the nullable type C#'s ?? takes on its left (CS0019
    /// otherwise): an aggregate through its element; a value that may be null already - a
    /// nullable text - stays as it is. COALESCE(SUM(x), 0) is the Sum of EF Core exactly and is
    /// written as it (decision 155).
    /// </summary>
    [Fact]
    public void CoalesceLiftsANonNullableLeftSideInLinq()
    {
        var grouped = Text(Sql(
            ORMEnum.EFCore,
            "SELECT s.CustomerId AS CustomerId, COALESCE(MIN(o.Quantity), 0) AS Least, COALESCE(SUM(o.Quantity), 0) AS Later, COALESCE(MAX(o.Notes), '') AS Note FROM Sales AS s LEFT JOIN Sales AS o ON o.CustomerId = s.CustomerId GROUP BY s.CustomerId"));

        Assert.Contains("Least = (g.Min(t => (int?)t.o.Quantity) ?? 0)", grouped, StringComparison.Ordinal);
        Assert.Contains("Later = g.Sum(t => t.o.Quantity)", grouped, StringComparison.Ordinal);
        Assert.Contains("Note = (g.Max(t => t.o.Notes) ?? \"\")", grouped, StringComparison.Ordinal);

        var rows = Text(Sql(ORMEnum.EFCore, "SELECT s.SaleId AS SaleId, COALESCE(o.Quantity, 0) AS Quantity FROM Sales AS s LEFT JOIN Sales AS o ON o.SaleId = s.SaleId"));
        Assert.Contains("Quantity = ((int?)t.o.Quantity ?? 0)", rows, StringComparison.Ordinal);
    }

    /// <summary>
    /// EclipseLink binds every literal as a parameter (measured): a key with a literal in it
    /// would reach SQL Server as another expression than the projection. Binding is a setting
    /// of the query, so EclipseLink writes the key in JPQL and the method sets the hint that
    /// has the query write its literals inline - on that query alone: a key without a literal
    /// gets no hint, and Hibernate, which writes literals inline, never does.
    /// </summary>
    [Fact]
    public void EclipseLinkWritesAKeyWithALiteralUnderTheHintThatInlinesLiterals()
    {
        const string byBand = "SELECT CASE WHEN s.Quantity > 2 THEN 1 ELSE 0 END AS Band, COUNT(*) AS Sold FROM Sales AS s GROUP BY CASE WHEN s.Quantity > 2 THEN 1 ELSE 0 END";
        const string hint = ".setHint(QueryHints.BIND_PARAMETERS, HintValues.FALSE)";

        const string byYear = "SELECT YEAR(s.SoldAt) AS SoldYear, COUNT(*) AS Sold FROM Sales AS s GROUP BY YEAR(s.SoldAt)";

        Assert.Contains("group by case when s.Quantity > 2 then 1 else 0 end", Text(Sql(ORMEnum.EclipseLink, byBand)), StringComparison.Ordinal);
        Assert.Contains(hint, Method(Sql(ORMEnum.EclipseLink, byBand)), StringComparison.Ordinal);

        Assert.Contains("group by extract(year from s.SoldAt)", Text(Sql(ORMEnum.EclipseLink, byYear)), StringComparison.Ordinal);
        Assert.DoesNotContain("setHint", Method(Sql(ORMEnum.EclipseLink, byYear)), StringComparison.Ordinal);

        Assert.Contains("group by case when s.Quantity > 2 then 1 else 0 end", Text(Sql(ORMEnum.Hibernate, byBand)), StringComparison.Ordinal);
        Assert.DoesNotContain("setHint", Method(Sql(ORMEnum.Hibernate, byBand)), StringComparison.Ordinal);

        Assert.Contains("group by case when s.Quantity > 2 then 1 else 0 end", Text(Sql(ORMEnum.NHibernate, byBand)), StringComparison.Ordinal);
    }

    /// <summary>
    /// Under the hint EclipseLink writes a string parameter into the text as a literal without
    /// N, which loses a character outside the code page of the column's collation
    /// (eclipselink/InlineParameterClaimsTest): the query goes out in native SQL, which binds
    /// it, a collection included. A parameter of a number stays JPQL under the hint, and
    /// Hibernate, which needs no hint, keeps the string in JPQL.
    /// </summary>
    [Theory]
    [InlineData("s.Code = @code", "code", "s.Code = @code")]
    [InlineData("s.Notes LIKE @pattern", "pattern", "s.Notes LIKE @pattern")]
    [InlineData("s.Code IN @codes", "codes", "s.Code IN ")]
    public void AStringParameterUnderTheHintGoesToNativeSqlInEclipseLink(string predicate, string name, string native)
    {
        var sql = $"SELECT CASE WHEN s.Quantity > 2 THEN 1 ELSE 0 END AS Band, COUNT(*) AS Sold FROM Sales AS s WHERE {predicate} GROUP BY CASE WHEN s.Quantity > 2 THEN 1 ELSE 0 END";

        var builder = Sql(ORMEnum.EclipseLink, sql);
        Assert.Contains(native, FellBack(builder, QueryFeature.QueryParameter), StringComparison.Ordinal);
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Fallback
            && r.Reason.Contains($"writes the string parameter '{name}' into the text as a literal without N", StringComparison.Ordinal));

        Assert.DoesNotContain("setHint", Method(Sql(ORMEnum.Hibernate, sql)), StringComparison.Ordinal);
    }

    [Fact]
    public void ANumberParameterUnderTheHintStaysJpqlInEclipseLink()
    {
        const string sql = "SELECT CASE WHEN s.Quantity > 2 THEN 1 ELSE 0 END AS Band, COUNT(*) AS Sold FROM Sales AS s WHERE s.CustomerId = @customer GROUP BY CASE WHEN s.Quantity > 2 THEN 1 ELSE 0 END";

        Assert.Contains("where s.CustomerId = :customer", Text(Sql(ORMEnum.EclipseLink, sql)), StringComparison.Ordinal);
        Assert.Contains(".setHint(QueryHints.BIND_PARAMETERS, HintValues.FALSE)", Method(Sql(ORMEnum.EclipseLink, sql)), StringComparison.Ordinal);
    }

    /// <summary>The Java method a JPA target writes beside its JPQL - the calls on the query object live there, not in the bare text.</summary>
    private static string Method(AbstractQueryBuilder builder)
    {
        var built = builder.Build();
        Assert.DoesNotContain(builder.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        return built.Single(s => s.ContentType == ConversionContentType.JavaQuery).Content;
    }

    /// <summary>What LINQ, HQL and JPQL write reads back as the same grouping: g.Key is the key's value, in a projection and inside an expression over it.</summary>
    [Fact]
    public void EveryReaderReadsTheGroupingBack()
    {
        Assert.Equal(
            "SELECT YEAR(s.SoldAt) AS SoldYear, COUNT(*) AS Sold FROM Sales AS s GROUP BY YEAR(s.SoldAt)",
            Text(Linq(ORMEnum.Dapper, "GroupBy(s => s.SoldAt.Year).Select(g => new { SoldYear = g.Key, Sold = g.Count() })")));
        Assert.Equal(
            "SELECT YEAR(s.SoldAt) AS SoldYear, s.CustomerId AS CustomerId, SUM(s.Total) AS Total FROM Sales AS s GROUP BY YEAR(s.SoldAt), s.CustomerId",
            Text(Linq(ORMEnum.Dapper, "GroupBy(s => new { SoldYear = s.SoldAt.Year, s.CustomerId }).Select(g => new { SoldYear = g.Key.SoldYear, CustomerId = g.Key.CustomerId, Total = g.Sum(x => x.Total) })")));
        Assert.Equal(
            "SELECT YEAR(s.SoldAt) + 1 AS NextYear FROM Sales AS s GROUP BY YEAR(s.SoldAt)",
            Text(Linq(ORMEnum.Dapper, "GroupBy(s => s.SoldAt.Year).Select(g => new { NextYear = g.Key + 1 })")));
        Assert.Equal(
            "SELECT YEAR(s.SoldAt) AS SoldYear, COUNT(*) AS Sold FROM Sales AS s GROUP BY YEAR(s.SoldAt)",
            Text(Hql(ORMEnum.Dapper, "select year(s.SoldAt) as SoldYear, count(*) as Sold from Sale s group by year(s.SoldAt)")));
        Assert.Equal(
            "SELECT YEAR(s.SoldAt) AS SoldYear, COUNT(*) AS Sold FROM Sales AS s GROUP BY YEAR(s.SoldAt)",
            Text(Jpql(ORMEnum.Dapper, "select extract(year from s.SoldAt) as SoldYear, count(*) as Sold from Sale s group by extract(year from s.SoldAt)", hibernate: false)));
    }

    /// <summary>
    /// The rule of grouping, held for every target: beside its keys a grouped query names a
    /// column only under an aggregate or inside a value equal to a key - a value computed over
    /// the key passes, another part of the same column does not.
    /// </summary>
    [Fact]
    public void AColumnOutsideEveryKeyAndAggregateRefuses()
    {
        var record = Refused(Sql(ORMEnum.Dapper, "SELECT s.CustomerId AS CustomerId, COUNT(*) AS Sold FROM Sales AS s GROUP BY YEAR(s.SoldAt)"), QueryFeature.Grouping);
        Assert.Contains("s.CustomerId", record.Reason, StringComparison.Ordinal);

        Refused(Sql(ORMEnum.EFCore, "SELECT MONTH(s.SoldAt) AS SoldMonth FROM Sales AS s GROUP BY YEAR(s.SoldAt)"), QueryFeature.Grouping);
        Refused(Sql(ORMEnum.Dapper, "SELECT COUNT(*) AS Sold FROM Sales AS s GROUP BY YEAR(s.SoldAt) HAVING MAX(s.Total) > s.Quantity"), QueryFeature.Grouping);
        Refused(Sql(ORMEnum.Dapper, "SELECT YEAR(s.SoldAt) AS SoldYear FROM Sales AS s GROUP BY YEAR(s.SoldAt) ORDER BY s.SoldAt"), QueryFeature.Grouping);

        Assert.Contains("YEAR(s.SoldAt) + 1 AS NextYear", Text(Sql(ORMEnum.Dapper, "SELECT YEAR(s.SoldAt) + 1 AS NextYear FROM Sales AS s GROUP BY YEAR(s.SoldAt)")), StringComparison.Ordinal);
    }

    // ---- functions ------------------------------------------------------------------------

    /// <summary>DATEADD and DATEDIFF with their unit, the abbreviations of the datepart read as the unit they abbreviate.</summary>
    [Fact]
    public void TheDateFunctionsRoundTripInTSql()
    {
        Assert.Equal(
            "SELECT DATEADD(day, 30, s.SoldAt) AS DueAt, DATEDIFF(minute, s.SoldAt, CURRENT_TIMESTAMP) AS Age FROM Sales AS s",
            Text(Sql(ORMEnum.Dapper, "SELECT DATEADD(dd, 30, s.SoldAt) AS DueAt, DATEDIFF(mi, s.SoldAt, CURRENT_TIMESTAMP) AS Age FROM Sales AS s")));
    }

    /// <summary>
    /// Each target writes the date functions its language has: LINQ the Add methods and
    /// EF.Functions.DateDiff…, HQL 7.4 timestampadd and timestampdiff - which it writes as
    /// DATEADD and DATEDIFF_BIG, counting boundaries (verified). HQL 5.7 and JPQL have none,
    /// and NHibernate and EclipseLink write the query in native SQL.
    /// </summary>
    [Fact]
    public void EachTargetWritesTheDateFunctionsItHas()
    {
        const string sql = "SELECT DATEADD(hour, s.Quantity, s.SoldAt) AS DueAt, DATEDIFF(day, s.SoldAt, CURRENT_TIMESTAMP) AS Age FROM Sales AS s";

        var linq = Text(Sql(ORMEnum.EFCore, sql));
        Assert.Contains("DueAt = s.SoldAt.AddHours(s.Quantity)", linq, StringComparison.Ordinal);
        Assert.Contains("Age = EF.Functions.DateDiffDay(s.SoldAt, DateTime.Now)", linq, StringComparison.Ordinal);

        Assert.Equal(
            "select timestampadd(hour, s.Quantity, s.SoldAt) as DueAt, timestampdiff(day, s.SoldAt, current_timestamp) as Age from Sale s",
            Text(Sql(ORMEnum.Hibernate, sql)));

        Assert.Equal(OneLine(sql), FellBack(Sql(ORMEnum.NHibernate, sql), QueryFeature.Expression));
        Assert.Equal(OneLine(sql), FellBack(Sql(ORMEnum.EclipseLink, sql), QueryFeature.Expression));
    }

    /// <summary>
    /// The quarter, the week and the millisecond are units of the vocabulary (decision 247): the
    /// datepart and its abbreviations read into the unit, and T-SQL writes the unit back.
    /// </summary>
    [Fact]
    public void AQuarterAWeekAndAMillisecondRoundTripInTSql()
    {
        Assert.Equal(
            "SELECT DATEDIFF(week, s.SoldAt, CURRENT_TIMESTAMP) AS Weeks, DATEDIFF(quarter, s.SoldAt, CURRENT_TIMESTAMP) AS Quarters, DATEADD(millisecond, 250, s.SoldAt) AS Later FROM Sales AS s",
            Text(Sql(ORMEnum.Dapper, "SELECT DATEDIFF(WEEK, s.SoldAt, CURRENT_TIMESTAMP) AS Weeks, DATEDIFF(qq, s.SoldAt, CURRENT_TIMESTAMP) AS Quarters, DATEADD(ms, 250, s.SoldAt) AS Later FROM Sales AS s")));

        Assert.Equal(
            "SELECT DATEADD(week, 2, s.SoldAt) AS Later, DATEADD(quarter, 1, s.SoldAt) AS Next, DATEDIFF(millisecond, s.SoldAt, CURRENT_TIMESTAMP) AS Age FROM Sales AS s",
            Text(Sql(ORMEnum.Dapper, "SELECT DATEADD(wk, 2, s.SoldAt) AS Later, DATEADD(q, 1, s.SoldAt) AS Next, DATEDIFF(ms, s.SoldAt, CURRENT_TIMESTAMP) AS Age FROM Sales AS s")));

        Refused(Sql(ORMEnum.Dapper, "SELECT s.SaleId AS SaleId FROM Sales AS s WHERE DATEDIFF(dayofyear, s.SoldAt, CURRENT_TIMESTAMP) > 3"), QueryFeature.Expression);
    }

    /// <summary>
    /// Each target writes the units its language has (decision 247, measured): EF Core a
    /// difference in weeks and in milliseconds and an addition of milliseconds - it has no
    /// difference in quarters, and .NET no method that adds weeks or quarters -, HQL 7.4 the
    /// week and the quarter and no millisecond. What a target does not have goes out in native
    /// SQL.
    /// </summary>
    [Fact]
    public void EachTargetWritesTheUnitsItHas()
    {
        const string weeks = "SELECT DATEDIFF(week, s.SoldAt, CURRENT_TIMESTAMP) AS Weeks FROM Sales AS s";
        const string quarters = "SELECT DATEDIFF(quarter, s.SoldAt, CURRENT_TIMESTAMP) AS Quarters FROM Sales AS s";
        const string milliseconds = "SELECT DATEDIFF(millisecond, s.SoldAt, CURRENT_TIMESTAMP) AS Age, DATEADD(millisecond, 250, s.SoldAt) AS Later FROM Sales AS s";
        const string added = "SELECT DATEADD(week, 2, s.SoldAt) AS Later, DATEADD(quarter, 1, s.SoldAt) AS Next FROM Sales AS s";

        Assert.Contains("Weeks = EF.Functions.DateDiffWeek(s.SoldAt, DateTime.Now)", Text(Sql(ORMEnum.EFCore, weeks)), StringComparison.Ordinal);
        var linq = Text(Sql(ORMEnum.EFCore, milliseconds));
        Assert.Contains("Age = EF.Functions.DateDiffMillisecond(s.SoldAt, DateTime.Now)", linq, StringComparison.Ordinal);
        Assert.Contains("Later = s.SoldAt.AddMilliseconds(250)", linq, StringComparison.Ordinal);
        Assert.Equal(quarters, FellBack(Sql(ORMEnum.EFCore, quarters), QueryFeature.Expression));
        Assert.Equal(added, FellBack(Sql(ORMEnum.EFCore, added), QueryFeature.Expression));

        Assert.Equal("select timestampdiff(week, s.SoldAt, current_timestamp) as Weeks from Sale s", Text(Sql(ORMEnum.Hibernate, weeks)));
        Assert.Equal("select timestampdiff(quarter, s.SoldAt, current_timestamp) as Quarters from Sale s", Text(Sql(ORMEnum.Hibernate, quarters)));
        Assert.Equal("select timestampadd(week, 2, s.SoldAt) as Later, timestampadd(quarter, 1, s.SoldAt) as Next from Sale s", Text(Sql(ORMEnum.Hibernate, added)));
        Assert.Equal(milliseconds, FellBack(Sql(ORMEnum.Hibernate, milliseconds), QueryFeature.Expression));

        Assert.Equal(weeks, FellBack(Sql(ORMEnum.NHibernate, weeks), QueryFeature.Expression));
        Assert.Equal(weeks, FellBack(Sql(ORMEnum.EclipseLink, weeks), QueryFeature.Expression));
    }

    /// <summary>What LINQ and HQL 7.4 write over the new units reads back as the same call; a millisecond is no unit HQL reads.</summary>
    [Fact]
    public void TheUnitsReadBack()
    {
        Assert.Equal(
            "SELECT DATEDIFF(week, s.SoldAt, CURRENT_TIMESTAMP) AS Weeks, DATEDIFF(millisecond, s.SoldAt, CURRENT_TIMESTAMP) AS Age, DATEADD(millisecond, 250, s.SoldAt) AS Later FROM Sales AS s",
            Text(Linq(ORMEnum.Dapper, "Select(s => new { Weeks = EF.Functions.DateDiffWeek(s.SoldAt, DateTime.Now), Age = EF.Functions.DateDiffMillisecond(s.SoldAt, DateTime.Now), Later = s.SoldAt.AddMilliseconds(250) })")));

        Assert.Equal(
            "SELECT DATEDIFF(week, s.SoldAt, CURRENT_TIMESTAMP) AS Weeks, DATEADD(quarter, 1, s.SoldAt) AS Next FROM Sales AS s",
            Text(Jpql(ORMEnum.Dapper, "select timestampdiff(week, s.SoldAt, current_timestamp) as Weeks, timestampadd(quarter, 1, s.SoldAt) as Next from Sale s")));
    }

    /// <summary>
    /// EF.Functions.DateDiff… takes two values of one type, so a date against a moment has no
    /// overload C# can choose and the call does not compile (measured against EF Core
    /// 10.0.10): EF Core writes such a query in native SQL, and two values of one type stay
    /// in LINQ.
    /// </summary>
    [Fact]
    public void EFCoreWritesADateDifferenceOverTwoTypesInNativeSql()
    {
        static EntityMap Loans()
        {
            var id = new Property { Name = "LoanId", Type = LangType.Scalar(ScalarType.Int) };
            var due = new Property { Name = "DueOn", Type = LangType.Scalar(ScalarType.Date) };
            var loaned = new Property { Name = "LoanedAt", Type = LangType.Scalar(ScalarType.DateTime) };
            var returned = new Property { Name = "ReturnedAt", Type = LangType.Scalar(ScalarType.DateTime, isNullable: true) };

            return new EntityMap
            {
                Entity = new Entity { Name = "Loan", Properties = [id, due, loaned, returned] },
                Table = "Loans",
                PropertyMaps = [.. new[] { id, due, loaned, returned }.Select(p => new PropertyMap { Property = p, ColumnName = p.Name })],
            };
        }

        static AbstractQueryBuilder Read(string sql)
        {
            var builder = new EFCoreLinqQueryBuilder { EntityMaps = [Loans()] };
            new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql, [Loans()]);
            return builder;
        }

        const string mixed = "SELECT l.LoanId AS LoanId, DATEDIFF(day, l.DueOn, l.ReturnedAt) AS DaysLate FROM Loans AS l";
        Assert.Equal(mixed, FellBack(Read(mixed), QueryFeature.Expression));

        Assert.Contains(
            "DaysOut = EF.Functions.DateDiffDay(l.LoanedAt, l.ReturnedAt)",
            Text(Read("SELECT l.LoanId AS LoanId, DATEDIFF(day, l.LoanedAt, l.ReturnedAt) AS DaysOut FROM Loans AS l")),
            StringComparison.Ordinal);
    }

    /// <summary>What LINQ and HQL 7.4 write reads back as the same call.</summary>
    [Fact]
    public void TheDateFunctionsReadBack()
    {
        const string expected = "SELECT DATEADD(hour, s.Quantity, s.SoldAt) AS DueAt, DATEDIFF(day, s.SoldAt, CURRENT_TIMESTAMP) AS Age FROM Sales AS s";

        Assert.Equal(expected, Text(Linq(ORMEnum.Dapper, "Select(s => new { DueAt = s.SoldAt.AddHours(s.Quantity), Age = EF.Functions.DateDiffDay(s.SoldAt, DateTime.Now) })")));
        Assert.Equal(expected, Text(Jpql(ORMEnum.Dapper, "select timestampadd(hour, s.Quantity, s.SoldAt) as DueAt, timestampdiff(day, s.SoldAt, current_timestamp) as Age from Sale s")));
    }

    /// <summary>
    /// A moment T-SQL writes as a string inside a date function takes the scalar of its
    /// position, as a string compared with a moment column does, so that LINQ and JPQL get a
    /// moment; a string that reads as no moment refuses.
    /// </summary>
    [Fact]
    public void AStringMomentInADateFunctionIsTypedByItsPosition()
    {
        const string sql = "SELECT DATEDIFF(hour, '2025-01-01', s.SoldAt) AS Hours FROM Sales AS s";

        Assert.Contains("EF.Functions.DateDiffHour(DateTime.Parse(\"2025-01-01 00:00:00\"), s.SoldAt)", Text(Sql(ORMEnum.EFCore, sql)), StringComparison.Ordinal);
        Assert.Contains("timestampdiff(hour, cast('2025-01-01T00:00:00' as LocalDateTime), s.SoldAt)", Text(Sql(ORMEnum.Hibernate, sql)), StringComparison.Ordinal);
        Assert.Contains("DATEDIFF(hour, '2025-01-01T00:00:00', s.SoldAt)", Text(Sql(ORMEnum.Dapper, sql)), StringComparison.Ordinal);

        Refused(Sql(ORMEnum.Dapper, "SELECT DATEDIFF(hour, 'soon', s.SoldAt) AS Hours FROM Sales AS s"), QueryFeature.Expression);
    }

    /// <summary>
    /// A whole number where a moment stands - the idiom that cuts a moment down to the start of
    /// its day or week - stays the number it is (decision 249): T-SQL reads it as the datetime
    /// that many days after 1900-01-01 and converts the other moment into a datetime with it,
    /// so a literal of that day in its place answers with another value where the rounding of
    /// datetime crosses midnight (<c>Combined/DateUnitTest</c> holds the server to it). The SQL
    /// targets write the number; LINQ has no overload over a number and a moment, and Hibernate
    /// 7.4.5 refuses a number there (<c>hibernate/DateUnitClaimsTest</c>), so both write the
    /// query in native SQL.
    /// </summary>
    [Fact]
    public void AWholeNumberInThePlaceOfAMomentStaysTheNumber()
    {
        const string sql = "SELECT DATEDIFF(day, 0, s.SoldAt) AS Days FROM Sales AS s";
        const string week = "SELECT DATEADD(week, DATEDIFF(week, 0, s.SoldAt), 0) AS WeekStart FROM Sales AS s";

        Assert.Equal(sql, Text(Sql(ORMEnum.Dapper, sql)));
        Assert.Equal(week, Text(Sql(ORMEnum.Dapper, "SELECT DATEADD(wk, DATEDIFF(wk, 0, s.SoldAt), 0) AS WeekStart FROM Sales AS s")));

        const string added = "SELECT DATEADD(day, 5, 0) AS Fixed FROM Sales AS s";

        Assert.Equal(sql, FellBack(Sql(ORMEnum.EFCore, sql), QueryFeature.Expression));
        Assert.Equal(added, FellBack(Sql(ORMEnum.EFCore, added), QueryFeature.Expression));
        Assert.Equal(added, FellBack(Sql(ORMEnum.Hibernate, added), QueryFeature.Expression));
        Assert.Equal(sql, FellBack(Sql(ORMEnum.Hibernate, sql), QueryFeature.Expression));
        Assert.Equal(week, FellBack(Sql(ORMEnum.Hibernate, week), QueryFeature.Expression));
    }

    /// <summary>A parameter inside a date function takes its scalar from its position: the count is a whole number, a moment a moment.</summary>
    [Fact]
    public void AParameterOfADateFunctionIsTypedByItsPosition()
    {
        var method = Sql(ORMEnum.Dapper, "SELECT s.SaleId AS SaleId FROM Sales AS s WHERE DATEADD(day, @days, s.SoldAt) > @asOf AND DATEDIFF(day, @since, s.SoldAt) > 0")
            .Build().Single(s => s.ContentType == ConversionContentType.CSharpQuery).Content;

        Assert.Contains("int days", method, StringComparison.Ordinal);
        Assert.Contains("DateTime asOf", method, StringComparison.Ordinal);
        Assert.Contains("DateTime since", method, StringComparison.Ordinal);
    }

    /// <summary>ROUND and SQRT in every language that writes them, read back from each; LINQ casts a decimal to double for Math.Sqrt, as SQL Server converts it anyway.</summary>
    [Fact]
    public void RoundAndSqrtGoEverywhere()
    {
        const string sql = "SELECT ROUND(s.Total, 1) AS Rounded, SQRT(s.Total) AS Root FROM Sales AS s";

        Assert.Equal(OneLine(sql), Text(Sql(ORMEnum.Dapper, sql)));
        Assert.Contains("Rounded = Math.Round(s.Total, 1), Root = Math.Sqrt((double)(s.Total))", Text(Sql(ORMEnum.EFCore, sql)), StringComparison.Ordinal);
        Assert.Equal("select round(s.Total, 1) as Rounded, sqrt(s.Total) as Root from Sale s", Text(Sql(ORMEnum.NHibernate, sql)));
        Assert.Equal("select round(s.Total, 1) as Rounded, sqrt(s.Total) as Root from Sale s", Text(Sql(ORMEnum.Hibernate, sql)));
        Assert.Equal("select round(s.Total, 1) as Rounded, sqrt(s.Total) as Root from Sale s", Text(Sql(ORMEnum.EclipseLink, sql)));

        // The cast LINQ needs for Math.Sqrt is the overload's, not the query's: SQRT converts
        // its argument itself, so it reads back as the argument.
        Assert.Equal(OneLine(sql), Text(Linq(ORMEnum.Dapper, "Select(s => new { Rounded = Math.Round(s.Total, 1), Root = Math.Sqrt((double)(s.Total)) })")));
        Assert.Equal(OneLine(sql), Text(Hql(ORMEnum.Dapper, "select round(s.Total, 1) as Rounded, sqrt(s.Total) as Root from Sale s")));
        Assert.Equal(OneLine(sql), Text(Jpql(ORMEnum.Dapper, "select round(s.Total, 1) as Rounded, sqrt(s.Total) as Root from Sale s", hibernate: false)));
    }

    /// <summary>Math.Round without places is ROUND to whole units, the one form T-SQL has; a ROUND that truncates is refused by name.</summary>
    [Fact]
    public void RoundTakesTwoArgumentsAlways()
    {
        Assert.Contains("ROUND(s.Total, 0) AS Rounded", Text(Linq(ORMEnum.Dapper, "Select(s => new { Rounded = Math.Round(s.Total) })")), StringComparison.Ordinal);

        var truncating = Sql(ORMEnum.Dapper, "SELECT s.SaleId AS SaleId, ROUND(s.Total, 1, 1) AS Cut FROM Sales AS s");
        Assert.NotEmpty(truncating.Build());
        Assert.Contains(truncating.Records, r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains("truncates", StringComparison.Ordinal));
    }

    /// <summary>Math.Round over a whole number has no overload C# can choose, so EF Core writes the query in native SQL.</summary>
    [Fact]
    public void RoundOverAWholeNumberFallsBackInEFCore()
    {
        FellBack(Sql(ORMEnum.EFCore, "SELECT ROUND(s.Quantity, -1) AS Tens FROM Sales AS s"), QueryFeature.Expression);
    }

    /// <summary>
    /// CAST into the five scalars of Jakarta Persistence 3.2, written in T-SQL without a length
    /// or a precision that could change the value; a conversion into text concatenates.
    /// </summary>
    [Fact]
    public void ACastRoundTripsInTSqlAndConcatenates()
    {
        const string sql = "SELECT '#' + CAST(s.SaleId AS NVARCHAR(MAX)) AS Label, CAST(s.Quantity AS BIGINT) AS Big, CAST(s.Total AS FLOAT) AS Approximate, CAST(s.Quantity AS REAL) AS Single, CAST(s.Total AS INT) AS Whole FROM Sales AS s";

        Assert.Equal(sql, Text(Sql(ORMEnum.Dapper, sql)));
        Assert.Contains(
            "Label = \"#\" + s.SaleId.ToString(), Big = (long)(s.Quantity), Approximate = (double)(s.Total), Single = (float)(s.Quantity), Whole = (int)(s.Total)",
            Text(Sql(ORMEnum.EFCore, sql)),
            StringComparison.Ordinal);
        Assert.Contains(
            "select concat('#', cast(s.SaleId as string)) as Label, cast(s.Quantity as long) as Big, cast(s.Total as double) as Approximate, cast(s.Quantity as float) as Single, cast(s.Total as int) as Whole",
            Text(Sql(ORMEnum.NHibernate, sql)),
            StringComparison.Ordinal);
        Assert.Contains(
            "select concat('#', cast(s.SaleId as String)) as Label, cast(s.Quantity as Long) as Big, cast(s.Total as Double) as Approximate, cast(s.Quantity as Float) as Single, cast(s.Total as Integer) as Whole",
            Text(Sql(ORMEnum.Hibernate, sql)),
            StringComparison.Ordinal);
    }

    /// <summary>What LINQ, HQL and JPQL write reads back as the same conversion.</summary>
    [Fact]
    public void ACastReadsBack()
    {
        const string expected = "SELECT '#' + CAST(s.SaleId AS NVARCHAR(MAX)) AS Label, CAST(s.Quantity AS BIGINT) AS Big FROM Sales AS s";

        Assert.Equal(expected, Text(Linq(ORMEnum.Dapper, "Select(s => new { Label = \"#\" + s.SaleId.ToString(), Big = (long)(s.Quantity) })")));
        Assert.Equal(expected, Text(Hql(ORMEnum.Dapper, "select concat('#', cast(s.SaleId as string)) as Label, cast(s.Quantity as long) as Big from Sale s")));
        Assert.Equal(expected, Text(Jpql(ORMEnum.Dapper, "select concat('#', cast(s.SaleId as String)) as Label, cast(s.Quantity as Long) as Big from Sale s")));
    }

    /// <summary>A conversion with a length, into text that is not unicode, or into a decimal could cut or change the value, which the model does not carry: refused by name.</summary>
    [Theory]
    [InlineData("CAST(s.SaleId AS NVARCHAR(10))")]
    [InlineData("CAST(s.SaleId AS VARCHAR(MAX))")]
    [InlineData("CAST(s.Total AS DECIMAL(10, 2))")]
    public void ACastThatCouldChangeTheValueRefuses(string cast)
    {
        var record = Refused(Sql(ORMEnum.Dapper, $"SELECT s.SaleId AS SaleId FROM Sales AS s WHERE {cast} IS NOT NULL"), QueryFeature.Expression);
        Assert.Contains("conversion", record.Reason, StringComparison.Ordinal);
    }

    /// <summary>
    /// A conversion of text into text: HQL 5.7 converts into NVARCHAR(4000) and HQL 7.4 into
    /// varchar(max) (both verified), narrower than the NVARCHAR(MAX) of the model, so over a
    /// text both write the query in native SQL; EclipseLink has no cast that SQL Server takes.
    /// </summary>
    [Fact]
    public void ACastOfTextFallsBackWhereTheTargetConvertsNarrower()
    {
        const string sql = "SELECT CAST(s.Code AS NVARCHAR(MAX)) + '!' AS Label FROM Sales AS s";

        FellBack(Sql(ORMEnum.NHibernate, sql), QueryFeature.Expression);
        FellBack(Sql(ORMEnum.Hibernate, sql), QueryFeature.Expression);
        FellBack(Sql(ORMEnum.EclipseLink, "SELECT CAST(s.SaleId AS NVARCHAR(MAX)) AS Label FROM Sales AS s"), QueryFeature.Expression);
    }

    // ---- ranking functions over a window ----------------------------------------------------

    private const string Ranked =
        "SELECT s.SaleId AS SaleId, ROW_NUMBER() OVER (PARTITION BY s.CustomerId ORDER BY s.SoldAt DESC) AS RowNumber, RANK() OVER (ORDER BY s.Total DESC) AS TotalRank, DENSE_RANK() OVER (PARTITION BY s.CustomerId, s.Code ORDER BY s.Quantity ASC, s.SaleId ASC) AS QuantityRank FROM Sales AS s";

    /// <summary>T-SQL reads and writes the three ranking functions with their partitions and ordering.</summary>
    [Fact]
    public void TheRankingFunctionsRoundTripInTSql()
    {
        Assert.Equal(Ranked, Text(Sql(ORMEnum.Dapper, Ranked)));
    }

    /// <summary>HQL 7.4 writes them as SQL does (verified), and what it writes reads back.</summary>
    [Fact]
    public void HibernateWritesTheRankingFunctions()
    {
        const string hql = "select s.SaleId as SaleId, row_number() over (partition by s.CustomerId order by s.SoldAt desc) as RowNumber, rank() over (order by s.Total desc) as TotalRank, dense_rank() over (partition by s.CustomerId, s.Code order by s.Quantity asc, s.SaleId asc) as QuantityRank from Sale s";

        Assert.Equal(hql, Text(Sql(ORMEnum.Hibernate, Ranked)));
        Assert.Equal(Ranked, Text(Jpql(ORMEnum.Dapper, hql)));
    }

    /// <summary>LINQ, HQL 5.7 and JPQL have no window, and the three targets write the query in native SQL.</summary>
    [Theory]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void ATargetWithoutAWindowFallsBack(ORMEnum target)
    {
        Assert.Equal(Ranked, FellBack(Sql(target, Ranked), QueryFeature.WindowFunction));
    }

    /// <summary>
    /// The best row of every group: the window in an intermediate result and the filter over
    /// it, as anyone writes it - in T-SQL and HQL 7.4, and in native SQL elsewhere.
    /// </summary>
    [Fact]
    public void TheBestRowOfAGroupGoesThroughAnIntermediateResult()
    {
        const string sql = """
            WITH Latest AS (
                SELECT s.SaleId AS SaleId, s.CustomerId AS CustomerId, ROW_NUMBER() OVER (PARTITION BY s.CustomerId ORDER BY s.SoldAt DESC) AS RowNumber
                FROM Sales AS s)
            SELECT l.SaleId AS SaleId, l.CustomerId AS CustomerId FROM Latest AS l WHERE l.RowNumber = 1
            """;

        Assert.Contains("ROW_NUMBER() OVER (PARTITION BY s.CustomerId ORDER BY s.SoldAt DESC) AS RowNumber", Text(Sql(ORMEnum.Dapper, sql)), StringComparison.Ordinal);
        Assert.Contains("row_number() over (partition by s.CustomerId order by s.SoldAt desc) as RowNumber", Text(Sql(ORMEnum.Hibernate, sql)), StringComparison.Ordinal);
        Assert.Contains("WHERE l.RowNumber = 1", FellBack(Sql(ORMEnum.EFCore, sql), QueryFeature.WindowFunction), StringComparison.Ordinal);
    }

    /// <summary>A window stands in a projection and nowhere else - not in a filter, not under an aggregate (decision 113); SQL Server computes it nowhere else.</summary>
    [Fact]
    public void AWindowOutsideAProjectionRefuses()
    {
        Refused(Sql(ORMEnum.Dapper, "SELECT s.SaleId AS SaleId FROM Sales AS s ORDER BY ROW_NUMBER() OVER (ORDER BY s.SoldAt)"), QueryFeature.WindowFunction);
        Refused(Sql(ORMEnum.Dapper, "SELECT MAX(ROW_NUMBER() OVER (ORDER BY s.SoldAt)) AS Last FROM Sales AS s"), QueryFeature.WindowFunction);
    }

    // ---- aggregates over a window (decision 161) ----------------------------------------

    private const string Windowed =
        "SELECT s.SaleId AS SaleId, AVG(s.Total) OVER (PARTITION BY s.CustomerId) AS Average, SUM(s.Quantity) OVER (PARTITION BY s.CustomerId ORDER BY s.SoldAt ASC) AS Running, COUNT(*) OVER () AS Sales, MIN(s.Total) OVER (ORDER BY s.SoldAt DESC) AS Lowest FROM Sales AS s";

    /// <summary>T-SQL reads and writes the five aggregates over a window, the ordering optional, COUNT over the whole row included.</summary>
    [Fact]
    public void TheWindowAggregatesRoundTripInTSql()
    {
        Assert.Equal(Windowed, Text(Sql(ORMEnum.Dapper, Windowed)));

    }

    /// <summary>
    /// HQL 7.4 writes them as SQL does (verified against 7.4.5 over SQL Server) - the average
    /// converted into the decimal SQL answers in, as without a window (decision 161) -, and what
    /// it writes reads back.
    /// </summary>
    [Fact]
    public void HibernateWritesTheWindowAggregates()
    {
        const string hql = "select s.SaleId as SaleId, cast(avg(s.Total) over (partition by s.CustomerId) as BigDecimal(38,6)) as Average, sum(s.Quantity) over (partition by s.CustomerId order by s.SoldAt asc) as Running, count(*) over () as Sales, min(s.Total) over (order by s.SoldAt desc) as Lowest from Sale s";

        Assert.Equal(hql, Text(Sql(ORMEnum.Hibernate, Windowed)));
        Assert.Equal(Windowed, Text(Jpql(ORMEnum.Dapper, hql)));
    }

    /// <summary>LINQ, HQL 5.7 and JPQL have no window, so the three targets write the query in native SQL, as for a ranking function.</summary>
    [Theory]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void ATargetWithoutAWindowFallsBackOnAWindowAggregate(ORMEnum target)
    {
        Assert.Equal(Windowed, FellBack(Sql(target, Windowed), QueryFeature.WindowFunction));
    }

    /// <summary>
    /// The average of a partition beside every row, in an intermediate result, with the filter
    /// over it outside - the shape of FIBEN q237 -, in T-SQL and HQL 7.4, and in native SQL
    /// elsewhere; the column of the definition is typed from the aggregate's argument.
    /// </summary>
    [Fact]
    public void AWindowAggregateInsideAnIntermediateResultIsReadByTheQueryAroundIt()
    {
        const string sql = """
            WITH Averaged AS (
                SELECT s.SaleId AS SaleId, s.Total AS Total, AVG(s.Total) OVER (PARTITION BY s.CustomerId) AS Average
                FROM Sales AS s)
            SELECT a.SaleId AS SaleId, a.Total AS Total, a.Average AS Average FROM Averaged AS a WHERE a.Total > a.Average
            """;

        Assert.Contains("AVG(s.Total) OVER (PARTITION BY s.CustomerId) AS Average", Text(Sql(ORMEnum.Dapper, sql)), StringComparison.Ordinal);
        Assert.Contains("cast(avg(s.Total) over (partition by s.CustomerId) as BigDecimal(38,6)) as Average", Text(Sql(ORMEnum.Hibernate, sql)), StringComparison.Ordinal);
        Assert.Contains("WHERE a.Total > a.Average", FellBack(Sql(ORMEnum.EFCore, sql), QueryFeature.WindowFunction), StringComparison.Ordinal);
    }

    /// <summary>
    /// What a window aggregate does not carry, refused by name: a frame of rows, which would
    /// make the aggregate another value; DISTINCT inside the window, which SQL Server does not
    /// compute; an aggregate over an aggregate, which no target writes; and a function that is
    /// neither a ranking nor an aggregate. In a projection the refusal is a loss, inside an
    /// intermediate result a failure, because the query around it reads the column by name.
    /// </summary>
    [Theory]
    [InlineData("SUM(s.Total) OVER (PARTITION BY s.CustomerId ORDER BY s.SoldAt ROWS BETWEEN 1 PRECEDING AND CURRENT ROW)")]

    [InlineData("LAG(s.Total) OVER (ORDER BY s.SoldAt)")]
    public void AWindowOutsideTheVocabularyIsNotRead(string window)
    {
        var read = Sql(ORMEnum.Dapper, $"SELECT s.SaleId AS SaleId, {window} AS W FROM Sales AS s");
        Assert.NotEmpty(read.Build());
        Assert.Contains(read.Records, r => r.Kind == ConversionRecordKind.Loss && r.Feature == QueryFeature.WindowFunction);

        Refused(
            Sql(ORMEnum.Dapper, $"SELECT d.W AS W FROM (SELECT s.SaleId AS SaleId, {window} AS W FROM Sales AS s) AS d"),
            QueryFeature.WindowFunction);
    }

    /// <summary>DISTINCT inside a window aggregate SQL Server does not compute; T-SQL's grammar refuses it before the reader, HQL's reader by name.</summary>
    [Fact]
    public void DistinctInsideAWindowAggregateIsNotRead()
    {
        var read = Jpql(ORMEnum.Dapper, "select s.SaleId as SaleId, count(distinct s.Code) over (partition by s.CustomerId) as Codes from Sale s");
        read.Build();
        Assert.True(
            read.Records.Any(r => r.Feature == QueryFeature.WindowFunction && r.Reason.Contains("distinct values inside a window", StringComparison.Ordinal)),
            string.Join("\n", read.Records.Select(r => $"[{r.Kind}/{r.Feature}] {r.Reason}")));
    }

    /// <summary>An aggregate over an aggregate inside a window is the refusal of decision 107, in its words.</summary>
    [Fact]
    public void AnAggregateUnderAWindowAggregateIsRefused()
    {
        var record = Refused(
            Sql(ORMEnum.Dapper, "SELECT s.CustomerId AS CustomerId, AVG(COUNT(*)) OVER () AS Average FROM Sales AS s GROUP BY s.CustomerId"),
            QueryFeature.Expression);
        Assert.Contains("aggregate over an aggregate", record.Reason, StringComparison.Ordinal);
    }

    /// <summary>
    /// LINQ composes two anonymous types in a set operation, which are one type only when their
    /// members are spelled alike: every member takes the leftmost member's names by position,
    /// the names SQL gives the result anyway (decision 112; found over the FIBEN catalog).
    /// </summary>
    [Fact]
    public void ASetOperationInLinqNamesEveryMemberAfterTheLeftmost()
    {
        var text = Text(Sql(ORMEnum.EFCore, "SELECT s.SaleId AS Chosen FROM Sales AS s WHERE s.Total > 10 UNION SELECT s.CustomerId AS Other FROM Sales AS s WHERE s.Total < 5"));

        Assert.Equal(2, text.Split("new { Chosen = ").Length - 1);
        Assert.DoesNotContain("Other", text, StringComparison.Ordinal);
    }

    /// <summary>
    /// A numeric literal has no scale of its own: beside a decimal or a floating-point value it
    /// takes that value's scalar, as SQL Server makes the two one when it computes - so the gate
    /// does not refuse the arithmetic as mixed, and LINQ writes the suffix the column needs
    /// (found over the FIBEN catalog, decision 149: FLOAT columns against 1.5 and 50.0).
    /// </summary>
    [Fact]
    public void ANumericLiteralTakesTheScalarOfTheValueBesideIt()
    {
        var arithmetic = Sql(ORMEnum.EFCore, "SELECT s.SaleId AS SaleId, s.Total * 1.0E6 AS Scaled FROM Sales AS s WHERE s.Total > 2.5E3");
        var text = Text(arithmetic);

        Assert.DoesNotContain(arithmetic.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains("* 1.0E6m", text, StringComparison.Ordinal);
        Assert.Contains("> 2.5E3m", text, StringComparison.Ordinal);
    }

    /// <summary>
    /// T-SQL resolves an alias without regard to case; a target that names its range variables
    /// in C# or Java does not, so a reference takes the spelling the alias was declared with.
    /// </summary>
    [Fact]
    public void AnAliasReferencedInAnotherCaseTakesItsDeclaredSpelling()
    {
        var text = Text(Sql(ORMEnum.EFCore, "SELECT s.SaleId AS SaleId FROM Sales AS s WHERE S.Total > 10"));

        Assert.Contains("s.Total", text, StringComparison.Ordinal);
        Assert.DoesNotContain("S.Total", text, StringComparison.Ordinal);
    }

    /// <summary>
    /// EclipseLink 5.0.0 leaves the joins of a member of a set operation out of its SQL (measured
    /// over the FIBEN catalog, decision 149), so a union with a joined member goes out in native
    /// SQL there; Hibernate writes it in JPQL.
    /// </summary>
    [Fact]
    public void ASetOperationWithAJoinedMemberLeavesEclipseLinkInNativeSql()
    {
        const string sql = "SELECT s.SaleId AS Id FROM Sales AS s INNER JOIN Sales AS t ON t.SaleId = s.CustomerId WHERE t.Total > 10 UNION SELECT s.SaleId AS Id FROM Sales AS s WHERE s.Total < 5";

        FellBack(Sql(ORMEnum.EclipseLink, sql), QueryFeature.SetOperation);
        Assert.Contains("union", Text(Sql(ORMEnum.Hibernate, sql)), StringComparison.Ordinal);
    }

    /// <summary>The HQL parser of NHibernate 5.7 reads no exponent, so a number written with one goes out in full.</summary>
    [Fact]
    public void ANumberWithAnExponentIsWrittenOutInHql()
    {
        var text = Text(Sql(ORMEnum.NHibernate, "SELECT s.SaleId AS SaleId FROM Sales AS s WHERE s.Total > 1.5E6"));

        Assert.Contains("1500000", text, StringComparison.Ordinal);
        Assert.DoesNotContain("E6", text, StringComparison.Ordinal);
        Assert.Contains("1.5E6", Text(Sql(ORMEnum.Dapper, "SELECT s.SaleId AS SaleId FROM Sales AS s WHERE s.Total > 1.5E6")), StringComparison.Ordinal);
    }

    // ---- the aggregate into a list ----------------------------------------------------------

    private const string Listed =
        "SELECT s.CustomerId AS CustomerId, STRING_AGG(s.Code, ', ') WITHIN GROUP (ORDER BY s.Code ASC) AS Codes FROM Sales AS s GROUP BY s.CustomerId";

    /// <summary>T-SQL reads and writes STRING_AGG with its separator and its ordering.</summary>
    [Fact]
    public void AListRoundTripsInTSql()
    {
        Assert.Equal(Listed, Text(Sql(ORMEnum.Dapper, Listed)));
        Assert.Equal(
            "SELECT s.CustomerId AS CustomerId, STRING_AGG(s.Code, ';') AS Codes FROM Sales AS s GROUP BY s.CustomerId",
            Text(Sql(ORMEnum.Dapper, "SELECT s.CustomerId AS CustomerId, STRING_AGG(s.Code, ';') AS Codes FROM Sales AS s GROUP BY s.CustomerId")));
    }

    /// <summary>HQL 7.4 writes listagg, which it writes as STRING_AGG (verified); LINQ writes string.Join over the elements of the group, ordered by the steps before its Select.</summary>
    [Fact]
    public void HibernateAndEFCoreWriteTheList()
    {
        Assert.Equal(
            "select s.CustomerId as CustomerId, listagg(s.Code, ', ') within group (order by s.Code asc) as Codes from Sale s group by s.CustomerId",
            Text(Sql(ORMEnum.Hibernate, Listed)));
        Assert.Contains(
            "Codes = string.Join(\", \", g.OrderBy(s => s.Code).Select(s => s.Code))",
            Text(Sql(ORMEnum.EFCore, Listed)),
            StringComparison.Ordinal);
    }

    /// <summary>What both write reads back as the same aggregate.</summary>
    [Fact]
    public void TheListReadsBack()
    {
        Assert.Equal(Listed, Text(Jpql(ORMEnum.Dapper, "select s.CustomerId as CustomerId, listagg(s.Code, ', ') within group (order by s.Code asc) as Codes from Sale s group by s.CustomerId")));
        Assert.Equal(Listed, Text(Linq(ORMEnum.Dapper, "GroupBy(s => s.CustomerId).Select(g => new { CustomerId = g.Key, Codes = string.Join(\", \", g.OrderBy(x => x.Code).Select(x => x.Code)) })")));
    }

    /// <summary>
    /// EF Core 10 turns every NULL into the empty string before STRING_AGG (verified), so over
    /// a value that may be NULL - a column, or an expression with such a column in it - EF Core
    /// writes the query in native SQL; read from LINQ over such a column, the list is over the
    /// value with its NULL as the empty string, which is what the source joins (decision 228).
    /// HQL 5.7 and JPQL have no list at all.
    /// </summary>
    [Fact]
    public void AListFallsBackWhereTheTargetJoinsOtherwise()
    {
        const string nullable = "SELECT s.CustomerId AS CustomerId, STRING_AGG(s.Notes, ', ') AS Notes FROM Sales AS s GROUP BY s.CustomerId";
        const string nullableInside = "SELECT s.CustomerId AS CustomerId, STRING_AGG(s.Code + ':' + s.Notes, ', ') AS Codes FROM Sales AS s GROUP BY s.CustomerId";

        Assert.Equal(nullable, FellBack(Sql(ORMEnum.EFCore, nullable), QueryFeature.ListAggregation));
        Assert.Equal(nullableInside, FellBack(Sql(ORMEnum.EFCore, nullableInside), QueryFeature.ListAggregation));
        Assert.Equal(Listed, FellBack(Sql(ORMEnum.NHibernate, Listed), QueryFeature.ListAggregation));
        Assert.Equal(Listed, FellBack(Sql(ORMEnum.EclipseLink, Listed), QueryFeature.ListAggregation));

        var read = Linq(ORMEnum.Dapper, "GroupBy(s => s.CustomerId).Select(g => new { CustomerId = g.Key, Notes = string.Join(\", \", g.Select(x => x.Notes)) })");
        Assert.Equal("SELECT s.CustomerId AS CustomerId, STRING_AGG(COALESCE(s.Notes, ''), ', ') AS Notes FROM Sales AS s GROUP BY s.CustomerId", Text(read));
        Assert.DoesNotContain(read.Records, r => r.Kind == ConversionRecordKind.Loss);
    }

    /// <summary>
    /// A concatenation over a value that may be NULL is NULL in SQL, HQL and JPQL, where C#
    /// takes a null in <c>+</c> as the empty string and EF Core 10 translates it so -
    /// <c>COALESCE(a, N'') + COALESCE(b, N'')</c> -: a path that concatenated
    /// <c>',' + CAST(NULL AS NVARCHAR(MAX))</c> came out of the EF Core artifact as <c>,</c>
    /// (the LDBC judge over IC 14, 2026-10-15). EF Core therefore writes such a concatenation
    /// under a guard over the values the mapping does not vouch for, which the provider
    /// translates to a CASE over IS NULL, and the LINQ reader takes the guard back as the
    /// bare concatenation; a guard over anything else is the CASE it is. A value no guard
    /// tests is read with its NULL as the empty string, as C# concatenates it (decision 228),
    /// so no reading loses anything. Over columns that hold no NULL nothing changes.
    /// </summary>
    [Fact]
    public void AConcatenationOverAValueThatMayBeNullIsGuardedInLinq()
    {
        const string nullable = "SELECT s.SaleId AS SaleId, s.Code + ' (' + s.Notes + ')' AS Label FROM Sales AS s";
        const string guarded = "Label = (s.Notes == null ? null : s.Code + \" (\" + s.Notes + \")\")";

        var written = Sql(ORMEnum.EFCore, nullable);
        Assert.Contains(guarded, Text(written), StringComparison.Ordinal);
        Assert.DoesNotContain(written.Records, r => r.Kind is ConversionRecordKind.Loss or ConversionRecordKind.Fallback);

        var read = Linq(ORMEnum.Dapper, "Select(s => new { SaleId = s.SaleId, Label = s.Notes == null ? null : s.Code + \" (\" + s.Notes + \")\" })");
        Assert.Equal(nullable, Text(read));
        Assert.DoesNotContain(read.Records, r => r.Kind == ConversionRecordKind.Loss);
        Assert.Contains(guarded, Text(Linq(ORMEnum.EFCore, "Select(s => new { SaleId = s.SaleId, Label = s.Notes == null ? null : s.Code + \" (\" + s.Notes + \")\" })")), StringComparison.Ordinal);

        var other = Linq(ORMEnum.Dapper, "Select(s => new { SaleId = s.SaleId, Label = s.Code == null ? null : \"x\" + s.Notes })");
        Assert.Contains("CASE WHEN s.Code IS NULL THEN null ELSE 'x' + COALESCE(s.Notes, '') END AS Label", Text(other), StringComparison.Ordinal);
        Assert.DoesNotContain(other.Records, r => r.Kind == ConversionRecordKind.Loss);

        // A guard that leaves a value which may be NULL untested: over a NULL Notes the source
        // yields the text without it, and so does the value read with its NULL as the empty
        // string - the guard over the rest is then SQL's own NULL and the bare concatenation.
        var partial = Linq(ORMEnum.Dapper, "Select(s => new { SaleId = s.SaleId, Label = s.Code == null ? null : s.Code + \" (\" + s.Notes + \")\" })");
        Assert.Contains("s.Code + ' (' + COALESCE(s.Notes, '') + ')' AS Label", Text(partial), StringComparison.Ordinal);
        Assert.DoesNotContain(partial.Records, r => r.Kind == ConversionRecordKind.Loss);

        Assert.Contains(
            "Label = s.Code + \":\" + s.Quantity.ToString()",
            Text(Sql(ORMEnum.EFCore, "SELECT s.SaleId AS SaleId, s.Code + ':' + CAST(s.Quantity AS NVARCHAR(MAX)) AS Label FROM Sales AS s")),
            StringComparison.Ordinal);
    }

    /// <summary>
    /// What the guard tests: the values whose NULL makes the concatenation NULL and which the
    /// mapping does not vouch for - a CASE without an ELSE and a scalar subquery as wholes, a
    /// column declared NOT NULL on the optional side of an outer join -, and not a COALESCE
    /// that ends in a literal. A NULL literal is the whole value: the concatenation is NULL.
    /// </summary>
    [Fact]
    public void TheGuardTestsTheValuesThatMayBeNull()
    {
        var caseWithoutElse = Text(Sql(ORMEnum.EFCore, "SELECT s.SaleId AS SaleId, 'x' + CASE WHEN s.Quantity > 1 THEN 'many' END AS Label FROM Sales AS s"));
        Assert.Contains("Label = ((s.Quantity > 1 ? \"many\" : (string)null) == null ? null : \"x\" + (s.Quantity > 1 ? \"many\" : (string)null))", caseWithoutElse, StringComparison.Ordinal);

        var subquery = Text(Sql(ORMEnum.EFCore, "SELECT s.SaleId AS SaleId, 'x' + (SELECT MAX(o.Code) FROM Sales AS o WHERE o.CustomerId = s.CustomerId) AS Label FROM Sales AS s"));
        Assert.Contains(".Max(o => o.Code) == null ? null : \"x\" + ", subquery, StringComparison.Ordinal);

        var outerJoin = Text(Sql(ORMEnum.EFCore, "SELECT s.SaleId AS SaleId, 'x' + o.Code AS Label FROM Sales AS s LEFT JOIN Sales AS o ON o.CustomerId = s.CustomerId"));
        Assert.Contains(".Code == null ? null : \"x\" + ", outerJoin, StringComparison.Ordinal);

        Assert.Contains(
            "Label = s.Code + (s.Notes ?? \"\")",
            Text(Sql(ORMEnum.EFCore, "SELECT s.SaleId AS SaleId, s.Code + COALESCE(s.Notes, '') AS Label FROM Sales AS s")),
            StringComparison.Ordinal);

        Assert.Contains(
            "Label = (string)null",
            Text(Sql(ORMEnum.EFCore, "SELECT s.SaleId AS SaleId, 'x' + NULL AS Label FROM Sales AS s")),
            StringComparison.Ordinal);
    }

    /// <summary>
    /// A list over an expression joins the same in both languages when no column in it may be
    /// NULL - a concatenation of texts that hold no NULL and a number converted into text is
    /// never NULL -, so EF Core writes it as string.Join over the expression, where a list over
    /// a nullable column inside the expression went to native SQL above.
    /// </summary>
    [Fact]
    public void AListOverAnExpressionOfValuesThatHoldNoNullIsWritten()
    {
        const string composed = "SELECT s.CustomerId AS CustomerId, STRING_AGG(s.Code + ':' + CAST(s.Quantity AS NVARCHAR(MAX)), ', ') AS Codes FROM Sales AS s GROUP BY s.CustomerId";

        Assert.Contains(
            "Codes = string.Join(\", \", g.Select(s => s.Code + \":\" + s.Quantity.ToString()))",
            Text(Sql(ORMEnum.EFCore, composed)),
            StringComparison.Ordinal);
        Assert.Contains("listagg(concat(s.Code, ':', cast(s.Quantity as String)), ', ')", Text(Sql(ORMEnum.Hibernate, composed)), StringComparison.Ordinal);
    }

    /// <summary>
    /// A list over a correlated subquery: EF Core 10 does not translate string.Join over a
    /// chain from a query root - it fetches the rows and joins them on the client -, but it
    /// does over the elements of a group, so LINQ writes the subquery as the chain grouped by a
    /// constant, the list over that one group and Max() over its at most one value (decision
    /// 159); over no rows there is no group and the subquery yields NULL, as STRING_AGG over
    /// nothing does (verified against 10.0.10, run at the fourth level by the category
    /// ListAggregationOverACorrelatedSubquery). HQL 7.4 writes listagg inside the subquery, and
    /// the LINQ form reads back as the subquery it stands for: a grouping that is the form's,
    /// not the query's - the form before decision 159, with FirstOrDefault(), as well.
    /// </summary>
    [Fact]
    public void AListOverACorrelatedSubqueryIsOneGroupInLinq()
    {
        const string correlated = "SELECT s.SaleId AS SaleId, (SELECT STRING_AGG(o.Code, ', ') FROM Sales AS o WHERE o.CustomerId = s.CustomerId) AS Codes FROM Sales AS s";
        const string linq = "Codes = ctx.Set<Sale>().Where(o => o.CustomerId == s.CustomerId).GroupBy(o => 1).Select(g => string.Join(\", \", g.Select(o => o.Code))).Max()";

        var written = Sql(ORMEnum.EFCore, correlated);
        Assert.Contains(linq, Text(written), StringComparison.Ordinal);
        Assert.DoesNotContain(written.Records, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.Contains("(select listagg(o.Code, ', ') from Sale o where o.CustomerId = s.CustomerId) as Codes", Text(Sql(ORMEnum.Hibernate, correlated)), StringComparison.Ordinal);

        foreach (var form in new[] { linq, linq.Replace(".Max()", ".FirstOrDefault()", StringComparison.Ordinal) })
        {
            var read = Linq(ORMEnum.Dapper, $"Select(s => new {{ SaleId = s.SaleId, {form} }})");
            Assert.Equal(correlated, Text(read));
            Assert.DoesNotContain(read.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Loss);
        }

        // A list the subquery may not join on the server - over a column that may hold NULL -
        // sends the query to native SQL from inside the one group as from any group.
        const string nullable = "SELECT s.SaleId AS SaleId, (SELECT STRING_AGG(o.Notes, ', ') FROM Sales AS o WHERE o.CustomerId = s.CustomerId) AS Notes FROM Sales AS s";
        Assert.Contains("(SELECT STRING_AGG(o.Notes, ', ') FROM Sales AS o WHERE o.CustomerId = s.CustomerId) AS Notes", FellBack(Sql(ORMEnum.EFCore, nullable), QueryFeature.ListAggregation), StringComparison.Ordinal);
    }

    /// <summary>
    /// The third level of the list over one group (decision 159): EF Core 10.0.10 writes the
    /// Max() over the one group as a MAX over the derived table that holds the STRING_AGG,
    /// without the TOP(1) it makes of FirstOrDefault(), past which SQL Server does not
    /// decorrelate a subquery.
    /// </summary>
    [Fact]
    public void EFCoreTranslatesTheListOverOneGroupWithoutTop()
    {
        var shape = QueryShapeInputs.Categories.Single(s => s.Name == "ListAggregationOverACorrelatedSubquery");
        var result = QueryShapeMatrixTest.Convert(shape, ORMEnum.Dapper, ORMEnum.EFCore);

        var compiled = GeneratedQueryCompiler.CompileOrFail(
            "ExpressionVocabulary_ListOverOneGroup",
            result.Sources.Single(s => s.ContentType == ConversionContentType.CSharpQuery).Content,
            result.Sources.Where(s => s.ContentType == ConversionContentType.CSharpEntity).Select(s => s.Content),
            GeneratedQueryCompiler.EFCoreConsumerReferences,
            "using System;\nusing Microsoft.EntityFrameworkCore;\nusing Shop;");

        var sql = OneLine(EFCoreQueryAcceptance.Translate(compiled));

        Assert.Matches(@"\( SELECT MAX\(\[\w+\]\.\[c\]\) FROM \( SELECT COALESCE\(STRING_AGG\(", sql);
        Assert.DoesNotContain("TOP", sql, StringComparison.Ordinal);
    }

    /// <summary>A list is an aggregate: nothing aggregates over it, it aggregates over nothing that aggregates, and a recursive member does not hold it.</summary>
    [Fact]
    public void AListIsAnAggregate()
    {
        Refused(Sql(ORMEnum.Dapper, "SELECT COUNT(STRING_AGG(s.Code, ',')) AS N FROM Sales AS s"), QueryFeature.Expression);
        Refused(Sql(ORMEnum.Dapper, "SELECT STRING_AGG(s.Code, ',') WITHIN GROUP (ORDER BY COUNT(*) ASC) AS Codes FROM Sales AS s GROUP BY s.CustomerId"), QueryFeature.ListAggregation);
        Refused(
            Sql(ORMEnum.Dapper, """
                WITH Walk AS (
                    SELECT s.SaleId AS SaleId, s.Code AS Codes FROM Sales AS s WHERE s.SaleId = 1
                    UNION ALL
                    SELECT n.SaleId, STRING_AGG(n.Code, ',') FROM Walk AS w INNER JOIN Sales AS n ON n.SaleId = w.SaleId + 1)
                SELECT w.Codes AS Codes FROM Walk AS w
                """),
            QueryFeature.IntermediateResult);
    }

    // ---- the descriptors ------------------------------------------------------------------

    // ---- ordering of a grouped query before the projection ---------------------------------

    private const string TopByCountThenKey =
        "SELECT TOP (3) s.CustomerId AS CustomerId, COUNT(*) AS Sold FROM Sales AS s GROUP BY s.CustomerId, s.Code ORDER BY Sold DESC, s.Code ASC";

    /// <summary>
    /// An ordering by the alias of a projected aggregate and then by a grouping key the
    /// projection does not carry, under a slice - the shape of LDBC IC 5. After the projection
    /// the second key would have nothing to name and the slice would pick other rows, so the
    /// whole ordering stands before the projection, over the group, the alias resolved to the
    /// aggregate it names. The provider of NHibernate 5.7.0 translates the chain
    /// (NHibernate/NHibernateLinqProviderTest), so the second form of NHibernate carries it too.
    /// </summary>
    [Fact]
    public void AGroupedQueryUnderASliceOrdersBeforeTheProjection()
    {
        var linq = Text(Sql(ORMEnum.EFCore, TopByCountThenKey));

        Assert.Contains(".GroupBy(s => new { s.CustomerId, s.Code })", linq, StringComparison.Ordinal);
        Assert.Contains(".OrderByDescending(g => g.Count()) .ThenBy(g => g.Key.Code) .Select(g => new { CustomerId = g.Key.CustomerId, Sold = g.Count() }) .Take(3)", linq, StringComparison.Ordinal);

        var nhibernate = Sql(ORMEnum.NHibernate, TopByCountThenKey);
        var forms = nhibernate.Build();
        var second = OneLine(forms.Single(s => s.ContentType == ConversionContentType.CSharpLinqQuery).Content);

        Assert.Contains(".OrderByDescending(g => g.Count()) .ThenBy(g => g.Key.Code) .Select(", second, StringComparison.Ordinal);
        Assert.DoesNotContain(nhibernate.Records, r => r.Kind is ConversionRecordKind.Omitted or ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
    }

    /// <summary>
    /// The third level of the shape (decision 027): EF Core 10.0.10 translates an ordering
    /// between GroupBy and Select with an aggregate in its lambda, keeping both keys and the
    /// slice in the SQL it makes of the category of the matrix.
    /// </summary>
    [Fact]
    public void EFCoreTranslatesTheOrderingOverTheGroup()
    {
        var shape = QueryShapeInputs.Categories.Single(s => s.Name == "OrderingByAnUnprojectedKeyUnderASlice");
        var result = QueryShapeMatrixTest.Convert(shape, ORMEnum.Dapper, ORMEnum.EFCore);

        var compiled = GeneratedQueryCompiler.CompileOrFail(
            "ExpressionVocabulary_OrderingOverTheGroup",
            result.Sources.Single(s => s.ContentType == ConversionContentType.CSharpQuery).Content,
            result.Sources.Where(s => s.ContentType == ConversionContentType.CSharpEntity).Select(s => s.Content),
            GeneratedQueryCompiler.EFCoreConsumerReferences,
            "using System;\nusing Microsoft.EntityFrameworkCore;\nusing Shop;");

        var sql = OneLine(EFCoreQueryAcceptance.Translate(compiled));

        Assert.Matches(@"SELECT TOP\(\S+\)", sql);
        Assert.Matches(@"ORDER BY COUNT\(\*\) DESC, \[\w+\]\.\[ProductId\]", sql);
    }

    /// <summary>
    /// Who speaks what of decision 113, as the probes against the pinned releases found it:
    /// T-SQL all of it, LINQ all but the window, HQL 7.4 all of it, HQL 5.7 grouping by an
    /// expression, ROUND, SQRT and CAST, EclipseLink's JPQL grouping by an expression, ROUND and
    /// SQRT; ISNULL, typed by its first argument, T-SQL alone (decision 252). A fact about today,
    /// held here and not by the type.
    /// </summary>
    [Fact]
    public void EachDescriptorSpeaksWhatItsProbeFound()
    {
        static void Speaks(TargetFrameworkDescriptor descriptor, QueryFeature[] features, QueryFunction[] functions)
        {
            QueryFeature[] all = [QueryFeature.ComputedGrouping, QueryFeature.WindowFunction, QueryFeature.ListAggregation];
            QueryFunction[] added = [QueryFunction.DateAdd, QueryFunction.DateDiff, QueryFunction.Round, QueryFunction.Sqrt, QueryFunction.Cast, QueryFunction.IsNull];

            Assert.All(all, feature => Assert.Equal(
                features.Contains(feature) ? FactSupport.Expressible : FactSupport.NotExpressible,
                descriptor.SupportOf(feature)));
            Assert.All(added, function => Assert.Equal(functions.Contains(function), descriptor.Speaks(function)));
        }

        QueryFunction[] every = [QueryFunction.DateAdd, QueryFunction.DateDiff, QueryFunction.Round, QueryFunction.Sqrt, QueryFunction.Cast];
        QueryFunction[] withIsNull = [.. every, QueryFunction.IsNull];

        Speaks(DapperDescriptor.Instance, [QueryFeature.ComputedGrouping, QueryFeature.WindowFunction, QueryFeature.ListAggregation], withIsNull);
        Speaks(MyBatisDescriptor.Instance, [QueryFeature.ComputedGrouping, QueryFeature.WindowFunction, QueryFeature.ListAggregation], withIsNull);
        Speaks(HibernateDescriptor.Instance, [QueryFeature.ComputedGrouping, QueryFeature.WindowFunction, QueryFeature.ListAggregation], every);
        Speaks(EFCoreDescriptor.Instance, [QueryFeature.ComputedGrouping, QueryFeature.ListAggregation], every);
        Speaks(NHibernateDescriptor.Instance, [QueryFeature.ComputedGrouping], [QueryFunction.Round, QueryFunction.Sqrt, QueryFunction.Cast]);
        Speaks(EclipseLinkDescriptor.Instance, [QueryFeature.ComputedGrouping], [QueryFunction.Round, QueryFunction.Sqrt]);
    }
}
