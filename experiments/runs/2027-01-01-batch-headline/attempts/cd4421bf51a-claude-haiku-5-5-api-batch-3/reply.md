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

    [Required]
    public string Name { get; set; }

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

    [Required]
    public string Description { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    public string ProductName { get; set; }

    [Required]
    public string Sku { get; set; }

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
public class ShopOrderCountRow
{
    public int? CompanyId { get; set; }

    public int? PlacedYear { get; set; }

    public int Orders { get; set; }
}

[NotMapped]
public class ShopProductPriceRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
}

[NotMapped]
public class ShopRunningQuantityRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int Quantity { get; set; }

    public int RunningQuantity { get; set; }
}

[NotMapped]
public class ShopPreviousOrderDateRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public DateTime? PreviousPlacedAt { get; set; }
}

[NotMapped]
public class ShopPriceQuartileRow
{
    public int ProductId { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quartile { get; set; }
}

[NotMapped]
public class ShopCustomerLabelRow
{
    public int CustomerId { get; set; }

    public string Label { get; set; } = string.Empty;
}

[NotMapped]
public class ShopLatestOrderRow
{
    public int CustomerId { get; set; }

    public DateTime? LatestInCompany1 { get; set; }

    public DateTime? LatestInCompany2 { get; set; }
}

[NotMapped]
public class ShopMonthEndRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public DateTime MonthEnd { get; set; }
}
```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using System.Linq;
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
        return ctx.Database.SqlQueryRaw<ShopOrderCountRow>(sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
        => ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
            .Select(p => new { p.ProductId, p.ProductName });
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using System.Linq;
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
        return ctx.Database.SqlQueryRaw<ShopProductPriceRow>(sql);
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
using System.Linq;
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
        return ctx.Database.SqlQueryRaw<ShopRunningQuantityRow>(sql);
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
using System.Linq;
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
        return ctx.Database.SqlQueryRaw<ShopPreviousOrderDateRow>(sql);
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
using System.Linq;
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
        return ctx.Database.SqlQueryRaw<ShopPriceQuartileRow>(sql);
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
using System.Linq;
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
        return ctx.Database.SqlQueryRaw<ShopCustomerLabelRow>(sql);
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
using System.Linq;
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
        return ctx.Database.SqlQueryRaw<ShopLatestOrderRow>(sql);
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
using System.Linq;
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
        return ctx.Database.SqlQueryRaw<ShopMonthEndRow>(sql);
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
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The tables are named by the plural of the entity class names: ShopCustomers, ShopOrders, ShopOrderLines, ShopProducts, all in {{schema}}; the column names equal the property names, as the SQL texts use them.",
    "Keys are inferred: ShopCustomer.CustomerId, ShopProduct.ProductId single keys; ShopOrder (CompanyId, OrderId) and ShopOrderLine (CompanyId, OrderId, LineNumber) composite keys via [PrimaryKey]. The real database keys were not given; they only serve entity tracking.",
    "A non-nullable reference property (Name, Description, Sku, ProductName) is a NOT NULL column; Notes is nullable. Non-nullable reference properties of the entity classes are kept as in the input, so the compiler reports CS8618 warnings for them.",
    "No column types, lengths or identity settings were given, so no TypeName, MaxLength or DatabaseGenerated attributes are written; they affect only writes and schema, not the read queries.",
    "Queries that EF Core cannot express in LINQ (ROLLUP, TOP PERCENT, window functions LAG/SUM/NTILE, PIVOT, EOMONTH, CONCAT_WS) run as raw SQL through ctx.Database.SqlQueryRaw<T> with the SQL text copied verbatim; the result types are unmapped [NotMapped] row classes in ShopRows.cs, so they are not registered as entity types.",
    "Nullable result columns are typed nullable: CompanyId and PlacedYear of the ROLLUP query (rollup rows return NULL), PreviousPlacedAt (LAG returns NULL for the first row), and the PIVOT columns LatestInCompany1 and LatestInCompany2 (a customer may have no order in a company).",
    "FindProductsMatching is written in LINQ: EF.Functions.Collate applies COLLATE Latin1_General_CS_AS to ProductName and EF.Functions.Like with the pattern parameter reproduces LIKE without an ESCAPE clause; the projection is an anonymous type with ProductId and ProductName.",
    "FindOrdersOfCustomer is written in LINQ as Where(CustomerId == customerId) over ShopOrder, returning entity rows with tracking as the environment states.",
    "FindUpperHalfByPrice is run as raw SQL and compared in order. Its TOP (50) PERCENT ... ORDER BY UnitPrice DESC is kept verbatim and no outer ORDER BY is added; the order is assumed to survive EF Core wrapping the SQL in a derived table. Ties in UnitPrice have no defined order in the source either.",
    "Projections (raw and anonymous) are returned as non-generic IQueryable, as the spec names for projections; the entity query returns IQueryable<ShopOrder>.",
    "The static query classes are named <MethodName>Query, because a class cannot have a member with the name of its enclosing type.",
    "The SQL texts are inlined as const raw string literals in the query files; the .sql files repeat them with {{schema}} left as the placeholder, and nothing reads the .sql files at run time.",
    "The input's 'using System;' is kept in the entity file and System and System.Linq are also imported explicitly where used; a duplicate of a caller's implicit using is assumed to produce no error.",
    "The parameter pattern of FindProductsMatching is assumed to be passed as nvarchar, the usual mapping of a .NET string, and the customerId parameter as int."
  ]
}
```