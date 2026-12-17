using AbstractWrappers.Descriptors;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Combined;

/// <summary>
/// A table or a column whose name is no regular identifier - <c>Order Lines</c>,
/// <c>Unit Price</c> - is delimited wherever a target names it, by the mechanism that delimits
/// a reserved word (architecture §5): T-SQL's brackets, NHibernate's backticks, the delimited
/// identifier of Jakarta Persistence. Bare, NHibernate wrote <c>order0_.Unit Price</c>, which
/// the server reads as a column and an alias (<c>NHibernate/NHibernateDelimitedNameProviderTest</c>).
/// The rows of the .NET targets are those of the table.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class NonIdentifierNameTest(TestSchemaFixture fixture)
{
    private static int assemblies;

    private string Units => $$"""
        using System.ComponentModel.DataAnnotations;
        using System.ComponentModel.DataAnnotations.Schema;
        using Microsoft.EntityFrameworkCore;

        namespace Shop;

        [Table("Order Lines", Schema = "{{fixture.SchemaName}}")]
        public class Line
        {
            [Key]
            [Column("Line No")]
            public int LineId { get; set; }

            [Column("Unit Price")]
            [Precision(10, 2)]
            public decimal UnitPrice { get; set; }

            public int Quantity { get; set; }
        }

        public class ShopContext : DbContext
        {
            public DbSet<Line> Lines { get; set; } = null!;
        }
        """;

    private const string Query = """
        public static class Queries
        {
            public static object FindLineAmounts(ShopContext ctx)
                => ctx.Lines.Where(l => l.Quantity > 1).Select(l => new { l.LineId, Amount = l.UnitPrice * l.Quantity }).ToList();
        }
        """;

    private ConversionResult Translate(ORMEnum target)
        => ConversionHandler.Convert(ORMEnum.EFCore, target,
        [
            new() { Name = "Line.cs", ContentType = ConversionContentType.CSharp, Content = Units },
            new() { Name = "FindLineAmounts.cs", ContentType = ConversionContentType.CSharp, Content = Query },
        ]);

    private static string Text(ConversionResult result, ConversionContentType type)
        => string.Join("\n", result.Sources.Where(s => s.ContentType == type).Select(s => s.Content));

    [Fact]
    public void NHibernateBackticksTheNameInTheMapping()
    {
        var mapping = Text(Translate(ORMEnum.NHibernate), ConversionContentType.XML);

        Assert.Contains("table=\"`Order Lines`\"", mapping, StringComparison.Ordinal);
        Assert.Contains("column=\"`Line No`\"", mapping, StringComparison.Ordinal);
        Assert.Contains("column=\"`Unit Price`\"", mapping, StringComparison.Ordinal);
        Assert.Contains("<property name=\"Quantity\"", mapping, StringComparison.Ordinal);
        Assert.DoesNotContain("`Quantity`", mapping, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void AJpaTargetWritesTheDelimitedIdentifierAndReadsItBack(ORMEnum target)
    {
        var result = Translate(target);
        var entity = Text(result, ConversionContentType.JavaEntity);

        Assert.Contains("@Table(name = \"\\\"Order Lines\\\"\"", entity, StringComparison.Ordinal);
        Assert.Contains("@Column(name = \"\\\"Unit Price\\\"\"", entity, StringComparison.Ordinal);
        Assert.Contains("@Column(name = \"Quantity\"", entity, StringComparison.Ordinal);

        var back = ConversionHandler.Convert(target, ORMEnum.NHibernate,
            [.. result.Sources.Where(s => s.ContentType == ConversionContentType.JavaEntity).Select(s => new ConversionSource { Content = s.Content, ContentType = ConversionContentType.Java })]);
        var mapping = Text(back, ConversionContentType.XML);

        Assert.Contains("table=\"`Order Lines`\"", mapping, StringComparison.Ordinal);
        Assert.Contains("`Unit Price`", mapping, StringComparison.Ordinal);
        Assert.DoesNotContain("&quot;", mapping, StringComparison.Ordinal);
    }

    [Fact]
    public void MyBatisBracketsTheNameInItsSql()
    {
        var mapper = Text(Translate(ORMEnum.MyBatis), ConversionContentType.XML);

        Assert.Contains("[Order Lines]", mapper, StringComparison.Ordinal);
        Assert.Contains(".[Unit Price]", mapper, StringComparison.Ordinal);
    }

    [Fact]
    public void TheDotNetTargetsReadTheRowsOfTheTable()
    {
        fixture.SkipIfUnavailable();
        var table = $"{fixture.SchemaName}.[Order Lines]";
        Execute($"""
            IF OBJECT_ID('{table}') IS NOT NULL DROP TABLE {table};
            CREATE TABLE {table} ([Line No] int NOT NULL PRIMARY KEY, [Unit Price] decimal(10,2) NOT NULL, Quantity int NOT NULL);
            INSERT INTO {table} VALUES (1, 2.50, 2), (2, 10.00, 1), (3, 1.25, 4);
            """);
        try
        {
            var expected = Rows(ORMEnum.Dapper);
            Assert.Equal(["1", "3"], expected.Select(row => row.Split('\t')[0]));

            Assert.Equal(expected, Rows(ORMEnum.EFCore));
            Assert.Equal(expected, Rows(ORMEnum.NHibernate));
        }
        finally
        {
            Execute($"IF OBJECT_ID('{table}') IS NOT NULL DROP TABLE {table};");
        }
    }

    private List<string> Rows(ORMEnum target)
    {
        using var prepared = PreparedQuery.Prepare(
            $"NonIdentifierName{Interlocked.Increment(ref assemblies)}", target, Translate(target), TestDatabase.ConnectionString!);
        var rows = prepared.Run("non-identifier-name", [], ["LineId", "Amount"], projection: true);

        return ResultRow.Sorted(rows.Select(row => ResultRow.Render(row, new ResultRow.RenderSettings())));
    }

    private void Execute(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
