FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name", TypeName = "nvarchar(100)")]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes", TypeName = "nvarchar(400)")]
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
    [Column("Description", TypeName = "nvarchar(200)")]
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
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName", TypeName = "nvarchar(100)")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Unicode(false)]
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
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public virtual ShopDepartment? Parent { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name", TypeName = "nvarchar(100)")]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
               join p in ctx.Set<ShopDepartment>() on d.ParentDepartmentId equals (int?)p.DepartmentId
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
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return from d in ctx.Set<ShopDepartment>()
               join p in ctx.Set<ShopDepartment>() on d.ParentDepartmentId equals (int?)p.DepartmentId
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
               where ol.Quantity >= ctx.Set<ShopOrderLine>().Sum(x => x.Quantity)
                                    / ctx.Set<ShopOrderLine>().Count()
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
                   ParentSum = g.Count(x => x.ParentDepartmentId != null) > 0
                       ? (long?)g.Sum(x => x.ParentDepartmentId)
                       : null
               };
    }
}
```

REPORT:
```json
{
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a 'userEmail' context item (the user's e-mail address) in a system reminder; it was ignored and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, date, model name); it was not used for the translation apart from naming the model in this report."
  ],
  "assumptions": [
    "The NHibernate dialect is a SQL Server dialect (MsSql2008/2012 family) that renders HQL concat(...) as '(a + b + ...)'. Under CONCAT_NULL_YIELDS_NULL ON, Label is therefore NULL when Notes is NULL. EF Core would wrap nullable operands in COALESCE, so the translation returns null explicitly when Notes is null.",
    "HQL avg(...) over the int column Quantity is rendered as plain T-SQL AVG(int), without a cast. SQL Server returns an integer, truncated toward zero, which NHibernate reads as a double. EF Core's Average would cast to float, so the queries use SUM/COUNT integer division instead. FindAverageByProduct casts the result to double.",
    "Implicit association joins through d.Parent (in select and where) are inner joins in NHibernate 5.7. Departments without a parent are therefore excluded in FindDepartmentParents and FindDepartmentsNotUnderTools. The translation uses explicit inner joins on ParentDepartmentId = DepartmentId. This also stops EF Core from adding 'OR Name IS NULL' to the <> comparison.",
    "HQL sum(...) over an Int32 property has the NHibernate return type Int64, and it is NULL when there are no rows or all values are NULL. EF Core always wraps SUM in COALESCE(...,0). The translation therefore returns long? and yields null explicitly: through EXISTS in FindBulkQuantities and through a count of non-null values in FindParentSumByName.",
    "In FindLinesAtOrAboveAverage the uncorrelated AVG subquery is expressed as SUM/COUNT over the whole table. When the table is empty the outer query has no rows, so the division is not expected to be evaluated.",
    "Each query returns an anonymous type whose member names equal the HQL select aliases, typed as non-generic IQueryable.",
    "All entity classes are kept in one entity file, Shop.cs, as in the input. The Equals/GetHashCode overrides and [Serializable] are retained. Non-nullable string properties are initialised with null! to satisfy nullable reference types.",
    "Only the ShopDepartment.Parent self-reference is mapped as a navigation, since it is the only association in the NHibernate mapping. No other relationships are modelled, because the input does not map them and no query needs them.",
    "Keys with assigned values are marked DatabaseGeneratedOption.None. ShopCustomer.CustomerId is marked Identity, matching the identity generator."
  ]
}
```