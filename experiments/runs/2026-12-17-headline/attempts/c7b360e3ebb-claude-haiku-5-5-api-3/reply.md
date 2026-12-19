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

public static class FindOrderCountsWithSubtotalsQuery
{
    public sealed class Result
    {
        public int? CompanyId { get; set; }

        public int? PlacedYear { get; set; }

        public int Orders { get; set; }
    }

    public static IQueryable<Result> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>("""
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
    public sealed class Result
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;
    }

    public static IQueryable<Result> FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
            .Select(p => new Result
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
    public sealed class Result
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public decimal UnitPrice { get; set; }
    }

    public static IQueryable<Result> FindUpperHalfByPrice(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>("""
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
    public sealed class Result
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int Quantity { get; set; }

        public int RunningQuantity { get; set; }
    }

    public static IQueryable<Result> FindRunningQuantities(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>("""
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
    public sealed class Result
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public DateTime PlacedAt { get; set; }

        public DateTime? PreviousPlacedAt { get; set; }
    }

    public static IQueryable<Result> FindPreviousOrderDates(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>("""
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
    public sealed class Result
    {
        public int ProductId { get; set; }

        public decimal UnitPrice { get; set; }

        public long Quartile { get; set; }
    }

    public static IQueryable<Result> FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>("""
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
    public sealed class Result
    {
        public int CustomerId { get; set; }

        public string Label { get; set; } = null!;
    }

    public static IQueryable<Result> FindCustomerLabels(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>("""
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
    public sealed class Result
    {
        public int CustomerId { get; set; }

        public DateTime? LatestInCompany1 { get; set; }

        public DateTime? LatestInCompany2 { get; set; }
    }

    public static IQueryable<Result> FindLatestOrderPerCompany(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>("""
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
    public sealed class Result
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public DateTime MonthEnd { get; set; }
    }

    public static IQueryable<Result> FindMonthEnds(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>("""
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
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId == customerId)
            .AsNoTracking();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of the EF Core 10 and SQL Server APIs and has not been verified.",
    "{{schema}} is written in every Table attribute and in every SQL text, including the SQL embedded in the C# files.",
    "Entities carry no navigation properties; the foreign keys of the input are not mapped as EF relationships, and the entities expose the columns only.",
    "ShopCustomers.CustomerId is an identity key; ShopProducts.ProductId is a key with DatabaseGenerated None, because the input column has no IDENTITY.",
    "ShopOrders and ShopOrderLines have composite keys declared with [PrimaryKey]; their key properties carry no [Key] attribute.",
    "Column types are fixed where EF's default would differ: datetime2(3) for PlacedAt, decimal(18,4) for the prices, varchar(32) for Sku.",
    "Non-nullable string properties carry '= null!' initializers; this only silences nullable warnings and changes no mapping.",
    "FindProductsMatching is LINQ: the case-sensitive collation is applied with EF.Functions.Collate (EF Core 8 or later) inside EF.Functions.Like; the pattern is passed unchanged.",
    "FindOrdersOfCustomer is LINQ returning entities with AsNoTracking; no ordering is added because the input has none.",
    "The queries that EF Core cannot express in LINQ (ROLLUP, TOP PERCENT, window functions, LAG, NTILE, CONCAT_WS, PIVOT, EOMONTH) are written with SqlQueryRaw using the SQL text of the input, so the server runs the same statement; each has a matching SqlQuery file.",
    "Each raw query has its result class nested in its static query class, named Result, so no extra public class is added to the entity files or the registered entity types.",
    "Nullability of the result classes follows the SQL semantics: ROLLUP subtotal rows give NULL in CompanyId and PlacedYear (int?), LAG gives NULL for the first order of a customer (DateTime?), and PIVOT gives NULL for a company without orders (DateTime?). NTILE returns bigint, so Quartile is long; SUM over int returns int.",
    "EOMONTH is mapped to DateTime; SqlClient reads both date and datetime2 results as DateTime.",
    "FindUpperHalfByPrice keeps its ORDER BY and TOP PERCENT in the raw SQL, so its order is the order of the server; ties on UnitPrice are ordered as the server chooses, exactly as in the source.",
    "Result rows of the other queries are unordered, as in the source, so they are to be compared as multisets or after the caller imposes an order.",
    "The static query classes are named <QueryName>Query, because a member cannot carry the name of its enclosing class.",
    "The SQL text appears twice: inside the C# method and in the SqlQuery file of the same name.",
    "No DbContext, configuration or connection string is written, as the form requires."
  ]
}
```