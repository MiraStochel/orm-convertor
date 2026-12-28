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
    // Shape of one result row. It is no entity type and maps no table.
    // CompanyId and PlacedYear are NULL in the subtotal rows that ROLLUP adds.
    internal sealed class FindOrderCountsWithSubtotalsRow
    {
        public int? CompanyId { get; set; }
        public int? PlacedYear { get; set; }
        public int Orders { get; set; }
    }

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindOrderCountsWithSubtotalsRow>(
            """
            SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
            FROM [{{schema}}].[ShopOrders] AS o
            GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
            """);
    }
}
```

FILE: FindOrderCountsWithSubtotals.sql | SqlQuery
```sql
SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM [{{schema}}].[ShopOrders] AS o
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
    // Shape of one result row. It is no entity type and maps no table.
    internal sealed class FindUpperHalfByPriceRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }
    }

    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
    {
        // Returned as it is, with no LINQ operator over it, so that the statement
        // reaches the server unchanged and its ORDER BY orders the rows.
        return ctx.Database.SqlQueryRaw<FindUpperHalfByPriceRow>(
            """
            SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 0
            ORDER BY p.UnitPrice DESC
            """);
    }
}
```

FILE: FindUpperHalfByPrice.sql | SqlQuery
```sql
SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
FROM [{{schema}}].[ShopProducts] AS p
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
    public static IQueryable FindRunningQuantities(DbContext ctx)
    {
        // LineNumber is unique within (CompanyId, OrderId) by the primary key, so the frame
        // "ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW" ordered by LineNumber holds
        // exactly the lines of the same order whose LineNumber is not above the current one.
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new
            {
                CompanyId = ol.CompanyId,
                OrderId = ol.OrderId,
                LineNumber = ol.LineNumber,
                Quantity = ol.Quantity,
                RunningQuantity = ctx.Set<ShopOrderLine>()
                    .Where(x => x.CompanyId == ol.CompanyId && x.OrderId == ol.OrderId && x.LineNumber <= ol.LineNumber)
                    .Sum(x => x.Quantity)
            });
    }
}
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
    // Shape of one result row. It is no entity type and maps no table.
    internal sealed class FindPreviousOrderDatesRow
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime PlacedAt { get; set; }
        public DateTime? PreviousPlacedAt { get; set; }
    }

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPreviousOrderDatesRow>(
            """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
                   LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
            FROM [{{schema}}].[ShopOrders] AS o
            """);
    }
}
```

FILE: FindPreviousOrderDates.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
       LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
FROM [{{schema}}].[ShopOrders] AS o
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
    // Shape of one result row. It is no entity type and maps no table.
    // NTILE returns bigint, so Quartile is a 64-bit integer, as Dapper reads it.
    internal sealed class FindPriceQuartilesRow
    {
        public int ProductId { get; set; }

        [Precision(18, 4)]
        public decimal UnitPrice { get; set; }

        public long Quartile { get; set; }
    }

    public static IQueryable FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPriceQuartilesRow>(
            """
            SELECT p.ProductId, p.UnitPrice,
                   NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
            FROM [{{schema}}].[ShopProducts] AS p
            """);
    }
}
```

FILE: FindPriceQuartiles.sql | SqlQuery
```sql
SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM [{{schema}}].[ShopProducts] AS p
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
        // CONCAT_WS skips NULL arguments together with their separator. Name is NOT NULL,
        // so the label is the name alone when Notes is NULL and "Name - Notes" otherwise.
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
    public static IQueryable FindLatestOrderPerCompany(DbContext ctx)
    {
        // PIVOT groups the derived table by its remaining column, CustomerId, and takes
        // MAX(PlacedAt) for the rows of company 1 and of company 2: one row per customer
        // that has any order, with NULL where the customer has no order in that company.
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
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindMonthEndsQuery
{
    // Shape of one result row. It is no entity type and maps no table.
    // EOMONTH returns date, which is read as a DateTime at midnight, as Dapper reads it.
    internal sealed class FindMonthEndsRow
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public DateTime MonthEnd { get; set; }
    }

    public static IQueryable FindMonthEnds(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindMonthEndsRow>(
            """
            SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
            FROM [{{schema}}].[ShopOrders] AS o
            """);
    }
}
```

FILE: FindMonthEnds.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM [{{schema}}].[ShopOrders] AS o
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A note attached by the interface that holds the e-mail address of the user's account; ignored, not used and not repeated here.",
    "Environment information supplied by the interface (working directory, platform, shell, operating system, current date, name of the model); ignored, except for the model name this report asks for.",
    "The translation of the rule-based program (tool 2.5.1), its records and the result of its test run, which came in the same message as the task; used as the basis of this answer."
  ],
  "assumptions": [
    "Nothing in this answer was compiled or run; statements about the behaviour of EF Core and of SQL Server come from memory.",
    "Entity classes: the four entity files are kept exactly as the program wrote them. They hold no navigation properties, so the three foreign keys of the tables are not modelled (the program's Incompleteness records); no query needs them. ShopCustomer.CustomerId is IDENTITY only by the provider's convention (the program's Loss record); no query depends on it.",
    "No query lacks anything in the input: the table definitions and the SQL texts hold everything the ten queries need.",
    "FindOrdersOfCustomer: left as the program wrote it, as instructed. It returns an untyped IQueryable of a projection with the five members CompanyId, OrderId, CustomerId, PlacedAt and IsCancelled instead of IQueryable<ShopOrder>, although the task says the query is read into ShopOrder; the rows and their values are the same.",
    "Fallback (FindOrderCountsWithSubtotals, FindUpperHalfByPrice, FindPreviousOrderDates, FindPriceQuartiles, FindMonthEnds): EF Core 10 has no LINQ form for ROLLUP, TOP PERCENT, LAG, NTILE or EOMONTH, so these run the T-SQL of the source through ctx.Database.SqlQueryRaw<T> and are not built from ctx.Set<TEntity>(). Each statement is also given as a file of role SqlQuery.",
    "Row types of the SQL queries: SqlQueryRaw needs a named type, so each of these query files holds an internal sealed class nested in its public static class, with one public property per column of the select list. It is no entity type, is not public and is meant to be registered nowhere; the methods return the untyped IQueryable. This assumes that the caller reads the members of the rows the way it reads the members of an anonymous type, and that EF Core maps a non-public nested class as an ad-hoc type.",
    "Schema in SQL text: written as [{{schema}}] with brackets, as in the table definitions. SqlQueryRaw treats its text as a format string, so this assumes that the real schema name holds no braces and no closing bracket.",
    "FindOrderCountsWithSubtotals: CompanyId and PlacedYear are nullable 32-bit integers, because the subtotal rows of ROLLUP carry NULL there; Orders is a 32-bit integer, the type of COUNT(*).",
    "FindUpperHalfByPrice: the order comes from the ORDER BY of the statement, which is sent as it is because no LINQ operator is composed over the query; a caller that composes over it loses that order. Among products with the same UnitPrice neither the order nor the cut of TOP (50) PERCENT is determined, in the source as well.",
    "FindPreviousOrderDates: PreviousPlacedAt is a nullable DateTime. Where two orders of one customer have the same PlacedAt, LAG is not determined, in the source as well; the SQL is kept so that the translation has exactly the behaviour of the source.",
    "FindPriceQuartiles: Quartile is a 64-bit integer, because NTILE returns bigint and Dapper reads it as Int64.",
    "FindMonthEnds: MonthEnd is a DateTime at midnight, because EOMONTH returns date and Dapper reads date as DateTime.",
    "FindRunningQuantities: corrected in LINQ. The program had dropped RunningQuantity; it is now a correlated Sum over the lines of the same order with LineNumber not above the current one, which equals the windowed SUM because the primary key makes LineNumber unique within (CompanyId, OrderId).",
    "FindCustomerLabels: corrected in LINQ. The program had dropped Label; it is now Name when Notes is NULL and Name + ' - ' + Notes otherwise, which equals CONCAT_WS(N' - ', Name, Notes) because Name is NOT NULL. string.Join is not used, because EF Core's translation of it, as far as I remember, turns NULL into an empty string instead of skipping it.",
    "FindLatestOrderPerCompany: written in LINQ as a grouping by CustomerId with MAX over a conditional expression for company 1 and for company 2, which is what the PIVOT computes: one row per customer with any order, NULL where there is no order in that company. LatestInCompany1 and LatestInCompany2 are nullable DateTime.",
    "FindProductsMatching: written in LINQ with EF.Functions.Collate and EF.Functions.Like, which gives ProductName COLLATE Latin1_General_CS_AS LIKE @pattern. EF Core types the parameter after the column (nvarchar) where Dapper sends nvarchar(4000); the match is the same.",
    "File and class names: the query files added here follow the program's convention, <Query>Query.cs with the static class <Query>Query and the method <Query>; the SQL files are named <Query>.sql."
  ]
}
```