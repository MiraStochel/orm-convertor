using System.Globalization;
using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EFCoreWrappers;
using HibernateWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using NHibernateWrappers;
using Tests.Database;

namespace Tests.Combined;

/// <summary>
/// A string compared with a smalldatetime or a datetime, or standing among the values of a
/// COALESCE or a CASE beside one, is the moment SQL Server converts it into (decision 234):
/// the server converts the string into the type of the column, rounding it to the minute or to
/// three hundredths of a second, and a target that writes a typed constant would compare the
/// moment as written. The builder template converts it when it types the string, and refuses
/// where the server would fail or no decimal spelling states the result. The second half of
/// the decision is the spelling: datetime and smalldatetime read a moment with a space by the
/// language of the connection, so T-SQL and HQL write it with a T. The facts of the server come
/// first; the conversion of the tool is then held to the server's over a series of strings.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class LegacyMomentTest(TestSchemaFixture fixture)
{
    private static EntityMap Orders()
    {
        var id = new Property { Name = "OrderID", Type = LangType.Scalar(ScalarType.Int) };
        var placed = new Property { Name = "PlacedAt", Type = LangType.Scalar(ScalarType.DateTime) };
        var stamped = new Property { Name = "StampedAt", Type = LangType.Scalar(ScalarType.DateTime) };
        var shipped = new Property { Name = "ShippedAt", Type = LangType.Scalar(ScalarType.DateTime) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Order", Properties = [id, placed, stamped, shipped] },
            Table = "Orders",
            Schema = "Sales",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "OrderID" },
                new PropertyMap { Property = placed, ColumnName = "PlacedAt", Type = DatabaseType.Timestamp, SourceSqlType = "smalldatetime", IsNullable = true },
                new PropertyMap { Property = stamped, ColumnName = "StampedAt", Type = DatabaseType.Timestamp, SourceSqlType = "datetime", IsNullable = true },
                new PropertyMap { Property = shipped, ColumnName = "ShippedAt", Type = DatabaseType.Timestamp, IsNullable = true },
            ],
        };
    }

    private static AbstractQueryBuilder Filtering(AbstractQueryBuilder builder, string predicate)
    {
        builder.EntityMaps = [Orders()];
        new DapperSqlQueryParser(() => builder).Parse(
            ConversionContentType.SqlQuery,
            $"SELECT o.OrderID AS Id FROM Sales.Orders AS o WHERE {predicate}");
        return builder;
    }

    private static AbstractQueryBuilder Projecting(AbstractQueryBuilder builder, string value)
    {
        builder.EntityMaps = [Orders()];
        new DapperSqlQueryParser(() => builder).Parse(
            ConversionContentType.SqlQuery,
            $"SELECT o.OrderID AS Id, {value} AS Moment FROM Sales.Orders AS o");
        return builder;
    }

    private static string Artifact(AbstractQueryBuilder builder, ConversionContentType type)
    {
        var outputs = builder.Build();
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        return outputs.Single(s => s.ContentType == type).Content;
    }

    private string? Scalar(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar() is string text ? text : null;
    }

    // ---- The facts of the server ---------------------------------------------------

    /// <summary>
    /// What SQL Server converts a string into for the two types: a smalldatetime to the
    /// minute, 29.998 s down and 29.999 s up; a datetime to its three hundredths of a second.
    /// An upgrade of the server that converted otherwise fails here.
    /// </summary>
    [Theory]
    [InlineData("smalldatetime", "2025-03-31T10:20:29.998", "2025-03-31 10:20:00.000")]
    [InlineData("smalldatetime", "2025-03-31T10:20:29.999", "2025-03-31 10:21:00.000")]
    [InlineData("smalldatetime", "2025-03-31T10:20:31", "2025-03-31 10:21:00.000")]
    [InlineData("smalldatetime", "2025-03-31T23:59:59.5", "2025-04-01 00:00:00.000")]
    [InlineData("datetime", "2025-03-31T10:20:30.002", "2025-03-31 10:20:30.003")]
    [InlineData("datetime", "2025-03-31T10:20:30.005", "2025-03-31 10:20:30.007")]
    [InlineData("datetime", "2025-03-31T10:20:30.999", "2025-03-31 10:20:31.000")]
    [InlineData("datetime", "2025-03-31T10:20:30.12", "2025-03-31 10:20:30.120")]
    public void TheServerConvertsTheStringIntoTheTypeOfTheColumn(string type, string text, string converted)
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(converted, Scalar($"SELECT CONVERT(varchar(30), CAST('{text}' AS {type}), 121)"));
    }

    /// <summary>
    /// Where the server fails: more than three digits of a second, and a moment outside the
    /// range of the type. The cast fails as a comparison with the column would.
    /// </summary>
    [Theory]
    [InlineData("smalldatetime", "2025-03-31T10:20:29.1234")]
    [InlineData("smalldatetime", "2079-06-06T23:59:30")]
    [InlineData("smalldatetime", "1899-12-31T00:00:00")]
    [InlineData("datetime", "2025-03-31T10:20:30.1225")]
    [InlineData("datetime", "1700-01-01T00:00:00")]
    public void TheServerFailsOnAStringTheTypeCannotHold(string type, string text)
    {
        fixture.SkipIfUnavailable();

        Assert.Null(Scalar($"SELECT CONVERT(varchar(30), TRY_CAST('{text}' AS {type}), 121)"));
    }

    /// <summary>
    /// Why the conversion matters: the comparison with a string differs from the one with a
    /// typed constant of the moment as written, which is how Hibernate writes it - a
    /// smalldatetime of 10:21 is not greater than '10:20:31' and is greater than the constant;
    /// a datetime of .123 holds .1233333, equal to the string and not to the constant. A
    /// moment the type holds exactly compares the same either way, and against a datetime2
    /// the string is not rounded to the scale of the column.
    /// </summary>
    [Fact]
    public void TheComparisonWithAStringDiffersFromTheOneWithATypedConstant()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(
            "0 1 1 1 0 1 1 1",
            Scalar(
                """
                DECLARE @held smalldatetime = '2025-03-31T10:21:00', @stamp datetime = '2025-03-31T10:20:30.123',
                        @even datetime = '2025-03-31T10:20:30.12', @second datetime2(0) = '2025-03-31T10:20:31';
                SELECT CONCAT_WS(' ',
                    CASE WHEN @held > '2025-03-31T10:20:31' THEN 1 ELSE 0 END,
                    CASE WHEN @held > CAST('2025-03-31 10:20:31.000000' AS datetimeoffset) THEN 1 ELSE 0 END,
                    CASE WHEN @held = CAST('2025-03-31 10:21:00.000000' AS datetimeoffset) THEN 1 ELSE 0 END,
                    CASE WHEN @stamp = '2025-03-31T10:20:30.123' THEN 1 ELSE 0 END,
                    CASE WHEN @stamp = CAST('2025-03-31 10:20:30.123' AS datetimeoffset) THEN 1 ELSE 0 END,
                    CASE WHEN @even = '2025-03-31T10:20:30.12' THEN 1 ELSE 0 END,
                    CASE WHEN @even = CAST('2025-03-31 10:20:30.12' AS datetimeoffset) THEN 1 ELSE 0 END,
                    CASE WHEN @second > '2025-03-31T10:20:30.5' THEN 1 ELSE 0 END);
                """));
    }

    /// <summary>
    /// The type a value computed from such a column has: DATEADD keeps it, COALESCE and CASE
    /// take the type of highest precedence among their moments - datetime2 before datetime
    /// before smalldatetime - and convert the string into it.
    /// </summary>
    [Theory]
    [InlineData("DATEADD(day, 1, @held)", "smalldatetime")]
    [InlineData("COALESCE(@held, '2025-03-31T10:20:31')", "smalldatetime")]
    [InlineData("CASE WHEN 1 = 1 THEN '2025-03-31T10:20:31' ELSE @held END", "smalldatetime")]
    [InlineData("COALESCE(@held, @stamp, '2025-03-31T10:20:31')", "datetime")]
    [InlineData("COALESCE(@held, @shipped, '2025-03-31T10:20:31')", "datetime2")]
    public void AComputedValueHasTheTypeOfItsMomentsByPrecedence(string value, string type)
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(
            type,
            Scalar(
                $"""
                DECLARE @held smalldatetime = '2025-03-31T10:21:00', @stamp datetime = '2025-03-31T10:20:30', @shipped datetime2(7) = '2025-03-31T10:20:30';
                SELECT CAST(SQL_VARIANT_PROPERTY({value}, 'BaseType') AS varchar(32));
                """));
    }

    /// <summary>
    /// datetime and smalldatetime read a moment with a space, and a date alone, by the
    /// DATEFORMAT of the language of the connection: under British English year, day, month.
    /// The form with a T reads the same under every language, and datetime2 reads both.
    /// </summary>
    [Fact]
    public void DatetimeReadsAMomentWithASpaceByTheLanguageOfTheConnection()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(
            "2025-04-03 2025-04-03 2025-03-04 2025-03-04 2025-03-04",
            Scalar(
                """
                SET LANGUAGE British;
                DECLARE @result varchar(80) = CONCAT_WS(' ',
                    CONVERT(varchar(10), CAST('2025-03-04 10:20:30' AS datetime), 23),
                    CONVERT(varchar(10), CAST('2025-03-04 10:20:00' AS smalldatetime), 23),
                    CONVERT(varchar(10), CAST('2025-03-04T10:20:30' AS datetime), 23),
                    CONVERT(varchar(10), CAST('2025-03-04T10:20:00' AS smalldatetime), 23),
                    CONVERT(varchar(10), CAST('2025-03-04 10:20:30' AS datetime2), 23));
                SET LANGUAGE us_english;
                SELECT @result;
                """));
    }

    /// <summary>
    /// What is left open (decision 234): SQL Server reads the ODBC escape the JPQL target
    /// writes, <c>{ts '…'}</c>, as a datetime literal and rounds its fraction to three
    /// hundredths of a second. Whether EclipseLink hands the escape to the server unchanged is
    /// not measured; where it does, a datetime2 column is compared with the rounded value.
    /// </summary>
    [Fact]
    public void TheServerReadsAnOdbcTimestampAsADatetime()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(
            "datetime 2025-03-31 10:20:30.127",
            Scalar(
                """
                SELECT CONCAT_WS(' ',
                    CAST(SQL_VARIANT_PROPERTY({ts '2025-03-31 10:20:30.125'}, 'BaseType') AS varchar(32)),
                    CONVERT(varchar(30), {ts '2025-03-31 10:20:30.125'}, 121));
                """));
    }

    // ---- The conversion of the tool is the server's ----------------------------------

    /// <summary>
    /// <see cref="LegacyMoment.Convert"/> against the server over a series of strings around
    /// every boundary: where the tool converts, the server converts into the same moment;
    /// where the server fails, the tool refuses; where the tool refuses a datetime the server
    /// holds, the server's value lies off the hundredths of a second.
    /// </summary>
    [Fact]
    public void TheToolConvertsAsTheServerDoes()
    {
        fixture.SkipIfUnavailable();

        var texts = new List<string>
        {
            "2025-03-31T10:20:00", "2025-03-31T10:20:29", "2025-03-31T10:20:29.998", "2025-03-31T10:20:29.999",
            "2025-03-31T10:20:30", "2025-03-31T10:20:59.999", "2025-03-31T23:59:59.5", "2025-03-31T10:20:29.1234",
            "1900-01-01T00:00:00", "1899-12-31T23:59:59", "2079-06-06T23:59:29.998", "2079-06-06T23:59:29.999",
            "2079-06-06T23:59:30", "1753-01-01T00:00:00", "1752-12-31T23:59:59", "9999-12-31T23:59:59.997",
            "9999-12-31T23:59:59.999", "9999-12-31T23:59:59.998", "2025-03-31T10:20:30.1230", "2025-03-31T10:21",
        };
        texts.AddRange(Enumerable.Range(0, 1000).Where(ms => ms < 25 || ms > 985 || ms % 37 == 0)
            .Select(ms => $"2025-03-31T10:20:30.{ms:D3}"));

        foreach (var type in new[] { "smalldatetime", "datetime" })
        {
            var legacy = LegacyMoment.Of(type)!.Value;
            var values = string.Join(", ", texts.Select(t => $"('{t}')"));

            using var connection = fixture.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText =
                $"SELECT t, CONVERT(varchar(27), CAST(TRY_CAST(t AS {type}) AS datetime2(7)), 121) FROM (VALUES {values}) AS v(t)";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var text = reader.GetString(0);
                var server = reader.IsDBNull(1) ? null : reader.GetString(1);
                var tool = LegacyMoment.Convert(text, legacy, out var refusal);

                if (server is null)
                {
                    Assert.True(tool is null, $"{type} '{text}': the server fails, the tool gives '{tool}'.");
                }
                else if (tool is not null)
                {
                    Assert.True(
                        DateTime.Parse(tool, CultureInfo.InvariantCulture) == DateTime.Parse(server, CultureInfo.InvariantCulture),
                        $"{type} '{text}': the server converts into '{server}', the tool into '{tool}'.");
                }
                else if (refusal!.Contains("the range of", StringComparison.Ordinal))
                {
                    // The last minute of 1899, which the server takes for the first of 1900.
                    Assert.StartsWith("1899-12-31T23:59", text, StringComparison.Ordinal);
                }
                else
                {
                    Assert.Equal(LegacyMomentType.DateTime, legacy);
                    Assert.NotEqual(0, DateTime.Parse(server, CultureInfo.InvariantCulture).Ticks % (TimeSpan.TicksPerMillisecond * 10));
                    Assert.Contains("three hundredths", refusal, StringComparison.Ordinal);
                }
            }
        }
    }

    [Theory]
    [InlineData("smalldatetime", LegacyMomentType.SmallDateTime)]
    [InlineData("SmallDateTime", LegacyMomentType.SmallDateTime)]
    [InlineData("[datetime]", LegacyMomentType.DateTime)]
    [InlineData("DATETIME", LegacyMomentType.DateTime)]
    [InlineData("datetime2(3)", null)]
    [InlineData("datetimeoffset", null)]
    [InlineData("date", null)]
    [InlineData(null, null)]
    public void TheLiteralTypeNamesTheLegacyMoment(string? literal, LegacyMomentType? type)
        => Assert.Equal(type, LegacyMoment.Of(literal));

    // ---- The string becomes the converted moment ------------------------------------

    /// <summary>Every target writes the minute the server rounds to; T-SQL and HQL with a T.</summary>
    [Fact]
    public void AStringAgainstASmallDateTimeIsTheMinuteInEveryTarget()
    {
        const string Predicate = "o.PlacedAt > '2025-03-31 10:20:31'";

        Assert.Contains(
            "DateTime.Parse(\"2025-03-31 10:21:00\")",
            Artifact(Filtering(new EFCoreLinqQueryBuilder(), Predicate), ConversionContentType.CSharpQuery));

        Assert.Contains(
            "{ts '2025-03-31 10:21:00'}",
            Artifact(Filtering(new HibernateJpqlQueryBuilder(), Predicate), ConversionContentType.JpqlQuery));

        Assert.Contains(
            "o.PlacedAt > '2025-03-31T10:21:00'",
            Artifact(Filtering(new DapperSqlQueryBuilder(), Predicate), ConversionContentType.SqlQuery));

        Assert.Contains(
            "'2025-03-31T10:21:00'",
            Artifact(Filtering(new NHibernateHqlQueryBuilder(), Predicate), ConversionContentType.HqlQuery));
    }

    /// <summary>
    /// The conversion wherever the template types the string: beside the column, in a list,
    /// against DATEADD, a subquery and a COALESCE over it; against a datetime to the hundredth;
    /// against a datetime2 - a column without the literal - not at all.
    /// </summary>
    [Theory]
    [InlineData("o.PlacedAt > '2025-03-31 10:20:29.998'", "DateTime.Parse(\"2025-03-31 10:20:00\")")]
    [InlineData("'2025-03-31T23:59:59.5' < o.PlacedAt", "DateTime.Parse(\"2025-04-01 00:00:00\")")]
    [InlineData("o.PlacedAt IN ('2025-03-31 10:20:31', '2025-03-31')", "DateTime.Parse(\"2025-03-31 10:21:00\")")]
    [InlineData("DATEADD(day, 1, o.PlacedAt) > '2025-03-31 10:20:31'", "DateTime.Parse(\"2025-03-31 10:21:00\")")]
    [InlineData("(SELECT MAX(x.PlacedAt) FROM Sales.Orders AS x) > '2025-03-31 10:20:31'", "DateTime.Parse(\"2025-03-31 10:21:00\")")]
    [InlineData("COALESCE(o.PlacedAt, o.PlacedAt) > '2025-03-31 10:20:31'", "DateTime.Parse(\"2025-03-31 10:21:00\")")]
    [InlineData("o.StampedAt > '2025-03-31 10:20:30.12'", "DateTime.Parse(\"2025-03-31 10:20:30.12\")")]
    [InlineData("o.StampedAt > '2025-03-31 10:20:30.999'", "DateTime.Parse(\"2025-03-31 10:20:31\")")]
    [InlineData("o.ShippedAt > '2025-03-31 10:20:31.5'", "DateTime.Parse(\"2025-03-31 10:20:31.5\")")]
    [InlineData("COALESCE(o.PlacedAt, o.ShippedAt) > '2025-03-31 10:20:31'", "DateTime.Parse(\"2025-03-31 10:20:31\")")]
    public void TheStringIsTheMomentTheServerConvertsItInto(string predicate, string written)
        => Assert.Contains(written, Artifact(Filtering(new EFCoreLinqQueryBuilder(), predicate), ConversionContentType.CSharpQuery));

    /// <summary>
    /// Among the values of a COALESCE or a CASE beside such a column the conversion decides,
    /// a fraction of a second included; beside a datetime2 among them nothing is converted.
    /// </summary>
    [Theory]
    [InlineData("COALESCE(o.PlacedAt, '2025-03-31 10:20:31')", "o.PlacedAt ?? DateTime.Parse(\"2025-03-31 10:21:00\")")]
    [InlineData("COALESCE(o.PlacedAt, '2025-03-31 10:20:29.999')", "o.PlacedAt ?? DateTime.Parse(\"2025-03-31 10:21:00\")")]
    [InlineData("CASE WHEN o.OrderID > 5 THEN '2025-03-31 10:20:31' ELSE o.PlacedAt END", "DateTime.Parse(\"2025-03-31 10:21:00\")")]
    [InlineData("COALESCE(o.StampedAt, '2025-03-31 10:20:30.25')", "o.StampedAt ?? DateTime.Parse(\"2025-03-31 10:20:30.25\")")]
    [InlineData("COALESCE(o.PlacedAt, o.StampedAt, '2025-03-31 10:20:31')", "DateTime.Parse(\"2025-03-31 10:20:31\")")]
    [InlineData("COALESCE(o.PlacedAt, o.ShippedAt, '2025-03-31 10:20:31')", "DateTime.Parse(\"2025-03-31 10:20:31\")")]
    public void AmongTheValuesTheStringIsTheMomentOfTheirType(string value, string written)
        => Assert.Contains(written, Artifact(Projecting(new EFCoreLinqQueryBuilder(), value), ConversionContentType.CSharpQuery));

    /// <summary>
    /// Where the server would fail on the string, or converts it into a datetime no decimal
    /// spelling states, the artifact is refused with the string and the type named.
    /// </summary>
    [Theory]
    [InlineData("o.PlacedAt > '2025-03-31 10:20:29.1234'", "more than three digits of a second")]
    [InlineData("o.PlacedAt > '2025-03-31 10:20:29.1230'", "more than three digits of a second")]
    [InlineData("o.StampedAt > '2025-03-31T10:20'", "without seconds")]
    [InlineData("o.PlacedAt > '2079-06-06 23:59:30'", "the range of a smalldatetime")]
    [InlineData("o.PlacedAt < '1899-12-31'", "the range of a smalldatetime")]
    [InlineData("o.StampedAt > '2025-03-31 10:20:30.123'", "three hundredths of a second")]
    [InlineData("o.StampedAt > '1700-01-01'", "the range of a datetime")]
    public void AStringTheTypeCannotHoldRefusesTheArtifact(string predicate, string reason)
    {
        var builder = Filtering(new EFCoreLinqQueryBuilder(), predicate);

        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure
                && r.Feature == QueryFeature.Filtering
                && r.Reason.Contains("which is a ", StringComparison.Ordinal)
                && r.Reason.Contains(reason, StringComparison.Ordinal));
    }

    [Fact]
    public void AmongTheValuesAStringTheTypeCannotHoldRefusesTheArtifact()
    {
        var builder = Projecting(new DapperSqlQueryBuilder(), "COALESCE(o.StampedAt, '2025-03-31 10:20:30.123')");

        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure
                && r.Feature == QueryFeature.Expression
                && r.Reason.Contains("the others of which are a datetime", StringComparison.Ordinal)
                && r.Reason.Contains("three hundredths of a second", StringComparison.Ordinal));
    }

    // ---- The spelling into SQL ----------------------------------------------------

    /// <summary>
    /// T-SQL and HQL write a moment with a T, whichever form the source wrote, and read it
    /// back; LINQ and JPQL keep the model's spelling.
    /// </summary>
    [Theory]
    [InlineData("o.ShippedAt > '2025-03-04 10:20:30'")]
    [InlineData("o.ShippedAt > '2025-03-04T10:20:30'")]
    [InlineData("o.ShippedAt > '2025-03-04 10:20:30.000'")]
    public void SqlAndHqlWriteAMomentWithAT(string predicate)
    {
        var sql = Artifact(Filtering(new DapperSqlQueryBuilder(), predicate), ConversionContentType.SqlQuery);
        Assert.Contains("o.ShippedAt > '2025-03-04T10:20:30'", sql);

        Assert.Contains(
            "'2025-03-04T10:20:30'",
            Artifact(Filtering(new NHibernateHqlQueryBuilder(), predicate), ConversionContentType.HqlQuery));

        var back = new EFCoreLinqQueryBuilder { EntityMaps = [Orders()] };
        new DapperSqlQueryParser(() => back).Parse(ConversionContentType.SqlQuery, sql);
        Assert.Contains("DateTime.Parse(\"2025-03-04 10:20:30\")", Artifact(back, ConversionContentType.CSharpQuery));
    }
}
