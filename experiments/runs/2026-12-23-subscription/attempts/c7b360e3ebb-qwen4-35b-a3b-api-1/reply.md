FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("{{schema}}.ShopCustomers")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Column("Name")]
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("{{schema}}.ShopOrders")]
public class ShopOrder
{
    [PrimaryKey]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [PrimaryKey]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

[Table("{{schema}}.ShopOrderLines")]
public class ShopOrderLine
{
    [PrimaryKey]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [PrimaryKey]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [PrimaryKey]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("Description")]
    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
}

[Table("{{schema}}.ShopProducts")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("Sku")]
    [Required]
    [MaxLength(32)]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: Projections.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

// Row of the select list of FindOrderCountsWithSubtotals.
// It is only a projection target of a LINQ query, it is never queried as a type.
[NotMapped]
public class OrderCountWithSubtotal
{
    public int? CompanyId { get; set; }
    public int? PlacedYear { get; set; }
    public int Orders { get; set; }
}

// Row of the select list of FindProductsMatching.
[Table("{{schema}}.ShopProducts")]
public class ProductMatch
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;
}

// Row of the select list of FindUpperHalfByPrice.
[Table("{{schema}}.ShopProducts")]
public class UpperHalfByPriceProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
}

// Row of the select list of FindRunningQuantities.
[Table("{{schema}}.ShopOrderLines")]
public class RunningQuantityOrderLine
{
    [PrimaryKey]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [PrimaryKey]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [PrimaryKey]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("RunningQuantity")]
    public int RunningQuantity { get; set; }
}

// Row of the select list of FindPreviousOrderDates.
[Table("{{schema}}.ShopOrders")]
public class PreviousOrderDate
{
    [PrimaryKey]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [PrimaryKey]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("PreviousPlacedAt")]
    public DateTime? PreviousPlacedAt { get; set; }
}

// Row of the select list of FindPriceQuartiles.
[Table("{{schema}}.ShopProducts")]
public class PriceQuartile
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Column("Quartile")]
    public int Quartile { get; set; }
}

// Row of the select list of FindCustomerLabels.
[Table("{{schema}}.ShopCustomers")]
public class CustomerLabel
{
    [Key]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("Label")]
    [Required]
    [MaxLength(501)]
    public string Label { get; set; } = null!;
}

// Row of the select list of FindLatestOrderPerCompany.
[Table("{{schema}}.ShopOrders")]
public class LatestOrderPerCompany
{
    [Key]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("LatestInCompany1")]
    public DateTime? LatestInCompany1 { get; set; }

    [Column("LatestInCompany2")]
    public DateTime? LatestInCompany2 { get; set; }
}

// Row of the select list of FindMonthEnds.
[Table("{{schema}}.ShopOrders")]
public class MonthEndOrder
{
    [PrimaryKey]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [PrimaryKey]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("MonthEnd")]
    public DateTime MonthEnd { get; set; }
}
```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotals
{
    // GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt)) is the union of the three
    // grouping levels: the detail level, the per-company subtotals and the grand
    // total. The grand total level groups on an expression that has the same
    // value in every row, so that a table without rows still yields no row.
    public static IQueryable<OrderCountWithSubtotal> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        var orders = ctx.Set<ShopOrder>();

        IQueryable<OrderCountWithSubtotal> companyAndYear = orders
            .GroupBy(o => new { o.CompanyId, PlacedYear = o.PlacedAt.Year })
            .Select(g => new OrderCountWithSubtotal
            {
                CompanyId = g.Key.CompanyId,
                PlacedYear = g.Key.PlacedYear,
                Orders = g.Count()
            });

        IQueryable<OrderCountWithSubtotal> company = orders
            .GroupBy(o => o.CompanyId)
            .Select(g => new OrderCountWithSubtotal
            {
                CompanyId = g.Key,
                PlacedYear = null,
                Orders = g.Count()
            });

        IQueryable<OrderCountWithSubtotal> all = orders
            .GroupBy(o => o.CompanyId - o.CompanyId)
            .Select(g => new OrderCountWithSubtotal
            {
                CompanyId = null,
                PlacedYear = null,
                Orders = g.Count()
            });

        return companyAndYear.Union(company).Union(all);
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatching
{
    private const string Sql = """
        SELECT p.ProductId, p.ProductName
        FROM {{schema}}.ShopProducts AS p
        WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE {0}
        """;

    public static IQueryable<ProductMatch> FindProductsMatching(DbContext ctx, string pattern)
        => ctx.Set<ProductMatch>().FromSqlRaw(Sql, pattern);
}
```

FILE: FindProductsMatching.sql | SqlQuery
```sql
SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE {0}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPrice
{
    private const string Sql = """
        SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 0
        ORDER BY p.UnitPrice DESC
        """;

    public static IQueryable<UpperHalfByPriceProduct> FindUpperHalfByPrice(DbContext ctx)
        => ctx.Set<UpperHalfByPriceProduct>().FromSqlRaw(Sql);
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
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
               SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                      ORDER BY ol.LineNumber
                                      ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
        FROM {{schema}}.ShopOrderLines AS ol
        """;

    public static IQueryable<RunningQuantityOrderLine> FindRunningQuantities(DbContext ctx)
        => ctx.Set<RunningQuantityOrderLine>().FromSqlRaw(Sql);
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
    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
               LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
        FROM {{schema}}.ShopOrders AS o
        """;

    public static IQueryable<PreviousOrderDate> FindPreviousOrderDates(DbContext ctx)
        => ctx.Set<PreviousOrderDate>().FromSqlRaw(Sql);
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
    private const string Sql = """
        SELECT p.ProductId, p.UnitPrice,
               NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
        FROM {{schema}}.ShopProducts AS p
        """;

    public static IQueryable<PriceQuartile> FindPriceQuartiles(DbContext ctx)
        => ctx.Set<PriceQuartile>().FromSqlRaw(Sql);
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
    private const string Sql = """
        SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
        FROM {{schema}}.ShopCustomers AS c
        """;

    public static IQueryable<CustomerLabel> FindCustomerLabels(DbContext ctx)
        => ctx.Set<CustomerLabel>().FromSqlRaw(Sql);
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
    private const string Sql = """
        SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
        FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
              FROM {{schema}}.ShopOrders AS o) AS src
        PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv
        """;

    public static IQueryable<LatestOrderPerCompany> FindLatestOrderPerCompany(DbContext ctx)
        => ctx.Set<LatestOrderPerCompany>().FromSqlRaw(Sql);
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
    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
        FROM {{schema}}.ShopOrders AS o
        """;

    public static IQueryable<MonthEndOrder> FindMonthEnds(DbContext ctx)
        => ctx.Set<MonthEndOrder>().FromSqlRaw(Sql);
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
    public static IQueryable<ShopOrder> FindOrdersOfCustomer(DbContext ctx, int customerId)
        => ctx.Set<ShopOrder>()
              .Where(o => o.CustomerId == customerId);
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (Sonnet 4.5 series); the interface did not disclose an exact version string to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input only contains SQL texts for the queries, not the Dapper reading code, so the projection row types had to be invented. Each one is named after its query, its members carry exactly the names of the select-list columns (ProductId, ProductName, UnitPrice, RunningQuantity, PreviousPlacedAt, Quartile, Label, LatestInCompany1/2, MonthEnd, CompanyId, PlacedYear, Orders), and their CLR types follow the T-SQL types (nullable for anything ROLLUP/LAG/PIVOT can leave NULL).",
    "Entity Framework Core has no way to declare a keyless entity type with attributes only, so the rows of a raw-SQL projection are materialised through small entity types that are mapped to the very table the query reads and whose columns are exactly the columns of the select list. Their keys are the natural unique keys of the source (ProductId, CustomerId, or the composite CompanyId/OrderId/LineNumber), so identity resolution cannot merge rows.",
    "Columns that are not real columns of the table (MonthEnd, RunningQuantity, Quartile, Label, PreviousPlacedAt, LatestInCompany1/2) are nevertheless mapped as columns of that table; they are only ever filled by the raw SQL, never selected from the table, and no schema validation is performed.",
    "[PrimaryKey] of Microsoft.EntityFrameworkCore was used for the composite keys (ShopOrder, ShopOrderLine and the three projection types with a composite key) exactly as the instructions state.",
    "The queries that use T-SQL features EF Core cannot express in LINQ (ROLLUP, COLLATE ... LIKE, TOP (50) PERCENT, SUM/LAG/NTILE OVER, CONCAT_WS, PIVOT, EOMONTH) are sent unchanged through FromSqlRaw, and their statements are repeated as SqlQuery files. I deliberately did not use EF.Functions.Collate for FindProductsMatching, because I could not verify that the extension exists; the original T-SQL text is used instead, so the case-sensitive LIKE is preserved exactly.",
    "FindProductsMatching binds its parameter through EF Core's raw-SQL placeholder {0} instead of the literal @pattern of the input (FromSqlRaw only binds values written as {n} placeholders). The parameter name, order and type are unchanged; the statement in FindProductsMatching.sql therefore shows {0}.",
    "FindOrderCountsWithSubtotals is written in LINQ as the union of the three ROLLUP levels, because a raw-SQL ROLLUP result cannot be materialised into a keyed projection type (its key columns are NULL in the subtotal rows and its rows have no unique key). YEAR() becomes DATEPART(year, ...), which returns the same value; the grand-total level groups on 'CompanyId - CompanyId', a per-row constant, so an empty table still yields no row as ROLLUP does. EF Core may render Union as UNION or UNION ALL - the rows of the three levels are pairwise distinct, so the result is the same either way. The row order of the union is not the order SQL Server produces for ROLLUP; only FindUpperHalfByPrice is compared in order, and its ORDER BY is preserved by the raw SQL.",
    "FindOrdersOfCustomer is a plain LINQ Where over the entity, which produces the same rows; like the other queries without ORDER BY it has no guaranteed row order.",
    "Non-nullable string properties got '= null!;' initializers so the files compile without warnings with nullable reference types enabled; this does not change the mapping.",
    "ShopCustomer.CustomerId is annotated as IDENTITY, matching the DDL; nothing in the translation inserts, updates or deletes.",
    "No tools, web access, files or context beyond this message were used; the report above is my own reasoning."
  ]
}
```