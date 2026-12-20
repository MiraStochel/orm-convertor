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
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    public sealed class Row
    {
        public int? CompanyId { get; set; }
        public int? PlacedYear { get; set; }
        public int Orders { get; set; }
    }

    private const string Sql = """
        SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
        FROM [{{schema}}].[ShopOrders] AS o
        GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
        """;

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
        => ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"), pattern))
            .Select(p => new { p.ProductId, p.ProductName });
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
    }

    private const string Sql = """
        SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
        FROM [{{schema}}].[ShopProducts] AS p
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
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC
```

FILE: FindRunningQuantities.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    public sealed class Row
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
        FROM [{{schema}}].[ShopOrderLines] AS ol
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
FROM [{{schema}}].[ShopOrderLines] AS ol
```

FILE: FindPreviousOrderDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    public sealed class Row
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
        FROM [{{schema}}].[ShopOrders] AS o
        """;

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    public sealed class Row
    {
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public long Quartile { get; set; }
    }

    private const string Sql = """
        SELECT p.ProductId, p.UnitPrice,
               NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
        FROM [{{schema}}].[ShopProducts] AS p
        """;

    public static IQueryable FindPriceQuartiles(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public DateTime MonthEnd { get; set; }
    }

    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
        FROM [{{schema}}].[ShopOrders] AS o
        """;

    public static IQueryable FindMonthEnds(DbContext ctx)
        => ctx.Database.SqlQueryRaw<Row>(Sql);
}
```

FILE: FindMonthEnds.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM [{{schema}}].[ShopOrders] AS o
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Agent SDK) attached a system reminder with the user's account email address (userEmail); it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, model name, date); it was not used for the translation except for naming the model."
  ],
  "assumptions": [
    "Each query lives in a static class named <QueryName>Query, because C# forbids a method with the same name as its enclosing class.",
    "Queries that return projections are declared with return type IQueryable (non-generic), as the task allows; result members carry the select-list column names.",
    "Queries that LINQ cannot express faithfully in EF Core 10 (ROLLUP, TOP PERCENT, window functions SUM OVER / LAG / NTILE, EOMONTH) are written as raw SQL via ctx.Database.SqlQueryRaw<Row>, with Row a public class nested inside the static query class so that it is not registered as an entity type; each such query has a matching .sql file.",
    "The raw SQL is the source SQL with the table names bracketed as [{{schema}}].[Table]; it is not composed further, so EF Core sends it unchanged.",
    "NTILE returns bigint, so Quartile is typed long; COUNT(*), YEAR and SUM of int are int; ROLLUP subtotal columns CompanyId and PlacedYear are int? because they are NULL in subtotal rows; EOMONTH returns date, read as DateTime; LAG returns NULL for the first order, so PreviousPlacedAt is DateTime?.",
    "FindProductsMatching uses EF.Functions.Collate(..., \"Latin1_General_CS_AS\") with EF.Functions.Like(..., pattern), which translates to COLLATE ... LIKE @pattern with no escape clause, matching the source.",
    "FindCustomerLabels reproduces CONCAT_WS(N' - ', Name, Notes) as CASE WHEN Notes IS NULL THEN Name ELSE Name + N' - ' + Notes END; Name is NOT NULL, and CONCAT_WS skips only NULLs (not empty strings), so results are identical.",
    "FindLatestOrderPerCompany reproduces PIVOT(MAX(PlacedAt) FOR CompanyId IN ([1],[2])) as GROUP BY CustomerId with MAX(CASE WHEN CompanyId = n THEN PlacedAt END); PIVOT groups by the remaining source column CustomerId, so the same rows result, including customers with orders in neither company 1 nor 2 (both columns NULL).",
    "No navigation properties are added; the foreign keys exist only in the database and are not needed by any query.",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types without changing their mapping."
  ]
}
```