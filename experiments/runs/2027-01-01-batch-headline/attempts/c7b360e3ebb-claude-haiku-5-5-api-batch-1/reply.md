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
[PrimaryKey("CompanyId", "OrderId")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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

FILE: Results.cs | CSharpEntity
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
public class FindProductsMatchingRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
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
    public static IQueryable<FindOrderCountsWithSubtotalsRow> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        const string sql = """
            SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
            FROM {{schema}}.ShopOrders AS o
            GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
            """;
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

public static class FindProductsMatchingQuery
{
    public static IQueryable<FindProductsMatchingRow> FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
            .Select(p => new FindProductsMatchingRow
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName
            });
    }
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    public static IQueryable<FindUpperHalfByPriceRow> FindUpperHalfByPrice(DbContext ctx)
    {
        const string sql = """
            SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0
            ORDER BY p.UnitPrice DESC
            """;
        return ctx.Database.SqlQueryRaw<FindUpperHalfByPriceRow>(sql);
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
    public static IQueryable<FindRunningQuantitiesRow> FindRunningQuantities(DbContext ctx)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
                   SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                          ORDER BY ol.LineNumber
                                          ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
            FROM {{schema}}.ShopOrderLines AS ol
            """;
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

public static class FindPreviousOrderDatesQuery
{
    public static IQueryable<FindPreviousOrderDatesRow> FindPreviousOrderDates(DbContext ctx)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                   LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
            FROM {{schema}}.ShopOrders AS o
            """;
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

public static class FindPriceQuartilesQuery
{
    public static IQueryable<FindPriceQuartilesRow> FindPriceQuartiles(DbContext ctx)
    {
        const string sql = """
            SELECT p.ProductId, p.UnitPrice,
                   NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
            FROM {{schema}}.ShopProducts AS p
            """;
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

public static class FindCustomerLabelsQuery
{
    public static IQueryable<FindCustomerLabelsRow> FindCustomerLabels(DbContext ctx)
    {
        const string sql = """
            SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
            FROM {{schema}}.ShopCustomers AS c
            """;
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

public static class FindLatestOrderPerCompanyQuery
{
    public static IQueryable<FindLatestOrderPerCompanyRow> FindLatestOrderPerCompany(DbContext ctx)
    {
        const string sql = """
            SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
            FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
                  FROM {{schema}}.ShopOrders AS o) AS src
            PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv
            """;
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

public static class FindMonthEndsQuery
{
    public static IQueryable<FindMonthEndsRow> FindMonthEnds(DbContext ctx)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
            FROM {{schema}}.ShopOrders AS o
            """;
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
    {
        return ctx.Set<ShopOrder>().Where(o => o.CustomerId == customerId);
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query classes are named <FileName>Query because a member cannot carry the name of its enclosing type; the method names equal the file base names as required.",
    "Projection result types are [NotMapped] classes named <QueryName>Row in Results.cs, so the caller does not register them as entities; they are unmapped types used only in projections and SqlQueryRaw.",
    "FindProductsMatching is written in LINQ: EF.Functions.Collate(ProductName, 'Latin1_General_CS_AS') combined with EF.Functions.Like, which produces the same COLLATE ... LIKE predicate; no SqlQuery file is needed for it.",
    "FindOrdersOfCustomer is written in LINQ and returns ShopOrder entities, which match its five selected columns.",
    "Queries that LINQ cannot express (ROLLUP, TOP PERCENT, window functions, PIVOT, EOMONTH, CONCAT_WS) are run with SqlQueryRaw with the same SQL text; the SQL is embedded as a constant in the .cs file and also provided as a .sql file of role SqlQuery.",
    "The SQL queries have no parameters, so no SqlParameter is needed; the SQL is executed directly and not composed with further LINQ, so the ORDER BY of FindUpperHalfByPrice is not wrapped in a subquery.",
    "FindUpperHalfByPrice is returned in the order of its SQL ORDER BY; rows with equal UnitPrice have no defined relative order in the source, so the same SQL is used to keep the same tie behaviour as far as the server allows.",
    "FindOrderCountsWithSubtotals: ROLLUP produces NULL in CompanyId (grand total row) and PlacedYear (company subtotal rows), so both are nullable in its result type; Orders is int from COUNT(*).",
    "FindPriceQuartiles: NTILE returns bigint, so Quartile is long.",
    "FindRunningQuantities: SUM over an int column returns int, so RunningQuantity is int.",
    "FindPreviousOrderDates and FindLatestOrderPerCompany: LAG and PIVOT's MAX can yield NULL, so PreviousPlacedAt and LatestInCompany1/2 are DateTime?.",
    "FindMonthEnds: EOMONTH of a datetime2(3) argument returns date or datetime2 depending on the server's rules; both are read as DateTime with a zero time part, so MonthEnd is DateTime.",
    "FindCustomerLabels: CONCAT_WS never returns NULL for these non-null Name and nullable Notes, so Label is string.",
    "Composite keys of ShopOrder and ShopOrderLine are declared with [PrimaryKey] on the class, with [DatabaseGenerated(None)] on each key property; ShopCustomer and ShopProduct use [Key], with Identity for ShopCustomer and None for ShopProduct, so EF Core does not treat ProductId as an identity column.",
    "Column types are declared explicitly to match the tables: datetime2(3) for PlacedAt, decimal(18,4) for UnitPrice, varchar(32) for Sku, and nvarchar lengths through MaxLength.",
    "No navigation properties were added, so no relationships are configured; the foreign keys of the tables are not mapped, which does not affect the read-only queries.",
    "The entity classes use '= null!' for non-nullable reference properties to avoid nullable warnings; this does not change names or mapping.",
    "The {{schema}} placeholder is written unchanged in the Table attributes, in the SQL text of the .cs files and in the .sql files.",
    "The entity file keeps the name Shop.cs and the namespace Shop of the input; the result types are in Results.cs, also in namespace Shop.",
    "Queries are not marked AsNoTracking, following the configured default of tracking entities."
  ]
}
```