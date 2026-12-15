using System.Collections;
using System.Globalization;
using System.Reflection;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Verification;

namespace Tests.Combined;

/// <summary>
/// The fourth level over the units of decision 247: a difference in weeks and in milliseconds
/// and an addition of milliseconds, written by the EF Core target in its own language
/// (<c>EF.Functions.DateDiffWeek</c>, <c>DateDiffMillisecond</c>, <c>AddMilliseconds</c>; the
/// provider's facts in <c>EFCore/EFCoreDateUnitProviderTest</c>), answer over the orders of
/// the shared domain with the values SQL Server computes from the source. The shapes each
/// target writes are in <c>Combined/ExpressionVocabularyTest</c>.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class DateUnitTest(TestSchemaFixture fixture)
{
    private const string Units =
        "SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, "
        + "DATEDIFF(week, o.PlacedAt, '2025-03-01T00:00:00') AS Weeks, "
        + "DATEDIFF(millisecond, o.PlacedAt, DATEADD(day, 1, o.PlacedAt)) AS InADay, "
        + "DATEADD(millisecond, 250, o.PlacedAt) AS Later "
        + "FROM {{schema}}.ShopOrders AS o";

    [Fact]
    public void TheArtifactComputesTheValuesOfTheSource()
    {
        fixture.SkipIfUnavailable();

        var expected = Direct(Units);
        Assert.NotEmpty(expected);
        Assert.Contains(expected, row => row.Split('|')[3] == "86400000");
        Assert.True(expected.Select(row => row.Split('|')[2]).Distinct().Count() > 1, "The orders of the fixture span more than one week.");

        var result = ConversionHandler.Convert(
            ORMEnum.Dapper,
            ORMEnum.EFCore,
            [
                new() { Content = QueryShapeInputs.Read("entities/dapper/Shop.cs"), ContentType = ConversionContentType.CSharp },
                new() { Content = Units.Replace("{{schema}}", fixture.SchemaName), ContentType = ConversionContentType.SqlQuery },
            ],
            fixture.CatalogReader);

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        var method = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.CSharpQuery).Content;
        Assert.Contains("EF.Functions.DateDiffWeek(o.PlacedAt, ", method, StringComparison.Ordinal);
        Assert.Contains("EF.Functions.DateDiffMillisecond(o.PlacedAt, o.PlacedAt.AddDays(1))", method, StringComparison.Ordinal);
        Assert.Contains("o.PlacedAt.AddMilliseconds(250)", method, StringComparison.Ordinal);

        var compiled = GeneratedQueryCompiler.CompileOrFail(
            "DateUnit_Units",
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

        rows.Sort(StringComparer.Ordinal);
        Assert.Equal(expected, rows);
    }

    /// <summary>
    /// A whole number where a moment stands is not the day it names written as text (decision
    /// 249). With the number SQL Server converts the other moment into a datetime, whose
    /// thirds of a hundredth round the last millisecond of a day up into the next one; with the
    /// text of that day it does not. An order placed in that millisecond is therefore a day
    /// further from 1900-01-01 by the number than by the text - the reason the number stays a
    /// number and a target without one writes native SQL.
    /// </summary>
    [Fact]
    public void AWholeNumberInThePlaceOfAMomentIsNotItsDayAsText()
    {
        fixture.SkipIfUnavailable();

        const string moment = "CAST('2025-03-31T23:59:59.999' AS datetime2(3))";

        Assert.Equal(["45746"], Direct($"SELECT DATEDIFF(day, 0, {moment})"));
        Assert.Equal(["45745"], Direct($"SELECT DATEDIFF(day, '1900-01-01T00:00:00', {moment})"));
    }

    /// <summary>The rows as SQL Server answers the source query itself.</summary>
    private List<string> Direct(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql.Replace("{{schema}}", fixture.SchemaName);

        var rows = new List<string>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            rows.Add(string.Join("|", Enumerable.Range(0, reader.FieldCount).Select(i => Format(reader.IsDBNull(i) ? null : reader.GetValue(i)))));
        }

        rows.Sort(StringComparer.Ordinal);
        return rows;
    }

    private static string Format(object? value) => value switch
    {
        null => "NULL",
        DateTime moment => moment.ToString("O", CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture)!,
    };
}
