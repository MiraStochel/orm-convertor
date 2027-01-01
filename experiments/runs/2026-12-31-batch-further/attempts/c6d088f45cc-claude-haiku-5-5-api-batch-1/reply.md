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
    public string Name { get; set; }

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
    public string Description { get; set; }

    public int Quantity { get; set; }

    [Precision(18, 4)]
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
    public string ProductName { get; set; }

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindOrderCountsWithSubtotalsQuery.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[NotMapped]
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

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
            .Select(p => new { p.ProductId, p.ProductName });
    }
}
```

FILE: FindUpperHalfByPriceQuery.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[NotMapped]
public class FindUpperHalfByPriceRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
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

FILE: FindRunningQuantitiesQuery.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[NotMapped]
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

FILE: FindPreviousOrderDatesQuery.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[NotMapped]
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

FILE: FindPriceQuartilesQuery.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[NotMapped]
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

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[NotMapped]
public class FindCustomerLabelsRow
{
    public int CustomerId { get; set; }
    public string Label { get; set; } = string.Empty;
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

FILE: FindLatestOrderPerCompanyQuery.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[NotMapped]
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

FILE: FindMonthEndsQuery.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[NotMapped]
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

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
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
  "model": "Claude (Anthropic large language model; exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes map the four tables in the schema {{schema}} with [Table]; ShopCustomer.CustomerId is an identity key; the other keys are DatabaseGenerated None; ShopOrder and ShopOrderLine use [PrimaryKey] for their composite keys. No navigation properties and no fluent configuration were added.",
    "Column types are expressed with attributes: MaxLength for the NVARCHAR and VARCHAR lengths, Column(TypeName) for varchar(32) and datetime2(3), Precision(18, 4) for the DECIMAL(18,4) columns. Non-nullable strings carry Required, as NOT NULL in the database; uninitialized non-nullable string properties keep the warnings of the input.",
    "Queries that LINQ cannot express (ROLLUP, LAG, NTILE, the windowed SUM, PIVOT, TOP (50) PERCENT, CONCAT_WS, EOMONTH) are written as SqlQueryRaw over the SQL text. The same SQL text appears as a constant in each query file and as a SqlQuery file; the constant is what runs. Their SQL has no parameters, so no SqlParameter is needed.",
    "The row classes of the raw queries are public classes in the query files, marked NotMapped so that they are not entity types; their names (for example FindMonthEndsRow) and their property types were chosen by me.",
    "Nullability and types of the raw result columns: ROLLUP subtotal rows give NULL for CompanyId and PlacedYear, so they are int?; COUNT(*) is int; the windowed SUM over int is int; LAG gives NULL for the first row of each customer, so PreviousPlacedAt is DateTime?; NTILE returns bigint, so Quartile is long; the PIVOT columns are DateTime? because a company without orders gives NULL; CONCAT_WS with a non-null Name is never NULL, so Label is string; EOMONTH returns date or datetime2 and both read as DateTime.",
    "FindUpperHalfByPrice is compared in order. EF Core wraps the raw SQL in a derived table and adds no ORDER BY of its own; the order is the one SQL Server returns for the derived table of TOP (50) PERCENT ... ORDER BY UnitPrice DESC. Rows with equal UnitPrice have no defined order in the source either, so ties may come out in a different order. I added no outer ORDER BY, so that the order of the source query is kept.",
    "FindProductsMatching is written in LINQ: EF.Functions.Collate(ProductName, 'Latin1_General_CS_AS') followed by EF.Functions.Like with pattern, which produces the same COLLATE ... LIKE predicate. Its result is an anonymous projection, so the method returns the non-generic IQueryable, as the rules allow.",
    "FindOrdersOfCustomer is written in LINQ and returns ShopOrder entities, with customerId as an int parameter.",
    "The query classes are named after their methods with the suffix Query (for example FindMonthEndsQuery), following the pattern of the example; the .sql files are named after the SQL files.",
    "The model names of the two projections of the input (the query text and its column aliases) were used as the names of the members of the row classes and of the anonymous types, so that the columns match by name.",
    "No tools, sources or context outside this message were used."
  ]
}
```