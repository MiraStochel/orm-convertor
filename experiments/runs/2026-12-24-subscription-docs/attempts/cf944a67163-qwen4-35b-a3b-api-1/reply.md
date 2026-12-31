FILE: Shop.cs | CSharpEntity

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("{{schema}}.ShopCustomers")]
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

[Table("{{schema}}.ShopOrders")]
public class ShopOrder
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId))]
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("{{schema}}.ShopOrderLines")]
public class ShopOrderLine
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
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

[Table("{{schema}}.ShopProducts")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(32)")]
    [MaxLength(32)]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: FindOrderCountsWithSubtotals.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT o.CompanyId, YEAR(o.PlacedAt) AS PlacedYear, COUNT(*) AS Orders
/// FROM {{schema}}.ShopOrders AS o
/// GROUP BY ROLLUP (o.CompanyId, YEAR(o.PlacedAt))
///
/// Entity Framework Core has no LINQ translation for GROUP BY ROLLUP, so the three
/// grouping levels of the rollup - (CompanyId, year), (CompanyId) and the grand total -
/// are expressed as the union of three grouped queries. No row of one level can equal a
/// row of another level (the NULL pattern differs), so the DISTINCT of UNION does not
/// change the result set.
/// </summary>
public static class FindOrderCountsWithSubtotals
{
    public static IQueryable<Row> FindOrderCountsWithSubtotals(DbContext ctx)
    {
        var orders = ctx.Set<ShopOrder>();

        var companyAndYear = orders
            .GroupBy(o => new { o.CompanyId, Year = o.PlacedAt.Year })
            .Select(g => new Row
            {
                CompanyId = g.Key.CompanyId,
                PlacedYear = g.Key.Year,
                Orders = g.Count()
            });

        var company = orders
            .GroupBy(o => o.CompanyId)
            .Select(g => new Row
            {
                CompanyId = g.Key.CompanyId,
                PlacedYear = (int?)null,
                Orders = g.Count()
            });

        var overall = orders
            .Select(o => new Row
            {
                CompanyId = (int?)null,
                PlacedYear = (int?)null,
                Orders = orders.Count()
            })
            .Take(1);

        return companyAndYear.Union(company).Union(overall);
    }

    public sealed class Row
    {
        public int? CompanyId { get; set; }
        public int? PlacedYear { get; set; }
        public int Orders { get; set; }
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT p.ProductId, p.ProductName
/// FROM {{schema}}.ShopProducts AS p
/// WHERE p.ProductName COLLATE Latin1_General_CS_AS LIKE @pattern
///
/// The case-sensitive LIKE is reproduced by applying the collation to the left operand
/// before the LIKE, exactly as the source statement does.
/// </summary>
public static class FindProductsMatching
{
    public static IQueryable<Row> FindProductsMatching(DbContext ctx, string pattern)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(
                EF.Functions.Collate(p.ProductName, "Latin1_General_CS_AS"),
                pattern))
            .Select(p => new Row
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName
            });
    }

    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
    }
}
```

FILE: FindUpperHalfByPrice.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.UnitPrice
/// FROM {{schema}}.ShopProducts AS p
/// WHERE p.IsDiscontinued = 0
/// ORDER BY p.UnitPrice DESC
///
/// TOP (n) PERCENT has no LINQ translation, so the statement is run through FromSqlRaw
/// (see FindUpperHalfByPrice.sql). The statement lists every column of ShopProduct so the
/// entity can be read from the raw rows; the outer ORDER BY restores the ordering of the
/// source select list, because an ORDER BY inside a derived table does not order the
/// result of the surrounding query.
/// </summary>
public static class FindUpperHalfByPrice
{
    private const string Sql = @"SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC";

    public static IQueryable<Row> FindUpperHalfByPrice(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .FromSqlRaw(Sql)
            .OrderByDescending(p => p.UnitPrice)
            .Select(p => new Row
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                UnitPrice = p.UnitPrice
            });
    }

    public sealed class Row
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
    }
}
```

FILE: FindUpperHalfByPrice.sql | SqlQuery

```sql
SELECT TOP (50) PERCENT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
ORDER BY p.UnitPrice DESC
```

FILE: FindRunningQuantities.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity,
///        SUM(ol.Quantity) OVER (PARTITION BY ol.CompanyId, ol.OrderId
///                               ORDER BY ol.LineNumber
///                               ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningQuantity
/// FROM {{schema}}.ShopOrderLines AS ol
///
/// EF Core has no translation for a windowed SUM, so the frame - every line of the same
/// order with a line number up to and including the current one - is computed with a
/// correlated aggregate subquery. (CompanyId, OrderId, LineNumber) is the primary key, so
/// the frame is exactly those rows.
/// </summary>
public static class FindRunningQuantities
{
    public static IQueryable<Row> FindRunningQuantities(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return lines.Select(ol => new Row
        {
            CompanyId = ol.CompanyId,
            OrderId = ol.OrderId,
            LineNumber = ol.LineNumber,
            Quantity = ol.Quantity,
            RunningQuantity = lines
                .Where(x => x.CompanyId == ol.CompanyId
                            && x.OrderId == ol.OrderId
                            && x.LineNumber <= ol.LineNumber)
                .Sum(x => x.Quantity)
        });
    }

    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int Quantity { get; set; }
        public int RunningQuantity { get; set; }
    }
}
```

FILE: FindPreviousOrderDates.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt,
///        LAG(o.PlacedAt) OVER (PARTITION BY o.CustomerId ORDER BY o.PlacedAt) AS PreviousPlacedAt
/// FROM {{schema}}.ShopOrders AS o
///
/// EF Core has no translation for LAG, so the previous value is the greatest PlacedAt of
/// the earlier orders of the same customer; the subquery yields NULL for the first order
/// of a customer, as LAG does. The selector is cast to DateTime? so that "no earlier order"
/// reads as NULL rather than as the default value.
/// </summary>
public static class FindPreviousOrderDates
{
    public static IQueryable<Row> FindPreviousOrderDates(DbContext ctx)
    {
        var orders = ctx.Set<ShopOrder>();

        return orders.Select(o => new Row
        {
            CompanyId = o.CompanyId,
            OrderId = o.OrderId,
            CustomerId = o.CustomerId,
            PlacedAt = o.PlacedAt,
            PreviousPlacedAt = orders
                .Where(x => x.CustomerId == o.CustomerId && x.PlacedAt < o.PlacedAt)
                .Max(x => (DateTime?)x.PlacedAt)
        });
    }

    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime PlacedAt { get; set; }
        public DateTime? PreviousPlacedAt { get; set; }
    }
}
```

FILE: FindPriceQuartiles.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT p.ProductId, p.UnitPrice,
///        NTILE(4) OVER (ORDER BY p.UnitPrice, p.ProductId) AS Quartile
/// FROM {{schema}}.ShopProducts AS p
///
/// EF Core has no translation for NTILE. The bucket of a row is
/// floor((position - 1) * 4 / total) + 1, where position is the row's 1-based place in the
/// ordering (UnitPrice, ProductId) - a total ordering, ProductId being the primary key - and
/// total is the number of products. Both counts use COUNT_BIG, because NTILE returns bigint,
/// so the whole expression is computed in 64-bit integers.
/// </summary>
public static class FindPriceQuartiles
{
    public static IQueryable<Row> FindPriceQuartiles(DbContext ctx)
    {
        var products = ctx.Set<ShopProduct>();

        return products.Select(p => new Row
        {
            ProductId = p.ProductId,
            UnitPrice = p.UnitPrice,
            Quartile = (products
                            .Where(x => x.UnitPrice < p.UnitPrice
                                        || (x.UnitPrice == p.UnitPrice && x.ProductId <= p.ProductId))
                            .LongCount() - 1L) * 4L / products.LongCount() + 1L
        });
    }

    public sealed class Row
    {
        public int ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public long Quartile { get; set; }
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT c.CustomerId, CONCAT_WS(N' - ', c.Name, c.Notes) AS Label
/// FROM {{schema}}.ShopCustomers AS c
///
/// CONCAT_WS skips NULL arguments. Name is NOT NULL, so the only case to handle is a NULL
/// Notes, for which the separator must be omitted as well.
/// </summary>
public static class FindCustomerLabels
{
    public static IQueryable<Row> FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new Row
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null ? c.Name : c.Name + " - " + c.Notes
            });
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }
        public string Label { get; set; } = null!;
    }
}
```

FILE: FindLatestOrderPerCompany.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT pv.CustomerId, pv.[1] AS LatestInCompany1, pv.[2] AS LatestInCompany2
/// FROM (SELECT o.CustomerId, o.CompanyId, o.PlacedAt
///       FROM {{schema}}.ShopOrders AS o) AS src
/// PIVOT (MAX(src.PlacedAt) FOR src.CompanyId IN ([1], [2])) AS pv
///
/// EF Core has no translation for PIVOT. One row is produced per CustomerId occurring in
/// ShopOrders, and each of the two pivoted columns is the greatest PlacedAt of that
/// customer's orders in the given company, NULL when the customer has none there.
/// </summary>
public static class FindLatestOrderPerCompany
{
    public static IQueryable<Row> FindLatestOrderPerCompany(DbContext ctx)
    {
        var orders = ctx.Set<ShopOrder>();
        var customerIds = orders.Select(o => o.CustomerId).Distinct();

        return customerIds.Select(customerId => new Row
        {
            CustomerId = customerId,
            LatestInCompany1 = orders
                .Where(o => o.CustomerId == customerId && o.CompanyId == 1)
                .Max(o => (DateTime?)o.PlacedAt),
            LatestInCompany2 = orders
                .Where(o => o.CustomerId == customerId && o.CompanyId == 2)
                .Max(o => (DateTime?)o.PlacedAt)
        });
    }

    public sealed class Row
    {
        public int CustomerId { get; set; }
        public DateTime? LatestInCompany1 { get; set; }
        public DateTime? LatestInCompany2 { get; set; }
    }
}
```

FILE: FindMonthEnds.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT o.CompanyId, o.OrderId, EOMONTH(o.PlacedAt) AS MonthEnd
/// FROM {{schema}}.ShopOrders AS o
///
/// EF Core has no mapping for EOMONTH, so the last day of the month is built with
/// DATEFROMPARTS from the year and month of PlacedAt and the number of days in that month
/// (leap years included). EOMONTH returns midnight of that day, which is what
/// DATEFROMPARTS yields as well.
/// </summary>
public static class FindMonthEnds
{
    public static IQueryable<Row> FindMonthEnds(DbContext ctx)
    {
        var orders = ctx.Set<ShopOrder>();

        return orders.Select(o => new Row
        {
            CompanyId = o.CompanyId,
            OrderId = o.OrderId,
            MonthEnd = EF.Functions.DateFromParts(
                o.PlacedAt.Year,
                o.PlacedAt.Month,
                o.PlacedAt.Month == 2
                    ? (o.PlacedAt.Year % 4 == 0 && (o.PlacedAt.Year % 100 != 0 || o.PlacedAt.Year % 400 == 0) ? 29 : 28)
                    : (o.PlacedAt.Month == 4 || o.PlacedAt.Month == 6 || o.PlacedAt.Month == 9 || o.PlacedAt.Month == 11 ? 30 : 31))
        });
    }

    public sealed class Row
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public DateTime MonthEnd { get; set; }
    }
}
```

FILE: FindOrdersOfCustomer.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
/// FROM {{schema}}.ShopOrders AS o
/// WHERE o.CustomerId = @customerId
///
/// The select list is the whole entity, so the rows are read into ShopOrder.
/// </summary>
public static class FindOrdersOfCustomer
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
  "model": "Qwen (Qwen series, Alibaba Group); the interface did not report a more specific version string than the family name.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema is written into every table mapping as [Table(\"{{schema}}.ShopOrders\")] (and into the raw SQL). The BCL [Table] attribute carries a single name and no fluent ToTable(name, schema) may be used, so the assumption is that Entity Framework Core resolves a dotted table name as schema plus table. If it does not, no attribute-only mapping of a non-default schema exists and the queries would have to name the tables in SQL text only.",
    "Composite keys use [PrimaryKey(...)] of Microsoft.EntityFrameworkCore, as the task statement specifies.",
    "Precision and scale are expressed with [Column(TypeName = \"decimal(18,4)\")] and [Column(TypeName = \"datetime2(3)\")] instead of [Precision], because the store types are identical and this avoids depending on which namespace the [Precision] attribute lives in. Sku is mapped as varchar(32) with [Column(TypeName = \"varchar(32)\")] plus [MaxLength(32)].",
    "No navigation properties are declared, so the foreign keys of the database are not modelled as relationships; they do not influence any of the translated queries and cannot be configured without the fluent API.",
    "EF Core 10 has no LINQ translation for ROLLUP, LAG, NTILE, SUM OVER, PIVOT, EOMONTH or TOP (n) PERCENT, so those constructs are reproduced: ROLLUP as the union of its three grouping levels, LAG/PIVOT as correlated MAX subqueries over a nullable selector, the running sum as a correlated SUM subquery, NTILE as floor((position-1)*4/total)+1 with COUNT_BIG, EOMONTH as DATEFROMPARTS with a computed days-in-month, and TOP (50) PERCENT as raw SQL through FromSqlRaw.",
    "FindPreviousOrderDates assumes no two orders of the same customer share a PlacedAt value: with ties LAG's result depends on the engine's tie-breaking and no LINQ expression can reproduce it. With distinct values, the greatest strictly earlier PlacedAt is exactly LAG's value.",
    "FindPriceQuartiles assumes the NTILE ordering (UnitPrice, ProductId) is a total order, which the primary key on ProductId guarantees; the bucket is then position-based and no tie-breaking ambiguity arises. Quartile is typed long because NTILE returns bigint in T-SQL; RunningQuantity is typed int because SUM(int) returns int.",
    "FindOrderCountsWithSubtotals: the grand-total row is produced by Take(1) over ShopOrders with a COUNT(*) subquery, because LINQ cannot emit a row from an empty grouping set. This assumes ShopOrders is not empty (SQL Server's ROLLUP would still return (NULL, NULL, 0) for an empty table). The three levels are combined with Union; no row of one level can equal a row of another (the NULL pattern differs), so the DISTINCT of UNION does not alter the result set.",
    "FindUpperHalfByPrice: TOP (50) PERCENT cannot be expressed in LINQ (Take requires a constant), so the statement is run as SQL. The SQL text lists all five columns of ShopProduct so the entity can be materialised from the raw rows; the outer projection returns only the three source columns. An outer ORDER BY UnitPrice DESC is added because an ORDER BY inside a derived table does not order the surrounding query. It is assumed that UnitPrice values in the upper half are distinct, so the unspecified tie-breaking of TOP (n) PERCENT and the row order are reproducible.",
    "EF.Functions.DateFromParts is assumed to return DateTime (matching EOMONTH's midnight datetime value); the returned date is midnight of the last day of the month, equal in value to EOMONTH's datetime result.",
    "Max(x => (DateTime?)column) is assumed to translate to MAX(column) whose empty result reads as NULL; the cast to the nullable type is what makes 'no earlier order' / 'no order in that company' come back as NULL instead of the default value.",
    "EF.Functions.Collate with the literal \"Latin1_General_CS_AS\" applied to ProductName before EF.Functions.Like reproduces the case-sensitive LIKE of the source statement.",
    "Projection rows are nested public classes inside each query class, with member names equal to the source select-list column names, so that the caller does not register them as entity types and so that SQL NULLs surface as null on int?/DateTime? members.",
    "FindOrdersOfCustomer returns IQueryable<ShopOrder> and takes customerId as an Int32, matching @customerId; FindProductsMatching takes pattern as a string, matching @pattern."
  ]
}
```