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

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId))]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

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

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("Sku", TypeName = "varchar")]
    [Required]
    [MaxLength(32)]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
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

// Row of the select list of FindOrderCountsWithSubtotals. It is only the target of a
// LINQ projection, it is never queried through a DbSet, so it carries no mapping.
[NotMapped]
public class OrderCountWithSubtotal
{
    public int? CompanyId { get; set; }

    public int? PlacedYear { get; set; }

    public int Orders { get; set; }
}

// Row of the select list of FindProductsMatching.
[Table("ShopProducts", Schema = "{{schema}}")]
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
[Table("ShopProducts", Schema = "{{schema}}")]
public class UpperHalfByPriceProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

// Row of the select list of FindRunningQuantities.
[Table("ShopOrderLines", Schema = "{{schema}}")]
public class RunningQuantityOrderLine
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("RunningQuantity")]
    public int RunningQuantity { get; set; }
}

// Row of the select list of FindPreviousOrderDates.
[Table("ShopOrders", Schema = "{{schema}}")]
public class PreviousOrderDate
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId))]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("PreviousPlacedAt", TypeName = "datetime2(3)")]
    public DateTime? PreviousPlacedAt { get; set; }
}

// Row of the select list of FindPriceQuartiles.
[Table("ShopProducts", Schema = "{{schema}}")]
public class PriceQuartile
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("Quartile")]
    public int Quartile { get; set; }
}

// Row of the select list of FindCustomerLabels.
[Table("ShopCustomers", Schema = "{{schema}}")]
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
[Table("ShopOrders", Schema = "{{schema}}")]
public class LatestOrderPerCompany
{
    [Key]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("LatestInCompany1", TypeName = "datetime2(3)")]
    public DateTime? LatestInCompany1 { get; set; }

    [Column("LatestInCompany2", TypeName = "datetime2(3)")]
    public DateTime? LatestInCompany2 { get; set; }
}

// Row of the select list of FindMonthEnds.
[Table("ShopOrders", Schema = "{{schema}}")]
public class MonthEndOrder
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId))]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("MonthEnd", TypeName = "date")]
    public DateTime MonthEnd { get; set; }
}
```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQueries
{
    // GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt)) is the union of its three
    // grouping sets: the detail level, the per-company subtotals and the grand total.
    public static IQueryable<OrderCountWithSubtotal> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        var orders = ctx.Set<ShopOrder>();

        IQueryable<OrderCountWithSubtotal> byCompanyAndYear = orders
            .GroupBy(o => new { o.CompanyId, PlacedYear = o.PlacedAt.Year })
            .Select(g => new OrderCountWithSubtotal
            {
                CompanyId = g.Key.CompanyId,
                PlacedYear = g.Key.PlacedYear,
                Orders = g.Count()
            });

        IQueryable<OrderCountWithSubtotal> byCompany = orders
            .GroupBy(o => o.CompanyId)
            .Select(g => new OrderCountWithSubtotal
            {
                CompanyId = g.Key,
                PlacedYear = null,
                Orders = g.Count()
            });

        IQueryable<OrderCountWithSubtotal> grandTotal = orders
            .GroupBy(o => o.CompanyId - o.CompanyId)
            .Select(g => new OrderCountWithSubtotal
            {
                CompanyId = null,
                PlacedYear = null,
                Orders = g.Count()
            });

        return byCompanyAndYear
            .Union(byCompany)
            .Union(grandTotal);
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQueries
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

public static class FindUpperHalfByPriceQueries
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

public static class FindRunningQuantitiesQueries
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

public static class FindPreviousOrderDatesQueries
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

public static class FindPriceQuartilesQueries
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

public static class FindCustomerLabelsQueries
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

public static class FindLatestOrderPerCompanyQueries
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

public static class FindMonthEndsQueries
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

public static class FindOrdersOfCustomerQueries
{
    public static IQueryable<ShopOrder> FindOrdersOfCustomer(DbContext ctx, int customerId)
        => ctx.Set<ShopOrder>()
              .Where(o => o.CustomerId == customerId);
}
```

REPORT:

```json
{
  "model": "Anthropic Claude; the interface did not disclose an exact model name or version string to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The holder class of each query method is named '<Query>Queries' instead of '<Query>', because C# forbids a member with the same name as its enclosing type (CS0542); the method itself keeps the exact name of its SQL file, which is what the caller looks for.",
    "Composite keys are declared with [PrimaryKey(nameof(First), nameof(Second), ...)] on the first key property, because Microsoft.EntityFrameworkCore.PrimaryKeyAttribute has no parameterless form.",
    "Every [Table] attribute writes the schema with its Schema property - [Table(\"ShopOrders\", Schema = \"{{schema}}\")] - so that Entity Framework Core renders [{{schema}}].[ShopOrders] rather than one dotted identifier; the raw SQL texts keep the dotted form.",
    "The input holds only SQL texts, so the projection row types had to be invented. Each is named after its query and its members are exactly the columns of the select list (CompanyId, PlacedYear, Orders; ProductId, ProductName; UnitPrice; RunningQuantity; PreviousPlacedAt; Quartile; Label; LatestInCompany1/2; MonthEnd), with CLR types following the T-SQL types (nullable wherever ROLLUP, LAG or PIVOT can leave NULL).",
    "Entity Framework Core has no way to declare a keyless entity type with attributes alone, so the rows of a raw-SQL projection are materialised through small entity types mapped to the very table the query reads, whose key is the natural unique key of the source (ProductId, CustomerId, or the composite CompanyId/OrderId/LineNumber) so that no two rows can collide while tracking. Their mapped properties are exactly the columns the raw SQL returns.",
    "Columns that are not real columns of the table (MonthEnd, RunningQuantity, Quartile, Label, PreviousPlacedAt, LatestInCompany1/2) are mapped as columns of that table anyway; they are filled only by the raw SQL, are never selected from the table, and the caller performs no schema validation. OrderCountWithSubtotal is different: it is only a LINQ projection target, so it is marked [NotMapped] and has no mapping at all.",
    "Queries that use T-SQL features EF Core cannot express in LINQ (ROLLUP, COLLATE ... LIKE, TOP (50) PERCENT, SUM/LAG/NTILE OVER, CONCAT_WS, PIVOT, EOMONTH) are sent unchanged through FromSqlRaw, and their statements are repeated as SqlQuery files. EF.Functions.Collate could not be verified to exist, so the original T-SQL text is used for the case-sensitive LIKE, which keeps its semantics exactly.",
    "FindProductsMatching binds its parameter through EF Core's raw-SQL placeholder {0} instead of the literal @pattern (FromSqlRaw binds only {n} placeholders); the name, order and type of the parameter are unchanged, so FindProductsMatching.sql shows {0}.",
    "FindOrderCountsWithSubtotals is written in LINQ as the union of the three ROLLUP grouping sets, because a raw ROLLUP result has NULL key columns in its subtotal rows and cannot be materialised through a keyed entity type. YEAR() becomes DATEPART(year, ...) (same value); the grand-total level groups on 'CompanyId - CompanyId', a per-row constant. EF Core may render Union as UNION or UNION ALL; the three levels are pairwise distinct, so the rows are the same either way. One known deviation: over an empty ShopOrders the source ROLLUP still yields its single grand-total row (NULL, NULL, 0), while this LINQ form yields no row, because a GROUP BY over no rows produces no group.",
    "FindOrdersOfCustomer is a plain LINQ Where over the entity and returns the same rows; like the other queries without ORDER BY it has no guaranteed row order. Only FindUpperHalfByPrice is compared in order, and its ORDER BY is preserved by the raw SQL.",
    "Store types are stated where they differ from EF Core's defaults for fidelity (decimal(18,4), varchar(32), datetime2(3), date); nothing is inserted, updated or deleted, so they only describe the mapping. ShopCustomer.CustomerId is annotated as IDENTITY, matching the DDL.",
    "Non-nullable string properties carry '= null!;' initializers so the files compile without warnings with nullable reference types enabled; this does not change the mapping.",
    "No tools, web access, files, memory or context beyond this message were used; the report above is my own reasoning."
  ]
}
```