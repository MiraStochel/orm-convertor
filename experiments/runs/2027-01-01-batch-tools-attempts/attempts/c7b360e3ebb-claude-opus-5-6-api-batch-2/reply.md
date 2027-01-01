FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Unicode(false)]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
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
    public class Row
    {
        public int? CompanyId { get; set; }
        public int? PlacedYear { get; set; }
        public int Orders { get; set; }
    }

    private const string Sql = """
        SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
        FROM {{schema}}.ShopOrders AS o
        GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
        """;

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    public class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }
    }

    private const string Sql = """
        SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 0
        ORDER BY p.UnitPrice DESC
        """;

    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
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
    public class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int Quantity { get; set; }
        public int RunningQuantity { get; set; }
    }

    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
               SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                      ORDER BY ol.LineNumber
                                      ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
        FROM {{schema}}.ShopOrderLines AS ol
        """;

    public static IQueryable FindRunningQuantities(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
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
    public class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime PlacedAt { get; set; }
        public DateTime? PreviousPlacedAt { get; set; }
    }

    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
               LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
        FROM {{schema}}.ShopOrders AS o
        """;

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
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

        // NTILE returns bigint
        public long Quartile { get; set; }
    }

    private const string Sql = """
        SELECT p.ProductId, p.UnitPrice,
               NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
        FROM {{schema}}.ShopProducts AS p
        """;

    public static IQueryable FindPriceQuartiles(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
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
    // CONCAT_WS skips NULL arguments together with their separator, but keeps empty strings.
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
    // PIVOT groups by the remaining column, CustomerId, and keeps customers without a match in either company.
    public static IQueryable FindLatestOrderPerCompany(DbContext ctx)
        => ctx.Set<ShopOrder>()
            .GroupBy(o => o.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                LatestInCompany1 = g.Max(o => o.CompanyId == 1 ? (DateTime?)o.PlacedAt : (DateTime?)null),
                LatestInCompany2 = g.Max(o => o.CompanyId == 2 ? (DateTime?)o.PlacedAt : (DateTime?)null)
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
    public class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public DateTime MonthEnd { get; set; }
    }

    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
        FROM {{schema}}.ShopOrders AS o
        """;

    public static IQueryable FindMonthEnds(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
}
```

FILE: FindMonthEnds.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates (my generation speed); it had no bearing on the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EF Core and T-SQL alone.",
    "ROLLUP, TOP PERCENT, the window functions (SUM OVER, LAG, NTILE) and EOMONTH have no direct LINQ translation in EF Core 10, so those six queries use Database.SqlQueryRaw with the source SQL unchanged.",
    "The result type of each SqlQueryRaw query is a public class Row nested in the static class of its query file, so that it is not registered as an entity type. EF Core maps it as an unmapped (ad hoc) query type.",
    "The caller runs the returned queries without composing further operators over them, so the SQL text of FindUpperHalfByPrice is sent as it is and its ORDER BY determines the order of the rows.",
    "FindUpperHalfByPrice (equal UnitPrice) and FindPreviousOrderDates (equal PlacedAt for one customer) leave the order of ties undefined in the source; no tie-breaker was added.",
    "Quartile is a 64-bit integer because NTILE returns bigint. MonthEnd is a DateTime because Dapper reads a date column without a target type as DateTime.",
    "CompanyId and PlacedYear are nullable in FindOrderCountsWithSubtotals because the subtotal rows of ROLLUP hold NULL there.",
    "FindCustomerLabels uses a conditional concatenation instead of string.Join, because EF Core replaces NULL by an empty string in string.Join and would leave a trailing separator. Name is NOT NULL, so the result equals that of CONCAT_WS.",
    "FindLatestOrderPerCompany is written as GROUP BY CustomerId with conditional MAX, which is equivalent to the PIVOT, including customers whose orders are all in other companies.",
    "The static classes carry the suffix Query because a C# method cannot have the name of its enclosing class; the methods have the names of the SQL files.",
    "No navigation properties were added, since the input classes have none; the foreign keys of the database are therefore not part of the model.",
    "The non-nullable string properties are initialized with null! only to avoid nullable warnings."
  ]
}
```