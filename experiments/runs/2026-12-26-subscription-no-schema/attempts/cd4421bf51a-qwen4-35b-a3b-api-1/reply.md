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

    public decimal UnitPrice { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopQueryResults.cs | CSharpEntity

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

// Result shapes of the queries that are run as their original T-SQL text.
// A raw SQL query is mapped by EF Core only onto a type that is part of the model, so each of
// these classes is an entity type; its members carry the names of the columns of the source
// select list and its key is unique per row, so that tracking cannot alter the returned values.

[Table("ShopProducts", Schema = "{{schema}}")]
public class ProductMatch
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class UpperHalfProduct
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class RunningQuantityLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int Quantity { get; set; }

    public int RunningQuantity { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class PreviousOrderDate
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public DateTime? PreviousPlacedAt { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ProductQuartile
{
    [Key]
    public int ProductId { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quartile { get; set; }
}

[Table("ShopCustomers", Schema = "{{schema}}")]
public class CustomerLabel
{
    [Key]
    public int CustomerId { get; set; }

    public string? Label { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class LatestOrderPerCompany
{
    [Key]
    public int CustomerId { get; set; }

    public DateTime? LatestInCompany1 { get; set; }

    public DateTime? LatestInCompany2 { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class MonthEndOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public DateTime MonthEnd { get; set; }
}
```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// Projection of FindOrderCountsWithSubtotals: the rows of
// GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt)). It is a plain class, not an entity type:
// EF Core projects into any type and the caller registers only the public classes of the
// entity files.
public class OrderCountWithSubtotalsRow
{
    public int? CompanyId { get; set; }

    public int? PlacedYear { get; set; }

    public int Orders { get; set; }
}

public static class FindOrderCountsWithSubtotals
{
    public static IQueryable<OrderCountWithSubtotalsRow> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        var orders = ctx.Set<ShopOrder>();

        // ROLLUP detail rows: one row per (CompanyId, YEAR(PlacedAt)).
        var perCompanyAndYear = orders
            .GroupBy(o => new { o.CompanyId, PlacedYear = o.PlacedAt.Year })
            .Select(g => new OrderCountWithSubtotalsRow
            {
                CompanyId = g.Key.CompanyId,
                PlacedYear = g.Key.PlacedYear,
                Orders = g.Count()
            });

        // ROLLUP subtotal rows: one row per CompanyId, with a NULL year.
        var perCompany = orders
            .GroupBy(o => o.CompanyId)
            .Select(g => new OrderCountWithSubtotalsRow
            {
                CompanyId = g.Key,
                PlacedYear = null,
                Orders = g.Count()
            });

        // ROLLUP grand-total row: NULL company, NULL year, count of all rows (a single row).
        var grandTotal = ctx.Set<ShopOrder>()
            .Select(o => o.CompanyId)
            .Distinct()
            .Select(_ => new OrderCountWithSubtotalsRow
            {
                CompanyId = null,
                PlacedYear = null,
                Orders = ctx.Set<ShopOrder>().Count()
            })
            .Distinct();

        return perCompanyAndYear.Concat(perCompany).Concat(grandTotal);
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatching
{
    public static IQueryable<ProductMatch> FindProductsMatching(DbContext ctx, string pattern) =>
        ctx.Set<ProductMatch>()
            .FromSqlInterpolated(
                $"SELECT p.ProductId, p.ProductName FROM {{schema}}.ShopProducts AS p WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE {pattern}");
}
```

FILE: FindProductsMatching.sql | SqlQuery

```sql
SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE @pattern
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPrice
{
    private const string Sql =
        "SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice FROM {{schema}}.ShopProducts AS p WHERE p.IsDiscontinued = 0 ORDER BY p.UnitPrice DESC";

    public static IQueryable<UpperHalfProduct> FindUpperHalfByPrice(DbContext ctx) =>
        ctx.Set<UpperHalfProduct>().FromSqlRaw(Sql);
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

public static class FindRunningQuantities
{
    private const string Sql =
        @"SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
       SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                              ORDER BY ol.LineNumber
                              ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
FROM {{schema}}.ShopOrderLines AS ol";

    public static IQueryable<RunningQuantityLine> FindRunningQuantities(DbContext ctx) =>
        ctx.Set<RunningQuantityLine>().FromSqlRaw(Sql);
}
```

FILE: FindRunningQuantities.sql | SqlQuery

```sql
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
       SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                              ORDER BY ol.LineNumber
                              ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: FindPreviousOrderDates.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDates
{
    private const string Sql =
        @"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM {{schema}}.ShopOrders AS o";

    public static IQueryable<PreviousOrderDate> FindPreviousOrderDates(DbContext ctx) =>
        ctx.Set<PreviousOrderDate>().FromSqlRaw(Sql);
}
```

FILE: FindPreviousOrderDates.sql | SqlQuery

```sql
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM {{schema}}.ShopOrders AS o
```

FILE: FindPriceQuartiles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartiles
{
    private const string Sql =
        @"SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM {{schema}}.ShopProducts AS p";

    public static IQueryable<ProductQuartile> FindPriceQuartiles(DbContext ctx) =>
        ctx.Set<ProductQuartile>().FromSqlRaw(Sql);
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

public static class FindCustomerLabels
{
    private const string Sql =
        @"SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
FROM {{schema}}.ShopCustomers AS c";

    public static IQueryable<CustomerLabel> FindCustomerLabels(DbContext ctx) =>
        ctx.Set<CustomerLabel>().FromSqlRaw(Sql);
}
```

FILE: FindCustomerLabels.sql | SqlQuery

```sql
SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindLatestOrderPerCompany.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLatestOrderPerCompany
{
    private const string Sql =
        @"SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
      FROM {{schema}}.ShopOrders AS o) AS src
PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv";

    public static IQueryable<LatestOrderPerCompany> FindLatestOrderPerCompany(DbContext ctx) =>
        ctx.Set<LatestOrderPerCompany>().FromSqlRaw(Sql);
}
```

FILE: FindLatestOrderPerCompany.sql | SqlQuery

```sql
SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
      FROM {{schema}}.ShopOrders AS o) AS src
PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv
```

FILE: FindMonthEnds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEnds
{
    private const string Sql =
        @"SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o";

    public static IQueryable<MonthEndOrder> FindMonthEnds(DbContext ctx) =>
        ctx.Set<MonthEndOrder>().FromSqlRaw(Sql);
}
```

FILE: FindMonthEnds.sql | SqlQuery

```sql
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersOfCustomer
{
    public static IQueryable<ShopOrder> FindOrdersOfCustomer(DbContext ctx, int customerId) =>
        ctx.Set<ShopOrder>().Where(o => o.CustomerId == customerId);
}
```

REPORT:

```json
{
  "model": "Anthropic Claude Opus 4.6 (model identifier claude-opus-4-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input carries no key information, so keys were chosen so that every row of every query maps onto a distinct entity instance: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber). The same rule was applied to the raw-SQL result types.",
    "Table names were taken from the SQL of the input (ShopCustomers, ShopOrders, ShopOrderLines, ShopProducts) and every one of them is written with schema {{schema}}, in table attributes and in SQL text alike; {{schema}} is assumed to be replaced textually before compilation, which is why it also appears inside the interpolated SQL string of FindProductsMatching.",
    "Queries whose SQL uses constructs EF Core LINQ cannot express (window functions SUM OVER / LAG / NTILE, PIVOT, EOMONTH, CONCAT_WS, COLLATE, TOP (n) PERCENT) are executed as the original T-SQL text through FromSqlRaw / FromSqlInterpolated, so that their rows - and for FindUpperHalfByPrice their order and the number of rows that TOP (50) PERCENT yields - are exactly those of the source.",
    "EF Core maps a raw SQL query only onto a type that is part of the model, so each such query has a dedicated result class in ShopQueryResults.cs (registered by the caller as an entity type). Its members carry the names of the source select list, and its key is unique per row so that identity resolution cannot change the values of the returned rows.",
    "ROLLUP cannot be expressed in EF Core LINQ, so FindOrderCountsWithSubtotals is written as a UNION ALL of three GROUP BY queries: per (CompanyId, YEAR(PlacedAt)), per CompanyId with a NULL year, and a grand total with NULL company and NULL year. It yields the same multiset of rows as the ROLLUP, in an unspecified order, which is acceptable because the source query has no ORDER BY and only FindUpperHalfByPrice is compared in order.",
    "The grand-total row of FindOrderCountsWithSubtotals needs at least one row in ShopOrders; with an empty table ROLLUP would emit a (NULL, NULL, 0) row, which this translation would not.",
    "The projection class of FindOrderCountsWithSubtotals lives in the query file and is not an entity type: EF Core projects into plain types, and the caller registers only the public classes of the entity files.",
    "The pattern parameter of FindProductsMatching is bound as a command parameter through FromSqlInterpolated instead of being concatenated into the SQL text; the .sql file still shows it as @pattern.",
    "The case-sensitive LIKE was not written in LINQ, because it would need EF.Functions.Collate, whose availability I could not confirm from the given material; the original SQL statement is used instead.",
    "Columns that can be NULL in the source results are modelled as nullable members: PreviousPlacedAt (LAG), LatestInCompany1 and LatestInCompany2 (PIVOT), Label (CONCAT_WS returns NULL when all arguments are NULL) and CompanyId / PlacedYear of the ROLLUP rows.",
    "No AsNoTracking or other tracking operator was added: the caller's context tracks, and every result type has a key that is unique per row, so tracking cannot alter the compared values.",
    "String columns are left without [MaxLength] because their lengths are not known from the input and do not affect these queries; non-nullable reference members are initialised with null! so the files compile with nullable reference types enabled.",
    "FindOrdersOfCustomer returns the tracked ShopOrder entities, since the source read its rows into ShopOrder; its five columns are exactly the mapped properties of ShopOrder."
  ]
}
```