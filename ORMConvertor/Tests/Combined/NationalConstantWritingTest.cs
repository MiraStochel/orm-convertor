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

namespace Tests.Combined;

/// <summary>
/// How the targets write a text outside ASCII (decision 239): SQL as a national literal, a
/// text in ASCII as before; NHibernate and Hibernate, whose query languages hand the literal
/// over without N, in native SQL; EclipseLink in JPQL, which binds the constant, and in native
/// SQL only under the hint that writes its literals inline; EF Core in LINQ. What the server
/// and the frameworks do is measured by <c>Combined/NationalConstantTest</c>,
/// <c>hibernate/NationalConstantClaimsTest</c> and <c>eclipselink/InlineParameterClaimsTest</c>.
/// </summary>
public class NationalConstantWritingTest
{
    private static EntityMap Labels()
    {
        var id = new Property { Name = "LabelId", Type = LangType.Scalar(ScalarType.Int) };
        var text = new Property { Name = "Text", Type = LangType.Scalar(ScalarType.String) };
        var quantity = new Property { Name = "Quantity", Type = LangType.Scalar(ScalarType.Int) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Label", Properties = [id, text, quantity] },
            Table = "Labels",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "LabelId" },
                new PropertyMap { Property = text, ColumnName = "Text" },
                new PropertyMap { Property = quantity, ColumnName = "Quantity" },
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
        builder.EntityMaps = [Labels()];
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql, [Labels()]);
        return builder;
    }

    /// <summary>Every artifact of the query, with the records, which must not refuse it.</summary>
    private static (string Text, IReadOnlyList<ConversionRecord> Records) Built(AbstractQueryBuilder builder)
    {
        var built = builder.Build();
        Assert.True(built.Count > 0, string.Join("\n", builder.Records.Select(r => $"[{r.Kind}/{r.Feature}] {r.Reason}")));
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        return (string.Join("\n", built.Select(s => s.Content)), builder.Records);
    }

    private static bool FellBack(IReadOnlyList<ConversionRecord> records)
        => records.Any(r => r.Kind == ConversionRecordKind.Fallback && r.Feature == QueryFeature.Expression
            && r.Reason.Contains("outside ASCII", StringComparison.Ordinal));

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.MyBatis)]
    public void SqlWritesANationalLiteralOutsideAscii(ORMEnum target)
    {
        Assert.Contains("l.Text = N'Žluťoučký'", Built(Sql(target, "SELECT l.LabelId FROM Labels AS l WHERE l.Text = N'Žluťoučký'")).Text, StringComparison.Ordinal);
        Assert.Contains("l.Text = N'Žluťoučký'", Built(Sql(target, "SELECT l.LabelId FROM Labels AS l WHERE l.Text = 'Žluťoučký'")).Text, StringComparison.Ordinal);
        Assert.Contains("l.Text = N'O''Brien ť'", Built(Sql(target, "SELECT l.LabelId FROM Labels AS l WHERE l.Text = N'O''Brien ť'")).Text, StringComparison.Ordinal);

        var plain = Built(Sql(target, "SELECT l.LabelId FROM Labels AS l WHERE l.Text = N'plain'")).Text;
        Assert.Contains("l.Text = 'plain'", plain, StringComparison.Ordinal);
        Assert.DoesNotContain("N'", plain, StringComparison.Ordinal);
    }

    [Fact]
    public void SqlWritesASeparatorAndAnEscapeOutsideAsciiNational()
    {
        Assert.Contains("STRING_AGG(l.Text, N' – ')", Built(Sql(ORMEnum.Dapper, "SELECT STRING_AGG(l.Text, N' – ') AS Texts FROM Labels AS l")).Text, StringComparison.Ordinal);
        Assert.Contains("LIKE N'Žluť%' ESCAPE N'§'", Built(Sql(ORMEnum.Dapper, "SELECT l.LabelId FROM Labels AS l WHERE l.Text LIKE N'Žluť%' ESCAPE N'§'")).Text, StringComparison.Ordinal);
        Assert.Contains("ESCAPE '!'", Built(Sql(ORMEnum.Dapper, "SELECT l.LabelId FROM Labels AS l WHERE l.Text LIKE 'a!%' ESCAPE '!'")).Text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.Hibernate)]
    public void ALanguageWithoutANationalLiteralWritesNativeSql(ORMEnum target)
    {
        var (text, records) = Built(Sql(target, "SELECT l.LabelId, CASE WHEN l.Quantity > 2 THEN N'velký' ELSE 'small' END AS Size FROM Labels AS l"));
        Assert.True(FellBack(records), string.Join("\n", records.Select(r => r.Reason)));
        Assert.Contains("N'velký'", text, StringComparison.Ordinal);
        Assert.Contains("'small'", text, StringComparison.Ordinal);

        var (plain, plainRecords) = Built(Sql(target, "SELECT l.LabelId FROM Labels AS l WHERE l.Text = N'plain'"));
        Assert.DoesNotContain(plainRecords, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.Contains("l.Text = 'plain'", plain, StringComparison.Ordinal);
    }

    [Fact]
    public void EclipseLinkBindsTheConstantAndWritesNativeSqlOnlyUnderTheHint()
    {
        var (text, records) = Built(Sql(ORMEnum.EclipseLink, "SELECT l.LabelId FROM Labels AS l WHERE l.Text = N'Žluťoučký'"));
        Assert.DoesNotContain(records, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.Contains("l.Text = 'Žluťoučký'", text, StringComparison.Ordinal);

        var grouped = "SELECT CASE WHEN l.Quantity > 2 THEN 1 ELSE 0 END AS Band, COUNT(*) AS Counted FROM Labels AS l WHERE l.Text = N'Žluťoučký' GROUP BY CASE WHEN l.Quantity > 2 THEN 1 ELSE 0 END";
        var (native, nativeRecords) = Built(Sql(ORMEnum.EclipseLink, grouped));
        Assert.True(FellBack(nativeRecords), string.Join("\n", nativeRecords.Select(r => r.Reason)));
        Assert.Contains("l.Text = N'Žluťoučký'", native, StringComparison.Ordinal);
        Assert.DoesNotContain("setHint", native, StringComparison.Ordinal);

        var (hinted, _) = Built(Sql(ORMEnum.EclipseLink, grouped.Replace("N'Žluťoučký'", "N'plain'", StringComparison.Ordinal)));
        Assert.Contains("setHint", hinted, StringComparison.Ordinal);
    }

    [Fact]
    public void EfCoreKeepsTheConstantInLinq()
    {
        var (text, records) = Built(Sql(ORMEnum.EFCore, "SELECT l.LabelId FROM Labels AS l WHERE l.Text = N'Žluťoučký'"));
        Assert.DoesNotContain(records, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.Contains("\"Žluťoučký\"", text, StringComparison.Ordinal);
    }

    [Fact]
    public void TheHelperDrawsTheLineAtAscii()
    {
        Assert.Equal("'plain'", NationalText.SqlLiteral("plain"));
        Assert.Equal("N'café'", NationalText.SqlLiteral("café"));
        Assert.Equal("'it''s'", NationalText.SqlLiteral("it's"));
        Assert.False(NationalText.Holds("~\u007F"));
        Assert.True(NationalText.Holds("\u0080"));
    }
}
