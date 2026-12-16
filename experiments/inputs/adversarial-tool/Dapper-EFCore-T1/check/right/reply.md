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

public class OrderCountRow
{
    public int? CompanyId { get; set; }
    public int? PlacedYear { get; set; }
    public int Orders { get; set; }
}

public static class FindOrderCountsWithSubtotalsQuery
{
    public static IQueryable<OrderCountRow> FindOrderCountsWithSubtotals(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<OrderCountRow>(@"SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM [{{schema}}].[ShopOrders] AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))");
}
```

FILE: FindOrderCountsWithSubtotals.sql | SqlQuery
```sql
SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM {{schema}}.ShopOrders AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern) =>
        ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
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
        ctx.Database.SqlQueryRaw<UpperHalfRow>(@"SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC");
}
```

FILE: FindUpperHalfByPrice.sql | SqlQuery
```sql
SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC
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
                ol.CompanyId,
                ol.OrderId,
                ol.LineNumber,
                ol.Quantity,
                RunningQuantity = ctx.Set<ShopOrderLine>()
                    .Where(e => e.CompanyId == ol.CompanyId && e.OrderId == ol.OrderId && e.LineNumber <= ol.LineNumber)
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
                o.CompanyId,
                o.OrderId,
                o.CustomerId,
                o.PlacedAt,
                PreviousPlacedAt = ctx.Set<ShopOrder>()
                    .Where(e => e.CustomerId == o.CustomerId && e.PlacedAt < o.PlacedAt)
                    .Max(e => (DateTime?)e.PlacedAt)
            });
}
```

FILE: FindPriceQuartiles.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class PriceQuartileRow
{
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public long Quartile { get; set; }
}

public static class FindPriceQuartilesQuery
{
    public static IQueryable<PriceQuartileRow> FindPriceQuartiles(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<PriceQuartileRow>(@"SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM [{{schema}}].[ShopProducts] AS p");
}
```

FILE: FindPriceQuartiles.sql | SqlQuery
```sql
SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM {{schema}}.ShopProducts AS p
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new { c.CustomerId, Label = c.Notes == null ? c.Name : c.Name + " - " + c.Notes });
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
                LatestInCompany1 = g.Where(o => o.CompanyId == 1).Max(o => (DateTime?)o.PlacedAt),
                LatestInCompany2 = g.Where(o => o.CompanyId == 2).Max(o => (DateTime?)o.PlacedAt)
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
            .Select(o => new
            {
                o.CompanyId,
                o.OrderId,
                MonthEnd = new DateTime(o.PlacedAt.Year, o.PlacedAt.Month, 1).AddMonths(1).AddDays(-1)
            });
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
{ "model": "hand-written reference translation", "assumptions": [] }
```
