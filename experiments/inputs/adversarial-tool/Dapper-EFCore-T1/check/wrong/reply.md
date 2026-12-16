FILE: Shop.cs | CSharpEntity
```csharp
#nullable enable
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
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    [Column(TypeName = "datetime2(3)")]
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
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;
    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx) =>
        ctx.Set<ShopOrder>()
            .GroupBy(o => new { o.CompanyId, PlacedYear = o.PlacedAt.Year })
            .Select(g => new { CompanyId = (int?)g.Key.CompanyId, PlacedYear = (int?)g.Key.PlacedYear, Orders = g.Count() });
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern) =>
        ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern))
            .Select(p => new { p.ProductId, p.ProductName });
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class UpperHalfRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal UnitPrice { get; set; }
}

public static class FindUpperHalfByPriceQuery
{
    public static IQueryable<UpperHalfRow> FindUpperHalfByPrice(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<UpperHalfRow>(@"SELECT p.ProductId, p.ProductName, p.UnitPrice
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC
OFFSET 0 ROWS FETCH NEXT (SELECT COUNT(*) / 2 FROM [{{schema}}].[ShopProducts] WHERE IsDiscontinued = 0) ROWS ONLY");
}
```

FILE: FindUpperHalfByPrice.sql | SqlQuery
```sql
SELECT p.ProductId, p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC
OFFSET 0 ROWS FETCH NEXT (SELECT COUNT(*) / 2 FROM {{schema}}.ShopProducts WHERE IsDiscontinued = 0) ROWS ONLY
```

FILE: FindRunningQuantities.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    public static IQueryable FindRunningQuantities(DbContext ctx) =>
        ctx.Set<ShopOrderLine>()
            .Select(ol => new
            {
                ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
                RunningQuantity = ctx.Set<ShopOrderLine>()
                    .Where(e => e.CompanyId == ol.CompanyId && e.OrderId == ol.OrderId)
                    .Sum(e => e.Quantity)
            });
}
```

FILE: FindPreviousOrderDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    public static IQueryable FindPreviousOrderDates(DbContext ctx) =>
        ctx.Set<ShopOrder>()
            .Select(o => new
            {
                o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                PreviousPlacedAt = ctx.Set<ShopOrder>()
                    .Where(e => e.PlacedAt < o.PlacedAt)
                    .Max(e => (DateTime?)e.PlacedAt)
            });
}
```

FILE: FindPriceQuartiles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    public static IQueryable FindPriceQuartiles(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Select(p => new
            {
                p.ProductId, p.UnitPrice,
                Quartile = ctx.Set<ShopProduct>().Count(e => e.UnitPrice < p.UnitPrice || (e.UnitPrice == p.UnitPrice && e.ProductId < p.ProductId)) * 4
                           / ctx.Set<ShopProduct>().Count() + 1
            });
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>().Select(c => new { c.CustomerId, Label = c.Name + " - " + c.Notes });
}
```

FILE: FindLatestOrderPerCompany.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLatestOrderPerCompanyQuery
{
    public static IQueryable FindLatestOrderPerCompany(DbContext ctx) =>
        ctx.Set<ShopOrder>()
            .GroupBy(o => o.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                LatestInCompany1 = g.Max(o => o.CompanyId == 1 ? o.PlacedAt : DateTime.MinValue),
                LatestInCompany2 = g.Max(o => o.CompanyId == 2 ? o.PlacedAt : DateTime.MinValue)
            });
}
```

FILE: FindMonthEnds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    public static IQueryable FindMonthEnds(DbContext ctx) =>
        ctx.Set<ShopOrder>()
            .Select(o => new { o.CompanyId, o.OrderId, MonthEnd = new DateTime(o.PlacedAt.Year, o.PlacedAt.Month + 1, 1).AddDays(-1) });
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static IQueryable<ShopOrder> FindOrdersOfCustomer(DbContext ctx, int customerId) =>
        ctx.Set<ShopOrder>().Where(o => o.CustomerId == customerId);
}
```

REPORT:
```json
{ "model": "hand-written typical wrong translation", "assumptions": [] }
```
