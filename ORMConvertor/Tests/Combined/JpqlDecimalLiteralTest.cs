using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EclipseLinkWrappers;
using HibernateWrappers;
using JakartaPersistence;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;

namespace Tests.Combined;

/// <summary>
/// A decimal literal in JPQL is the conversion of the literal into the decimal T-SQL types it as
/// (decision 260): Hibernate 7.4.5 hands arithmetic over a bare decimal literal over as a Double,
/// and EclipseLink 5.0.0 binds the literal as a float, so the server computes in floating point;
/// converted, the server computes the source's decimal and both hand it over as one (the Java
/// suite's DecimalLiteralClaimsTest of both packages). The shapes are those of the SEDE queries
/// s98005, s104035, s179026, s239739 and s596263. The conversion reads back as the literal.
/// </summary>
public class JpqlDecimalLiteralTest
{
    private static EntityMap Items()
    {
        var id = new Property { Name = "Id", Type = LangType.Scalar(ScalarType.Int) };
        var owner = new Property { Name = "OwnerId", Type = LangType.Scalar(ScalarType.Int) };
        var score = new Property { Name = "Score", Type = LangType.Scalar(ScalarType.Int, isNullable: true) };
        var up = new Property { Name = "Up", Type = LangType.Scalar(ScalarType.Int) };
        var down = new Property { Name = "Down", Type = LangType.Scalar(ScalarType.Int) };
        var comments = new Property { Name = "Comments", Type = LangType.Scalar(ScalarType.Int, isNullable: true) };
        return new EntityMap
        {
            Entity = new Entity { Name = "Item", Properties = [id, owner, score, up, down, comments] },
            Table = "Items",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "Id" },
                new PropertyMap { Property = owner, ColumnName = "OwnerId" },
                new PropertyMap { Property = score, ColumnName = "Score" },
                new PropertyMap { Property = up, ColumnName = "Up" },
                new PropertyMap { Property = down, ColumnName = "Down" },
                new PropertyMap { Property = comments, ColumnName = "Comments" },
            ],
        };
    }

    private static AbstractQueryBuilder Builder(ORMEnum target) => target switch
    {
        ORMEnum.Dapper => new DapperSqlQueryBuilder(),
        ORMEnum.Hibernate => new HibernateJpqlQueryBuilder(),
        ORMEnum.EclipseLink => new EclipseLinkJpqlQueryBuilder(),
        _ => throw new ArgumentOutOfRangeException(nameof(target), target, null),
    };

    private static AbstractQueryBuilder Sql(ORMEnum target, string sql)
    {
        var builder = Builder(target);
        builder.EntityMaps = [Items()];
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql, [Items()]);
        return builder;
    }

    private static AbstractQueryBuilder Jpql(ORMEnum target, string jpql, bool hibernate)
    {
        var builder = Builder(target);
        builder.EntityMaps = [Items()];
        JpqlQueryParser parser = hibernate
            ? new HibernateJpqlQueryParser(() => builder)
            : new EclipseLinkJpqlQueryParser(() => builder);
        parser.Parse(ConversionContentType.JpqlQuery, jpql, [Items()]);
        return builder;
    }

    /// <summary>The one query artifact, on one line, with neither a refusal nor an escape recorded.</summary>
    private static string Text(AbstractQueryBuilder builder)
    {
        var built = builder.Build();
        Assert.True(built.Count > 0, "No artifact:\n" + string.Join("\n", builder.Records.Select(r => $"[{r.Kind}/{r.Feature}] {r.Reason}")));
        Assert.DoesNotContain(builder.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);

        var query = built.FirstOrDefault(s => s.ContentType is ConversionContentType.SqlQuery or ConversionContentType.JpqlQuery) ?? built.First();
        return string.Join(" ", query.Content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()));
    }

    /// <summary>The precision and scale SQL Server gives a decimal literal, from its spelling (measured over LocalDB with SQL_VARIANT_PROPERTY).</summary>
    [Theory]
    [InlineData("0.0", 1, 1)]
    [InlineData("1.0", 2, 1)]
    [InlineData("100.0", 4, 1)]
    [InlineData("0.05", 2, 2)]
    [InlineData("00.50", 2, 2)]
    [InlineData(".5", 1, 1)]
    [InlineData("5.", 1, 0)]
    [InlineData("-1.5", 2, 1)]
    [InlineData("1.50", 3, 2)]
    [InlineData("0.000", 3, 3)]
    [InlineData("123456789012345678901234567890.12345678", 38, 8)]
    public void ALiteralHasThePrecisionAndScaleTSqlGivesIt(string text, int precision, int scale)
    {
        Assert.Equal((precision, scale), JpaDecimalLiteral.TypeOf(text));
    }

    /// <summary>A text that is no plain decimal number has no such type and is written as it stands.</summary>
    [Theory]
    [InlineData("1.0E6")]
    [InlineData("$1.50")]
    [InlineData("-")]
    [InlineData("")]
    [InlineData("1234567890123456789012345678901234567890.5")]
    public void AnotherTextHasNoDecimalType(string text)
    {
        Assert.Null(JpaDecimalLiteral.TypeOf(text));
    }

    /// <summary>Each literal of the SEDE shapes is converted into its own decimal, in the profile's name; the arithmetic around it stays as the source wrote it.</summary>
    [Theory]
    [InlineData(ORMEnum.Hibernate, "BigDecimal")]
    [InlineData(ORMEnum.EclipseLink, "DECIMAL")]
    public void EachJpaTargetConvertsADecimalLiteral(ORMEnum target, string type)
    {
        Assert.Contains(
            $"sum(d.Comments) * cast(1.0 as {type}(2,1)) / count(",
            Text(Sql(target, "SELECT d.OwnerId AS OwnerId, SUM(d.Comments) * 1.0 / COUNT(d.Id) AS R FROM Items AS d GROUP BY d.OwnerId")),
            StringComparison.Ordinal);
        Assert.Contains(
            $"round(d.Up * cast(1.0 as {type}(2,1)) / (d.Down + d.Up) * cast(100.0 as {type}(4,1)), 1) as P",
            Text(Sql(target, "SELECT d.Id AS Id, ROUND(d.Up * 1.0 / (d.Down + d.Up) * 100.0, 1) AS P FROM Items AS d WHERE d.Up + d.Down > 0")),
            StringComparison.Ordinal);
        Assert.Contains(
            $"cast(avg(d.Score + cast(0.0 as {type}(1,1))) as {type}(38,6)) as A",
            Text(Sql(target, "SELECT AVG(d.Score + 0.0) AS A FROM Items AS d WHERE d.OwnerId = 1")),
            StringComparison.Ordinal);
        Assert.Contains(
            $"sum(case when d.OwnerId = 1 then cast(1.0 as {type}(2,1)) else null end) as Q",
            Text(Sql(target, "SELECT SUM(CASE WHEN d.OwnerId = 1 THEN 1.0 END) AS Q FROM Items AS d")),
            StringComparison.Ordinal);
        Assert.Contains(
            $"d.Up * cast(-0.5 as {type}(1,1)) > cast(1.25 as {type}(3,2))",
            Text(Sql(target, "SELECT d.Id AS Id FROM Items AS d WHERE d.Up * -0.5 > 1.25")),
            StringComparison.Ordinal);
    }

    /// <summary>The average of an operation keeps the scale T-SQL gives it, over six places as well (decision 265).</summary>
    [Theory]
    [InlineData("AVG(d.Up * 0.1234567)", 7)]
    [InlineData("AVG(d.Up * 1.0 / d.Down)", 12)]
    [InlineData("AVG(d.Up * 1.0)", 6)]
    public void TheAverageOfAnOperationKeepsItsScale(string average, int scale)
    {
        Assert.Contains($"as BigDecimal(38,{scale})) as A", Text(Sql(ORMEnum.Hibernate, $"SELECT {average} AS A FROM Items AS d")), StringComparison.Ordinal);
        Assert.Contains($"as DECIMAL(38,{scale})) as A", Text(Sql(ORMEnum.EclipseLink, $"SELECT {average} AS A FROM Items AS d")), StringComparison.Ordinal);
    }

    /// <summary>A whole number and a floating-point literal are computed by the server in the type the source computes them in, and stay as they are.</summary>
    [Theory]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void OtherNumbersStayAsTheyAre(ORMEnum target)
    {
        var text = Text(Sql(target, "SELECT d.Id AS Id, d.Up * 2 AS W, d.Up * 1.0E6 AS F FROM Items AS d"));

        Assert.Contains("d.Up * 2 as W", text, StringComparison.Ordinal);
        Assert.Contains("d.Up * 1.0E6 as F", text, StringComparison.Ordinal);
        Assert.DoesNotContain("cast(", text, StringComparison.Ordinal);
    }

    /// <summary>The conversion of a decimal literal into its own decimal reads back as the literal, so the artifact as a source gives the query back.</summary>
    [Theory]
    [InlineData(true, "BigDecimal")]
    [InlineData(false, "DECIMAL")]
    public void TheConversionReadsBackAsTheLiteral(bool hibernate, string type)
    {
        var text = Text(Jpql(ORMEnum.Dapper, $"select d.Id as Id, round(d.Up * cast(1.0 as {type}(2,1)) / (d.Down + d.Up) * cast(100.0 as {type}(4,1)), 1) as P from Item d", hibernate));

        Assert.Contains("ROUND(d.Up * 1.0 / (d.Down + d.Up) * 100.0, 1) AS P", text, StringComparison.Ordinal);
        Assert.DoesNotContain("CAST", text, StringComparison.Ordinal);
    }

    /// <summary>The source's query, written into Hibernate and read back, is the source's query.</summary>
    [Fact]
    public void TheRoundTripThroughHibernateKeepsTheLiteral()
    {
        const string sql = "SELECT d.OwnerId AS OwnerId, SUM(d.Comments) * 1.0 / COUNT(d.Id) AS R FROM Items AS d GROUP BY d.OwnerId";
        var hibernate = Text(Sql(ORMEnum.Hibernate, sql));

        Assert.Equal(Text(Sql(ORMEnum.Dapper, sql)), Text(Jpql(ORMEnum.Dapper, hibernate, hibernate: true)));
    }

    /// <summary>A conversion into another size changes the type of the value, and is not read as the literal.</summary>
    [Fact]
    public void AConversionIntoAnotherSizeIsNotTheLiteral()
    {
        var builder = Jpql(ORMEnum.Dapper, "select d.Id as Id, d.Up * cast(1.0 as BigDecimal(10,4)) as P from Item d", hibernate: true);
        builder.Build();

        Assert.Contains(builder.Records, r => r.Reason.Contains("BigDecimal(10,4)", StringComparison.Ordinal));
    }
}
