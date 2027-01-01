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
    public string Name { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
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
        const string sql = """
            SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
            FROM {{schema}}.ShopOrders AS o
            GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
            """;
        return ctx.Database.SqlQueryRaw<Result>(sql);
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
        public string ProductName { get; set; } = string.Empty;
    }

    public static IQueryable<Result> FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(
                EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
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
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
    }

    public static IQueryable<Result> FindUpperHalfByPrice(DbContext ctx)
    {
        const string sql = """
            SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0
            ORDER BY p.UnitPrice DESC
            """;
        return ctx.Database.SqlQueryRaw<Result>(sql);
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
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
                   SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                          ORDER BY ol.LineNumber
                                          ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
            FROM {{schema}}.ShopOrderLines AS ol
            """;
        return ctx.Database.SqlQueryRaw<Result>(sql);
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
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                   LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
            FROM {{schema}}.ShopOrders AS o
            """;
        return ctx.Database.SqlQueryRaw<Result>(sql);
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
        const string sql = """
            SELECT p.ProductId, p.UnitPrice,
                   NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
            FROM {{schema}}.ShopProducts AS p
            """;
        return ctx.Database.SqlQueryRaw<Result>(sql);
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
        public string Label { get; set; } = string.Empty;
    }

    public static IQueryable<Result> FindCustomerLabels(DbContext ctx)
    {
        const string sql = """
            SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
            FROM {{schema}}.ShopCustomers AS c
            """;
        return ctx.Database.SqlQueryRaw<Result>(sql);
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
        const string sql = """
            SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
            FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
                  FROM {{schema}}.ShopOrders AS o) AS src
            PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv
            """;
        return ctx.Database.SqlQueryRaw<Result>(sql);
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
        const string sql = """
            SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
            FROM {{schema}}.ShopOrders AS o
            """;
        return ctx.Database.SqlQueryRaw<Result>(sql);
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
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId);
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the names used in the SQL texts (ShopCustomers, ShopOrders, ShopOrderLines, ShopProducts) in schema {{schema}}; each entity class maps to its plural table through [Table].",
    "Column names equal the property names of the entity classes; no [Column] renaming is applied.",
    "Primary keys are not stated in the input. Assumed: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber). They are needed so that every registered entity class has a key; they affect no query result because the entity queries use AsNoTracking.",
    "Non-nullable C# properties (string, int, bool, decimal, DateTime without ?) are assumed to correspond to NOT NULL columns; nullable ones (string? Notes) to nullable columns.",
    "Entity classes keep the input's non-nullable string properties without initializers, so the compiler reports CS8618 warnings; these are warnings only.",
    "Decimal column precision and other type details are not stated; no [Column(TypeName)] is given since it does not affect reads.",
    "The queries that EF Core cannot express in LINQ (ROLLUP, window functions SUM/LAG/NTILE, PIVOT, TOP PERCENT with ORDER BY, CONCAT_WS, EOMONTH) are run through Database.SqlQueryRaw with the SQL text of the input, so their rows and their order match the source. The SQL of each such query appears both in its .cs file (as a constant) and in its .sql file.",
    "FindProductsMatching is written in LINQ: EF.Functions.Collate(ProductName, 'Latin1_General_CS_AS') with EF.Functions.Like(..., pattern); this yields the same predicate as the source SQL.",
    "FindOrdersOfCustomer returns ShopOrder entities (its select list is all columns of ShopOrder) and uses AsNoTracking so that rows with equal keys are not merged by identity resolution.",
    "Result types of the raw and projected queries are public nested classes inside the query classes, not entity files; they are therefore not registered as entity types and need no [NotMapped] or [Keyless]. Each query class is named <Method>Query because a member cannot have the name of its enclosing class.",
    "SqlQueryRaw with result types that are not in the model is assumed to work as a keyless, unmapped result type in EF Core 10.",
    "Result types follow SQL types: COUNT and YEAR give int; SUM over int gives int; NTILE gives bigint, mapped to long; ROLLUP NULL rows require int? for CompanyId and PlacedYear; LAG and PIVOT results are nullable DateTime; EOMONTH returns a date type, mapped to DateTime.",
    "The SQL-based queries are not composed with further LINQ by the caller; they are executed as written, so the ORDER BY of FindUpperHalfByPrice is honored.",
    "Parameter names: FindProductsMatching takes string pattern; FindOrdersOfCustomer takes int customerId; the SQL texts use @pattern and @customerId, which match these names in the LINQ version through the method parameters.",
    "No tool, web source, repository, memory, saved fact, custom instruction, project or file was used or consulted."
  ]
}
```