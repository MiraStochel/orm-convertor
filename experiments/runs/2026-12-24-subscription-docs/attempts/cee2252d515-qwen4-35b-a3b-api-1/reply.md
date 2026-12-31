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
[Serializable]
public class ShopOrder
{
    [PrimaryKey]
    public int CompanyId { get; set; }

    [PrimaryKey]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Precision(3)]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[Serializable]
public class ShopOrderLine
{
    [PrimaryKey]
    public int CompanyId { get; set; }

    [PrimaryKey]
    public int OrderId { get; set; }

    [PrimaryKey]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[Serializable]
public class ShopOrderLineAllocation
{
    [PrimaryKey]
    public int CompanyId { get; set; }

    [PrimaryKey]
    public int OrderId { get; set; }

    [PrimaryKey]
    public int LineNumber { get; set; }

    [PrimaryKey]
    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLineAllocation other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Precision(18, 4)]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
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
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParents
{
    // HQL: select d.DepartmentId as DepartmentId, d.Parent.Name as ParentName from ShopDepartment d
    // The implicit HQL join through the to-one association is an inner join, so departments
    // without a parent are not returned.
    public static IQueryable FindDepartmentParents(DbContext ctx)
        => ctx.Set<ShopDepartment>()
            .Where(d => d.Parent != null)
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                ParentName = d.Parent!.Name
            });
}
```

FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProduct
{
    // HQL: select ol.ProductId as ProductId, avg(ol.Quantity) as AverageQuantity
    //      from ShopOrderLine ol group by ol.ProductId
    // On SQL Server AVG over an INT column is evaluated as an integer (truncated), which is what
    // Hibernate's avg() returns as a Double. SUM/COUNT with integer division reproduces it, and the
    // result is widened to double as Hibernate does.
    public static IQueryable FindAverageByProduct(DbContext ctx)
        => ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = (double)(g.Sum(x => x.Quantity) / g.Count())
            });
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantities
{
    // HQL: select p.ProductId as ProductId,
    //             (select sum(ol.Quantity) from ShopOrderLine ol
    //              where ol.ProductId = p.ProductId and ol.Quantity > 10) as BulkQuantity
    //      from ShopProduct p
    // sum() over an integral argument yields a (nullable) Long in Hibernate, and is NULL when no
    // line matches, so the selector is cast to long?.
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        var bulkLines = ctx.Set<ShopOrderLine>().Where(ol => ol.Quantity > 10);

        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = bulkLines
                    .Where(ol => ol.ProductId == p.ProductId)
                    .Sum(ol => (long?)ol.Quantity)
            });
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProducts
{
    // HQL: select ol.ProductId as ProductId from ShopOrderLine ol
    //      group by ol.ProductId having avg(ol.Quantity) > 5
    // The HAVING compares the truncated (integer) AVG with 5, as SQL Server evaluates it for
    // Hibernate's avg(ol.Quantity).
    public static IQueryable FindBusyProducts(DbContext ctx)
        => ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = g.Sum(x => x.Quantity) / g.Count()
            })
            .Where(g => g.AverageQuantity > 5)
            .Select(g => new
            {
                ProductId = g.ProductId
            });
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabels
{
    // HQL: select c.CustomerId as CustomerId, concat(c.Name, ' (', c.Notes, ')') as Label
    //      from ShopCustomer c
    // SQL Server's CONCAT treats NULL as an empty string; the only nullable argument is Notes.
    public static IQueryable FindCustomerLabels(DbContext ctx)
        => ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + (c.Notes ?? "") + ")"
            });
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderTools
{
    // HQL: select d.DepartmentId as DepartmentId, d.Name as Name from ShopDepartment d
    //      where d.Parent.Name <> 'Tools'
    // The implicit HQL join is an inner join: departments without a parent are not returned. With
    // the left join EF generates, the three-valued comparison drops exactly those rows.
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
        => ctx.Set<ShopDepartment>()
            .Where(d => d.Parent!.Name != "Tools")
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name
            });
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverage
{
    // HQL: select ol.LineNumber as LineNumber, ol.Quantity as Quantity from ShopOrderLine ol
    //      where ol.Quantity >= (select avg(x.Quantity) from ShopOrderLine x)
    // SQL Server evaluates AVG over an INT column as an integer, so the subquery is the integer
    // quotient SUM/COUNT, compared as integers just as Hibernate's SQL does.
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();
        var averageQuantity = lines.Sum(x => x.Quantity) / lines.Count();

        return lines
            .Where(ol => ol.Quantity >= averageQuantity)
            .Select(ol => new
            {
                LineNumber = ol.LineNumber,
                Quantity = ol.Quantity
            });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByName
{
    // HQL: select d.Name as Name, sum(d.ParentDepartmentId) as ParentSum
    //      from ShopDepartment d group by d.Name
    // sum() over an integral argument yields a (nullable) Long in Hibernate; SUM ignores the NULL
    // parent ids, exactly as Hibernate's SQL does.
    public static IQueryable FindParentSumByName(DbContext ctx)
        => ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(x => (long?)x.ParentDepartmentId)
            });
}
```

REPORT:

```json
{
  "model": "claude-opus-4-6-20260121",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Composite keys are annotated with [PrimaryKey] of Microsoft.EntityFrameworkCore, as the task's rules require (it is assumed to exist in EF Core 10.0.10). Single-column keys use [Key] from System.ComponentModel.DataAnnotations.",
    "HQL implicit joins through a to-one association are taken to be inner joins (standard Hibernate/NHibernate behaviour). FindDepartmentParents therefore filters out departments whose ParentDepartmentId is NULL; FindDepartmentsNotUnderTools relies on SQL three-valued logic to drop the same rows.",
    "SQL Server evaluates AVG over an INT column as an integer (truncated), and that is what Hibernate's avg() over an integer property returns as a Double. The averages are therefore written as SUM/COUNT with integer division, cast to double, so FindAverageByProduct, FindBusyProducts and FindLinesAtOrAboveAverage reproduce the truncated numeric values Hibernate's SQL produces.",
    "Hibernate's sum() over an integral argument is taken to widen to Long, so BulkQuantity and ParentSum are projected as long?. BulkQuantity is nullable because SQL SUM over no rows is NULL, matching Hibernate.",
    "HQL concat(...) on SQL Server becomes SQL Server CONCAT, which treats NULL as an empty string; only Notes is nullable, so it is coalesced to '' before the '+' concatenation.",
    "Projection queries return the non-generic IQueryable, as the task's rules state; each element is an anonymous type whose members are named exactly after the source query's select-list aliases.",
    "Column facets are set from the HBM types so the model matches the existing tables: decimal(18,4) via [Precision(18,4)], datetime2(3) via [Precision(3)], varchar(32) for Sku (AnsiString) via [Column(TypeName)], and nvarchar sizes via [MaxLength]. These facets do not change the rows read.",
    "The Equals/GetHashCode overrides and [Serializable] of the input are kept; the 'virtual' modifiers were dropped because no lazy-loading proxies are configured, so they have no effect on EF Core.",
    "[ForeignKey(nameof(ParentDepartmentId))] is put on ShopDepartment.Parent to pin the self-referencing foreign key to the existing column; if EF Core ignored it, the naming convention resolves the same column, so the query is unaffected either way.",
    "Relationships that EF Core's conventions may infer from foreign-key-named scalar properties (e.g. ShopOrderLine.ProductId, ShopOrder.CustomerId, ShopProductLink.From/ToProductId) add no joins to these queries and do not change the returned rows.",
    "FindLinesAtOrAboveAverage's subquery would raise a divide-by-zero if ShopOrderLines were empty; with rows present it behaves like SQL Server's AVG over an INT column.",
    "FindLinesAtOrAboveAverage returns the whole entity sequence filtered and projected by LINQ; no AsNoTracking, filtering or ordering was added, since none of the source queries has one."
  ]
}
```