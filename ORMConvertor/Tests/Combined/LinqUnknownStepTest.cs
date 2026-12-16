using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// The steps of a LINQ chain the representation does not carry (decision 250). <c>Reverse()</c>
/// after an ordering is the ordering with every key inverted, as EF Core 10 translates it
/// (<c>EFCore/EFCoreReverseProviderTest</c>); a step known to leave the rows alone - loading,
/// tracking, a tag, a materialization - goes out with a loss record; and a step the reading
/// does not know is refused, because an artifact without it may return other rows: an
/// extension method of the application that slices, an operator the vocabulary lacks.
/// </summary>
public class LinqUnknownStepTest
{
    private static readonly ConversionSource Entities = new()
    {
        Name = "Shop.cs",
        ContentType = ConversionContentType.CSharp,
        Content = """
            using System.ComponentModel.DataAnnotations;
            using System.ComponentModel.DataAnnotations.Schema;

            namespace Shop;

            [Table("ShopProducts")]
            public class ShopProduct
            {
                [Key]
                public int ProductId { get; set; }
                public string ProductName { get; set; }
                public decimal UnitPrice { get; set; }
            }
            """,
    };

    private static ConversionResult Translate(ORMEnum source, string chain, string? usings = null)
        => ConversionHandler.Convert(source, ORMEnum.Dapper,
        [
            Entities,
            new ConversionSource
            {
                Name = "Query.cs",
                ContentType = ConversionContentType.CSharp,
                Content = $$"""
                    {{usings}}
                    public void Query()
                    {
                        var q = {{chain}};
                    }
                    """,
            },
        ]);

    private static string Sql(ConversionResult result)
    {
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        return result.Sources.Single(s => s.ContentType == ConversionContentType.SqlQuery).Content;
    }

    private static ConversionRecord Refused(ConversionResult result)
    {
        Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery);
        return Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    [Fact]
    public void ReverseAfterAnOrderingInvertsItAndTheSliceTakesItsRowsFromTheInvertedOrder()
    {
        var result = Translate(ORMEnum.EFCore, "ctx.ShopProducts.OrderBy(p => p.UnitPrice).Reverse().Take(2).ToList()");
        var sql = Sql(result);

        Assert.Contains("TOP (2)", sql, StringComparison.Ordinal);
        Assert.Contains("ORDER BY p.UnitPrice DESC", sql, StringComparison.Ordinal);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains("Reverse", StringComparison.Ordinal));
    }

    [Fact]
    public void ReverseInvertsEveryKey()
    {
        var sql = Sql(Translate(ORMEnum.EFCore, "ctx.ShopProducts.OrderBy(p => p.UnitPrice).ThenByDescending(p => p.ProductName).Reverse().ToList()"));

        Assert.Contains("ORDER BY p.UnitPrice DESC, p.ProductName ASC", sql, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ctx.ShopProducts.Reverse().Take(2).ToList()", "without an ordering")]
    [InlineData("ctx.ShopProducts.OrderBy(p => p.UnitPrice).Take(5).Reverse().ToList()", "does not commute with the slice")]
    public void ReverseWithoutAnOrderingOrAfterASliceIsRefused(string chain, string reason)
    {
        Assert.Contains(reason, Refused(Translate(ORMEnum.EFCore, chain)).Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void ReverseFromNHibernateIsRefused()
    {
        var record = Refused(Translate(ORMEnum.NHibernate, "session.Query<ShopProduct>().OrderBy(p => p.UnitPrice).Reverse().Take(2).ToList()", "using NHibernate.Linq;"));

        Assert.Contains("does not translate", record.Reason, StringComparison.Ordinal);
    }

    /// <summary>An extension method of the application whose body is not in the input may slice - Page(page, size) did.</summary>
    [Theory]
    [InlineData("ctx.ShopProducts.OrderBy(p => p.ProductName).Page(page, size).ToList()", "Page")]
    [InlineData("ctx.ShopProducts.DistinctBy(p => p.ProductName).ToList()", "DistinctBy")]
    [InlineData("ctx.ShopProducts.OrderBy(p => p.ProductName).TakeLast(2).ToList()", "TakeLast")]
    [InlineData("ctx.ShopProducts.Order().Take(2).ToList()", "Order")]
    public void AStepTheReadingDoesNotKnowIsRefused(string chain, string step)
    {
        var record = Refused(Translate(ORMEnum.EFCore, chain));

        Assert.Contains($"calls {step}(), a step the reading does not know", record.Reason, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ORMEnum.EFCore, "ctx.ShopProducts.Include(p => p.ProductName).Where(p => p.UnitPrice > 5m).ToList()", "Include")]
    [InlineData(ORMEnum.EFCore, "ctx.ShopProducts.AsSplitQuery().TagWith(\"x\").Where(p => p.UnitPrice > 5m).ToList()", "AsSplitQuery")]
    [InlineData(ORMEnum.EFCore, "ctx.ShopProducts.Where(p => p.UnitPrice > 5m).ToDictionary(p => p.ProductId)", "ToDictionary")]
    [InlineData(ORMEnum.NHibernate, "session.Query<ShopProduct>().Where(p => p.UnitPrice > 5m).WithLock(LockMode.Upgrade).ToList()", "WithLock")]
    public void AStepKnownToLeaveTheRowsGoesOutWithALoss(ORMEnum source, string chain, string step)
    {
        var result = Translate(source, chain, "using NHibernate; using NHibernate.Linq;");

        Assert.Contains("UnitPrice > 5", Sql(result), StringComparison.Ordinal);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains($"calls {step}()", StringComparison.Ordinal));
    }
}
