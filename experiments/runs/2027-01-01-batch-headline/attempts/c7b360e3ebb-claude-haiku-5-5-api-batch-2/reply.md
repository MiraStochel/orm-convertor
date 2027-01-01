FILE: Shop.cs | CSharpEntity
```csharp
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

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindOrderCountsWithSubtotalsRow
{
    public int? CompanyId { get; set; }

    public int? PlacedYear { get; set; }

    public int Orders { get; set; }
}

public static class FindOrderCountsWithSubtotalsQuery
{
    public static IQueryable<FindOrderCountsWithSubtotalsRow> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        const string sql = @"SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM {{schema}}.ShopOrders AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))";

        return ctx.Database.SqlQueryRaw<FindOrderCountsWithSubtotalsRow>(sql);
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

public class FindProductsMatchingRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;
}

public static class FindProductsMatchingQuery
{
    public static IQueryable<FindProductsMatchingRow> FindProductsMatching(DbContext ctx, string pattern)
        => ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
            .Select(p => new FindProductsMatchingRow
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName
            });
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindUpperHalfByPriceRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal UnitPrice { get; set; }
}

public static class FindUpperHalfByPriceQuery
{
    public static IQueryable<FindUpperHalfByPriceRow> FindUpperHalfByPrice(DbContext ctx)
    {
        const string sql = @"SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC";

        return ctx.Database.SqlQueryRaw<FindUpperHalfByPriceRow>(sql)
            .OrderByDescending(r => r.UnitPrice);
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

public class FindRunningQuantitiesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int Quantity { get; set; }

    public int RunningQuantity { get; set; }
}

public static class FindRunningQuantitiesQuery
{
    public static IQueryable<FindRunningQuantitiesRow> FindRunningQuantities(DbContext ctx)
    {
        const string sql = @"SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
       SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                              ORDER BY ol.LineNumber
                              ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
FROM {{schema}}.ShopOrderLines AS ol";

        return ctx.Database.SqlQueryRaw<FindRunningQuantitiesRow>(sql);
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

public class FindPreviousOrderDatesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public DateTime? PreviousPlacedAt { get; set; }
}

public static class FindPreviousOrderDatesQuery
{
    public static IQueryable<FindPreviousOrderDatesRow> FindPreviousOrderDates(DbContext ctx)
    {
        const string sql = @"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM {{schema}}.ShopOrders AS o";

        return ctx.Database.SqlQueryRaw<FindPreviousOrderDatesRow>(sql);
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

public class FindPriceQuartilesRow
{
    public int ProductId { get; set; }

    public decimal UnitPrice { get; set; }

    public long Quartile { get; set; }
}

public static class FindPriceQuartilesQuery
{
    public static IQueryable<FindPriceQuartilesRow> FindPriceQuartiles(DbContext ctx)
    {
        const string sql = @"SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM {{schema}}.ShopProducts AS p";

        return ctx.Database.SqlQueryRaw<FindPriceQuartilesRow>(sql);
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

public class FindCustomerLabelsRow
{
    public int CustomerId { get; set; }

    public string Label { get; set; } = null!;
}

public static class FindCustomerLabelsQuery
{
    public static IQueryable<FindCustomerLabelsRow> FindCustomerLabels(DbContext ctx)
    {
        const string sql = @"SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
FROM {{schema}}.ShopCustomers AS c";

        return ctx.Database.SqlQueryRaw<FindCustomerLabelsRow>(sql);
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

public class FindLatestOrderPerCompanyRow
{
    public int CustomerId { get; set; }

    public DateTime? LatestInCompany1 { get; set; }

    public DateTime? LatestInCompany2 { get; set; }
}

public static class FindLatestOrderPerCompanyQuery
{
    public static IQueryable<FindLatestOrderPerCompanyRow> FindLatestOrderPerCompany(DbContext ctx)
    {
        const string sql = @"SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
      FROM {{schema}}.ShopOrders AS o) AS src
PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv";

        return ctx.Database.SqlQueryRaw<FindLatestOrderPerCompanyRow>(sql);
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

public class FindMonthEndsRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public DateTime MonthEnd { get; set; }
}

public static class FindMonthEndsQuery
{
    public static IQueryable<FindMonthEndsRow> FindMonthEnds(DbContext ctx)
    {
        const string sql = @"SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o";

        return ctx.Database.SqlQueryRaw<FindMonthEndsRow>(sql);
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
        => ctx.Set<ShopOrder>().Where(o => o.CustomerId == customerId);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Queries with no LINQ translation use DbContext.Database.SqlQueryRaw<T> with an unmapped, keyless-style result class: FindOrderCountsWithSubtotals (ROLLUP), FindUpperHalfByPrice (TOP PERCENT), FindRunningQuantities (window SUM), FindPreviousOrderDates (LAG), FindPriceQuartiles (NTILE), FindCustomerLabels (CONCAT_WS), FindLatestOrderPerCompany (PIVOT), FindMonthEnds (EOMONTH).",
    "Each SQL-based query method embeds its SQL text verbatim as a local constant; the matching .sql file carries the identical text. The method does not read the .sql file at run time.",
    "The {{schema}} placeholder is written in every table annotation and every SQL text, as required.",
    "NTILE returns bigint in SQL Server, so Quartile is typed long.",
    "EOMONTH on a datetime2 argument is assumed to return date or datetime2; both are read into DateTime.",
    "FindUpperHalfByPrice: an outer OrderByDescending on UnitPrice is added so that the rows keep the price order of the source. Rows with equal prices have no defined order in the source either, so tie order may differ.",
    "FindProductsMatching is written in LINQ with EF.Functions.Collate(ProductName, 'Latin1_General_CS_AS') and EF.Functions.Like, which yields the same predicate as the source SQL.",
    "FindOrdersOfCustomer is written in LINQ and returns ShopOrder entities with all five columns, as the source query selects them.",
    "The PIVOT in FindLatestOrderPerCompany is kept exactly as in the source, including the qualified FOR column src.CompanyId; it is assumed that SQL Server accepts it as the source does.",
    "Column types are fixed with TypeName to match SQL Server: datetime2(3) for PlacedAt, decimal(18,4) for prices, varchar(32) for Sku.",
    "ShopProduct.ProductId is not database-generated (DatabaseGeneratedOption.None); ShopCustomer.CustomerId is an identity column.",
    "ShopOrder and ShopOrderLine use [PrimaryKey] for their composite keys.",
    "No navigation properties are added, so the foreign keys are not mapped as relationships; no query needs them.",
    "Entity classes are kept in one file, Shop.cs, as in the input. Non-nullable reference properties are initialised with null! to avoid nullable warnings.",
    "Projection classes (FindOrderCountsWithSubtotalsRow and the others) are public classes in the query files and are not entities; the caller registers only the entity-file classes.",
    "Query methods take DbContext ctx and return IQueryable, without running the query.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied upon as the task states; no other using is omitted."
  ]
}
```