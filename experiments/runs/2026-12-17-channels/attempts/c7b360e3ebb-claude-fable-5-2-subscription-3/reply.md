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
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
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
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderCountsWithSubtotalsQuery
{
    private const string Sql = """
        SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
        FROM [{{schema}}].[ShopOrders] AS o
        GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
        """;

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindOrderCountsWithSubtotalsRow>(Sql);
    }
}

internal sealed class FindOrderCountsWithSubtotalsRow
{
    public int? CompanyId { get; set; }

    public int? PlacedYear { get; set; }

    public int Orders { get; set; }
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
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindUpperHalfByPriceQuery
{
    private const string Sql = """
        SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.IsDiscontinued = 0
        ORDER BY p.UnitPrice DESC
        """;

    public static IQueryable FindUpperHalfByPrice(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindUpperHalfByPriceRow>(Sql);
    }
}

internal sealed class FindUpperHalfByPriceRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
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
        FROM [{{schema}}].[ShopOrderLines] AS ol
        """;

    public static IQueryable FindRunningQuantities(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindRunningQuantitiesRow>(Sql);
    }
}

internal sealed class FindRunningQuantitiesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int Quantity { get; set; }

    public int RunningQuantity { get; set; }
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
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPreviousOrderDatesQuery
{
    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
               LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
        FROM [{{schema}}].[ShopOrders] AS o
        """;

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPreviousOrderDatesRow>(Sql);
    }
}

internal sealed class FindPreviousOrderDatesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime? PreviousPlacedAt { get; set; }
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
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPriceQuartilesQuery
{
    private const string Sql = """
        SELECT p.ProductId, p.UnitPrice,
               NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
        FROM [{{schema}}].[ShopProducts] AS p
        """;

    public static IQueryable FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPriceQuartilesRow>(Sql);
    }
}

internal sealed class FindPriceQuartilesRow
{
    public int ProductId { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public long Quartile { get; set; }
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
    private const string Sql = """
        SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
        FROM [{{schema}}].[ShopOrders] AS o
        """;

    public static IQueryable FindMonthEnds(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindMonthEndsRow>(Sql);
    }
}

internal sealed class FindMonthEndsRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    [Column(TypeName = "date")]
    public DateTime MonthEnd { get; set; }
}
```

FILE: FindMonthEnds.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM [{{schema}}].[ShopOrders] AS o
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery
```csharp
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that holds the e-mail address of the user's account; it was ignored and is not used anywhere in the translation.",
    "The system prompt of the interface (agent identity, model name, working directory, operating system, shell, current date); only the model name was used, to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EF Core and T-SQL alone.",
    "EF Core 10 has no LINQ operator or function mapping for GROUP BY ROLLUP, TOP (n) PERCENT, the window functions SUM() OVER with a ROWS frame, LAG and NTILE, and EOMONTH. Those six queries (FindOrderCountsWithSubtotals, FindUpperHalfByPrice, FindRunningQuantities, FindPreviousOrderDates, FindPriceQuartiles, FindMonthEnds) therefore run the T-SQL of the source through ctx.Database.SqlQueryRaw<T> rather than from ctx.Set<TEntity>(), and each has a SqlQuery file with the same statement.",
    "The row types of the raw SQL queries are internal sealed classes in the query files. They are not public and stand in no entity file, so they are not registered as entity types; EF Core maps them ad hoc as keyless types. Their public properties carry the names of the select-list columns and the CLR types Dapper yields: NTILE is bigint, so Quartile is long; EOMONTH is date, so MonthEnd is DateTime; the ROLLUP subtotal columns CompanyId and PlacedYear are int?; PreviousPlacedAt is DateTime?.",
    "FindUpperHalfByPrice returns the raw query uncomposed, so EF Core sends the statement as written and its ORDER BY p.UnitPrice DESC decides the row order. The order among equal UnitPrice values, and which of them falls inside the 50 percent, is undefined in the source as well. A caller that composes further operators over the returned query would wrap it in a subquery and lose the guaranteed order.",
    "FindCustomerLabels is written as a conditional (Notes == null ? Name : Name + \" - \" + Notes) and not as string.Join. EF Core translates string.Join to CONCAT_WS with COALESCE(Notes, N''), which would return 'Name - ' for a NULL note where the source returns 'Name'. Name is NOT NULL, so the conditional equals CONCAT_WS(N' - ', Name, Notes) for every row.",
    "FindLatestOrderPerCompany replaces PIVOT with its definition: GROUP BY CustomerId with MAX(CASE WHEN CompanyId = 1/2 THEN PlacedAt END). As with PIVOT, a customer whose orders are all in other companies appears with both dates NULL.",
    "FindProductsMatching uses EF.Functions.Like over EF.Functions.Collate(ProductName, \"Latin1_General_CS_AS\"), which produces the same COLLATE ... LIKE @pattern predicate. EF Core types the parameter from the nvarchar(100) column (and widens it for a longer value) where Dapper sends nvarchar(4000); the matched rows are the same.",
    "The raw SQL writes the schema as [{{schema}}] with bracket-quoted table names, as the CREATE TABLE statements do. The real schema name is assumed to contain no closing bracket and no curly brace; SqlQueryRaw treats braces as format placeholders.",
    "The entity classes keep the names and property types of the input. No navigation properties were added, so the foreign keys of the database are not part of the EF model; this has no effect on the queries, and nothing is created from the model.",
    "Non-nullable string properties got the initializer '= null!' to compile without nullable warnings. ShopCustomer.CustomerId is mapped as an identity column, ShopProduct.ProductId as not generated, and the composite keys with [PrimaryKey].",
    "Each query class is named <MethodName>Query, because C# does not allow a method to carry the name of its enclosing class; the method itself has the name of the SQL file.",
    "FindOrdersOfCustomer uses AsNoTracking, because the Dapper source returns plain untracked objects; the rows returned are the same with or without it."
  ]
}
```