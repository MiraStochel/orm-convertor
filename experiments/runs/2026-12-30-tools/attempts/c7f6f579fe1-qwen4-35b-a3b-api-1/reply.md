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
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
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
    public static IQueryable<OrderCountRow> FindOrderCountsWithSubtotals(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<OrderCountRow>(
            "SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders " +
            "FROM {{schema}}.ShopOrders AS o " +
            "GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))");
}

public class OrderCountRow
{
    public int? CompanyId { get; set; }
    public int? PlacedYear { get; set; }
    public int Orders { get; set; }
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
    public static IQueryable<ProductMatchRow> FindProductsMatching(DbContext ctx, string pattern) =>
        ctx.Database.SqlQueryRaw<ProductMatchRow>(
            "SELECT p.ProductId, p.ProductName FROM {{schema}}.ShopProducts AS p " +
            "WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE {0}",
            pattern);
}

public class ProductMatchRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
}
```

FILE: FindProductsMatching.sql | SqlQuery
```sql
SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE @pattern
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    public static IQueryable<ProductPriceRow> FindUpperHalfByPrice(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<ProductPriceRow>(
            "SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice " +
            "FROM {{schema}}.ShopProducts AS p " +
            "WHERE p.IsDiscontinued = 0 " +
            "ORDER BY p.UnitPrice DESC");
}

public class ProductPriceRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal UnitPrice { get; set; }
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
    public static IQueryable<RunningQuantityRow> FindRunningQuantities(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<RunningQuantityRow>(
            "SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity, " +
            "SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId " +
            "ORDER BY ol.LineNumber " +
            "ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity " +
            "FROM {{schema}}.ShopOrderLines AS ol");
}

public class RunningQuantityRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
    public int RunningQuantity { get; set; }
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
    public static IQueryable<PreviousOrderDateRow> FindPreviousOrderDates(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<PreviousOrderDateRow>(
            "SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, " +
            "LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt " +
            "FROM {{schema}}.ShopOrders AS o");
}

public class PreviousOrderDateRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public DateTime? PreviousPlacedAt { get; set; }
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
    public static IQueryable<PriceQuartileRow> FindPriceQuartiles(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<PriceQuartileRow>(
            "SELECT p.ProductId, p.UnitPrice, " +
            "NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile " +
            "FROM {{schema}}.ShopProducts AS p");
}

public class PriceQuartileRow
{
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public long Quartile { get; set; }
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
    public static IQueryable<CustomerLabelRow> FindCustomerLabels(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<CustomerLabelRow>(
            "SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label " +
            "FROM {{schema}}.ShopCustomers AS c");
}

public class CustomerLabelRow
{
    public int CustomerId { get; set; }
    public string Label { get; set; } = null!;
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
    public static IQueryable<LatestOrderPerCompanyRow> FindLatestOrderPerCompany(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<LatestOrderPerCompanyRow>(
            "SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2 " +
            "FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt " +
            "FROM {{schema}}.ShopOrders AS o) AS src " +
            "PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv");
}

public class LatestOrderPerCompanyRow
{
    public int CustomerId { get; set; }
    public DateTime? LatestInCompany1 { get; set; }
    public DateTime? LatestInCompany2 { get; set; }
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
    public static IQueryable<MonthEndRow> FindMonthEnds(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<MonthEndRow>(
            "SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd " +
            "FROM {{schema}}.ShopOrders AS o");
}

public class MonthEndRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public DateTime MonthEnd { get; set; }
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
    public static IQueryable<ShopOrder> FindOrdersOfCustomer(DbContext ctx, int customerId) =>
        ctx.Set<ShopOrder>().Where(o => o.CustomerId == customerId);
}
```

REPORT:

```json
{
  "model": "Qwen3.8-Max",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Queries that use T-SQL features EF Core LINQ cannot translate (GROUP BY ROLLUP, window functions LAG/SUM OVER/NTILE, PIVOT, CONCAT_WS, EOMONTH, a COLLATE-based LIKE, TOP (50) PERCENT) are written as raw SQL through ctx.Database.SqlQueryRaw<T>, whose SQL text is kept identical to the source statement and is also supplied as a SqlQuery file; FindOrdersOfCustomer is plain LINQ over ctx.Set<ShopOrder>().",
    "C# does not allow a member to carry the same name as its enclosing type (CS0542), so the static classes are named <QueryName>Query while the methods keep the exact names of the SQL files, as the caller matches queries by method name.",
    "The projection row classes (OrderCountRow, ProductMatchRow, ProductPriceRow, RunningQuantityRow, PreviousOrderDateRow, PriceQuartileRow, CustomerLabelRow, LatestOrderPerCompanyRow, MonthEndRow) are declared in the query files, so the caller does not register them as entity types; SqlQuery supports populating unmapped CLR types whose properties match the result columns, and their member names carry the select-list column names of the source queries.",
    "Row member types mirror the SQL result types and nullability: CompanyId and PlacedYear are nullable (ROLLUP grouping rows), PreviousPlacedAt is nullable (LAG first row), LatestInCompany1/LatestInCompany2 are nullable (PIVOT columns with no order for a company), and Quartile is Int64 because NTILE returns bigint in SQL Server.",
    "The parameter @pattern becomes the positional placeholder {0} of SqlQueryRaw (bound as a database parameter with the same value); customerId is used in the LINQ Where for FindOrdersOfCustomer.",
    "The literal {{schema}} is assumed to be replaced with the real schema name before compilation, in table annotations and in every SQL text, as the task states.",
    "Entities are mapped with attributes only: [Table] with the {{schema}} schema, [Key]/[PrimaryKey] for the primary keys (ShopOrders and ShopOrderLines have composite keys), and [Required]/[MaxLength]/[Column(TypeName)] to mirror the column types; no navigations or relationships are configured, since no query needs them.",
    "For FindUpperHalfByPrice the identical SQL text is executed, so the row order (compared in order) matches the source; for the other queries the comparison is assumed to be order-insensitive, as the SQL order of grouped/window/pivoted queries is unspecified."
  ]
}
```