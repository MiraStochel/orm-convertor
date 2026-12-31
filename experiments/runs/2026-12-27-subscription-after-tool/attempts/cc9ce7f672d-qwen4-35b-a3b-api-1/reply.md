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
    private const string Sql = @"SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM {{schema}}.ShopOrders AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))";

    public class Row
    {
        public int? CompanyId { get; set; }
        public int? PlacedYear { get; set; }
        public int Orders { get; set; }
    }

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
using Microsoft.Data.SqlClient;

namespace Shop;

public static class FindProductsMatchingQuery
{
    private const string Sql = @"SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE @pattern";

    public class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
    }

    public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql, new SqlParameter("@pattern", pattern));
    }
}
```

FILE: FindProductsMatching.sql | SqlQuery
```sql
SELECT p.ProductId, p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE @pattern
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
    private const string Sql = @"SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC";

    public class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
    }

    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
    private const string Sql = @"SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
       SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                              ORDER BY ol.LineNumber
                              ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
FROM {{schema}}.ShopOrderLines AS ol";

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
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
    private const string Sql = @"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM {{schema}}.ShopOrders AS o";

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
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
    private const string Sql = @"SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM {{schema}}.ShopProducts AS p";

    public class Row
    {
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quartile { get; set; }
    }

    public static IQueryable FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
        return ctx.Set<ShopCustomer>()
            .Select(c => new { CustomerId = c.CustomerId, Label = c.Notes == null ? c.Name : c.Name + " - " + c.Notes });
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
    private const string Sql = @"SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
      FROM {{schema}}.ShopOrders AS o) AS src
PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv";

    public class Row
    {
        public int CustomerId { get; set; }
        public DateTime? LatestInCompany1 { get; set; }
        public DateTime? LatestInCompany2 { get; set; }
    }

    public static IQueryable FindLatestOrderPerCompany(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    private const string Sql = @"SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o";

    public class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public DateTime MonthEnd { get; set; }
    }

    public static IQueryable FindMonthEnds(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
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
  "model": "Qwen - Qwen3-Max; the interface states no version string",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Convention (ShopCustomer, ShopOrder, ShopOrderLine, ShopProduct, FindOrdersOfCustomer): kept as the rule-based translation wrote them; the framework accepts that mapping, no query written or corrected here needs a change to a class or a mapping, and the names of the classes, of their properties and of the query methods stay as the input has them.",
    "Incompleteness (ShopOrder, ShopOrderLine): the foreign keys FK_ShopOrders_ShopCustomers, FK_ShopOrderLines_ShopOrders and FK_ShopOrderLines_ShopProducts of the database have no navigation property in the classes of the input, so no relationship is configured; kept as the translation left them.",
    "Loss (ShopCustomer.CustomerId): the IDENTITY of the column is left to the provider default and no query of the input reads or writes a row; kept as the translation mapped it.",
    "Fallback (query FindOrderCountsWithSubtotals, unit FindOrderCountsWithSubtotals.sql, artifact SqlQuery): GROUP BY ROLLUP has no counterpart in the query language of the target, and a plain grouping would drop the subtotal and grand-total rows the source returns; the statement of the input is kept unchanged and run as raw SQL.",
    "Fallback (query FindProductsMatching, unit FindProductsMatching.sql, artifact SqlQuery): a column collation written with COLLATE has no counterpart in the query language of the target, and without it the LIKE matches under the database collation instead of Latin1_General_CS_AS; the statement of the input is kept unchanged and run as raw SQL.",
    "Fallback (query FindUpperHalfByPrice, unit FindUpperHalfByPrice.sql, artifact SqlQuery): TOP (n) PERCENT has no counterpart in the query language of the target, and dropping it would change which rows the query returns; the statement of the input is kept unchanged and run as raw SQL, ORDER BY p.UnitPrice DESC included, so the rows come back in the order the caller compares.",
    "Fallback (query FindRunningQuantities, unit FindRunningQuantities.sql, artifact SqlQuery): the windowed SUM with a frame of rows (ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) has no counterpart in the query language of the target; the running total the program had dropped is returned by the statement of the input, run as raw SQL.",
    "Fallback (query FindPreviousOrderDates, unit FindPreviousOrderDates.sql, artifact SqlQuery): the windowed function LAG has no counterpart in the query language of the target, and no self-join over the same rows reproduces it for equal PlacedAt values; the statement of the input is run as raw SQL.",
    "Fallback (query FindPriceQuartiles, unit FindPriceQuartiles.sql, artifact SqlQuery): the windowed ranking function NTILE has no counterpart in the query language of the target; the statement of the input is run as raw SQL.",
    "Fallback (query FindLatestOrderPerCompany, unit FindLatestOrderPerCompany.sql, artifact SqlQuery): a PIVOT table reference has no counterpart in the query language of the target; a GroupBy over CustomerId with conditional maxima would also return a row for a customer with no order in company 1 or 2, which the source does not, so the statement of the input is run as raw SQL.",
    "Fallback (query FindMonthEnds, unit FindMonthEnds.sql, artifact SqlQuery): EF Core holds no EOMONTH, and the arithmetic equivalent (PlacedAt.Date.AddMonths(1).AddDays(-1)) rests on a translation of DateTime.Date that I could not rely on, while EOMONTH returns the type date; the statement of the input is run as raw SQL so the column and its values stay as they are.",
    "Convention (query FindCustomerLabels): CONCAT_WS(N' - ', c.Name, c.Notes) is expressed in the query language of the target as c.Notes == null ? c.Name : c.Name + \" - \" + c.Notes; the two agree because ShopCustomers.Name is NOT NULL and CONCAT_WS skips only NULL arguments, an empty Notes yielding the same trailing separator in both.",
    "Convention (all raw SQL queries): the statement of the input stands as a constant of the query file and of the SqlQuery file, with {{schema}} written as the schema of every table, and is run with Database.SqlQueryRaw; the projection of each such query is a nested public row type of its query file, so the file still holds one public static class and no class of a query file is registered as an entity type.",
    "Incompleteness (query FindOrderCountsWithSubtotals, FindRunningQuantities, FindPreviousOrderDates, FindPriceQuartiles, FindLatestOrderPerCompany, FindCustomerLabels, FindMonthEnds): the input gives the select list by column name and Dapper read the values by that name, so the CLR type of the projected members is not in the input; it is taken from the database of the task - INT for CompanyId, LineNumber, Quantity, ProductId, CustomerId, OrderId, PlacedYear, Orders, Quartile, decimal(18,4) for UnitPrice, DATETIME2(3) for PlacedAt and MonthEnd, NVARCHAR for ProductName and Label - and the members that the source can leave NULL are nullable: CompanyId and PlacedYear of the ROLLUP, PreviousPlacedAt of the LAG, LatestInCompany1 and LatestInCompany2 of the PIVOT.",
    "Convention (query FindProductsMatching): the parameter is bound with Microsoft.Data.SqlClient.SqlParameter named @pattern, the name the statement of the input gives, so the pattern reaches the command as an nvarchar value and the explicit collation of the column decides the LIKE.",
    "Incompleteness (query FindLatestOrderPerCompany): the pivot values [1] and [2] are hard-coded in the input and have no counterpart in the entity classes or in the parameters of the method; they are kept as they are.",
    "Incompleteness (query FindOrderCountsWithSubtotals, FindRunningQuantities, FindPreviousOrderDates, FindCustomerLabels, FindLatestOrderPerCompany, FindMonthEnds): the source statement fixes no order for the rows, so no ORDER BY is added; only FindUpperHalfByPrice carries the ORDER BY of the input."
  ]
}
```