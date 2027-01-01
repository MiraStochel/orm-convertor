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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("AllocationId")]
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
    [Unicode(false)]
    [Column("Sku")]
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    // The implicit join of HQL is an inner join: a department without a parent is no row.
    public static IQueryable FindDepartmentParents(DbContext ctx) =>
        from d in ctx.Set<ShopDepartment>()
        join p in ctx.Set<ShopDepartment>() on d.ParentDepartmentId equals (int?)p.DepartmentId
        select new { d.DepartmentId, ParentName = p.Name };
}
```

FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    // AVG over an int column truncates in T-SQL; integer division keeps that.
    public static IQueryable FindAverageByProduct(DbContext ctx) =>
        from ol in ctx.Set<ShopOrderLine>()
        group ol by ol.ProductId into g
        select new { ProductId = g.Key, AverageQuantity = (double)(g.Sum(x => x.Quantity) / g.Count()) };
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    // The grouped subquery has no row, and so yields null, where no line matches.
    public static IQueryable FindBulkQuantities(DbContext ctx) =>
        from p in ctx.Set<ShopProduct>()
        select new
        {
            p.ProductId,
            BulkQuantity = ctx.Set<ShopOrderLine>()
                .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                .GroupBy(ol => ol.ProductId)
                .Select(g => (long?)g.Sum(x => x.Quantity))
                .FirstOrDefault()
        };
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    // AVG over an int column truncates in T-SQL; integer division keeps that.
    public static IQueryable FindBusyProducts(DbContext ctx) =>
        from ol in ctx.Set<ShopOrderLine>()
        group ol by ol.ProductId into g
        where g.Sum(x => x.Quantity) / g.Count() > 5
        select new { ProductId = g.Key };
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    // NHibernate renders concat with the + operator, so null Notes make the label null.
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        from c in ctx.Set<ShopCustomer>()
        select new
        {
            c.CustomerId,
            Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
        };
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    // The implicit join of HQL is an inner join: a department without a parent is no row.
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx) =>
        from d in ctx.Set<ShopDepartment>()
        join p in ctx.Set<ShopDepartment>() on d.ParentDepartmentId equals (int?)p.DepartmentId
        where p.Name != "Tools"
        select new { d.DepartmentId, d.Name };
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    // AVG over an int column truncates in T-SQL; integer division keeps that.
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx) =>
        from ol in ctx.Set<ShopOrderLine>()
        where ol.Quantity >= ctx.Set<ShopOrderLine>()
            .GroupBy(x => 1)
            .Select(g => g.Sum(x => x.Quantity) / g.Count())
            .FirstOrDefault()
        select new { ol.LineNumber, ol.Quantity };
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    // SUM over nulls alone is null in SQL, while Sum of EF Core yields 0.
    public static IQueryable FindParentSumByName(DbContext ctx) =>
        from d in ctx.Set<ShopDepartment>()
        group d by d.Name into g
        select new
        {
            Name = g.Key,
            ParentSum = g.Max(x => x.ParentDepartmentId) == null
                ? null
                : (long?)g.Sum(x => x.ParentDepartmentId)
        };
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction of the interface about how to state time estimates and how to issue tool calls; it had no influence on the translation"
  ],
  "assumptions": [
    "The implicit join d.Parent.Name of HQL is an inner join, so departments without a parent are left out of FindDepartmentParents and FindDepartmentsNotUnderTools.",
    "NHibernate passes avg over an int column to SQL Server as AVG(int), which truncates, and returns the value as a double; the translation uses the integer division of sum by count, and converts to double where the average is selected.",
    "NHibernate sums int columns to a 64-bit integer, so BulkQuantity and ParentSum are long?; both stay null where there is no non-null value to sum.",
    "NHibernate renders concat for SQL Server with the + operator, so the label of a customer without Notes is null.",
    "Maximum lengths and column types that the NHibernate mapping does not state were taken from the table definitions.",
    "The foreign keys that the NHibernate mapping does not map as associations were not added as navigations."
  ]
}
```