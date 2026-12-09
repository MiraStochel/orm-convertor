FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Precision(3)]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }
}
```

FILE: FindOuterJoinWithAFilterInOn.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOuterJoinWithAFilterInOnQuery
{
    public static IQueryable FindOuterJoinWithAFilterInOn(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .LeftJoin(ctx.Set<ShopOrderLine>().Where(ol => ol.Quantity > 5),
                p => p.ProductId,
                ol => ol.ProductId,
                (p, ol) => new { p.ProductName, ol.Description });
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static IQueryable<ShopOrder> FindOrdersPlacedSince(DbContext ctx, DateTime since, int[] customerIds)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.PlacedAt >= since && customerIds.Contains(o.CustomerId));
    }
}
```

REPORT:
```json
{ "model": "hand-written for the self-test", "toolsUsed": [], "sourcesConsulted": [], "contextUsed": [], "assumptions": [] }
```
