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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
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

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? Parent { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindDepartmentParentsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        // The implicit join of HQL is an inner join: departments without a parent are left out.
        return ctx.Set<ShopDepartment>()
            .Join(ctx.Set<ShopDepartment>(),
                d => d.ParentDepartmentId,
                p => (int?)p.DepartmentId,
                (d, p) => new { DepartmentId = d.DepartmentId, ParentName = p.Name });
    }
}
```

FILE: FindAverageByProductQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        // AVG over an INT column is an integer in T-SQL (truncated); NHibernate hands it out as a double.
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = (double)(int)g.Average(x => x.Quantity)
            });
    }
}
```

FILE: FindBulkQuantitiesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        // SUM over no rows is NULL in SQL, while EF Core turns it into 0: the NULL is kept explicitly.
        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = lines.Any(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    ? (long?)lines
                        .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                        .Sum(ol => (long)ol.Quantity)
                    : null
            });
    }
}
```

FILE: FindBusyProductsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        // AVG over an INT column is an integer in T-SQL (truncated), so the comparison is one of integers.
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => (int)g.Average(x => x.Quantity) > 5)
            .Select(g => new { ProductId = g.Key });
    }
}
```

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        // NHibernate renders concat with the operator +, so a NULL in Notes makes the whole label NULL.
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
            });
    }
}
```

FILE: FindDepartmentsNotUnderToolsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        // The implicit join of HQL is an inner join: departments without a parent are left out.
        return ctx.Set<ShopDepartment>()
            .Join(ctx.Set<ShopDepartment>(),
                d => d.ParentDepartmentId,
                p => (int?)p.DepartmentId,
                (d, p) => new { d, p })
            .Where(x => x.p.Name != "Tools")
            .Select(x => new { DepartmentId = x.d.DepartmentId, Name = x.d.Name });
    }
}
```

FILE: FindLinesAtOrAboveAverageQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        // AVG over an INT column is an integer in T-SQL (truncated), so the comparison is one of integers.
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= (int)lines.Average(x => x.Quantity))
            .Select(ol => new { LineNumber = ol.LineNumber, Quantity = ol.Quantity });
    }
}
```

FILE: FindParentSumByNameQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        // SUM over nothing but NULLs is NULL in SQL, while EF Core turns it into 0: the NULL is kept explicitly.
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(x => x.ParentDepartmentId != null) == 0
                    ? null
                    : g.Sum(x => (long?)x.ParentDepartmentId)
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) supplied the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied a description of the local environment (working directory, operating system, shell, date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions (handling of time estimates and of downloaded files); they had no effect on the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of NHibernate 5.7.0 and of EF Core 10 is stated from knowledge.",
    "The source application uses an NHibernate dialect for SQL Server (MsSql2012Dialect or a relative) with its default function registrations.",
    "The implicit join d.Parent.Name in HQL is an inner join in both the select and the where clause, so departments without a parent are not returned. An explicit Join is used because the optional navigation would give a LEFT JOIN in EF Core.",
    "HQL avg over an Int32 property is rendered as avg(column) without a cast, so SQL Server truncates the average to an integer. EF Core averages as float, so the result is cast to int, which truncates toward zero in the same way. In FindAverageByProduct the value is then converted to double, the type NHibernate returns for avg.",
    "HQL sum over an Int32 property is returned by NHibernate as Int64, so BulkQuantity and ParentSum are of type long?. They are null where SQL SUM is NULL (no rows, or only NULL values), instead of the 0 EF Core would return.",
    "The sums are computed as bigint; a sum beyond the range of int, which would raise an overflow error in the source query, returns a value here.",
    "HQL concat is rendered with the + operator on SQL Server, so Label is null when Notes is null.",
    "None of the source queries has an order by, so the order of the rows is undefined in both versions and none was added.",
    "The query classes are named after the .hql files with the suffix Query, and the methods carry the names of the .hql files.",
    "The virtual modifiers, [Serializable] and the Equals/GetHashCode overrides of the composite-key classes were dropped, as in the worked example: EF Core tracks identity by the mapped key and needs none of them.",
    "ParentDepartmentId is the foreign key property of the navigation Parent. In NHibernate the column is written through Parent only (insert=false, update=false on the property); in EF Core both are writable and kept in step by change tracking. No query is affected.",
    "Column lengths and types (MaxLength, varchar(32), decimal(18,4), datetime2(3)) were taken from the given table definitions."
  ]
}
```