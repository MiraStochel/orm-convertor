FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Unicode(false)]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class OrderCountsWithSubtotalsRow
{
    public int? CompanyId { get; set; }
    public int? PlacedYear { get; set; }
    public int Orders { get; set; }
}

public static class FindOrderCountsWithSubtotalsQuery
{
    private const string Sql = """
        SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
        FROM {{schema}}.ShopOrders AS o
        GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
        """;

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
        => ctx.Database.SqlQueryRaw<OrderCountsWithSubtotalsRow>(Sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
        => ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(
                EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"),
                pattern))
            .Select(p => new { p.ProductId, p.ProductName });
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class UpperHalfByPriceRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

public static class FindUpperHalfByPriceQuery
{
    private const string Sql = """
        SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 0
        ORDER BY p.UnitPrice DESC
        """;

    // Do not compose further operators on the result: the order of the rows is that of the SQL text.
    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
        => ctx.Database.SqlQueryRaw<UpperHalfByPriceRow>(Sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class RunningQuantitiesRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
    public int RunningQuantity { get; set; }
}

public static class FindRunningQuantitiesQuery
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
               SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                      ORDER BY ol.LineNumber
                                      ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
        FROM {{schema}}.ShopOrderLines AS ol
        """;

    public static IQueryable FindRunningQuantities(DbContext ctx)
        => ctx.Database.SqlQueryRaw<RunningQuantitiesRow>(Sql);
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
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class PreviousOrderDatesRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public DateTime? PreviousPlacedAt { get; set; }
}

public static class FindPreviousOrderDatesQuery
{
    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
               LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
        FROM {{schema}}.ShopOrders AS o
        """;

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
        => ctx.Database.SqlQueryRaw<PreviousOrderDatesRow>(Sql);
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
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class PriceQuartilesRow
{
    public int ProductId { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    // NTILE returns BIGINT.
    public long Quartile { get; set; }
}

public static class FindPriceQuartilesQuery
{
    private const string Sql = """
        SELECT p.ProductId, p.UnitPrice,
               NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
        FROM {{schema}}.ShopProducts AS p
        """;

    public static IQueryable FindPriceQuartiles(DbContext ctx)
        => ctx.Database.SqlQueryRaw<PriceQuartilesRow>(Sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    // CONCAT_WS skips a NULL argument together with its separator; an empty string keeps the separator.
    public static IQueryable FindCustomerLabels(DbContext ctx)
        => ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                Label = c.Notes == null ? c.Name : c.Name + " - " + c.Notes
            });
}
```

FILE: FindLatestOrderPerCompany.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLatestOrderPerCompanyQuery
{
    public static IQueryable FindLatestOrderPerCompany(DbContext ctx)
        => ctx.Set<ShopOrder>()
            .GroupBy(o => o.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                LatestInCompany1 = g.Max(o => o.CompanyId == 1 ? (DateTime?)o.PlacedAt : null),
                LatestInCompany2 = g.Max(o => o.CompanyId == 2 ? (DateTime?)o.PlacedAt : null)
            });
}
```

FILE: FindMonthEnds.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class MonthEndsRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public DateTime MonthEnd { get; set; }
}

public static class FindMonthEndsQuery
{
    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
        FROM {{schema}}.ShopOrders AS o
        """;

    public static IQueryable FindMonthEnds(DbContext ctx)
        => ctx.Database.SqlQueryRaw<MonthEndsRow>(Sql);
}
```

FILE: FindMonthEnds.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static IQueryable<ShopOrder> FindOrdersOfCustomer(DbContext ctx, int customerId)
        => ctx.Set<ShopOrder>().Where(o => o.CustomerId == customerId);
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (the exact version is not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ROLLUP, TOP PERCENT, the window functions (SUM OVER, LAG, NTILE) and EOMONTH are kept as the source SQL and run through Database.SqlQueryRaw; the other queries are written in LINQ.",
    "The result classes of the SqlQueryRaw queries stand in the query files beside the static class, so that they are not registered as entity types.",
    "The results of the SqlQueryRaw queries are enumerated without composing further operators; in particular, composing on FindUpperHalfByPrice could lose its order.",
    "CONCAT_WS is written as a conditional concatenation: a NULL in Notes drops the separator, an empty string keeps it. Name is NOT NULL.",
    "PIVOT is written as a grouping by CustomerId with conditional MAX aggregates; customers with orders only in other companies still appear, with NULL in both columns.",
    "NTILE returns BIGINT, so Quartile is a long; EOMONTH returns DATE, which is read as a DateTime at midnight, as Dapper reads it.",
    "Rows with equal UnitPrice in FindUpperHalfByPrice, and orders of one customer with equal PlacedAt in FindPreviousOrderDates, have no defined order in the source; the translation keeps the same SQL and adds no tie-breaker.",
    "The input declares no navigation properties, so none were added; the foreign keys exist in the database only and are not part of the EF Core model.",
    "Shop.cs is split into one file per entity class; non-nullable string properties are initialised with null! because nullable reference types are enabled."
  ]
}
```