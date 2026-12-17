A reply with a context of its own: the mapping is fluent configuration in OnModelCreating, and the query methods take that context.

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
```

FILE: ShopContext.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class ShopContext : DbContext
{
    public ShopContext(DbContextOptions<ShopContext> options)
        : base(options)
    {
    }

    public DbSet<ShopOrderLine> Lines { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("{{schema}}");
        modelBuilder.Entity<ShopOrderLine>(line =>
        {
            line.ToTable("ShopOrderLines");
            line.HasKey(l => new { l.CompanyId, l.OrderId, l.LineNumber });
            line.Property(l => l.Description).HasMaxLength(200);
            line.Property(l => l.UnitPrice).HasPrecision(18, 4);
        });
    }
}
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
namespace Shop;

public static class ShopQueries
{
    public static IQueryable FindAverageInAProjection(ShopContext ctx)
    {
        return ctx.Lines
            .GroupBy(ol => ol.ProductId)
            .Select(g => new { ProductId = g.Key, AverageQuantity = (int)g.Average(ol => ol.Quantity), AveragePrice = g.Average(ol => ol.UnitPrice) });
    }

    public static IQueryable<ShopOrderLine> FindLinesFromAQuantity(ShopContext ctx, int minQuantity)
    {
        return ctx.Lines
            .Where(ol => ol.Quantity >= minQuantity)
            .OrderBy(ol => ol.LineNumber);
    }
}
```
