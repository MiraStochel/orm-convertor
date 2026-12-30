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

FILE: ShopRows.cs | CSharpEntity
```csharp
using System;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Keyless]
public class OrderCountRow
{
    public int? CompanyId { get; set; }
    public int? PlacedYear { get; set; }
    public int Orders { get; set; }
}

[Keyless]
public class ProductMatchRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
}

[Keyless]
public class UpperHalfProductRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
}

[Keyless]
public class RunningQuantityRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
    public int RunningQuantity { get; set; }
}

[Keyless]
public class PreviousOrderDateRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public DateTime? PreviousPlacedAt { get; set; }
}

[Keyless]
public class PriceQuartileRow
{
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quartile { get; set; }
}

[Keyless]
public class CustomerLabelRow
{
    public int CustomerId { get; set; }
    public string Label { get; set; }
}

[Keyless]
public class LatestOrderPerCompanyRow
{
    public int CustomerId { get; set; }
    public DateTime? LatestInCompany1 { get; set; }
    public DateTime? LatestInCompany2 { get; set; }
}

[Keyless]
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
    private const string Sql = @"
SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM {{schema}}.ShopOrders AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))";

    public static IQueryable<OrderCountRow> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Set<OrderCountRow>().FromSqlRaw(Sql);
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
    private const string Sql = @"
SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE {0}";

    public static IQueryable<ProductMatchRow> FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Set<ProductMatchRow>().FromSqlRaw(Sql, pattern);
    }
}
```

FILE: FindProductsMatching.sql | SqlQuery
```sql
SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE {0}
```

FILE: FindUpperHalfByPriceQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    private const string Sql = @"
SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC";

    public static IQueryable<UpperHalfProductRow> FindUpperHalfByPrice(DbContext ctx)
    {
        return ctx.Set<UpperHalfProductRow>().FromSqlRaw(Sql);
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
    private const string Sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
       SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                              ORDER BY ol.LineNumber
                              ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
FROM {{schema}}.ShopOrderLines AS ol";

    public static IQueryable<RunningQuantityRow> FindRunningQuantities(DbContext ctx)
    {
        return ctx.Set<RunningQuantityRow>().FromSqlRaw(Sql);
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
    private const string Sql = @"
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM {{schema}}.ShopOrders AS o";

    public static IQueryable<PreviousOrderDateRow> FindPreviousOrderDates(DbContext ctx)
    {
        return ctx.Set<PreviousOrderDateRow>().FromSqlRaw(Sql);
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
    private const string Sql = @"
SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM {{schema}}.ShopProducts AS p";

    public static IQueryable<PriceQuartileRow> FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Set<PriceQuartileRow>().FromSqlRaw(Sql);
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
    private const string Sql = @"
SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
FROM {{schema}}.ShopCustomers AS c";

    public static IQueryable<CustomerLabelRow> FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<CustomerLabelRow>().FromSqlRaw(Sql);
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
    private const string Sql = @"
SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
      FROM {{schema}}.ShopOrders AS o) AS src
PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv";

    public static IQueryable<LatestOrderPerCompanyRow> FindLatestOrderPerCompany(DbContext ctx)
    {
        return ctx.Set<LatestOrderPerCompanyRow>().FromSqlRaw(Sql);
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
    private const string Sql = @"
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o";

    public static IQueryable<MonthEndRow> FindMonthEnds(DbContext ctx)
    {
        return ctx.Set<MonthEndRow>().FromSqlRaw(Sql);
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
  "model": "Qwen3-Coder (Qwen, Alibaba Group); I cannot state an exact minor version with certainty",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nine of the ten source queries use T-SQL-only constructs (ROLLUP, COLLATE ... LIKE, TOP (n) PERCENT, SUM/LAG/NTILE OVER, CONCAT_WS, PIVOT, EOMONTH) that LINQ cannot express over SQL Server, so they are written as raw SQL through DbSet.FromSqlRaw, rooted at ctx.Set<...>() as required; only FindOrdersOfCustomer is plain LINQ returning ShopOrder entities.",
    "EF Core materialises raw-SQL rows only into entity types that are in the model, so each projection needs a type. The row types (OrderCountRow, ProductMatchRow, UpperHalfProductRow, RunningQuantityRow, PreviousOrderDateRow, PriceQuartileRow, CustomerLabelRow, LatestOrderPerCompanyRow, MonthEndRow) are therefore added in the entity file ShopRows.cs as [Keyless] public classes; their property names are exactly the names of the source select-list columns, so the returned objects carry those names. They are keyless because the source queries can return repeated/NULL-keyed rows and the caller tracks entities.",
    "Column nullability follows the source SQL: ROLLUP super-aggregate rows give NULL CompanyId and NULL PlacedYear (int?), LAG gives NULL PreviousPlacedAt (DateTime?), and a PIVOT column with no matching order gives NULL (DateTime? for both LatestInCompany1 and LatestInCompany2).",
    "The '{{schema}}' token is written literally in every [Table] schema and in every SQL text; I assume it is textually replaced by the real schema name before compilation, so no braces remain in the compiled raw-SQL strings.",
    "In FindProductsMatching the input parameter @pattern is replaced by the EF Core raw-SQL placeholder {0} and bound through FromSqlRaw(Sql, pattern); the matching .sql file shows the same statement with {0} rather than @pattern.",
    "The SQL text of every raw-SQL query is given both inline (as a const string in the query file, since the file must compile on its own) and once more as a .sql file, as the answer form requires.",
    "Entity annotations are kept to [Table] (with Schema), [Key] and [PrimaryKey]; all other names match the table columns by convention, and no schema validation or type/length configuration is performed.",
    "I assume EF Core 10 accepts a keyless entity type without a key as a FromSqlRaw query source (the documented pattern for raw SQL over non-entity result shapes).",
    "ShopOrderLine is mapped although no source query reads it; it maps {{schema}}.ShopOrderLines with the composite key (CompanyId, OrderId, LineNumber).",
    "I did not search the web, open links or repositories, run code, or read or write any file; nothing beyond this message was used."
  ]
}
```