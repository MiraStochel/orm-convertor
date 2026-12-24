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
[PrimaryKey("CompanyId", "OrderId")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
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
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId == customerId);
    }
}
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
            .Select(p => new
            {
                p.ProductId,
                p.ProductName
            });
    }
}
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
        // CONCAT_WS skips NULL arguments; Name is NOT NULL, so only Notes can be skipped.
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
        // PIVOT (MAX(PlacedAt) FOR CompanyId IN ([1], [2])) groups by the remaining column
        // (CustomerId) and is a conditional aggregation per listed company.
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

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class FindOrderCountsWithSubtotalsRow
{
    public int? CompanyId { get; set; }

    public int? PlacedYear { get; set; }

    public int Orders { get; set; }
}

public static class FindOrderCountsWithSubtotalsQuery
{
    private const string Sql =
        """
        SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
        FROM [{{schema}}].[ShopOrders] AS o
        GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
        """;

    public static IQueryable FindOrderCountsWithSubtotals(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindOrderCountsWithSubtotalsRow>(Sql);
    }
}
```

FILE: FindOrderCountsWithSubtotals.sql | SqlQuery
```sql
SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
FROM [{{schema}}].[ShopOrders] AS o
GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class FindUpperHalfByPriceRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

public static class FindUpperHalfByPriceQuery
{
    private const string Sql =
        """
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

public sealed class FindRunningQuantitiesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int Quantity { get; set; }

    public int RunningQuantity { get; set; }
}

public static class FindRunningQuantitiesQuery
{
    private const string Sql =
        """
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

public static class FindPreviousOrderDatesQuery
{
    private const string Sql =
        """
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
               LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
        FROM [{{schema}}].[ShopOrders] AS o
        """;

    public static IQueryable FindPreviousOrderDates(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPreviousOrderDatesRow>(Sql);
    }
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
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class FindPriceQuartilesRow
{
    public int ProductId { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    // NTILE returns bigint.
    public long Quartile { get; set; }
}

public static class FindPriceQuartilesQuery
{
    private const string Sql =
        """
        SELECT p.ProductId, p.UnitPrice,
               NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
        FROM [{{schema}}].[ShopProducts] AS p
        """;

    public static IQueryable FindPriceQuartiles(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindPriceQuartilesRow>(Sql);
    }
}
```

FILE: FindPriceQuartiles.sql | SqlQuery
```sql
SELECT p.ProductId, p.UnitPrice,
       NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
FROM [{{schema}}].[ShopProducts] AS p
```

FILE: FindMonthEnds.cs | CSharpQuery
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class FindMonthEndsRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    // EOMONTH returns date, which the driver hands out as System.DateTime.
    [Column(TypeName = "date")]
    public DateTime MonthEnd { get; set; }
}

public static class FindMonthEndsQuery
{
    private const string Sql =
        """
        SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
        FROM [{{schema}}].[ShopOrders] AS o
        """;

    public static IQueryable FindMonthEnds(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindMonthEndsRow>(Sql);
    }
}
```

FILE: FindMonthEnds.sql | SqlQuery
```sql
SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
FROM [{{schema}}].[ShopOrders] AS o
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent identity and an environment description (working directory, platform, shell, OS version, current date, model name). Ignored for the translation; only the model name was used, for this report.",
    "A system reminder attached by the interface carrying the user's e-mail address. Ignored and not used anywhere in the answer."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge of EF Core and T-SQL only.",
    "The four entity classes stay in one file, Shop.cs, as in the input. Non-nullable string properties are initialised with null! so that the file compiles cleanly with nullable reference types enabled.",
    "No navigation properties were added, so the foreign keys of the database are not modelled as EF relationships; no query needs them and the input classes have none.",
    "ShopCustomer.CustomerId is mapped as an identity column; ShopProduct.ProductId and the composite key columns are mapped as not database-generated, as the DDL declares them.",
    "A C# member cannot carry the name of its enclosing type, so each static class is named <QueryName>Query and holds the single public static method named after the SQL file.",
    "Queries that return a projection are declared as non-generic IQueryable. The LINQ queries return anonymous types and the raw SQL queries return a public row class declared in the query file. In both cases the members carry the names of the select-list columns. The row classes are not entity types, are not meant to be registered, and are materialised through the ad hoc mapping of SqlQueryRaw.",
    "Member types follow what SqlClient returns for the source columns, as Dapper would deliver them: NTILE is bigint, hence long; EOMONTH is date, hence DateTime; COUNT(*), YEAR and SUM over int are int; the ROLLUP keys and the LAG and PIVOT columns are nullable.",
    "FindOrdersOfCustomer, FindProductsMatching, FindCustomerLabels and FindLatestOrderPerCompany are written in LINQ.",
    "FindCustomerLabels: CONCAT_WS(N' - ', Name, Notes) is written as Notes == null ? Name : Name + \" - \" + Notes, which is equivalent because Name is NOT NULL and CONCAT_WS skips only NULL arguments. string.Join was avoided because of its different null handling.",
    "FindLatestOrderPerCompany: the PIVOT is written as GROUP BY CustomerId with MAX over a conditional expression per company. This assumes PIVOT groups over all source rows by the remaining column, so customers with orders only in other companies still yield a row with two NULLs.",
    "FindOrderCountsWithSubtotals (GROUP BY ROLLUP), FindUpperHalfByPrice (TOP 50 PERCENT), FindRunningQuantities, FindPreviousOrderDates and FindPriceQuartiles (window functions) and FindMonthEnds (EOMONTH) have no exact LINQ translation in EF Core 10. They run the original statement through ctx.Database.SqlQueryRaw, and each statement is also supplied as a .sql file.",
    "The raw SQL queries are meant to be enumerated as returned. EF Core then sends the statement unchanged, so the ORDER BY of FindUpperHalfByPrice stays the outermost ordering.",
    "Where the source query is itself non-deterministic for ties (order of equal UnitPrice in FindUpperHalfByPrice, LAG over equal PlacedAt of one customer), the same statement is kept, so the behaviour is that of the source.",
    "The schema placeholder is written bracketed in SQL text, as in the DDL, and as the Schema of every [Table] attribute. It is assumed to be replaced textually before compilation, so no braces reach EF Core's raw SQL formatting.",
    "FindProductsMatching passes pattern as an nvarchar parameter, as Dapper does; a null pattern returns no rows in both versions."
  ]
}
```