using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DatabaseCatalog;
using Model;
using Model.AbstractRepresentation.Enums;
using OrmConvertor;
using Tests.Catalog;

namespace Tests.Combined;

/// <summary>
/// Decision 264: a source that maps no class to a table names the table in its queries, and a
/// target that would otherwise read the table of its own convention gets the one the text
/// names. The catalog comes first, an ambiguous pairing states no table and says so, and a
/// property the catalog has no column for claims none.
/// </summary>
public class TableNamedByQueriesTest
{
    private const string Line = "public class OrderLine { public int Id { get; set; } public int Quantity { get; set; } }";

    private static ConversionResult Convert(ORMEnum target, ICatalogReader? catalog, string entity, params string[] queries)
        => ConversionHandler.Convert(ORMEnum.Dapper, target,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = entity },
            .. queries.Select((sql, i) => new ConversionSource { ContentType = ConversionContentType.SqlQuery, Content = sql, Name = $"Q{i}.sql" }),
        ], catalog);

    private static string Entity(ConversionResult result) => result.Sources.First(s => s.ContentType == ConversionContentType.CSharpEntity).Content;

    [Fact]
    public void TheEntityIsMappedToTheTableTheTextNames()
    {
        var result = Convert(ORMEnum.EFCore, null, Line, "SELECT l.Id, l.Quantity FROM Sales.OrderLines l WHERE l.Quantity > 2");

        Assert.Contains("[Table(\"OrderLines\", Schema = \"Sales\")]", Entity(result), StringComparison.Ordinal);
        var record = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Convention && r.Category == MappingFactCategory.TableName);
        Assert.Equal("OrderLine", record.Entity);
        Assert.Equal("Q0.sql", record.Unit);
        Assert.Contains("'Sales.OrderLines'", record.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void TwoTablesTheRulePairsLeaveTheEntityUnmapped()
    {
        var result = Convert(ORMEnum.EFCore, null, Line, "SELECT l.Id FROM Sales.OrderLines l", "SELECT l.Id FROM Archive.OrderLines l");

        Assert.DoesNotContain("[Table(", Entity(result), StringComparison.Ordinal);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Incompleteness && r.Category == MappingFactCategory.TableName
            && r.Reason.Contains("'Sales.OrderLines', 'Archive.OrderLines'", StringComparison.Ordinal));
    }

    /// <summary>The default schema written in one text and left out in the other is one table.</summary>
    [Fact]
    public void TheDefaultSchemaLeftOutIsTheSameTable()
    {
        var result = Convert(ORMEnum.EFCore, null, Line, "SELECT l.Id FROM OrderLines l", "SELECT l.Quantity FROM dbo.OrderLines l");

        Assert.Contains("[Table(\"OrderLines\", Schema = \"dbo\")]", Entity(result), StringComparison.Ordinal);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Incompleteness && r.Category == MappingFactCategory.TableName);
    }

    /// <summary>The record of the pairing is not contradicted by one that says no entity has the table.</summary>
    [Theory]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void APairedTableIsNotSaidToBeUnmapped(ORMEnum target)
        => Assert.DoesNotContain(Convert(target, null, Line, "SELECT l.Id FROM Sales.OrderLines l").Records,
            r => r.Reason.Contains("No entity was mapped to table", StringComparison.Ordinal) && !r.Reason.Contains("refused", StringComparison.Ordinal));

    [Fact]
    public void ATableTheRuleDoesNotPairIsNotGuessed()
    {
        var result = Convert(ORMEnum.EFCore, null, Line, "SELECT l.Id FROM Sales.Positions l");

        Assert.DoesNotContain("[Table(", Entity(result), StringComparison.Ordinal);
        Assert.DoesNotContain(result.Records, r => r.Category == MappingFactCategory.TableName && r.Kind == ConversionRecordKind.Convention);
    }

    /// <summary>An intermediate result is no table, whatever it is called.</summary>
    [Fact]
    public void ADefinitionNamedLikeTheEntityIsNoTable()
    {
        var result = Convert(ORMEnum.EFCore, null, Line, "WITH OrderLines AS (SELECT p.Id FROM Sales.Positions p) SELECT o.Id FROM OrderLines o");

        Assert.DoesNotContain("[Table(", Entity(result), StringComparison.Ordinal);
    }

    private static TableImage Table(string name, params (string Name, bool Key)[] columns) => new()
    {
        Schema = "Sales",
        Name = name,
        Columns = [.. columns.Select(c => new ColumnImage { Name = c.Name, Type = DatabaseType.Integer, IsNullable = false, IsIdentity = false })],
        PrimaryKeyColumns = [.. columns.Where(c => c.Key).Select(c => c.Name)],
        ForeignKeys = [],
    };

    [Fact]
    public void TheCatalogSuppliesTheTableFirst()
    {
        var result = Convert(ORMEnum.EFCore, new FakeCatalogReader(Table("OrderLines", ("Id", true), ("Quantity", false))), Line, "SELECT l.Id FROM Sales.OrderLines l");

        Assert.Contains("[Table(\"OrderLines\", Schema = \"Sales\")]", Entity(result), StringComparison.Ordinal);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Convention && r.Category == MappingFactCategory.TableName);
    }

    /// <summary>
    /// A class filled from a join: its Status stands for the column of the other table, which no
    /// class maps, and the catalog has none in its own, so the bare column stays bare.
    /// </summary>
    [Fact]
    public void AColumnTheCatalogDeniesTheEntityIsNotGivenToIt()
    {
        var result = Convert(ORMEnum.Hibernate,
            new FakeCatalogReader(Table("Orders", ("OrderId", true), ("Total", false)), Table("OrderStatus", ("LineId", true), ("Status", false))),
            "public class Order { public int OrderId { get; set; } public int Total { get; set; } public int Status { get; set; } }",
            "SELECT o.OrderId, Status FROM Sales.Orders o INNER JOIN Sales.OrderStatus s ON s.LineId = o.OrderId");

        var sql = result.Sources.Last(s => s.ContentType is ConversionContentType.SqlQuery or ConversionContentType.JpqlQuery).Content;
        Assert.DoesNotContain("o.Status", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Status", sql, StringComparison.Ordinal);
    }

    // ---- what a trimming target says about text nobody typed --------------------------------

    private const string Carrier = "public class Carrier { public int Id { get; set; } public string Code { get; set; } }";

    [Fact]
    public void EclipseLinkNamesTheTextNobodyTyped()
    {
        var result = Convert(ORMEnum.EclipseLink, null, Carrier, "SELECT c.Id, c.Code FROM Sales.Carriers c");

        var record = Assert.Single(result.Records, r => r.Reason.Contains("comes back trimmed", StringComparison.Ordinal));
        Assert.Equal(ConversionRecordKind.Incompleteness, record.Kind);
        Assert.Contains("'c.Code'", record.Reason, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ORMEnum.EclipseLink, "SELECT c.Id FROM Sales.Carriers c")]
    [InlineData(ORMEnum.Hibernate, "SELECT c.Id, c.Code FROM Sales.Carriers c")]
    public void NothingIsSaidWhereNothingIsTrimmed(ORMEnum target, string sql)
        => Assert.DoesNotContain(Convert(target, null, Carrier, sql).Records, r => r.Reason.Contains("comes back trimmed", StringComparison.Ordinal));

    // ---- a name MyBatis reads as a path -------------------------------------------------------

    [Theory]
    [InlineData("[Ave. score]")]
    [InlineData("[Score[0]]]")]
    public void AColumnNamedLikeAPathIsRefusedInMyBatis(string alias)
    {
        var result = Convert(ORMEnum.MyBatis, null, Line, $"SELECT l.Id, l.Quantity AS {alias} FROM Sales.OrderLines l");

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature == QueryFeature.Projection && r.Reason.Contains("as a path", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.JavaQuery);
    }

    /// <summary>In a MyBatis source the dotted name is the nesting its own row had.</summary>
    [Fact]
    public void AMyBatisSourceKeepsItsNesting()
    {
        const string mapper = """
            <?xml version="1.0" encoding="UTF-8" ?>
            <!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
            <mapper namespace="shop.LineMapper">
              <select id="lines" resultType="map">SELECT l.Id, l.Quantity AS "line.quantity" FROM Sales.OrderLines l</select>
            </mapper>
            """;
        var result = ConversionHandler.Convert(ORMEnum.MyBatis, ORMEnum.MyBatis, [new ConversionSource { ContentType = ConversionContentType.XML, Content = mapper }]);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains(result.Sources, s => s.Content.Contains("line.quantity", StringComparison.Ordinal));
    }
}
