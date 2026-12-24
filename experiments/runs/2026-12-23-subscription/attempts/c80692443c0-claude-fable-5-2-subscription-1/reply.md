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
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name", TypeName = "nvarchar(100)")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes", TypeName = "nvarchar(400)")]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description", TypeName = "nvarchar(200)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName", TypeName = "nvarchar(100)")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Unicode(false)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    private sealed class OrderCountRow
    {
        public int? CompanyId { get; set; }
        public int? PlacedYear { get; set; }
        public int Orders { get; set; }
    }

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
        => ctx.Database.SqlQueryRaw<OrderCountRow>(
            """
            SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
            FROM [{{schema}}].[ShopOrders] AS o
            GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
            """);
}
```

FILE: FindOrderCountsWithSubtotals.sql | SqlQuery
```sql
SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM [{{schema}}].[ShopOrders] AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
        => ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(
                EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"),
                pattern))
            .Select(p => new { p.ProductId, p.ProductName });
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    private sealed class UpperHalfRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }
    }

    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
        => ctx.Database.SqlQueryRaw<UpperHalfRow>(
            """
            SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 0
            ORDER BY p.UnitPrice DESC
            """);
}
```

FILE: FindUpperHalfByPrice.sql | SqlQuery
```sql
SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC
```

FILE: FindRunningQuantities.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    public static IQueryable FindRunningQuantities(DbContext ctx)
        => ctx.Set<ShopOrderLine>()
            .Select(ol => new
            {
                ol.CompanyId,
                ol.OrderId,
                ol.LineNumber,
                ol.Quantity,
                RunningQuantity = ctx.Set<ShopOrderLine>()
                    .Where(prev => prev.CompanyId == ol.CompanyId
                                   && prev.OrderId == ol.OrderId
                                   && prev.LineNumber <= ol.LineNumber)
                    .Sum(prev => prev.Quantity)
            });
}
```

FILE: FindPreviousOrderDates.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    private sealed class PreviousOrderDateRow
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime PlacedAt { get; set; }
        public DateTime? PreviousPlacedAt { get; set; }
    }

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
        => ctx.Database.SqlQueryRaw<PreviousOrderDateRow>(
            """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                   LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
            FROM [{{schema}}].[ShopOrders] AS o
            """);
}
```

FILE: FindPreviousOrderDates.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM [{{schema}}].[ShopOrders] AS o
```

FILE: FindPriceQuartiles.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    private sealed class PriceQuartileRow
    {
        public int ProductId { get; set; }

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }

        public long Quartile { get; set; }
    }

    public static IQueryable FindPriceQuartiles(DbContext ctx)
        => ctx.Database.SqlQueryRaw<PriceQuartileRow>(
            """
            SELECT p.ProductId, p.UnitPrice,
                   NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
            FROM [{{schema}}].[ShopProducts] AS p
            """);
}
```

FILE: FindPriceQuartiles.sql | SqlQuery
```sql
SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM [{{schema}}].[ShopProducts] AS p
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
        => ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                Label = c.Notes == null ? c.Name : c.Name + " - " + c.Notes
            });
}
```

FILE: FindLatestOrderPerCompany.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLatestOrderPerCompanyQuery
{
    public static IQueryable FindLatestOrderPerCompany(DbContext ctx)
        => ctx.Set<ShopOrder>()
            .GroupBy(o => o.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                LatestInCompany1 = g.Max(o => o.CompanyId == 1 ? (DateTime?)o.PlacedAt : null),
                LatestInCompany2 = g.Max(o => o.CompanyId == 2 ? (DateTime?)o.PlacedAt : null)
            });
}
```

FILE: FindMonthEnds.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    public static IQueryable FindMonthEnds(DbContext ctx)
        => ctx.Set<ShopOrder>()
            .Select(o => new
            {
                o.CompanyId,
                o.OrderId,
                MonthEnd = o.PlacedAt.Year == 9999 && o.PlacedAt.Month == 12
                    ? new DateTime(9999, 12, 31)
                    : EF.Functions.DateFromParts(o.PlacedAt.Year, o.PlacedAt.Month, 1)
                        .AddMonths(1)
                        .AddDays(-1)
            });
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrdersOfCustomerQuery
{
    public static IQueryable<ShopOrder> FindOrdersOfCustomer(DbContext ctx, int customerId)
        => ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId == customerId);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that holds the e-mail address of the user's account; it was ignored and not used in the translation.",
    "An environment description attached by the interface (working directory, platform, shell, OS version, current date, handling rules for downloaded files, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of EF Core 10 and its SQL Server provider.",
    "The input classes have no navigation properties, so none were added and the model holds no relationships; the foreign keys of the database are untouched and no query needs them.",
    "Each query class is named <QueryName>Query, because C# does not allow a method with the name of its enclosing class; the method names and parameter names are those of the SQL files.",
    "String properties that are NOT NULL are initialised with null! so the code compiles without nullable warnings; this does not change the mapping.",
    "FindOrderCountsWithSubtotals (GROUP BY ROLLUP), FindUpperHalfByPrice (TOP PERCENT), FindPreviousOrderDates (LAG) and FindPriceQuartiles (NTILE) have no LINQ form that is certain to return the same rows, so they run the source SQL through Database.SqlQueryRaw and each has a SqlQuery file with the same statement.",
    "The SQL is not composed further, so EF Core is expected to send it as written; this keeps the ORDER BY of FindUpperHalfByPrice. Where UnitPrice ties, the order and the cut-off are as undefined as in the source.",
    "The rows of the four SQL queries are read into private sealed classes nested in the query classes, which SqlQueryRaw maps as unmapped ad-hoc types by column name. They are not public and not in an entity file, so the caller does not register them. Their public properties carry the names of the select list.",
    "In those row classes Quartile is a long because NTILE returns bigint (Dapper reads it as Int64). CompanyId and PlacedYear of the ROLLUP query and PreviousPlacedAt are nullable.",
    "In the SQL texts the schema and table names are written in brackets ([{{schema}}].[ShopOrders]); the source wrote them without brackets.",
    "FindRunningQuantities is a correlated SUM over the lines of the same order with LineNumber <= the current one; it equals the window sum because (CompanyId, OrderId, LineNumber) is the primary key.",
    "FindLatestOrderPerCompany is a GROUP BY CustomerId with MAX(CASE WHEN CompanyId = n THEN PlacedAt END), which is how PIVOT is evaluated; customers with orders only in other companies still return a row with two NULLs.",
    "FindCustomerLabels is a CASE expression rather than string.Join, because CONCAT_WS skips a NULL Notes while string.Join semantics would keep the separator; Name is NOT NULL, so the CASE is exact.",
    "FindMonthEnds computes EOMONTH as DATEFROMPARTS(year, month, 1) plus one month minus one day; December 9999 is guarded because that DATEADD would overflow. MonthEnd is a DateTime at midnight, as Dapper reads a date column.",
    "FindProductsMatching uses EF.Functions.Collate and EF.Functions.Like; pattern is assumed not to be null (a null pattern returns no rows in the source).",
    "Except for FindUpperHalfByPrice no query has an ORDER BY, so the order of rows is unspecified, as in the source."
  ]
}
```