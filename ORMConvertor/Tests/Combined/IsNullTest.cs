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
using MyBatisWrappers;
using NHibernateWrappers;
using Tests.Database;

namespace Tests.Combined;

/// <summary>
/// T-SQL's ISNULL (decision 252). Its value has the type of the first argument, into which
/// SQL Server converts the replacement - cut to the width of a text, padded to a fixed
/// width, truncated to a whole number, rounded to the scale of a decimal or the precision of
/// a moment, a date without its time, an overflow error -, where COALESCE takes the type of
/// highest precedence among its arguments. The first half measures that over the SQL Server
/// of the suite; the second holds what the tool writes: ISNULL in SQL, the target's COALESCE
/// where the gate shows the two return the same value, and native SQL everywhere else.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class IsNullTest(TestSchemaFixture fixture)
{
    // ---- the server ----------------------------------------------------------------------

    /// <summary>The value of ISNULL and of COALESCE over a NULL of the declared type, as text.</summary>
    [Theory]
    [InlineData("char(2)", "'unknown'", "un", "unknown")]
    [InlineData("varchar(3)", "'abcdef'", "abc", "abcdef")]
    [InlineData("char(5)", "'ab'", "ab   ", "ab")]
    [InlineData("int", "2.7", "2", "2.7")]
    [InlineData("decimal(5,2)", "1.239", "1.24", "1.239")]
    [InlineData("datetime", "CAST('2025-03-31T10:20:30.1234567' AS datetime2)", "2025-03-31 10:20:30.123", "2025-03-31 10:20:30.1234567")]
    [InlineData("date", "CAST('2025-03-31T10:20:30' AS datetime)", "2025-03-31", "2025-03-31 10:20:30.000")]
    [InlineData("float", "1.5", "1.5", "1.5")]
    [InlineData("int", "0", "0", "0")]
    [InlineData("varchar(3)", "''", "", "")]
    public void IsNullHasTheTypeOfItsFirstArgument(string type, string replacement, string isNull, string coalesce)
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(isNull, Scalar($"DECLARE @v {type} = NULL; SELECT CONVERT(varchar(40), ISNULL(@v, {replacement}), 121);"));
        Assert.Equal(coalesce, Scalar($"DECLARE @v {type} = NULL; SELECT CONVERT(varchar(40), COALESCE(@v, {replacement}), 121);"));
    }

    /// <summary>A replacement the type of the first argument cannot hold is an error of ISNULL, and a value of COALESCE.</summary>
    [Fact]
    public void AReplacementOutsideTheRangeIsAnOverflow()
    {
        fixture.SkipIfUnavailable();

        Assert.ThrowsAny<Exception>(() => Scalar("DECLARE @v tinyint = NULL; SELECT ISNULL(@v, 300);"));
        Assert.Equal("300", Scalar("DECLARE @v tinyint = NULL; SELECT CONVERT(varchar(40), COALESCE(@v, 300));"));
    }

    private string Scalar(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return Convert.ToString(command.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
    }

    // ---- what the tool writes ------------------------------------------------------------

    private static EntityMap Members()
    {
        Property Scalar(string name, ScalarType type) => new() { Name = name, Type = LangType.Scalar(type, isNullable: true) };

        var id = new Property { Name = "MemberId", Type = LangType.Scalar(ScalarType.Int) };
        var country = Scalar("Country", ScalarType.String);
        var city = Scalar("City", ScalarType.String);
        var nickname = Scalar("Nickname", ScalarType.String);
        var rating = Scalar("Rating", ScalarType.Int);
        var balance = Scalar("Balance", ScalarType.Decimal);
        var joined = Scalar("JoinedAt", ScalarType.DateTime);

        return new EntityMap
        {
            Entity = new Entity { Name = "Member", Properties = [id, country, city, nickname, rating, balance, joined] },
            Table = "Members",
            Schema = "Club",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "MemberId" },
                new PropertyMap { Property = country, ColumnName = "Country", Type = DatabaseType.Char, Length = 2 },
                new PropertyMap { Property = city, ColumnName = "City", Length = 20 },
                new PropertyMap { Property = nickname, ColumnName = "Nickname" },
                new PropertyMap { Property = rating, ColumnName = "Rating" },
                new PropertyMap { Property = balance, ColumnName = "Balance", Precision = 7, Scale = 2 },
                new PropertyMap { Property = joined, ColumnName = "JoinedAt" },
            ],
        };
    }

    public static TheoryData<string> Targets => new() { "Dapper", "MyBatis", "EFCore", "NHibernate", "Hibernate", "EclipseLink" };

    private static AbstractQueryBuilder Builder(string target) => target switch
    {
        "Dapper" => new DapperSqlQueryBuilder(),
        "MyBatis" => new MyBatisSqlQueryBuilder(),
        "EFCore" => new EFCoreLinqQueryBuilder(),
        "NHibernate" => new NHibernateHqlQueryBuilder(),
        "Hibernate" => new HibernateJpqlQueryBuilder(),
        _ => new EclipseLinkJpqlQueryBuilder(),
    };

    private static (AbstractQueryBuilder Builder, string Output) Translate(string target, string projection)
    {
        var builder = Builder(target);
        builder.EntityMaps = [Members()];
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, $"SELECT m.MemberId, {projection} AS Shown FROM Club.Members AS m", [Members()]);
        var output = string.Join("\n", builder.Build().Select(s => s.Content));
        return (builder, output);
    }

    /// <summary>Where the value of ISNULL may differ from COALESCE's, a target that writes SQL keeps ISNULL and every other target writes the query in native SQL with it.</summary>
    [Theory]
    [MemberData(nameof(Targets))]
    public void AnIsNullThatMayDifferFromCoalesceStaysIsNull(string target)
    {
        foreach (var projection in (string[])["ISNULL(m.Country, 'unknown')", "ISNULL(m.Country, 'x')", "ISNULL(m.City, 'a replacement too long')", "ISNULL(m.Nickname, 'n/a')", "ISNULL(m.Rating, 2.7)", "ISNULL(m.Balance, 1.239)", "ISNULL(m.JoinedAt, CURRENT_TIMESTAMP)"])
        {
            var (builder, output) = Translate(target, projection);

            Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
            Assert.Contains("ISNULL(m.", output, StringComparison.Ordinal);
            if (target is not ("Dapper" or "MyBatis"))
            {
                Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Fallback && r.Feature == QueryFeature.Expression);
            }
        }
    }

    /// <summary>Where the gate shows ISNULL and COALESCE return the same value, every target writes its own COALESCE.</summary>
    [Theory]
    [MemberData(nameof(Targets))]
    public void AnIsNullThatIsCoalesceIsWrittenAsTheTargetsCoalesce(string target)
    {
        foreach (var projection in (string[])["ISNULL(m.Rating, 0)", "ISNULL(m.City, '')", "ISNULL(m.City, 'Brno')", "ISNULL(m.Country, 'CZ')", "ISNULL(m.Balance, 0)", "ISNULL(m.Balance, 100)", "ISNULL(m.JoinedAt, '2025-03-31T10:20:30')"])
        {
            var (builder, output) = Translate(target, projection);

            Assert.False(builder.Records.Any(r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback), projection);
            if (target is "Dapper" or "MyBatis")
            {
                Assert.Contains("ISNULL(m.", output, StringComparison.Ordinal);
            }
            else
            {
                Assert.DoesNotContain("ISNULL", output, StringComparison.Ordinal);
            }
        }
    }
}
