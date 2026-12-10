using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A global query filter of EF Core puts a condition on every query over its entity, and the
/// query representation carries none (decision 222): the filter is a fact of the entity's map,
/// stated by <c>HasQueryFilter</c> in the configuration or revealed by
/// <c>IgnoreQueryFilters()</c> in any query of the conversion over the entity, and the query
/// builder refuses every query over the entity that does not ignore it - by name, wherever the
/// entity stands -, since emitted without the filter it would return rows the source leaves
/// out. A query that calls <c>IgnoreQueryFilters()</c> reads every row in both.
/// </summary>
public class RowFilterTest
{
    private const string Entities = """
        public class Customer
        {
            public int CustomerId { get; set; }

            public string Name { get; set; } = "";
        }

        public class Order
        {
            public int OrderId { get; set; }

            public int CustomerId { get; set; }

            public int CompanyId { get; set; }

            public DateTime PlacedAt { get; set; }
        }


        """;

    private const string Context = """
        public class ShopContext : DbContext
        {
            public DbSet<Customer> Customers { get; set; } = null!;

            public DbSet<Order> Orders { get; set; } = null!;
        }


        """;

    private const string FilteringContext = """
        public class ShopContext : DbContext
        {
            public DbSet<Customer> Customers { get; set; } = null!;

            public DbSet<Order> Orders { get; set; } = null!;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Order>().HasQueryFilter(o => o.CompanyId == 1);
            }
        }


        """;

    private const string Recent = """
        public static class RecentOrders
        {
            public static List<Order> Query(ShopContext ctx, DateTime since) => ctx.Orders.Where(o => o.PlacedAt > since).ToList();
        }
        """;

    private const string All = """
        public static class AllOrders
        {
            public static List<Order> Query(ShopContext ctx, int customerId) => ctx.Orders.IgnoreQueryFilters().Where(o => o.CustomerId == customerId).ToList();
        }
        """;

    private const string Customers = """
        public static class BuyingCustomers
        {
            public static List<Customer> Query(ShopContext ctx) => ctx.Customers.Where(c => ctx.Orders.Any(o => o.CustomerId == c.CustomerId)).ToList();
        }
        """;

    private static ConversionSource Unit(string name, string content)
        => new() { ContentType = ConversionContentType.CSharp, Content = content, Name = name };

    private static ConversionResult Convert(params ConversionSource[] units)
        => ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper, [.. units]);

    private static List<string> Queries(ConversionResult result)
        => [.. result.Sources.Where(s => s.ContentType == ConversionContentType.SqlQuery).Select(s => s.Content)];

    private static bool RefusesForTheFilter(ConversionRecord record)
        => record.Kind == ConversionRecordKind.Failure
           && record.Feature == QueryFeature.Filtering
           && record.Reason.Contains("The query reads the entity 'Order', whose rows the source filters by", StringComparison.Ordinal);

    [Fact]
    public void IgnoreQueryFiltersInOneQueryRefusesTheOthersOverTheEntity()
    {
        // The query that reveals the filter is read after the one it concerns: reading every
        // unit comes before building any.
        var result = Convert(Unit("Model.cs", Entities), Unit("ShopContext.cs", Context), Unit("Recent.cs", Recent), Unit("All.cs", All));

        var refusal = Assert.Single(result.Records, RefusesForTheFilter);
        Assert.Contains("IgnoreQueryFilters() in a query over it reveals", refusal.Reason, StringComparison.Ordinal);
        var query = Assert.Single(Queries(result));
        Assert.Contains("CustomerId = @customerId", query, StringComparison.Ordinal);
    }

    [Fact]
    public void AnEntityInASubqueryIsRefusedToo()
    {
        var result = Convert(Unit("Model.cs", Entities), Unit("ShopContext.cs", Context), Unit("Customers.cs", Customers), Unit("All.cs", All));

        Assert.Single(result.Records, RefusesForTheFilter);
        Assert.Single(Queries(result));
    }

    [Fact]
    public void HasQueryFilterInTheConfigurationRefusesTheQueriesOverTheEntity()
    {
        var result = Convert(Unit("Model.cs", Entities), Unit("ShopContext.cs", FilteringContext), Unit("Recent.cs", Recent));

        var refusal = Assert.Single(result.Records, RefusesForTheFilter);
        Assert.Contains("HasQueryFilter", refusal.Reason, StringComparison.Ordinal);
        Assert.Empty(Queries(result));
    }

    [Fact]
    public void WithoutAFilterTheQueryIsTranslated()
    {
        var result = Convert(Unit("Model.cs", Entities), Unit("ShopContext.cs", Context), Unit("Recent.cs", Recent));

        Assert.DoesNotContain(result.Records, RefusesForTheFilter);
        Assert.Single(Queries(result));
    }
}
