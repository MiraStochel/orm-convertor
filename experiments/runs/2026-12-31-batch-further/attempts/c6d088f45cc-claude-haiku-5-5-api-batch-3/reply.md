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

    [Column(TypeName = "nvarchar(100)")]
    public string Name { get; set; }

    [Column(TypeName = "nvarchar(400)")]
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

    [Column(TypeName = "nvarchar(200)")]
    public string Description { get; set; }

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

    [Column(TypeName = "nvarchar(100)")]
    public string ProductName { get; set; }

    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopReports.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class OrderCountWithSubtotal
{
    public int? CompanyId { get; set; }
    public int? PlacedYear { get; set; }
    public int Orders { get; set; }
}

[NotMapped]
public class UpperHalfProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
}

[NotMapped]
public class RunningQuantityLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
    public int RunningQuantity { get; set; }
}

[NotMapped]
public class PreviousOrderDate
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public DateTime? PreviousPlacedAt { get; set; }
}

[NotMapped]
public class PriceQuartile
{
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public long Quartile { get; set; }
}

[NotMapped]
public class CustomerLabel
{
    public int CustomerId { get; set; }
    public string Label { get; set; }
}

[NotMapped]
public class LatestOrderPerCompany
{
    public int CustomerId { get; set; }
    public DateTime? LatestInCompany1 { get; set; }
    public DateTime? LatestInCompany2 { get; set; }
}

[NotMapped]
public class OrderMonthEnd
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public DateTime MonthEnd { get; set; }
}
```

FILE: FindOrderCountsWithSubtotalsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    public static IQueryable<OrderCountWithSubtotal> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        const string sql = @"
            SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
            FROM {{schema}}.ShopOrders AS o
            GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))";

        return ctx.Database.SqlQueryRaw<OrderCountWithSubtotal>(sql);
    }
}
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    public static IQueryable<UpperHalfProduct> FindUpperHalfByPrice(DbContext ctx)
    {
        const string sql = @"
            SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0
            ORDER BY p.UnitPrice DESC";

        return ctx.Database.SqlQueryRaw<UpperHalfProduct>(sql);
    }
}
```

FILE: FindRunningQuantitiesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    public static IQueryable<RunningQuantityLine> FindRunningQuantities(DbContext ctx)
    {
        const string sql = @"
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
                   SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                          ORDER BY ol.LineNumber
                                          ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
            FROM {{schema}}.ShopOrderLines AS ol";

        return ctx.Database.SqlQueryRaw<RunningQuantityLine>(sql);
    }
}
```

FILE: FindPreviousOrderDatesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    public static IQueryable<PreviousOrderDate> FindPreviousOrderDates(DbContext ctx)
    {
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                   LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
            FROM {{schema}}.ShopOrders AS o";

        return ctx.Database.SqlQueryRaw<PreviousOrderDate>(sql);
    }
}
```

FILE: FindPriceQuartilesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    public static IQueryable<PriceQuartile> FindPriceQuartiles(DbContext ctx)
    {
        const string sql = @"
            SELECT p.ProductId, p.UnitPrice,
                   NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
            FROM {{schema}}.ShopProducts AS p";

        return ctx.Database.SqlQueryRaw<PriceQuartile>(sql);
    }
}
```

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable<CustomerLabel> FindCustomerLabels(DbContext ctx)
    {
        const string sql = @"
            SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
            FROM {{schema}}.ShopCustomers AS c";

        return ctx.Database.SqlQueryRaw<CustomerLabel>(sql);
    }
}
```

FILE: FindLatestOrderPerCompanyQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLatestOrderPerCompanyQuery
{
    public static IQueryable<LatestOrderPerCompany> FindLatestOrderPerCompany(DbContext ctx)
    {
        const string sql = @"
            SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
            FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
                  FROM {{schema}}.ShopOrders AS o) AS src
            PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv";

        return ctx.Database.SqlQueryRaw<LatestOrderPerCompany>(sql);
    }
}
```

FILE: FindMonthEndsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    public static IQueryable<OrderMonthEnd> FindMonthEnds(DbContext ctx)
    {
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
            FROM {{schema}}.ShopOrders AS o";

        return ctx.Database.SqlQueryRaw<OrderMonthEnd>(sql);
    }
}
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

FILE: FindOrderCountsWithSubtotals.sql | SqlQuery
```sql
SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM {{schema}}.ShopOrders AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
```

FILE: FindUpperHalfByPrice.sql | SqlQuery
```sql
SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC
```

FILE: FindRunningQuantities.sql | SqlQuery
```sql
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
       SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                              ORDER BY ol.LineNumber
                              ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: FindPreviousOrderDates.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM {{schema}}.ShopOrders AS o
```

FILE: FindPriceQuartiles.sql | SqlQuery
```sql
SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM {{schema}}.ShopProducts AS p
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
FROM {{schema}}.ShopCustomers AS c
```

FILE: FindLatestOrderPerCompany.sql | SqlQuery
```sql
SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
      FROM {{schema}}.ShopOrders AS o) AS src
PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv
```

FILE: FindMonthEnds.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with [Table(name, Schema = \"{{schema}}\")]; every SQL text writes {{schema}} as the schema of its tables.",
    "Entity classes carry no navigation properties; foreign keys are mapped only as scalar columns, so no relationship is added to the model.",
    "ShopCustomer.CustomerId is an identity column and is marked DatabaseGenerated Identity; ShopProduct.ProductId is not an identity column and is marked DatabaseGenerated None, because EF Core would otherwise treat an integer key as generated on add. The composite keys of ShopOrder and ShopOrderLine are not value-generated, as EF Core's convention already does.",
    "decimal and DATETIME2 columns, and nvarchar/varchar columns, carry [Column(TypeName)] matching the table definitions, so the model agrees with the database types.",
    "Queries whose SQL uses ROLLUP, window functions, LAG, NTILE, PIVOT, CONCAT_WS, EOMONTH or TOP PERCENT are not expressible in LINQ with the same semantics, so they run through ctx.Database.SqlQueryRaw with the SQL text of the source, inlined in the C# method and also given as a SqlQuery file.",
    "The raw-SQL result types are classes in ShopReports.cs marked [NotMapped], so they are not registered as entity types. Their members carry the column names of the select lists. Nullability follows the SQL: GROUP BY ROLLUP yields NULL for CompanyId and PlacedYear in subtotal rows, LAG yields NULL for the first row of each partition, LatestInCompany1/2 are NULL where the pivot has no value; SUM over int gives int, COUNT gives int, YEAR gives int, NTILE gives bigint (long), EOMONTH gives date or datetime2 (both read as DateTime), CONCAT_WS never yields NULL here.",
    "The raw-SQL methods return IQueryable<T> with the NotMapped result class; the LINQ projection (FindProductsMatching) returns a non-generic IQueryable of an anonymous type, as the shape rule names for projections. FindOrdersOfCustomer returns IQueryable<ShopOrder>.",
    "FindProductsMatching keeps the case-sensitive comparison of the source by wrapping the column in EF.Functions.Collate(..., \"Latin1_General_CS_AS\") and matching with EF.Functions.Like; the pattern parameter is a string as in the source.",
    "The query classes are named <MethodName>Query, because a class cannot carry the name of one of its own members; the SQL files are named after the queries, as the rule requires.",
    "FindUpperHalfByPrice keeps the source SQL unchanged, including TOP (50) PERCENT and ORDER BY ... DESC, and adds no outer ORDER BY. The rows come back in the order SQL Server produces for that statement; ties in UnitPrice and the choice of rows at the 50% cut are decided by SQL Server, so equal ties may differ from the Dapper run unless the plan is the same.",
    "The other queries have no ORDER BY and are compared as sets of rows.",
    "Queries run without a transaction and in their own context, as the environment states; no lazy loading, no interceptor and no naming convention is used.",
    "Non-nullable reference properties (for example string Name) are NOT NULL by EF Core convention, as in the source; the compiler may warn about uninitialized non-nullable properties, as the input does.",
    "No tools, sources or outside context were used; the schema placeholder is written unchanged."
  ]
}
```