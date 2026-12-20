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
[PrimaryKey(nameof(ShopOrder.CompanyId), nameof(ShopOrder.OrderId))]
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
[PrimaryKey(nameof(ShopOrderLine.CompanyId), nameof(ShopOrderLine.OrderId), nameof(ShopOrderLine.LineNumber))]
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
    [MaxLength(32)]
    [Unicode(false)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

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
    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        const string sql = """
            SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
            FROM {{schema}}.ShopOrders AS o
            GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }

    internal sealed class Row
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
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(
                EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"),
                pattern))
            .Select(p => new { p.ProductId, p.ProductName });
    }
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
    {
        const string sql = """
            SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0
            ORDER BY p.UnitPrice DESC
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }

    internal sealed class Row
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

FILE: FindRunningQuantities.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindRunningQuantitiesQuery
{
    public static IQueryable FindRunningQuantities(DbContext ctx)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
                   SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
                                          ORDER BY ol.LineNumber
                                          ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
            FROM {{schema}}.ShopOrderLines AS ol
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }

    internal sealed class Row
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
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    public static IQueryable FindPreviousOrderDates(DbContext ctx)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                   LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
            FROM {{schema}}.ShopOrders AS o
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }

    internal sealed class Row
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

FILE: FindPriceQuartiles.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    public static IQueryable FindPriceQuartiles(DbContext ctx)
    {
        const string sql = """
            SELECT p.ProductId, p.UnitPrice,
                   NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
            FROM {{schema}}.ShopProducts AS p
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }

    internal sealed class Row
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

FILE: FindCustomerLabels.cs | CSharpQuery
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

FILE: FindLatestOrderPerCompany.cs | CSharpQuery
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

FILE: FindMonthEnds.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    public static IQueryable FindMonthEnds(DbContext ctx)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
            FROM {{schema}}.ShopOrders AS o
            """;

        return ctx.Database.SqlQueryRaw<Row>(sql);
    }

    internal sealed class Row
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

FILE: FindOrdersOfCustomer.cs | CSharpQuery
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
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId);
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's email address (userEmail). It was ignored and is not reproduced or used anywhere in the translation.",
    "The system prompt of the interface: an environment description (working directory, platform, shell, OS version, current date, handling rules for downloaded files) and the model identity. Only the model identity was used, to fill in the model field of this report; the rest was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and has not been tested against a database.",
    "C# does not allow a method to carry the name of its enclosing class, so each static class is named after the query with the suffix Query (for example FindMonthEndsQuery.FindMonthEnds). The caller is assumed to find the method by its name.",
    "The entity classes keep exactly the properties of the input. No navigation properties were added, so the foreign keys of the database are not modelled as EF relationships; no query needs them.",
    "Non-nullable string properties are initialised with null! to compile cleanly under nullable reference types; they are also marked [Required].",
    "ShopCustomer.CustomerId is mapped as an identity column and ShopProduct.ProductId as not database-generated, as the table definitions state.",
    "Six queries are run as their original T-SQL through Database.SqlQueryRaw because EF Core 10 LINQ has no direct equivalent: GROUP BY ROLLUP, TOP (50) PERCENT, the windowed SUM, LAG, NTILE and EOMONTH. Their SQL text is embedded unchanged in the C# file and repeated in a .sql file of role SqlQuery.",
    "The rows of the raw SQL queries are materialised into a non-public class Row nested in the static query class, whose public properties carry the column names of the select list. It is internal so that it can never be registered as an entity type; the caller is assumed to read members by reflection, as it must for anonymous types.",
    "Row property types follow the SQL Server result types as Dapper would return them: NTILE gives bigint, so Quartile is long; EOMONTH gives date, so MonthEnd is DateTime; COUNT(*), YEAR and SUM over int are int; CompanyId and PlacedYear of the ROLLUP query are nullable because subtotal rows carry NULL; PreviousPlacedAt is nullable.",
    "The schema placeholder is assumed to be replaced in the C# string literals as well as in the attributes and .sql files, and the real schema name is assumed to contain no curly braces, because SqlQueryRaw treats its SQL as a composite format string. The SQL writes the schema unbracketed, exactly as the source does.",
    "FindUpperHalfByPrice returns the SqlQueryRaw query uncomposed, so the original statement with its ORDER BY is sent as it is and the row order is that of the source. If the caller composes further LINQ operators on it, the order is no longer guaranteed. Ties in UnitPrice are as nondeterministic as in the source.",
    "FindPreviousOrderDates is as nondeterministic as the source when one customer has several orders with the same PlacedAt.",
    "FindProductsMatching is written in LINQ with EF.Functions.Collate and EF.Functions.Like, which produces ProductName COLLATE Latin1_General_CS_AS LIKE @pattern. A null pattern returns no rows, as in the source.",
    "FindCustomerLabels is written in LINQ as a conditional: Name when Notes is NULL, otherwise Name + ' - ' + Notes. This equals CONCAT_WS(N' - ', Name, Notes) because Name is NOT NULL and CONCAT_WS skips only NULL arguments. string.Join was not used, because EF Core translates it with C# semantics (NULL becomes an empty string and keeps the separator).",
    "FindLatestOrderPerCompany is written in LINQ as GROUP BY CustomerId with MAX over a conditional for CompanyId 1 and 2. This returns the same rows as the PIVOT, including customers whose orders are all in other companies (both values NULL).",
    "FindOrdersOfCustomer returns ShopOrder entities with AsNoTracking, since Dapper does not track; this does not change the rows.",
    "The LINQ projections return anonymous types whose members carry the column names of the source select list, behind the non-generic IQueryable return type.",
    "The explicit using directives for System and System.Linq repeat the caller's implicit usings on purpose, so that each file is self-contained."
  ]
}
```