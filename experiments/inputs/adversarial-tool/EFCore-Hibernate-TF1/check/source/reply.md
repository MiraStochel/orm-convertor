FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public enum OrderState
{
    Open = 1,
    Shipped = 2,
    Closed = 3
}

public class Customer
{
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public CustomerProfile? Profile { get; set; }
}

public class CustomerProfile
{
    [Key]
    [ForeignKey(nameof(Customer))]
    public int CustomerId { get; set; }

    [MaxLength(50)]
    public string Nickname { get; set; } = null!;

    public Customer Customer { get; set; } = null!;
}

public class Order
{
    public int OrderId { get; set; }

    public Customer? Buyer { get; set; }

    public OrderState State { get; set; }

    [Precision(10, 2)]
    public decimal Total { get; set; }
}
```

FILE: ShopQueries.cs | CSharpQuery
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

    public DbSet<CustomerProfile> Profiles { get; set; } = null!;

    public DbSet<Order> Orders { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("{{schema}}");
    }
}

public static class ShopQueries
{
    private static ShopContext Open(DbContext context)
        => new(new DbContextOptionsBuilder<ShopContext>().UseSqlServer(context.Database.GetConnectionString()).Options);

    public static object FindShippedOrders(DbContext context)
    {
        using var ctx = Open(context);
        return ctx.Orders
            .Where(o => o.State == OrderState.Shipped)
            .Select(o => new { o.OrderId, o.Total })
            .ToList();
    }

    public static object FindBuyerNames(DbContext context)
    {
        using var ctx = Open(context);
        return ctx.Orders
            .Select(o => new { o.OrderId, BuyerName = o.Buyer!.Name })
            .ToList();
    }

    public static object FindNicknames(DbContext context)
    {
        using var ctx = Open(context);
        return ctx.Customers
            .Select(c => new { c.CustomerId, Nickname = c.Profile!.Nickname })
            .ToList();
    }
}
```
