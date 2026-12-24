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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

FILE: FindOrderCountsWithSubtotalsQuery.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    private const string Sql = @"SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM {{schema}}.ShopOrders AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))";

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindOrderCountsWithSubtotalsRow>(Sql);
    }

    [Keyless]
    public sealed class FindOrderCountsWithSubtotalsRow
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

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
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
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    private const string Sql = @"SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC";

    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindUpperHalfByPriceRow>(Sql);
    }

    [Keyless]
    public sealed class FindUpperHalfByPriceRow
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        [Column(TypeName = "decimal(18,4)")]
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

FILE: FindRunningQuantitiesQuery.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    public static IQueryable FindRunningQuantities(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new
            {
                ol.CompanyId,
                ol.OrderId,
                ol.LineNumber,
                ol.Quantity,
                RunningQuantity = ctx.Set<ShopOrderLine>()
                    .Where(x => x.CompanyId == ol.CompanyId
                        && x.OrderId == ol.OrderId
                        && x.LineNumber <= ol.LineNumber)
                    .Sum(x => x.Quantity)
            });
    }
}
```

FILE: FindPreviousOrderDatesQuery.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    private const string Sql = @"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM {{schema}}.ShopOrders AS o";

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPreviousOrderDatesRow>(Sql);
    }

    [Keyless]
    public sealed class FindPreviousOrderDatesRow
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        [Column(TypeName = "datetime2(3)")]
        public DateTime PlacedAt { get; set; }

        [Column(TypeName = "datetime2(3)")]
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

FILE: FindPriceQuartilesQuery.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    private const string Sql = @"SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM {{schema}}.ShopProducts AS p";

    public static IQueryable FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPriceQuartilesRow>(Sql);
    }

    [Keyless]
    public sealed class FindPriceQuartilesRow
    {
        public int ProductId { get; set; }

        [Column(TypeName = "decimal(18,4)")]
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

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                Label = c.Notes == null ? c.Name : c.Name + " - " + c.Notes
            });
    }
}
```

FILE: FindLatestOrderPerCompanyQuery.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLatestOrderPerCompanyQuery
{
    public static IQueryable FindLatestOrderPerCompany(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .GroupBy(o => o.CustomerId)
            .Select(g => new
            {
                CustomerId = g.Key,
                LatestInCompany1 = g.Max(o => o.CompanyId == 1 ? (DateTime?)o.PlacedAt : null),
                LatestInCompany2 = g.Max(o => o.CompanyId == 2 ? (DateTime?)o.PlacedAt : null)
            });
    }
}
```

FILE: FindMonthEndsQuery.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    private const string Sql = @"SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM {{schema}}.ShopOrders AS o";

    public static IQueryable FindMonthEnds(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindMonthEndsRow>(Sql);
    }

    [Keyless]
    public sealed class FindMonthEndsRow
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        [Column(TypeName = "date")]
        public DateTime MonthEnd { get; set; }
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); none of it was used except the model name for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of EF Core 10 and SQL Server.",
    "Each query file is named <Query>Query.cs and holds a static class <Query>Query, as in the worked example, because a class cannot share the name of its method.",
    "Five queries (FindOrderCountsWithSubtotals, FindUpperHalfByPrice, FindPreviousOrderDates, FindPriceQuartiles, FindMonthEnds) run the source statement unchanged through ctx.Database.SqlQueryRaw<T>, because ROLLUP, TOP PERCENT, LAG, NTILE and EOMONTH have no faithful LINQ translation; each has a SqlQuery file with the same text.",
    "Those five queries are not composed further, so EF Core sends the statement as written; this keeps the ORDER BY of FindUpperHalfByPrice and the source's behaviour on ties (LAG, TOP PERCENT).",
    "The {{schema}} placeholder inside the raw SQL strings is replaced before compilation, so the strings contain no braces when EF Core formats them.",
    "The result type of each raw SQL query is a public nested class inside the query's static class, marked [Keyless]; it sits in a query file, so the caller does not register it as an entity type, and EF Core maps it ad hoc by column name.",
    "Result member types follow what SqlClient returns to Dapper: Quartile is long (NTILE returns bigint), MonthEnd is DateTime (EOMONTH returns date), CompanyId and PlacedYear are int? (NULL in the ROLLUP subtotal rows), PreviousPlacedAt is DateTime?.",
    "FindRunningQuantities is written in LINQ as a correlated SUM over the lines of the same order with LineNumber <= the current one; this equals the ROWS window because (CompanyId, OrderId, LineNumber) is the primary key.",
    "FindLatestOrderPerCompany is written in LINQ as GROUP BY CustomerId with MAX(CASE WHEN CompanyId = n THEN PlacedAt END), which is what the PIVOT computes, including customers with orders only in other companies.",
    "FindCustomerLabels is written in LINQ as Notes == null ? Name : Name + \" - \" + Notes, which equals CONCAT_WS because Name is NOT NULL; string.Join was avoided because EF Core coalesces NULL arguments to an empty string.",
    "FindProductsMatching uses EF.Functions.Like over EF.Functions.Collate; a null pattern returns no rows, as LIKE NULL does in the source.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; the entities have no navigation properties, so EF Core creates no relationships.",
    "ShopCustomer.CustomerId is mapped as identity and ShopProduct.ProductId as not generated, following the DDL; Sku is varchar(32), UnitPrice decimal(18,4), PlacedAt datetime2(3)."
  ]
}
```