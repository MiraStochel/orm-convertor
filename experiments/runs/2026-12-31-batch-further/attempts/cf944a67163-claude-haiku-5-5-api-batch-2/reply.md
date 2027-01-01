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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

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
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopRows.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindOrderCountsWithSubtotalsRow
{
    public int? CompanyId { get; set; }
    public int? PlacedYear { get; set; }
    public int Orders { get; set; }
}

[NotMapped]
public class FindUpperHalfByPriceRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal UnitPrice { get; set; }
}

[NotMapped]
public class FindRunningQuantitiesRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
    public int RunningQuantity { get; set; }
}

[NotMapped]
public class FindPreviousOrderDatesRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public DateTime? PreviousPlacedAt { get; set; }
}

[NotMapped]
public class FindPriceQuartilesRow
{
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public long Quartile { get; set; }
}

[NotMapped]
public class FindCustomerLabelsRow
{
    public int CustomerId { get; set; }
    public string Label { get; set; } = null!;
}

[NotMapped]
public class FindLatestOrderPerCompanyRow
{
    public int CustomerId { get; set; }
    public DateTime? LatestInCompany1 { get; set; }
    public DateTime? LatestInCompany2 { get; set; }
}

[NotMapped]
public class FindMonthEndsRow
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

public static class FindOrderCountsWithSubtotalsQuery
{
    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindOrderCountsWithSubtotalsRow>(
            """
            SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
            FROM {{schema}}.ShopOrders AS o
            GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
            """);
    }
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
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(
                EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
            .Select(p => new { p.ProductId, p.ProductName });
    }
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindUpperHalfByPriceRow>(
            """
            SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0
            ORDER BY p.UnitPrice DESC
            """);
    }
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
    public static IQueryable FindRunningQuantities(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindRunningQuantitiesRow>(
            """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
                   SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                          ORDER BY ol.LineNumber
                                          ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
            FROM {{schema}}.ShopOrderLines AS ol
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
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: FindPreviousOrderDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    public static IQueryable FindPreviousOrderDates(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPreviousOrderDatesRow>(
            """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                   LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
            FROM {{schema}}.ShopOrders AS o
            """);
    }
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

public static class FindPriceQuartilesQuery
{
    public static IQueryable FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPriceQuartilesRow>(
            """
            SELECT p.ProductId, p.UnitPrice,
                   NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
            FROM {{schema}}.ShopProducts AS p
            """);
    }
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
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindCustomerLabelsRow>(
            """
            SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
            FROM {{schema}}.ShopCustomers AS c
            """);
    }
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

public static class FindLatestOrderPerCompanyQuery
{
    public static IQueryable FindLatestOrderPerCompany(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindLatestOrderPerCompanyRow>(
            """
            SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
            FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
                  FROM {{schema}}.ShopOrders AS o) AS src
            PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv
            """);
    }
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

public static class FindMonthEndsQuery
{
    public static IQueryable FindMonthEnds(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindMonthEndsRow>(
            """
            SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
            FROM {{schema}}.ShopOrders AS o
            """);
    }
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

public static class FindOrdersOfCustomerQuery
{
    public static IQueryable<ShopOrder> FindOrdersOfCustomer(DbContext ctx, int customerId)
    {
        return ctx.Set<ShopOrder>().Where(o => o.CustomerId == customerId);
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are mapped with attributes only: [Table] with Schema = \"{{schema}}\", [Key] or [PrimaryKey] for composite keys, [DatabaseGenerated] set explicitly (Identity only for ShopCustomers.CustomerId, None elsewhere), [Column(TypeName)] for decimal(18,4), datetime2(3) and varchar(32), [MaxLength] and [Required] for the nvarchar columns.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; this changes no mapping.",
    "No navigation properties were added, so no relationship is configured explicitly; FK-named properties may be picked up by convention, which affects no query here.",
    "Queries that EF Core LINQ cannot express (window functions, ROLLUP, PIVOT, CONCAT_WS, EOMONTH, TOP PERCENT, NTILE, LAG) are written as SQL through Database.SqlQueryRaw<T> with the SQL text copied verbatim into the query method, and the same SQL is given as a .sql file.",
    "Row classes used by SqlQueryRaw are public [NotMapped] classes in ShopRows.cs, so the caller does not register them as entity types.",
    "Query methods whose result is a projection return the non-generic IQueryable, as the instructions prescribe; the names of the row classes and query classes (<Name>Query) were chosen by me, because the input names none.",
    "FindProductsMatching is written in LINQ with EF.Functions.Collate(ProductName, \"Latin1_General_CS_AS\") and EF.Functions.Like(..., pattern), which should produce the same predicate as the source COLLATE ... LIKE @pattern.",
    "FindOrdersOfCustomer is written in LINQ over ctx.Set<ShopOrder>() and returns the entity rows.",
    "FindUpperHalfByPrice stays raw SQL, because TOP (50) PERCENT (rounded up over the filtered count) has no LINQ form; no extra outer ORDER BY is added, so the order produced by the source ORDER BY is kept as far as EF Core's wrapping of SqlQueryRaw preserves it.",
    "FindLatestOrderPerCompany copies the PIVOT clause verbatim, including the qualified src.CompanyId in the FOR clause, as in the source; if SQL Server rejects that form, the source query would reject it too.",
    "EOMONTH on datetime2 is mapped to DateTime, which covers both the date and the datetime2 return types.",
    "NTILE returns bigint, so Quartile is mapped to long; SUM over int returns int, so RunningQuantity is int; COUNT(*) is int, so Orders is int.",
    "The SQL of each raw query is written with the literal placeholder {{schema}}, as the instructions require, and no parameters are passed to any raw query, so no SqlParameter is needed.",
    "No tool, search, file access or external source was used; no memory or other context was supplied."
  ]
}
```