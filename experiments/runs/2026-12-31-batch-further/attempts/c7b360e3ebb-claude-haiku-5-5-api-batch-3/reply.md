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

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        const string sql = """
            SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
            FROM {{schema}}.ShopOrders AS o
            GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
            """;

        return ctx.Database.SqlQueryRaw<OrderCountRow>(sql);
    }

    public class OrderCountRow
    {
        public int? CompanyId { get; set; }
        public int? PlacedYear { get; set; }
        public int Orders { get; set; }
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
        const string sql = """
            SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0
            ORDER BY p.UnitPrice DESC
            """;

        return ctx.Database.SqlQueryRaw<UpperHalfByPriceRow>(sql)
            .OrderByDescending(r => r.UnitPrice);
    }

    public class UpperHalfByPriceRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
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
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
                   SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                          ORDER BY ol.LineNumber
                                          ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
            FROM {{schema}}.ShopOrderLines AS ol
            """;

        return ctx.Database.SqlQueryRaw<RunningQuantityRow>(sql);
    }

    public class RunningQuantityRow
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int Quantity { get; set; }
        public int RunningQuantity { get; set; }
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
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                   LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
            FROM {{schema}}.ShopOrders AS o
            """;

        return ctx.Database.SqlQueryRaw<PreviousOrderDateRow>(sql);
    }

    public class PreviousOrderDateRow
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime PlacedAt { get; set; }
        public DateTime? PreviousPlacedAt { get; set; }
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
        const string sql = """
            SELECT p.ProductId, p.UnitPrice,
                   NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
            FROM {{schema}}.ShopProducts AS p
            """;

        return ctx.Database.SqlQueryRaw<PriceQuartileRow>(sql);
    }

    public class PriceQuartileRow
    {
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public long Quartile { get; set; }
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
        const string sql = """
            SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
            FROM {{schema}}.ShopCustomers AS c
            """;

        return ctx.Database.SqlQueryRaw<CustomerLabelRow>(sql);
    }

    public class CustomerLabelRow
    {
        public int CustomerId { get; set; }
        public string Label { get; set; } = null!;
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
        const string sql = """
            SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
            FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
                  FROM {{schema}}.ShopOrders AS o) AS src
            PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv
            """;

        return ctx.Database.SqlQueryRaw<LatestOrderPerCompanyRow>(sql);
    }

    public class LatestOrderPerCompanyRow
    {
        public int CustomerId { get; set; }
        public DateTime? LatestInCompany1 { get; set; }
        public DateTime? LatestInCompany2 { get; set; }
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
        const string sql = """
            SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
            FROM {{schema}}.ShopOrders AS o
            """;

        return ctx.Database.SqlQueryRaw<MonthEndRow>(sql);
    }

    public class MonthEndRow
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public DateTime MonthEnd { get; set; }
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
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId == customerId);
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file with the four entity classes; ShopCustomer, ShopOrder, ShopOrderLine and ShopProduct are mapped with [Table(..., Schema = \"{{schema}}\")].",
    "Composite keys use the class-level [PrimaryKey] attribute of Microsoft.EntityFrameworkCore; single keys use [Key]. Key columns are marked DatabaseGeneratedOption.None except ShopCustomer.CustomerId, which is Identity.",
    "No navigation properties are added; the foreign keys stay as scalar properties, so the entities have the same shape as the input.",
    "Column types are fixed with TypeName: decimal(18,4) for prices, datetime2(3) for PlacedAt, varchar(32) for Sku. Nullable reference types drive nullability; non-nullable string properties use null! initialisers.",
    "Each query method is named after its SQL file. Each query class is named <Method>Query, so that the class name does not clash with the method name.",
    "Queries that LINQ cannot express (ROLLUP, window functions, PIVOT, EOMONTH, CONCAT_WS, TOP PERCENT) run through DatabaseFacade.SqlQueryRaw with the SQL text of the input. The SQL is written inline as a const raw string literal in the method; the matching .sql file carries the same text and is not loaded at run time.",
    "The result types of those queries are nested public DTO classes in the query file. They are not entity types of the entity files and so are not registered. Their members match the select-list column names; ROLLUP's NULL subtotal keys are int?, LAG's first-row NULL is DateTime?, NTILE returns bigint and so is long, and the EOMONTH result is read as DateTime.",
    "FindUpperHalfByPrice is composed with OrderByDescending(UnitPrice) on the outer query so that the output is ordered explicitly. The rows come from the TOP (50) PERCENT of the inner SQL, so rows tied on UnitPrice at the cut-off, and the order among ties, are left to the server as in the source query.",
    "FindProductsMatching is written in LINQ: EF.Functions.Collate(ProductName, 'Latin1_General_CS_AS') followed by EF.Functions.Like(..., pattern), which produces the same case-sensitive LIKE as the source.",
    "FindOrdersOfCustomer is written in LINQ as a filter on ShopOrder and returns the entity type, with the same five columns as the entity.",
    "Projections return the non-generic IQueryable as the form requires. Projections written in LINQ use anonymous types whose members are named like the source columns.",
    "The PIVOT in FindLatestOrderPerCompany uses the qualified name src.CompanyId in its FOR clause, as the input does; I assumed SQL Server 2022 accepts it, and I did not change it.",
    "The DTO and anonymous-type members are assumed to be read by the caller by name, and the ROLLUP, PIVOT and window results are compared as multisets, since only FindUpperHalfByPrice is compared in order.",
    "No package, context, configuration or connection string is included, as the form requires. The entity and query files carry their own using directives, and System.Linq is not repeated because the caller supplies it implicitly."
  ]
}
```