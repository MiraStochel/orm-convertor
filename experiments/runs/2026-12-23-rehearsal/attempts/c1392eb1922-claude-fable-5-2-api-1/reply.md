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
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Serializable]
[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public virtual string Description { get; set; } = null!;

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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    [Column("AllocationId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public virtual int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public virtual ShopDepartment? Parent { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public virtual int LinkId { get; set; }

    [Column("FromProductId")]
    public virtual int FromProductId { get; set; }

    [Column("ToProductId")]
    public virtual int ToProductId { get; set; }
}
```

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        // HQL "d.Parent.Name" is an implicit INNER join: departments without a parent are not returned.
        return from d in departments
               join p in departments on d.ParentDepartmentId equals (int?)p.DepartmentId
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
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        // NHibernate emits avg(Quantity) over the INT column without a cast: SQL Server computes an
        // integer average (SUM / COUNT, truncated towards zero) and NHibernate reads it as a Double.
        // Queryable.Average would emit AVG(CAST(Quantity AS float)) and keep the fraction.
        return lines
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = (double)(g.Sum(ol => ol.Quantity) / g.Count())
            });
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        IQueryable<ShopProduct> products = ctx.Set<ShopProduct>();
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        // The HQL scalar subquery yields NULL when no line matches; EF Core's Sum would yield 0
        // (COALESCE), so the empty case is mapped to null explicitly. HQL sum(Int32) is typed Int64.
        return products.Select(p => new
        {
            ProductId = p.ProductId,
            BulkQuantity = lines.Any(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                ? (long?)lines
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    .Sum(ol => ol.Quantity)
                : null
        });
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        // avg(Quantity) of the source is SQL Server's integer average (SUM / COUNT, truncated towards zero).
        return lines
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Sum(ol => ol.Quantity) / g.Count() > 5)
            .Select(g => new
            {
                ProductId = g.Key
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
        IQueryable<ShopCustomer> customers = ctx.Set<ShopCustomer>();

        // NHibernate's SQL Server dialects render concat(...) with the + operator, so a NULL in Notes
        // makes the whole label NULL (CONCAT_NULL_YIELDS_NULL is on). Name is NOT NULL.
        return customers.Select(c => new
        {
            CustomerId = c.CustomerId,
            Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
        });
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        // HQL "d.Parent.Name" is an implicit INNER join: departments without a parent are not returned.
        return from d in departments
               join p in departments on d.ParentDepartmentId equals (int?)p.DepartmentId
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
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        // The source compares Quantity with SQL Server's integer average (truncated towards zero).
        // Truncating the float average gives the same integer and stays NULL (no row, no error) on an empty table.
        return lines
            .Where(ol => ol.Quantity >= Math.Truncate(lines.Average(x => x.Quantity)))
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
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        // SQL SUM over a group whose values are all NULL is NULL; EF Core's Sum would return 0 (COALESCE).
        // HQL sum(Int32) is typed Int64.
        return departments
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(d => d.ParentDepartmentId != null) == 0
                    ? null
                    : (long?)g.Sum(d => d.ParentDepartmentId)
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.7 and EF Core 10 behaviour.",
    "Each query sits in a static class named <QueryName>Query with one method named <QueryName>, because C# does not allow a method to carry the name of its enclosing class.",
    "All queries return the non-generic IQueryable over an anonymous type whose members carry the aliases of the HQL select list.",
    "NHibernate renders HQL avg(ol.Quantity) as avg(column) without a cast, so SQL Server computes an integer average (truncated towards zero); in the select list NHibernate reads it as Double. FindAverageByProduct and FindBusyProducts reproduce this as integer SUM / COUNT (cast to double in the projection). FindLinesAtOrAboveAverage truncates the float average instead, to avoid a possible division by zero on an empty table.",
    "HQL sum over an Int32 property is typed Int64 in NHibernate, so BulkQuantity and ParentSum are long?. They are null, not 0, when the subquery has no rows or the group has only NULL values.",
    "The implicit joins d.Parent.Name in FindDepartmentParents and FindDepartmentsNotUnderTools are inner joins in NHibernate, so departments without a parent are excluded; they are written as explicit inner joins.",
    "NHibernate's SQL Server dialects render concat(...) with the + operator, so Label is NULL when Notes is NULL; the translation returns null explicitly in that case.",
    "The caller's NHibernate session uses one of the standard MsSql dialects (for example MsSql2012Dialect) without custom function registrations.",
    "Rows are compared without regard to order, since no source query has an order by.",
    "ShopDepartment.Parent is kept as a navigation with [ForeignKey(nameof(ParentDepartmentId))]; EF Core conventions make it a one-to-many self reference without an inverse navigation. No other relationship is mapped, as the source maps none.",
    "Keys with generator 'assigned' and composite keys are marked DatabaseGeneratedOption.None; ShopCustomer.CustomerId is marked Identity.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; the virtual modifiers, [Serializable] and the Equals/GetHashCode overrides of the source classes are kept, although EF Core does not need them."
  ]
}
```