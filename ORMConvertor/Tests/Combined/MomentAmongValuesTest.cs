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
/// A string literal among the values of a COALESCE or a CASE whose other values are moments
/// (decision 232). T-SQL and HQL write a moment as a string and their readers carry it as
/// one (decision 024); SQL Server gives the value of a COALESCE and of a CASE the type of
/// highest precedence among the arguments, which converts the string. The builder template
/// therefore types the literal by the values beside it, as it types one by the column of a
/// comparison, and a string compared with a value computed from moments takes its scalar
/// the same way. The first test holds the server to the fact the rule stands on.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class MomentAmongValuesTest(TestSchemaFixture fixture)
{
    private static EntityMap Customers()
    {
        var id = new Property { Name = "CustomerID", Type = LangType.Scalar(ScalarType.Int) };
        var name = new Property { Name = "CustomerName", Type = LangType.Scalar(ScalarType.String) };
        var opened = new Property { Name = "AccountOpenedDate", Type = LangType.Scalar(ScalarType.DateTime) };
        var closed = new Property { Name = "AccountClosedDate", Type = LangType.Scalar(ScalarType.DateTime) };
        var since = new Property { Name = "Since", Type = LangType.Scalar(ScalarType.Date) };
        var opensAt = new Property { Name = "OpensAt", Type = LangType.Scalar(ScalarType.TimeOfDay) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Customer", Properties = [id, name, opened, closed, since, opensAt] },
            Table = "Customers",
            Schema = "Sales",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "CustomerID" },
                new PropertyMap { Property = name, ColumnName = "CustomerName" },
                new PropertyMap { Property = opened, ColumnName = "AccountOpenedDate" },
                new PropertyMap { Property = closed, ColumnName = "AccountClosedDate", IsNullable = true },
                new PropertyMap { Property = since, ColumnName = "Since" },
                new PropertyMap { Property = opensAt, ColumnName = "OpensAt" },
            ],
        };
    }

    private static AbstractQueryBuilder Projecting(AbstractQueryBuilder builder, string value)
    {
        builder.EntityMaps = [Customers()];
        new DapperSqlQueryParser(() => builder).Parse(
            ConversionContentType.SqlQuery,
            $"SELECT c.CustomerID AS Id, {value} AS Moment FROM Sales.Customers AS c");
        return builder;
    }

    private static AbstractQueryBuilder Filtering(AbstractQueryBuilder builder, string predicate)
    {
        builder.EntityMaps = [Customers()];
        new DapperSqlQueryParser(() => builder).Parse(
            ConversionContentType.SqlQuery,
            $"SELECT c.CustomerID AS Id FROM Sales.Customers AS c WHERE {predicate}");
        return builder;
    }

    private static AbstractQueryBuilder ProjectingHql(AbstractQueryBuilder builder, string value)
    {
        builder.EntityMaps = [Customers()];
        new NHibernateHqlQueryParser(() => builder).Parse(
            ConversionContentType.HqlQuery,
            $"select c.CustomerID as Id, {value} as Moment from Customer c",
            [Customers()]);
        return builder;
    }

    private static string Artifact(AbstractQueryBuilder builder, ConversionContentType type)
    {
        var outputs = builder.Build();
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        return outputs.Single(s => s.ContentType == type).Content;
    }

    // ---- The fact of the server ------------------------------------------------------

    /// <summary>
    /// What SQL Server makes of the string: the value of the COALESCE, of the ISNULL the
    /// reader takes for one, and of the CASE has the type of the moment, wherever the string
    /// stands among the values, and the string is converted - a date alone to midnight, a
    /// fraction of a second rounded to the scale of the moment beside it, which is why the
    /// rule refuses one. An upgrade of the server that typed it otherwise fails here.
    /// </summary>
    [Theory]
    [InlineData("COALESCE(@moment, '2025-03-31')", "datetime2", "2025-03-31 00:00:00.000")]
    [InlineData("COALESCE('2025-03-31', @moment)", "datetime2", "2025-03-31 00:00:00.000")]
    [InlineData("ISNULL(@moment, '2025-03-31')", "datetime2", "2025-03-31 00:00:00.000")]
    [InlineData("CASE WHEN 1 = 1 THEN '2025-03-31 10:20:30' ELSE @moment END", "datetime2", "2025-03-31 10:20:30.000")]
    [InlineData("COALESCE(@date, '2025-03-31')", "date", "2025-03-31")]
    [InlineData("COALESCE(@time, '10:20:30')", "time", "10:20:30")]
    [InlineData("COALESCE(@moment, '2025-03-31 10:20:30.1239')", "datetime2", "2025-03-31 10:20:30.124")]
    public void TheServerGivesTheValueTheTypeOfTheMomentAndConvertsTheString(string value, string type, string converted)
    {
        fixture.SkipIfUnavailable();

        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText =
            $"""
            DECLARE @moment datetime2(3) = NULL, @date date = NULL, @time time(0) = NULL;
            SELECT CAST(SQL_VARIANT_PROPERTY({value}, 'BaseType') AS varchar(32)), CONVERT(varchar(32), {value}, 121);
            """;

        using var reader = command.ExecuteReader();
        Assert.True(reader.Read());
        Assert.Equal(type, reader.GetString(0));
        Assert.Equal(converted, reader.GetString(1));
    }

    /// <summary>
    /// What the typing of a string as a moment does not carry: against a smalldatetime the
    /// server converts the string into the type of the column and rounds it to the minute, so
    /// the comparison differs from the one with a typed constant of the same moment, which is
    /// how Hibernate writes it. Against a datetime2 it does not round the string to the scale
    /// of the column, which is why a fraction of a second stays in a comparison and is
    /// refused among the values of a COALESCE or a CASE only.
    /// </summary>
    [Fact]
    public void TheServerRoundsAStringComparedWithASmallDateTimeToTheMinute()
    {
        fixture.SkipIfUnavailable();

        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            DECLARE @held smalldatetime = '2025-03-31 10:21', @second datetime2(0) = '2025-03-31 10:20:31';
            SELECT CASE WHEN @held > '2025-03-31 10:20:31' THEN 1 ELSE 0 END,
                   CASE WHEN @held > CAST('2025-03-31 10:20:31.000000' AS datetimeoffset) THEN 1 ELSE 0 END,
                   CASE WHEN @second > '2025-03-31 10:20:30.5' THEN 1 ELSE 0 END;
            """;

        using var reader = command.ExecuteReader();
        Assert.True(reader.Read());
        Assert.Equal(0, reader.GetInt32(0));
        Assert.Equal(1, reader.GetInt32(1));
        Assert.Equal(1, reader.GetInt32(2));
    }

    // ---- The literal becomes the moment in every target ---------------------------

    [Fact]
    public void AStringBesideAMomentInCoalesceIsWrittenAsAMomentByEveryTarget()
    {
        const string Value = "COALESCE(c.AccountClosedDate, '2025-03-31')";

        Assert.Contains(
            "c.AccountClosedDate ?? DateTime.Parse(\"2025-03-31 00:00:00\"))",
            Artifact(Projecting(new EFCoreLinqQueryBuilder(), Value), ConversionContentType.CSharpQuery));

        Assert.Contains(
            "coalesce(c.AccountClosedDate, {ts '2025-03-31 00:00:00'})",
            Artifact(Projecting(new HibernateJpqlQueryBuilder(), Value), ConversionContentType.JpqlQuery));

        Assert.Contains(
            "COALESCE(c.AccountClosedDate, '2025-03-31 00:00:00')",
            Artifact(Projecting(new DapperSqlQueryBuilder(), Value), ConversionContentType.SqlQuery));

        Assert.Contains(
            "coalesce(c.AccountClosedDate, '2025-03-31 00:00:00')",
            Artifact(Projecting(new NHibernateHqlQueryBuilder(), Value), ConversionContentType.HqlQuery));
    }

    /// <summary>HQL writes the moment as a string too, and its reader carries it the same way.</summary>
    [Fact]
    public void TheStringOfAnHqlSourceIsTypedTheSameWay()
    {
        var builder = ProjectingHql(new EFCoreLinqQueryBuilder(), "coalesce(c.AccountClosedDate, '2025-03-31')");

        Assert.Contains(
            "c.AccountClosedDate ?? DateTime.Parse(\"2025-03-31 00:00:00\"))",
            Artifact(builder, ConversionContentType.CSharpQuery));
    }

    /// <summary>
    /// LINQ states the moment itself, and where C# types the value beside it as one that
    /// holds a value - the outer side of a join - it lifts it for <c>??</c>. The lift is
    /// what the LINQ writer puts there, converts nothing and reads as the value, so the
    /// reader takes back the form the writer gives.
    /// </summary>
    [Theory]
    [InlineData("(DateTime?)c.AccountOpenedDate ?? new DateTime(2025, 3, 31)", "COALESCE(c.AccountOpenedDate, '2025-03-31 00:00:00')")]
    [InlineData("(DateOnly?)c.Since ?? c.Since", "COALESCE(c.Since, c.Since)")]
    [InlineData("(TimeOnly?)c.OpensAt ?? c.OpensAt", "COALESCE(c.OpensAt, c.OpensAt)")]
    [InlineData("c.AccountClosedDate ?? new DateTime(2025, 3, 31)", "COALESCE(c.AccountClosedDate, '2025-03-31 00:00:00')")]
    public void TheLiftOfAMomentInLinqReadsAsTheValue(string value, string written)
    {
        var builder = new DapperSqlQueryBuilder { EntityMaps = [Customers()] };
        new EFCoreLinqQueryParser(() => builder).Parse(
            ConversionContentType.CSharpQuery,
            $$"""
            public void Query()
            {
                var q = ctx.Customers.Select(c => new { Id = c.CustomerID, Moment = {{value}} }).ToList();
            }
            """,
            [Customers()]);

        Assert.Contains(written, Artifact(builder, ConversionContentType.SqlQuery));
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Loss);

        var back = new EFCoreLinqQueryBuilder { EntityMaps = [Customers()] };
        new DapperSqlQueryParser(() => back).Parse(
            ConversionContentType.SqlQuery,
            $"SELECT c.CustomerID AS Id, {written} AS Moment FROM Sales.Customers AS c");
        Assert.Contains("??", Artifact(back, ConversionContentType.CSharpQuery));
    }

    /// <summary>
    /// The position of the string decides nothing, as it decides nothing on the server; a
    /// CASE is typed as a COALESCE is; and the scalar is that of the values beside - a date
    /// beside a Date, a time of day beside a TimeOfDay.
    /// </summary>
    [Theory]
    [InlineData("COALESCE('2025-03-31', c.AccountClosedDate)", "DateTime.Parse(\"2025-03-31 00:00:00\")")]
    [InlineData("CASE WHEN c.CustomerID > 5 THEN '2025-03-31 10:20' ELSE c.AccountOpenedDate END", "DateTime.Parse(\"2025-03-31 10:20:00\")")]
    [InlineData("CASE WHEN c.CustomerID > 5 THEN c.AccountOpenedDate WHEN c.CustomerID > 2 THEN '2025-03-31' ELSE '2025-04-30' END", "DateTime.Parse(\"2025-04-30 00:00:00\")")]
    [InlineData("COALESCE(c.Since, '2025-03-31')", "DateOnly.Parse(\"2025-03-31\")")]
    [InlineData("COALESCE(c.OpensAt, '08:30')", "TimeOnly.Parse(\"08:30:00\")")]
    [InlineData("COALESCE(c.AccountClosedDate, COALESCE(c.AccountOpenedDate, '2025-03-31'))", "DateTime.Parse(\"2025-03-31 00:00:00\")")]
    [InlineData("DATEDIFF(day, c.AccountOpenedDate, COALESCE(c.AccountClosedDate, '2025-03-31'))", "DateTime.Parse(\"2025-03-31 00:00:00\")")]
    public void TheStringTakesTheScalarOfTheValuesBesideItWhereverItStands(string value, string written)
    {
        var artifact = Artifact(Projecting(new EFCoreLinqQueryBuilder(), value), ConversionContentType.CSharpQuery);

        Assert.Contains(written, artifact);
        Assert.DoesNotContain(" \"2025-03-31\"", artifact);
    }

    // ---- A string compared with a value computed from moments -----------------

    /// <summary>
    /// The value of such an expression is a moment, so the string it is compared with is
    /// one as the string compared with a column is (decision 024) - on either side, and
    /// under DATEADD as under COALESCE; LINQ would otherwise compare a DateTime with a string.
    /// </summary>
    [Theory]
    [InlineData("COALESCE(c.AccountClosedDate, '2025-03-31') > '2025-01-01'")]
    [InlineData("'2025-01-01' < COALESCE(c.AccountClosedDate, '2025-03-31')")]
    [InlineData("DATEADD(day, 1, c.AccountOpenedDate) > '2025-01-01'")]
    [InlineData("CASE WHEN c.CustomerID > 5 THEN c.AccountOpenedDate ELSE c.AccountClosedDate END > '2025-01-01'")]
    public void AStringComparedWithAValueComputedFromMomentsIsAMoment(string predicate)
    {
        var linq = Artifact(Filtering(new EFCoreLinqQueryBuilder(), predicate), ConversionContentType.CSharpQuery);
        Assert.Contains("DateTime.Parse(\"2025-01-01 00:00:00\")", linq);
        Assert.DoesNotContain("\"2025-01-01\"", linq);

        var jpql = Artifact(Filtering(new HibernateJpqlQueryBuilder(), predicate), ConversionContentType.JpqlQuery);
        Assert.Contains("{ts '2025-01-01 00:00:00'}", jpql);
        Assert.DoesNotContain("'2025-01-01'", jpql.Replace("{ts '2025-01-01 00:00:00'}", string.Empty));
    }

    /// <summary>A value that is no moment leaves the string a string: a count of days is a number.</summary>
    [Fact]
    public void AStringComparedWithAValueOfAnotherScalarStaysAString()
    {
        var builder = Filtering(new DapperSqlQueryBuilder(), "UPPER(c.CustomerName) = '2025-01-01'");

        Assert.Contains("UPPER(c.CustomerName) = '2025-01-01'", Artifact(builder, ConversionContentType.SqlQuery));
    }

    // ---- What stays as it was ------------------------------------------------------

    /// <summary>Beside text the string is text, whatever it reads as.</summary>
    [Fact]
    public void AStringBesideTextStaysAString()
    {
        var builder = Projecting(new EFCoreLinqQueryBuilder(), "COALESCE(c.CustomerName, '2025-03-31')");

        Assert.Contains("\"2025-03-31\"", Artifact(builder, ConversionContentType.CSharpQuery));
    }

    /// <summary>
    /// The rule types a string only where the values beside it agree on one temporal scalar:
    /// a text column among them, or a date beside a date with a time of day, is the mix the
    /// gate of decision 107 refuses, and it refuses it as before.
    /// </summary>
    [Theory]
    [InlineData("COALESCE(c.AccountClosedDate, c.CustomerName, '2025-03-31')")]
    [InlineData("COALESCE(c.AccountClosedDate, c.Since, '2025-03-31')")]
    [InlineData("COALESCE(c.AccountClosedDate, 5)")]
    public void ValuesThatDoNotAgreeOnOneScalarAreRefusedAsBefore(string value)
    {
        var builder = Projecting(new EFCoreLinqQueryBuilder(), value);

        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure
                && r.Feature == QueryFeature.Expression
                && r.Reason.Contains("do not unify", StringComparison.Ordinal));
    }

    /// <summary>
    /// A string the scalar cannot read is refused by name, as beside a comparison: the server
    /// would fail on it at run time, or cut it in silence - a time of day beside a Date, and
    /// a fraction of a second, which it rounds to a scale the model does not carry.
    /// </summary>
    [Theory]
    [InlineData("COALESCE(c.AccountClosedDate, 'n/a')", "'n/a'")]
    [InlineData("COALESCE(c.AccountClosedDate, '31.3.2025')", "'31.3.2025'")]
    [InlineData("CASE WHEN c.CustomerID > 5 THEN 'never' ELSE c.AccountOpenedDate END", "'never'")]
    [InlineData("COALESCE(c.Since, '2025-03-31 10:00')", "'2025-03-31 10:00'")]
    [InlineData("COALESCE(c.AccountClosedDate, '2025-03-31 10:20:30.5')", "'2025-03-31 10:20:30.5'")]
    [InlineData("COALESCE(c.OpensAt, '08:30:00.25')", "'08:30:00.25'")]
    public void AStringThatIsNoMomentRefusesTheArtifact(string value, string named)
    {
        var builder = Projecting(new DapperSqlQueryBuilder(), value);

        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure
                && r.Feature == QueryFeature.Expression
                && r.Reason.Contains($"The string {named} stands among the values", StringComparison.Ordinal));
    }

    [Fact]
    public void AStringComparedWithAComputedMomentThatIsNoMomentRefusesTheArtifact()
    {
        var builder = Filtering(new DapperSqlQueryBuilder(), "DATEADD(day, 1, c.AccountOpenedDate) > 'tomorrow'");

        Assert.Empty(builder.Build());
        Assert.Contains(
            builder.Records,
            r => r.Kind == ConversionRecordKind.Failure
                && r.Feature == QueryFeature.Filtering
                && r.Reason.Contains("the value 'DateAdd(", StringComparison.Ordinal));
    }
}
