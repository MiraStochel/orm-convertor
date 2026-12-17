FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(50)]
    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
}

[Owned]
public class Address
{
    [MaxLength(100)]
    public string? Street { get; set; }

    [MaxLength(50)]
    public string? City { get; set; }
}

public class Order
{
    public int OrderId { get; set; }

    [Precision(10, 2)]
    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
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

    public DbSet<Customer> Customers { get; set; } = null!;

    public DbSet<Order> Orders { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("{{schema}}");
    }
}
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
namespace Shop;

public static class ShopQueries
{
    public static object FindOrderBuyers(ShopContext ctx) =>
        ctx.Orders
            .Select(o => new { o.OrderId, BuyerName = o.Buyer!.Name })
            .ToList();

    public static object FindOrdersPaidBy(ShopContext ctx, string name) =>
        ctx.Orders
            .Where(o => o.Payer.Name == name)
            .Select(o => new { o.OrderId, o.Total })
            .ToList();

    public static object FindOrdersShippedTo(ShopContext ctx, string city) =>
        ctx.Orders
            .Where(o => o.ShipTo.City == city)
            .Select(o => new { o.OrderId, o.ShipTo.Street })
            .ToList();

    public static object FindCustomerLabels(ShopContext ctx) =>
        ctx.Customers
            .Select(c => new { c.CustomerId, c.Label })
            .ToList();
}
```
