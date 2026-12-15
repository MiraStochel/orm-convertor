using System.Collections;
using System.Globalization;
using System.Reflection;
using AbstractWrappers.Diagnostics;
using Model;
using AbstractWrappers.Descriptors;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;
using Tests.Verification;

namespace Tests.Combined;

/// <summary>
/// An aggregate over the whole result of a query - SELECT COUNT(*), SUM(x) FROM … without a
/// grouping - answers with exactly one row, over no rows too: a count of 0 and NULL for any
/// other aggregate. The EF Core target writes it as a query (decision 246, the provider's
/// facts in <c>EFCore/EFCoreWholeResultAggregateProviderTest</c>): the chain grouped by a
/// constant, the aggregates projected from that one group in types that hold NULL,
/// DefaultIfEmpty(), and a projection that answers 0 where SQL does. The LINQ reader reads the
/// shape back as the aggregates. The fourth level runs it over the products of the differential
/// matrix: all of them, the one without a weight, and none.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class WholeResultAggregateTest(TestSchemaFixture fixture)
{
    private const string Aggregates =
        "SELECT COUNT(*) AS N, COUNT(p.Weight) AS Weighed, COUNT(DISTINCT p.IsDiscontinued) AS Kinds, SUM(p.Weight) AS Weight, "
        + "COALESCE(SUM(p.ProductId), 0) AS Ids, MIN(p.ProductName) AS FirstName, MAX(p.UnitPrice) AS Dearest, AVG(p.ProductId) AS Middle "
        + "FROM {{schema}}.DifferentialProducts AS p WHERE ";

    /// <summary>
    /// The rows SQL Server answers the source with and the rows of the EF Core artifact are the
    /// same one row: over every product, over the one product whose weight is NULL - a sum over
    /// no value -, and over no product at all, where the counts and the provider's own Sum are
    /// 0 and every other aggregate is NULL.
    /// </summary>
    [Theory]
    [InlineData("p.ProductId > 0", "All", "6|5|2|9|21|Ukulele|2100.7500|3")]
    [InlineData("p.ProductId = 2", "NoValue", "1|0|1|NULL|2|Yarn|99.9900|2")]
    [InlineData("p.ProductId > 100", "NoRows", "0|0|0|NULL|0|NULL|NULL|NULL")]
    public void TheArtifactAnswersWithTheOneRowOfTheSource(string filter, string name, string row)
    {
        var sql = Aggregates + filter;

        var expected = Direct(sql);
        Assert.Equal(new[] { row }, expected);
        Assert.Equal(expected, Translated(sql, "WholeResultAggregate_" + name));
    }

    /// <summary>
    /// What is more than aggregates over all the rows - a constant beside them, a filter of the
    /// one row, an ordering or a slice after it - has no place in the form and goes out in
    /// native SQL as before (decision 113), and so does an aggregate whose C# type does not
    /// follow from the mapping.
    /// </summary>
    [Theory]
    [InlineData("SELECT COUNT(*) AS N, 1 AS One FROM {{schema}}.DifferentialProducts AS p")]
    [InlineData("SELECT COUNT(*) AS N FROM {{schema}}.DifferentialProducts AS p HAVING COUNT(*) > 100")]
    [InlineData("SELECT COUNT(*) AS N FROM {{schema}}.DifferentialProducts AS p ORDER BY N")]
    public void WhatIsMoreThanAggregatesGoesOutInNativeSql(string sql)
    {
        fixture.SkipIfUnavailable();

        var result = Convert(sql);

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        var method = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.CSharpQuery).Content;
        Assert.Contains("ctx.Database.SqlQuery<", method, StringComparison.Ordinal);
    }

    /// <summary>The second form of NHibernate keeps what it did: its provider was not measured against the chain, and the HQL that binds says the aggregate in its own language.</summary>
    [Fact]
    public void TheSecondFormOfNHibernateIsLeftOut()
    {
        fixture.SkipIfUnavailable();

        var result = ConversionHandler.Convert(
            ORMEnum.Dapper,
            ORMEnum.NHibernate,
            [
                new() { Content = DifferentialData.Read("inputs/dapper/Product.cs"), ContentType = ConversionContentType.CSharp },
                new() { Content = (Aggregates + "p.ProductId > 0").Replace("{{schema}}", fixture.SchemaName), ContentType = ConversionContentType.SqlQuery },
            ],
            fixture.CatalogReader);

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Omitted && r.Feature == QueryFeature.Aggregation);
        Assert.Contains(result.Sources, s => s.ContentType == ConversionContentType.HqlQuery && s.Content.Contains("count(*)", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.CSharpLinqQuery);
    }

    /// <summary>
    /// The shape reads back: the EF Core artifact translated on into Dapper is the aggregates of
    /// the source over the same rows, so the row it answers with is the source's.
    /// </summary>
    [Theory]
    [InlineData("p.ProductId > 0")]
    [InlineData("p.ProductId > 100")]
    public void TheShapeReadsBackAsTheAggregates(string filter)
    {
        fixture.SkipIfUnavailable();

        var sql = Aggregates + filter;
        var first = Convert(sql);
        var method = Assert.Single(first.Sources, s => s.ContentType == ConversionContentType.CSharpQuery).Content;

        var back = ConversionHandler.Convert(
            ORMEnum.EFCore,
            ORMEnum.Dapper,
            [
                .. first.Sources.Where(s => s.ContentType == ConversionContentType.CSharpEntity).Select(s => new ConversionSource { Content = s.Content, ContentType = ConversionContentType.CSharp }),
                new() { Content = method, ContentType = ConversionContentType.CSharp },
            ],
            fixture.CatalogReader);

        Assert.DoesNotContain(back.Records, r => r.Artifact?.IsQuery() == true && r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback or ConversionRecordKind.Loss);
        var text = Assert.Single(back.Sources, s => s.ContentType == ConversionContentType.SqlQuery).Content;
        Assert.DoesNotContain("GROUP BY", text, StringComparison.OrdinalIgnoreCase);

        Assert.Equal(Direct(sql), Direct(text));
    }

    private ConversionResult Convert(string sql) => ConversionHandler.Convert(
        ORMEnum.Dapper,
        ORMEnum.EFCore,
        [
            new() { Content = DifferentialData.Read("inputs/dapper/Product.cs"), ContentType = ConversionContentType.CSharp },
            new() { Content = sql.Replace("{{schema}}", fixture.SchemaName), ContentType = ConversionContentType.SqlQuery },
        ],
        fixture.CatalogReader);

    /// <summary>
    /// The form is the query's own. As a part of a larger query - a definition the query joins,
    /// a derived table it filters, a member of a set operation - the aggregate goes out in
    /// native SQL as before: joined as a definition, EF Core 10.0.10 reads the row
    /// DefaultIfEmpty() supplies into the value type of the count and fails over no rows
    /// ("Nullable object must have a value", measured 2026-12-15), and the other two were not
    /// worth a rule of their own.
    /// </summary>
    [Theory]
    [InlineData("WITH t AS (SELECT COUNT(*) AS N FROM {{schema}}.DifferentialProducts AS o WHERE o.ProductId > 100) SELECT p.ProductId AS ProductId, t.N AS N FROM {{schema}}.DifferentialProducts AS p CROSS JOIN t AS t")]
    [InlineData("SELECT s.N AS N FROM (SELECT COUNT(*) AS N, MAX(o.ProductId) AS M FROM {{schema}}.DifferentialProducts AS o WHERE o.ProductId > 100) AS s WHERE s.M IS NULL")]
    [InlineData("SELECT COUNT(*) AS N FROM {{schema}}.DifferentialProducts AS o UNION ALL SELECT COUNT(*) AS N FROM {{schema}}.DifferentialProducts AS p WHERE p.ProductId > 100")]
    public void APartOfALargerQueryGoesOutInNativeSql(string sql)
    {
        fixture.SkipIfUnavailable();

        var result = Convert(sql);

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        var method = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.CSharpQuery).Content;
        Assert.Contains("ctx.Database.SqlQuery<", method, StringComparison.Ordinal);
        Assert.DoesNotContain("DefaultIfEmpty", method, StringComparison.Ordinal);
    }

    /// <summary>
    /// The aggregates of the query itself over a definition it reads: the one group stands over
    /// the rows of the definition, over groups and over none.
    /// </summary>
    [Theory]
    [InlineData("OverGroups", "p.ProductId > 0", "4|2")]
    [InlineData("OverNoGroups", "p.ProductId > 100", "NULL|0")]
    public void TheAggregatesOfTheQueryStandOverADefinition(string name, string filter, string row)
    {
        var sql = "WITH t AS (SELECT p.IsDiscontinued AS D, COUNT(*) AS N FROM {{schema}}.DifferentialProducts AS p WHERE " + filter
            + " GROUP BY p.IsDiscontinued) SELECT MAX(t.N) AS Most, COUNT(*) AS Groups FROM t AS t";

        var expected = Direct(sql);
        Assert.Equal(new[] { row }, expected);
        Assert.Equal(expected, Translated(sql, "WholeResultAggregate_" + name, wholeQuery: false));
    }

    /// <summary>The rows of the EF Core artifact translated from the Dapper source, after the shape is checked.</summary>
    private List<string> Translated(string sql, string assembly, bool wholeQuery = true)
    {
        fixture.SkipIfUnavailable();

        var result = Convert(sql);

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        var method = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.CSharpQuery).Content;
        Assert.Contains(".DefaultIfEmpty()", method, StringComparison.Ordinal);
        if (wholeQuery)
        {
            Assert.Contains("N = r.N ?? 0", method, StringComparison.Ordinal);
            Assert.Contains(".GroupBy(p => 1)", method, StringComparison.Ordinal);
            Assert.Contains("Ids = r.Ids ?? 0", method, StringComparison.Ordinal);
            Assert.Contains("Weight = r.Weight,", method, StringComparison.Ordinal);
        }

        var compiled = GeneratedQueryCompiler.CompileOrFail(
            assembly,
            method,
            result.Sources.Where(s => s.ContentType == ConversionContentType.CSharpEntity).Select(s => s.Content),
            GeneratedQueryCompiler.EFCoreConsumerReferences,
            "using Microsoft.EntityFrameworkCore; using Shop;");

        var loaded = Assembly.Load(compiled);
        using var connection = fixture.OpenConnection();
        using var context = EFCoreAcceptance.OpenContext(loaded, connection);

        var query = loaded.GetTypes()
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Single(candidate => candidate.DeclaringType?.Name == "GeneratedQueries");

        var rows = new List<string>();
        foreach (var row in (IEnumerable)query.Invoke(null, [context])!)
        {
            rows.Add(string.Join("|", row.GetType().GetProperties().Select(property => Format(property.GetValue(row)))));
        }

        return rows;
    }

    /// <summary>The rows as SQL Server answers a query itself.</summary>
    private List<string> Direct(string sql)
    {
        fixture.SkipIfUnavailable();

        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql.Replace("{{schema}}", fixture.SchemaName);

        var rows = new List<string>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            rows.Add(string.Join("|", Enumerable.Range(0, reader.FieldCount).Select(i => Format(reader.IsDBNull(i) ? null : reader.GetValue(i)))));
        }

        return rows;
    }

    private static string Format(object? value) => value is null ? "NULL" : System.Convert.ToString(value, CultureInfo.InvariantCulture)!;
}
