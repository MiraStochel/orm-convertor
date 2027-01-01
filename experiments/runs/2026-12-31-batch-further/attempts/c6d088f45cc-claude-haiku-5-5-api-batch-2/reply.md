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

    [MaxLength(100)]
    public string Name { get; set; }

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

    [MaxLength(200)]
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

    [MaxLength(100)]
    public string ProductName { get; set; }

    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[NotMapped]
public class OrderCountRow
{
    public int? CompanyId { get; set; }
    public int? PlacedYear { get; set; }
    public int Orders { get; set; }
}

[NotMapped]
public class UpperHalfProductRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
}

[NotMapped]
public class RunningQuantityRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
    public int RunningQuantity { get; set; }
}

[NotMapped]
public class PreviousOrderDateRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public DateTime? PreviousPlacedAt { get; set; }
}

[NotMapped]
public class PriceQuartileRow
{
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public long Quartile { get; set; }
}

[NotMapped]
public class CustomerLabelRow
{
    public int CustomerId { get; set; }
    public string Label { get; set; }
}

[NotMapped]
public class LatestOrderPerCompanyRow
{
    public int CustomerId { get; set; }
    public DateTime? LatestInCompany1 { get; set; }
    public DateTime? LatestInCompany2 { get; set; }
}

[NotMapped]
public class MonthEndRow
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
    public static IQueryable<OrderCountRow> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        const string sql = @"
SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM {{schema}}.ShopOrders AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))";

        return ctx.Database.SqlQueryRaw<OrderCountRow>(sql);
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
            .Where(p => EF.Functions.Like(
                EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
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
    public static IQueryable<UpperHalfProductRow> FindUpperHalfByPrice(DbContext ctx)
    {
        const string sql = @"
SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC";

        return ctx.Database.SqlQueryRaw<UpperHalfProductRow>(sql)
            .OrderByDescending(p => p.UnitPrice);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    public static IQueryable<RunningQuantityRow> FindRunningQuantities(DbContext ctx)
    {
        const string sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
       SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                              ORDER BY ol.LineNumber
                              ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
FROM {{schema}}.ShopOrderLines AS ol";

        return ctx.Database.SqlQueryRaw<RunningQuantityRow>(sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    public static IQueryable<PreviousOrderDateRow> FindPreviousOrderDates(DbContext ctx)
    {
        const string sql = @"
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM {{schema}}.ShopOrders AS o";

        return ctx.Database.SqlQueryRaw<PreviousOrderDateRow>(sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    public static IQueryable<PriceQuartileRow> FindPriceQuartiles(DbContext ctx)
    {
        const string sql = @"
SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM {{schema}}.ShopProducts AS p";

        return ctx.Database.SqlQueryRaw<PriceQuartileRow>(sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable<CustomerLabelRow> FindCustomerLabels(DbContext ctx)
    {
        const string sql = @"
SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
FROM {{schema}}.ShopCustomers AS c";

        return ctx.Database.SqlQueryRaw<CustomerLabelRow>(sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLatestOrderPerCompanyQuery
{
    public static IQueryable<LatestOrderPerCompanyRow> FindLatestOrderPerCompany(DbContext ctx)
    {
        const string sql = @"
SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
      FROM {{schema}}.ShopOrders AS o) AS src
PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv";

        return ctx.Database.SqlQueryRaw<LatestOrderPerCompanyRow>(sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    public static IQueryable<MonthEndRow> FindMonthEnds(DbContext ctx)
    {
        const string sql = @"
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o";

        return ctx.Database.SqlQueryRaw<MonthEndRow>(sql);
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
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Queries that EF Core cannot express in LINQ (ROLLUP, TOP PERCENT, window functions SUM/LAG/NTILE, PIVOT, EOMONTH, CONCAT_WS) are written as SQL through Database.SqlQueryRaw<T> with the SQL text as a const string; the same text is added as a .sql file.",
    "SqlQueryRaw result types are public classes marked [NotMapped] in Shop.cs, so the caller's registration skips them; EF Core 8+ accepts unmapped result types for SqlQueryRaw.",
    "Result types follow the SQL types: NTILE returns bigint, so Quartile is long; YEAR and COUNT(*) are int; ROLLUP and LAG produce NULLs, so their members are nullable; EOMONTH result is read as DateTime (date or datetime2).",
    "FindUpperHalfByPrice is in order: the SQL keeps its TOP (50) PERCENT with ORDER BY UnitPrice DESC, and the translation adds an outer OrderByDescending(UnitPrice). Ties keep no defined order in either the source or the translation.",
    "EF Core wraps SqlQueryRaw in a derived table, so the SQL texts keep only the forms SQL Server accepts there: every select item is aliased or uniquely named, and the one ORDER BY sits with TOP.",
    "FindProductsMatching is written in LINQ with EF.Functions.Collate(ProductName, 'Latin1_General_CS_AS') and EF.Functions.Like(..., pattern), which yields the same COLLATE ... LIKE @pattern predicate; the projection is an anonymous type with ProductId and ProductName, returned as non-generic IQueryable as in the example.",
    "FindOrdersOfCustomer is in LINQ and returns IQueryable<ShopOrder>, because its select list is all columns of ShopOrders.",
    "Each query file is named <Name>Query.cs with class <Name>Query, following the example; the method keeps the name of its SQL file. Each SQL-based query has its .sql file with the input text.",
    "No query has a parameter in SQL form, so no SqlParameter is needed; the two parameterised queries are LINQ.",
    "Entities: no navigation properties and no relationships are modelled; foreign-key columns are plain properties, which the input's queries do not need for reads.",
    "ShopCustomer.CustomerId is identity; ShopProduct.ProductId and the composite keys are not identity, so ProductId has DatabaseGenerated.None. Column TypeName annotations (decimal(18,4), datetime2(3), varchar(32)) and MaxLength values follow the DDL; they do not change read results.",
    "Non-nullable string properties are written without initialisers, as in the input; the compiler may emit nullable warnings (CS8618) for them.",
    "{{schema}} is written unchanged in every Table attribute and every SQL text, as the rules require."
  ]
}
```