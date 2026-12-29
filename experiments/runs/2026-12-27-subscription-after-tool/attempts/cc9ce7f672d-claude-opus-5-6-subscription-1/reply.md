FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column(TypeName="int")]
    public required int CustomerId { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(400)]
    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column(TypeName="int")]
    public required int CompanyId { get; set; }

    [Column(TypeName="int")]
    public required int OrderId { get; set; }

    [Column(TypeName="int")]
    public required int CustomerId { get; set; }

    [Column(TypeName="datetime2")]
    [Precision(3)]
    public required DateTime PlacedAt { get; set; }

    [Column(TypeName="bit")]
    public required bool IsCancelled { get; set; }

}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column(TypeName="int")]
    public required int CompanyId { get; set; }

    [Column(TypeName="int")]
    public required int OrderId { get; set; }

    [Column(TypeName="int")]
    public required int LineNumber { get; set; }

    [Column(TypeName="int")]
    public required int ProductId { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(200)]
    public required string Description { get; set; }

    [Column(TypeName="int")]
    public required int Quantity { get; set; }

    [Column(TypeName="decimal")]
    [Precision(18, 4)]
    public required decimal UnitPrice { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column(TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int ProductId { get; set; }

    [Column(TypeName="nvarchar")]
    [MaxLength(100)]
    public required string ProductName { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(32)]
    public required string Sku { get; set; }

    [Column(TypeName="decimal")]
    [Precision(18, 4)]
    public required decimal UnitPrice { get; set; }

    [Column(TypeName="bit")]
    public required bool IsDiscontinued { get; set; }

}
```

FILE: FindOrderCountsWithSubtotalsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    public class Row
    {
        public int? CompanyId { get; set; }
        public int? PlacedYear { get; set; }
        public int Orders { get; set; }
    }

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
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

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
            .Select(p => new { ProductId = p.ProductId, ProductName = p.ProductName });
    }
}
```

FILE: FindUpperHalfByPriceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    public class Row
    {
        public int ProductId { get; set; }
        public required string ProductName { get; set; }

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }
    }

    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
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

FILE: FindRunningQuantitiesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    public class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int Quantity { get; set; }
        public int RunningQuantity { get; set; }
    }

    public static IQueryable FindRunningQuantities(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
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

FILE: FindPreviousOrderDatesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    public class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime PlacedAt { get; set; }
        public DateTime? PreviousPlacedAt { get; set; }
    }

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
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

FILE: FindPriceQuartilesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    public class Row
    {
        public int ProductId { get; set; }

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }

        // NTILE returns bigint.
        public long Quartile { get; set; }
    }

    public static IQueryable FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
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

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        // CONCAT_WS skips a NULL argument together with its separator.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null ? c.Name : c.Name + " - " + c.Notes
            });
    }
}
```

FILE: FindLatestOrderPerCompanyQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLatestOrderPerCompanyQuery
{
    public class Row
    {
        public int CustomerId { get; set; }
        public DateTime? LatestInCompany1 { get; set; }
        public DateTime? LatestInCompany2 { get; set; }
    }

    public static IQueryable FindLatestOrderPerCompany(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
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

FILE: FindMonthEndsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    public class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }

        [Column(TypeName = "date")]
        public DateTime MonthEnd { get; set; }
    }

    public static IQueryable FindMonthEnds(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(
            """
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

FILE: FindOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
public static IQueryable FindOrdersOfCustomer(DbContext ctx, int customerId)
{
    return ctx.Set<ShopOrder>()
        .Where(o => o.CustomerId == customerId)
        .Select(o => new { CompanyId = o.CompanyId, OrderId = o.OrderId, CustomerId = o.CustomerId, PlacedAt = o.PlacedAt, IsCancelled = o.IsCancelled });
}
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Agent SDK / Claude Code) supplied a system prompt with environment details (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The interface supplied the e-mail address of the user's account; it was ignored."
  ],
  "assumptions": [
    "The four entity classes and FindOrdersOfCustomer are kept as the rule-based program wrote them. FindOrdersOfCustomer returns a projection with the members of ShopOrder, not tracked ShopOrder entities.",
    "The foreign keys of the tables are not mapped as relationships, because the input classes have no navigation properties and no query needs them.",
    "FindOrderCountsWithSubtotals, FindUpperHalfByPrice, FindRunningQuantities, FindPreviousOrderDates, FindPriceQuartiles, FindLatestOrderPerCompany and FindMonthEnds are written as the source SQL through Database.SqlQueryRaw: ROLLUP, TOP PERCENT, window functions, PIVOT and EOMONTH are taken to have no direct LINQ counterpart in EF Core 10 with the SQL Server provider.",
    "Each of these SQL queries reads into a public class Row nested in its query class. It is assumed that the caller does not register these nested classes as entity types, since they stand in query files and not in entity files.",
    "The program's versions of FindRunningQuantities, FindPreviousOrderDates, FindPriceQuartiles, FindCustomerLabels and FindMonthEnds lacked a column of the select list and were corrected.",
    "FindOrderCountsWithSubtotals: CompanyId and PlacedYear are nullable, because the subtotal rows of ROLLUP hold NULL in them.",
    "FindPriceQuartiles: Quartile is a 64-bit integer, because NTILE returns bigint.",
    "FindMonthEnds: MonthEnd is a DateTime at midnight, the type in which Dapper reads a date column without a declared target type.",
    "FindProductsMatching is written in LINQ with EF.Functions.Collate and EF.Functions.Like; pattern is a non-null string.",
    "FindCustomerLabels is written in LINQ with a condition on Notes. Name is NOT NULL, so this equals CONCAT_WS, which skips a NULL argument and its separator but keeps an empty string.",
    "FindUpperHalfByPrice orders by UnitPrice alone, as the source does: among products of equal price the order, and which of them falls within the 50 percent, is not determined by the source query either. No tie-breaker was added.",
    "FindPreviousOrderDates orders its window by PlacedAt alone, as the source does: among orders of one customer with the same PlacedAt, which row receives which previous value is not determined by the source query either.",
    "The methods that use SqlQueryRaw return the query without further composition, so that EF Core sends the SQL as written and the ORDER BY of FindUpperHalfByPrice determines the order of the rows.",
    "The input holds everything the queries need; no query was left out. The code was neither compiled nor run for this answer."
  ]
}
```