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
    [Column("Name", TypeName = "nvarchar(100)")]
    public virtual string Name { get; set; }

    [Column("Notes", TypeName = "nvarchar(400)")]
    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
[Serializable]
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

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Serializable]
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
    [Column("Description", TypeName = "nvarchar(200)")]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Serializable]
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

    [Column("Notes", TypeName = "nvarchar(400)")]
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
    [Column("ProductName", TypeName = "nvarchar(100)")]
    public virtual string ProductName { get; set; }

    [Required]
    [Column("Sku", TypeName = "varchar(32)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public virtual ShopDepartment? Parent { get; set; }

    [Required]
    [Column("Name", TypeName = "nvarchar(100)")]
    public virtual string Name { get; set; }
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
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

public static class FindAverageByProductQuery
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        return from ol in ctx.Set<ShopOrderLine>()
               group ol by ol.ProductId into g
               select new
               {
                   ProductId = g.Key,
                   AverageQuantity = (double)(int)g.Average(x => x.Quantity)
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
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        return from p in ctx.Set<ShopProduct>()
               select new
               {
                   ProductId = p.ProductId,
                   BulkQuantity = (long?)ctx.Set<ShopOrderLine>()
                       .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                       .Sum(ol => (int?)ol.Quantity)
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
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        return from ol in ctx.Set<ShopOrderLine>()
               group ol by ol.ProductId into g
               where (int)g.Average(x => x.Quantity) > 5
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
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return from c in ctx.Set<ShopCustomer>()
               select new
               {
                   CustomerId = c.CustomerId,
                   Label = c.Name + " (" + c.Notes + ")"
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
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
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

public static class FindLinesAtOrAboveAverageQuery
{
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
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               group d by d.Name into g
               select new
               {
                   Name = g.Key,
                   ParentSum = (long?)g.Sum(x => x.ParentDepartmentId)
               };
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal placeholder {{schema}} is used as the schema in every table annotation and is replaced by the caller.",
    "The HBM mapping was translated into data-annotation attributes on the entity classes in Shop.cs; no separate mapping file is emitted.",
    "HQL implicit navigation joins to the optional ShopDepartment.Parent association are inner joins, so departments without a parent are excluded by those queries.",
    "NHibernate 5.7 on SQL Server translates HQL concat using T-SQL string addition, so a null Notes value makes the concatenated Label null; this is expressed with the C# + operator.",
    "SQL Server AVG over an integer operand is truncated to an integer before NHibernate exposes it as a double; the EF Core averages are therefore cast back to int before being exposed as double or compared.",
    "HQL sum over an integer operand has the NHibernate Int64 result type, including nullable Int64 when no non-null value is summed; the translated sums are cast to long or long?.",
    "No raw SQL was needed, so no SqlQuery files are emitted."
  ]
}
```