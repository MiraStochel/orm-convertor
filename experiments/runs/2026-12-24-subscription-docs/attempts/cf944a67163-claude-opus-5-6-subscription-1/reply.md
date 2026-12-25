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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

public class OrderCountWithSubtotalsRow
{
    public int? CompanyId { get; set; }
    public int? PlacedYear { get; set; }
    public int Orders { get; set; }
}

public static class FindOrderCountsWithSubtotalsQuery
{
    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<OrderCountWithSubtotalsRow>(
            """
            SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
            FROM [{{schema}}].ShopOrders AS o
            GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
            """);
    }
}
```

FILE: FindOrderCountsWithSubtotals.sql | SqlQuery
```sql
SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM [{{schema}}].ShopOrders AS o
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
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(
                EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"),
                pattern))
            .Select(p => new { p.ProductId, p.ProductName });
    }
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class UpperHalfByPriceRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

public static class FindUpperHalfByPriceQuery
{
    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<UpperHalfByPriceRow>(
            """
            SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
            FROM [{{schema}}].ShopProducts AS p
            WHERE p.IsDiscontinued = 0
            ORDER BY p.UnitPrice DESC
            """);
    }
}
```

FILE: FindUpperHalfByPrice.sql | SqlQuery
```sql
SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM [{{schema}}].ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC
```

FILE: FindRunningQuantities.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class RunningQuantityRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
    public int RunningQuantity { get; set; }
}

public static class FindRunningQuantitiesQuery
{
    public static IQueryable FindRunningQuantities(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<RunningQuantityRow>(
            """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
                   SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                          ORDER BY ol.LineNumber
                                          ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
            FROM [{{schema}}].ShopOrderLines AS ol
            """);
    }
}
```

FILE: FindRunningQuantities.sql | SqlQuery
```sql
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
       SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                              ORDER BY ol.LineNumber
                              ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
FROM [{{schema}}].ShopOrderLines AS ol
```

FILE: FindPreviousOrderDates.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class PreviousOrderDateRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime? PreviousPlacedAt { get; set; }
}

public static class FindPreviousOrderDatesQuery
{
    public static IQueryable FindPreviousOrderDates(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<PreviousOrderDateRow>(
            """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                   LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
            FROM [{{schema}}].ShopOrders AS o
            """);
    }
}
```

FILE: FindPreviousOrderDates.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM [{{schema}}].ShopOrders AS o
```

FILE: FindPriceQuartiles.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class PriceQuartileRow
{
    public int ProductId { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public long Quartile { get; set; }
}

public static class FindPriceQuartilesQuery
{
    public static IQueryable FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<PriceQuartileRow>(
            """
            SELECT p.ProductId, p.UnitPrice,
                   NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
            FROM [{{schema}}].ShopProducts AS p
            """);
    }
}
```

FILE: FindPriceQuartiles.sql | SqlQuery
```sql
SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM [{{schema}}].ShopProducts AS p
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                Label = c.Notes == null ? c.Name : c.Name + " - " + c.Notes
            });
    }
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
    {
        return ctx.Set<ShopOrder>()
            .GroupBy(o => o.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                LatestInCompany1 = g.Max(o => o.CompanyId == 1 ? (DateTime?)o.PlacedAt : null),
                LatestInCompany2 = g.Max(o => o.CompanyId == 2 ? (DateTime?)o.PlacedAt : null)
            });
    }
}
```

FILE: FindMonthEnds.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class MonthEndRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }

    [Column(TypeName = "date")]
    public DateTime MonthEnd { get; set; }
}

public static class FindMonthEndsQuery
{
    public static IQueryable FindMonthEnds(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<MonthEndRow>(
            """
            SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
            FROM [{{schema}}].ShopOrders AS o
            """);
    }
}
```

FILE: FindMonthEnds.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM [{{schema}}].ShopOrders AS o
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static IQueryable<ShopOrder> FindOrdersOfCustomer(DbContext ctx, int customerId)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId == customerId);
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address in a system reminder; it was not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Entity Framework Core and SQL Server alone.",
    "FindOrderCountsWithSubtotals, FindUpperHalfByPrice, FindRunningQuantities, FindPreviousOrderDates, FindPriceQuartiles and FindMonthEnds use ROLLUP, TOP PERCENT, window functions or EOMONTH, which have no direct LINQ translation in EF Core 10. They are written with Database.SqlQueryRaw, and each statement is also given as a SqlQuery file.",
    "The result classes of the SqlQueryRaw queries stand in the query files, beside the static class, because only the public classes of the entity files are registered as entity types. EF Core maps them ad hoc as unmapped query types.",
    "The caller enumerates the returned queries without composing further operators over them. In particular, the order of FindUpperHalfByPrice is guaranteed only when its SQL is sent as it stands.",
    "Products with equal UnitPrice in FindUpperHalfByPrice, and orders of one customer with equal PlacedAt in FindPreviousOrderDates, have no defined order in the source; the translation keeps the same SQL and adds no tie-breaker.",
    "In FindOrderCountsWithSubtotals, CompanyId and PlacedYear are nullable, because the subtotal rows of ROLLUP hold NULL in them.",
    "Quartile is a 64-bit integer, because NTILE returns bigint.",
    "MonthEnd is a DateTime mapped to date, because Dapper without a target type reads a date column as DateTime.",
    "FindCustomerLabels replaces CONCAT_WS with a conditional concatenation: Name is NOT NULL, so only a NULL in Notes has to be skipped together with its separator. string.Join was avoided because it treats NULL as an empty string and would keep the separator.",
    "FindLatestOrderPerCompany replaces PIVOT with a grouping by CustomerId and conditional MAX aggregates; customers with orders only in other companies stay in the result with NULL in both columns, as with PIVOT.",
    "The query classes are named after their method with the suffix Query, because a C# class cannot contain a method of its own name.",
    "The input classes have no navigation properties, so none were added, and the foreign keys of the database are not represented in the model.",
    "The entity classes of Shop.cs are split into one file per class. Non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "The schema placeholder is replaced with a bare schema name, so it is written in square brackets in the SQL texts, as in the table definitions of the input."
  ]
}
```