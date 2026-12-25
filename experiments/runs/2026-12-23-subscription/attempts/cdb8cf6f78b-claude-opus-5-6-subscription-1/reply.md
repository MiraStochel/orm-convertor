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
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    public virtual string? Notes { get; set; }
}

[Serializable]
[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public virtual DateTime PlacedAt { get; set; }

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
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

    [MaxLength(400)]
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
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int DepartmentId { get; set; }

    public virtual int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public virtual ShopDepartment? Parent { get; set; }

    [Required]
    [MaxLength(100)]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LinkId { get; set; }

    public virtual int FromProductId { get; set; }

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
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        // The implicit HQL join d.Parent is an inner join: departments without a parent are left out.
        return from d in ctx.Set<ShopDepartment>()
               join p in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId equals (int?)p.DepartmentId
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        // HQL sends avg(int) to SQL Server, which averages in integers; the result is then read as double.
        return from ol in ctx.Set<ShopOrderLine>()
               group ol by ol.ProductId into g
               select new
               {
                   ProductId = g.Key,
                   AverageQuantity = (double)(g.Sum(x => x.Quantity) / g.Count())
               };
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        // SQL's sum over no rows is NULL, while EF Core's Sum yields 0: the empty case is spelled out.
        return from p in ctx.Set<ShopProduct>()
               select new
               {
                   ProductId = p.ProductId,
                   BulkQuantity = lines.Any(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                       ? (long?)lines
                           .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                           .Sum(ol => ol.Quantity)
                       : null
               };
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        // Integer division reproduces SQL Server's avg over an int column.
        return from ol in ctx.Set<ShopOrderLine>()
               group ol by ol.ProductId into g
               where g.Sum(x => x.Quantity) / g.Count() > 5
               select new
               {
                   ProductId = g.Key
               };
    }
}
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
        // NHibernate renders concat with the + operator, so a NULL in Notes makes the whole label NULL.
        return from c in ctx.Set<ShopCustomer>()
               select new
               {
                   CustomerId = c.CustomerId,
                   Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")"
               };
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        // The implicit HQL join d.Parent is an inner join: departments without a parent are left out.
        return from d in ctx.Set<ShopDepartment>()
               join p in ctx.Set<ShopDepartment>()
                   on d.ParentDepartmentId equals (int?)p.DepartmentId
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

        // SQL Server's avg over an int column drops the fraction; EF Core averages as float, so it is truncated here.
        return from ol in ctx.Set<ShopOrderLine>()
               where ol.Quantity >= Math.Truncate(lines.Average(x => x.Quantity))
               select new
               {
                   LineNumber = ol.LineNumber,
                   Quantity = ol.Quantity
               };
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        // SQL's sum over nothing but NULLs is NULL, while EF Core's Sum yields 0: that case is spelled out.
        return from d in ctx.Set<ShopDepartment>()
               group d by d.Name into g
               select new
               {
                   Name = g.Key,
                   ParentSum = g.Count(x => x.ParentDepartmentId != null) == 0
                       ? null
                       : (long?)g.Sum(x => x.ParentDepartmentId)
               };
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
    "A system prompt of the interface (Claude Agent SDK): instructions on time estimates and file handling, the model name, the current date, and the working directory, platform and shell of the user's computer. Not used for the translation.",
    "A context block added by Claude Code with the user's e-mail address. Not used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate 5.7 and EF Core 10 behaviour.",
    "The source application uses one of NHibernate's SQL Server dialects (MsSql2000Dialect or a descendant, such as MsSql2012Dialect) without custom function registrations.",
    "Implicit joins in HQL (d.Parent.Name) are inner joins in both the select and the where clause, so departments without a parent are not returned; the translation uses explicit inner joins because the optional navigation would give a left join in EF Core.",
    "HQL avg over an int column is sent to SQL Server as avg(int) without a cast, so the average is truncated to an integer. FindAverageByProduct and FindBusyProducts reproduce it with integer division of sum by count, FindLinesAtOrAboveAverage with a truncated float average, which also avoids a division by zero on an empty table.",
    "NHibernate returns avg as System.Double and sum over int as System.Int64, so AverageQuantity is double and BulkQuantity and ParentSum are long?.",
    "HQL sum returns null where there are no rows or only null values; EF Core's Sum would return 0, so BulkQuantity and ParentSum return null explicitly in that case.",
    "NHibernate renders concat for SQL Server with the + operator, so Label is null where Notes is null; EF Core would replace the null with an empty string, so the null is returned explicitly.",
    "None of the source queries has an order by, so the order of the rows is undefined and the translation adds none.",
    "Shop.cs and Shop.hbm.xml are merged into the one entity file Shop.cs; the mapping is expressed as attributes, with lengths and column types taken from the given DDL.",
    "Foreign keys that the NHibernate mapping exposes only as scalar properties stay scalar properties; only ShopDepartment.Parent is a navigation.",
    "The insert=\"false\" update=\"false\" setting of ParentDepartmentId has no counterpart here: in EF Core the property is the foreign key of the Parent navigation. This affects no query.",
    "Each query class is named after its query with the suffix Query, and the method carries the name of the query."
  ]
}
```