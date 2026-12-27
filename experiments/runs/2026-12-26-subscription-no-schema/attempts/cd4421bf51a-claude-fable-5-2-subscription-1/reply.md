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
    public string Name { get; set; } = null!;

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

    [Required]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    public string ProductName { get; set; } = null!;

    [Required]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    private const string Sql = """
        SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
        FROM {{schema}}.ShopOrders AS o
        GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
        """;

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
        => ctx.Database.SqlQueryRaw<OrderCountRow>(Sql);

    public sealed class OrderCountRow
    {
        public int? CompanyId { get; set; }

        public int? PlacedYear { get; set; }

        public int Orders { get; set; }
    }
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
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    private const string Sql = """
        SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 0
        ORDER BY p.UnitPrice DESC
        """;

    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
        => ctx.Database.SqlQueryRaw<UpperHalfProductRow>(Sql);

    public sealed class UpperHalfProductRow
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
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

FILE: FindRunningQuantities.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
               SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                      ORDER BY ol.LineNumber
                                      ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
        FROM {{schema}}.ShopOrderLines AS ol
        """;

    public static IQueryable FindRunningQuantities(DbContext ctx)
        => ctx.Database.SqlQueryRaw<RunningQuantityRow>(Sql);

    public sealed class RunningQuantityRow
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int Quantity { get; set; }

        public int RunningQuantity { get; set; }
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

FILE: FindPreviousOrderDates.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
               LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
        FROM {{schema}}.ShopOrders AS o
        """;

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
        => ctx.Database.SqlQueryRaw<PreviousOrderDateRow>(Sql);

    public sealed class PreviousOrderDateRow
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public DateTime PlacedAt { get; set; }

        public DateTime? PreviousPlacedAt { get; set; }
    }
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
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    private const string Sql = """
        SELECT p.ProductId, p.UnitPrice,
               NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
        FROM {{schema}}.ShopProducts AS p
        """;

    public static IQueryable FindPriceQuartiles(DbContext ctx)
        => ctx.Database.SqlQueryRaw<PriceQuartileRow>(Sql);

    public sealed class PriceQuartileRow
    {
        public int ProductId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public long Quartile { get; set; }
    }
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
                Label = c.Notes == null ? c.Name : c.Name + " - " + c.Notes,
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
                LatestInCompany2 = g.Max(o => o.CompanyId == 2 ? (DateTime?)o.PlacedAt : null),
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
                MonthEnd = EF.Functions
                    .DateFromParts(o.PlacedAt.Year, o.PlacedAt.Month, 1)
                    .AddMonths(1)
                    .AddDays(-1),
            });
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder injected by the interface carrying the e-mail address of the user: ignored, not used and not reproduced.",
    "An environment description injected by the interface (working directory, platform, shell, operating system version, current date, model name): ignored, except that the model name is reported in the field model.",
    "A system prompt stating that I am a Claude agent built on the Claude Agent SDK: not used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of EF Core and T-SQL.",
    "Table names are taken from the SQL texts: ShopCustomers, ShopOrders, ShopOrderLines, ShopProducts, each in schema {{schema}}; column names equal the property names.",
    "Primary keys are not given in the input. Assumed: ShopCustomer(CustomerId), ShopProduct(ProductId), ShopOrder(CompanyId, OrderId), ShopOrderLine(CompanyId, OrderId, LineNumber). These combinations are assumed unique, which matters for identity resolution of the tracked FindOrdersOfCustomer.",
    "Non-nullable C# properties are NOT NULL columns; ShopCustomer.Notes is nullable. Column types match the C# types: int, bit, decimal, a date and time type readable as DateTime, character strings.",
    "String columns are left at the EF default (Unicode, no length), so the string parameter of FindProductsMatching is sent as nvarchar like Dapper sends it. The precision of the decimal columns is unknown; decimal(18,2), which is also the EF default, is written only to make the model explicit and does not change the values read.",
    "Value generation of the single-column integer keys is left to the EF convention; nothing is written, so it has no effect.",
    "The non-nullable string properties got the initializer = null! to avoid nullable warnings; names and types are unchanged.",
    "The static classes are named <Query>Query, because C# does not allow a method with the name of its enclosing type; the methods carry the names of the SQL files.",
    "LINQ is used for FindOrdersOfCustomer, FindProductsMatching (EF.Functions.Collate with EF.Functions.Like), FindCustomerLabels, FindLatestOrderPerCompany and FindMonthEnds. Their projections are anonymous types whose members carry the column names of the source select list.",
    "FindCustomerLabels: CONCAT_WS skips NULL arguments, while string.Join in EF Core would turn NULL into an empty string and keep the separator. So the label is a conditional expression: Name when Notes is NULL, else Name + ' - ' + Notes. This equals CONCAT_WS as long as Name is never NULL.",
    "FindLatestOrderPerCompany: the PIVOT is written as GROUP BY CustomerId with MAX over a conditional expression per company, which is what PIVOT computes; customers with orders only in other companies still return a row with two NULLs.",
    "FindMonthEnds: EOMONTH is written as DATEFROMPARTS(year, month, 1) plus one month minus one day, of type date and read as DateTime at midnight like Dapper reads it. It differs from EOMONTH only for dates in December 9999, where the addition overflows.",
    "FindOrderCountsWithSubtotals (ROLLUP), FindUpperHalfByPrice (TOP PERCENT), FindRunningQuantities (window frame), FindPreviousOrderDates (LAG) and FindPriceQuartiles (NTILE) have no LINQ translation in EF Core 10. They run the unchanged source SQL through ctx.Database.SqlQueryRaw, and the same SQL is given as a SqlQuery file.",
    "The result rows of the SQL-based queries are public classes nested in the static query class, not entity types and not in the entity files. They are not marked [NotMapped], because EF Core has to map them ad hoc for SqlQueryRaw. Their property names equal the column names.",
    "Types of the result rows follow SQL Server: Quartile is long because NTILE returns bigint (Dapper returns Int64 too); CompanyId and PlacedYear of the ROLLUP are nullable int for the subtotal rows; Orders and RunningQuantity are int; PreviousPlacedAt is a nullable DateTime.",
    "The SQL-based queries are meant to be enumerated as returned. Further composition would wrap the SQL in a subquery, and the ORDER BY of FindUpperHalfByPrice would no longer be the outermost one. The order among equal UnitPrice values is undefined, as in the source.",
    "The schema name that replaces {{schema}} contains no curly braces, because EF Core passes raw SQL through string.Format.",
    "Tracking behaviour is left as the caller configures it; no AsNoTracking is added."
  ]
}
```