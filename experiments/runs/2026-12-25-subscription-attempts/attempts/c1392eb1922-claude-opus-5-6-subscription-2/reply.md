FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
    [Column("Sku", TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    // The implicit join of HQL (d.Parent.Name) is an inner join:
    // departments without a parent are not returned.
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
    // avg over an INT column is an integer average in T-SQL (truncated toward zero),
    // which NHibernate hands out as a double.
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    // SQL sum over no rows is NULL, while Sum of EF Core yields 0:
    // the condition restores the NULL.
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        return from p in ctx.Set<ShopProduct>()
               select new
               {
                   ProductId = p.ProductId,
                   BulkQuantity = ctx.Set<ShopOrderLine>()
                       .Any(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                       ? (long?)ctx.Set<ShopOrderLine>()
                           .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                           .Sum(ol => ol.Quantity)
                       : null
               };
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    // avg over an INT column is an integer average in T-SQL (truncated toward zero),
    // so an average of 5.5 does not pass the condition.
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    // concat of HQL is rendered with the + operator on SQL Server:
    // the label is NULL where Notes is NULL.
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return from c in ctx.Set<ShopCustomer>()
               select new
               {
                   CustomerId = c.CustomerId,
                   Label = c.Notes == null
                       ? null
                       : c.Name + " (" + c.Notes + ")"
               };
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    // The implicit join of HQL (d.Parent.Name) is an inner join:
    // departments without a parent are not returned.
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    // avg over an INT column is an integer average in T-SQL (truncated toward zero);
    // EF Core averages as float, and the cast to int truncates in the same way.
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        return from ol in ctx.Set<ShopOrderLine>()
               where ol.Quantity >= (int)ctx.Set<ShopOrderLine>().Average(x => x.Quantity)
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    // SQL sum over nothing but NULLs is NULL, while Sum of EF Core yields 0:
    // the condition restores the NULL.
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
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
    "The interface (an agent built on the Claude Agent SDK) supplied a system prompt with environment information: working directory, operating system, shell, current date, model name, notes on handling downloaded files and a note on stating time estimates. Not used for the translation.",
    "The interface supplied the user's e-mail address as account context. Not used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate 5.7 and EF Core 10 behaviour.",
    "The NHibernate application uses a SQL Server dialect of the MsSql2000Dialect family (for example MsSql2012Dialect) with its default function registrations.",
    "The implicit join d.Parent.Name in HQL is an inner join, in the select clause as well as in the where clause, so departments without a parent are not returned by FindDepartmentParents and FindDepartmentsNotUnderTools.",
    "HQL avg over an Int32 property is sent as avg(column) without a cast, so SQL Server computes an integer average truncated toward zero. FindAverageByProduct returns that truncated value as double, the type NHibernate gives avg; FindBusyProducts and FindLinesAtOrAboveAverage compare with the truncated value.",
    "HQL sum over an Int32 property is typed Int64 by NHibernate, so BulkQuantity and ParentSum are long?. They are NULL where SQL sum is NULL (no matching rows, or only NULL values), whereas Sum of EF Core alone would return 0.",
    "HQL concat is rendered with the + operator on SQL Server, so under CONCAT_NULL_YIELDS_NULL ON the Label is NULL where Notes is NULL.",
    "None of the source queries has an order by, so the order of the rows is undefined and no ordering was added.",
    "Lengths, precision and column types in the attributes come from the CREATE TABLE statements where the hbm.xml mapping does not state them.",
    "Foreign keys that the NHibernate mapping exposes only as scalar properties stay scalar properties; no navigation was added. Only ShopDepartment.Parent is mapped as a navigation, over ParentDepartmentId.",
    "The insert=\"false\" update=\"false\" setting of ParentDepartmentId has no counterpart here: in EF Core the property is the foreign key of Parent and is writable. This does not affect the queries.",
    "Shop.cs and Shop.hbm.xml were merged into one attribute-mapped file per entity class. Non-nullable string properties are initialised with null! to satisfy nullable reference types.",
    "All queries are written in LINQ, so there is no file of role SqlQuery."
  ]
}
```