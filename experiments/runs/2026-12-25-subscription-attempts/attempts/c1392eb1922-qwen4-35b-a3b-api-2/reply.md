FILE: Shop.cs | CSharpEntity

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public virtual int CustomerId { get; set; }

    [Required]
    [Column("Name")]
    [StringLength(100)]
    public virtual string Name { get; set; }

    [Column("Notes")]
    [StringLength(400)]
    public virtual string? Notes { get; set; }
}

[Serializable]
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Key]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Required]
    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Column("PlacedAt")]
    public virtual DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public virtual bool IsCancelled { get; set; }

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

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

[Serializable]
[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Key]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Key]
    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Required]
    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [Column("Description")]
    [StringLength(200)]
    public virtual string Description { get; set; }

    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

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

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

[Serializable]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Key]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Key]
    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Key]
    [Column("AllocationId")]
    public virtual int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public virtual int AllocatedQuantity { get; set; }

    [Column("Notes")]
    [StringLength(400)]
    public virtual string? Notes { get; set; }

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

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber)
            && Equals(AllocationId, other.AllocationId);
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
    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    [StringLength(100)]
    public virtual string ProductName { get; set; }

    [Required]
    [Column("Sku")]
    [StringLength(32)]
    public virtual string Sku { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public virtual ShopDepartment? Parent { get; set; }

    [Required]
    [Column("Name")]
    [StringLength(100)]
    public virtual string Name { get; set; }
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    public virtual int LinkId { get; set; }

    [Required]
    [Column("FromProductId")]
    public virtual int FromProductId { get; set; }

    [Required]
    [Column("ToProductId")]
    public virtual int ToProductId { get; set; }
}
```

FILE: FindDepartmentParents.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParents
{
    // select d.DepartmentId, d.Parent.Name from ShopDepartment d
    // HQL resolves the d.Parent path with an inner join, so departments without a
    // parent are not part of the result: an explicit inner self-join is used.
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return
            from d in ctx.Set<ShopDepartment>()
            join p in ctx.Set<ShopDepartment>()
                on d.ParentDepartmentId equals p.DepartmentId
            select new
            {
                DepartmentId = d.DepartmentId,
                ParentName = p.Name
            };
    }
}
```

FILE: FindAverageByProduct.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProduct
{
    // select ol.ProductId, avg(ol.Quantity) from ShopOrderLine ol group by ol.ProductId
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return lines
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                // SQL Server's AVG over an INT column truncates to INT; the cast is
                // outside the aggregate so the value is that truncated result, typed
                // as the Double the Hibernate family reports for avg().
                AverageQuantity = (double)g.Average(x => x.Quantity)
            });
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantities
{
    // select p.ProductId,
    //        (select sum(ol.Quantity) from ShopOrderLine ol
    //          where ol.ProductId = p.ProductId and ol.Quantity > 10)
    // from ShopProduct p
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        var products = ctx.Set<ShopProduct>();
        var lines = ctx.Set<ShopOrderLine>();

        return products.Select(p => new
        {
            ProductId = p.ProductId,
            // sum() of an integer is reported as Int64 by the Hibernate family and is
            // NULL when the correlated sub-query has no rows.
            BulkQuantity = lines
                .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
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
    // select ol.ProductId from ShopOrderLine ol
    // group by ol.ProductId having avg(ol.Quantity) > 5
    // A single-item HQL select list yields the scalar value, not a row object.
    public static IQueryable<int> FindBusyProducts(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Average(x => x.Quantity) > 5)
            .Select(g => g.Key);
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabels
{
    // select c.CustomerId, concat(c.Name, ' (', c.Notes, ')') from ShopCustomer c
    // The HQL concat() is passed through to SQL Server's CONCAT(), which reads a NULL
    // argument as the empty string; the same rows are produced with the T-SQL + operator
    // once the nullable argument is coalesced to ''.
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>().Select(c => new
        {
            CustomerId = c.CustomerId,
            Label = c.Name + " (" + (c.Notes ?? "") + ")"
        });
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderTools
{
    // select d.DepartmentId, d.Name from ShopDepartment d where d.Parent.Name <> 'Tools'
    // HQL resolves the d.Parent path with an inner join, so departments without a
    // parent are not part of the result.
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return
            from d in ctx.Set<ShopDepartment>()
            join p in ctx.Set<ShopDepartment>()
                on d.ParentDepartmentId equals p.DepartmentId
            where p.Name != "Tools"
            select new
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name
            };
    }
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverage
{
    // select ol.LineNumber, ol.Quantity from ShopOrderLine ol
    // where ol.Quantity >= (select avg(x.Quantity) from ShopOrderLine x)
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return lines
            .Where(ol => ol.Quantity >= lines.Average(x => x.Quantity))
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
    // select d.Name, sum(d.ParentDepartmentId) from ShopDepartment d group by d.Name
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                // sum() of an integer is reported as Int64 by the Hibernate family and is
                // NULL when every value of the group is NULL.
                ParentSum = g.Sum(x => (long?)x.ParentDepartmentId)
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); no exact version string was supplied in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Composite keys are declared by repeating [System.ComponentModel.DataAnnotations.KeyAttribute] on each key property, the documented attribute-only way of doing it in EF Core; I did not use a [PrimaryKey] attribute because I could not confirm from this message alone that Microsoft.EntityFrameworkCore exports one, and a wrong attribute name would not compile.",
    "Every table carries [Table(\"...\", Schema = \"{{schema}}\")] with the placeholder written literally, and every column carries its own [Column(\"...\")] name from the DDL/HBM.",
    "The HBM file was the authority for mapping details; the C# Shop.cs only supplied property names and types. Property names, class names, the virtual modifiers, [Serializable] and the Equals/GetHashCode overrides are kept as written. Non-nullable string properties are declared exactly as in the input, which yields CS8618 warnings under nullable reference types but no errors and no mapping change.",
    "ShopDepartment.Parent is mapped as an optional self-reference whose foreign key property is the existing scalar ParentDepartmentId ([ForeignKey(nameof(ParentDepartmentId))]), reproducing the many-to-one that shares the column with the insert=false/update=false property. No other navigation exists in the input, so no other relationship is declared even though the DDL has foreign keys (ShopOrders.CustomerId, ShopOrderLines, ShopProductLinks).",
    "HQL resolves the path d.Parent.Name with an inner join, so FindDepartmentParents and FindDepartmentsNotUnderTools are written as explicit inner self-joins; for the WHERE query a left join would have given the same rows (NULL <> 'Tools' is unknown), but the explicit join removes the doubt.",
    "avg() over an INT column: SQL Server computes integer division, so the EF queries keep the plain AVG([Quantity]) (no cast pushed inside the aggregate). The CLR type of the projected AverageQuantity is double, because the Hibernate family reports avg() of an integer as Double; the cast is applied outside the aggregate so the value stays the truncated SQL result (1, not 1.5). FindLinesAtOrAboveAverage only compares, so no type question arises there.",
    "sum() over an INT column is projected as long? (Int64), following the Hibernate convention that sum of an Integer is a Long, and stays nullable so that groups/sub-queries without rows yield NULL as SQL and NHibernate do.",
    "HQL concat(c.Name, ' (', c.Notes, ')') is assumed to be passed through by NHibernate to SQL Server's CONCAT() function, where a NULL argument is read as the empty string. Since the T-SQL + operator propagates NULL, the translation writes the label with + while coalescing the nullable Notes to '' , which yields exactly CONCAT's rows whatever operator EF Core emits for the concatenation. If NHibernate instead emitted a + concatenation, customers with NULL Notes would have to come back with a NULL label instead.",
    "FindBusyProducts has a single-item select list; HQL returns the scalar value rather than a row object, so the method returns IQueryable<int>. Every other query returns IQueryable of an anonymous type whose members carry the HQL aliases (DepartmentId, ParentName, ProductId, AverageQuantity, BulkQuantity, CustomerId, Label, Name, LineNumber, Quantity, ParentSum); anonymous types cannot appear in a signature, hence the non-generic IQueryable.",
    "No SqlQuery files were needed: every query is expressed in LINQ, so no raw SQL text and no {{schema}} literal appears outside the entity attributes.",
    "Sku (VARCHAR(32)) and the string lengths are annotated with [StringLength] only; no query uses them, so no ANSI/Unicode type mapping was forced.",
    "Each query method builds and returns the query from ctx.Set<TEntity>() without executing it, with no tracking, split-query or other configuration, per the caller's environment."
  ]
}
```