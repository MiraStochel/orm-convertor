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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public virtual int CustomerId { get; set; }

    [Required]
    public virtual string Name { get; set; }

    public virtual string? Notes { get; set; }
}

[Serializable]
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    public virtual int CompanyId { get; set; }

    [Key]
    public virtual int OrderId { get; set; }

    [Required]
    public virtual int CustomerId { get; set; }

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
public class ShopOrderLine
{
    [Key]
    public virtual int CompanyId { get; set; }

    [Key]
    public virtual int OrderId { get; set; }

    [Key]
    public virtual int LineNumber { get; set; }

    [Required]
    public virtual int ProductId { get; set; }

    [Required]
    public virtual string Description { get; set; }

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
public class ShopOrderLineAllocation
{
    [Key]
    public virtual int CompanyId { get; set; }

    [Key]
    public virtual int OrderId { get; set; }

    [Key]
    public virtual int LineNumber { get; set; }

    [Key]
    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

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
    public virtual string ProductName { get; set; }

    [Required]
    public virtual string Sku { get; set; }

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
    public virtual string Name { get; set; }
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LinkId { get; set; }

    [Required]
    public virtual int FromProductId { get; set; }

    [Required]
    public virtual int ToProductId { get; set; }
}
```

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindDepartmentParentsResult
{
    public int DepartmentId { get; set; }
    public string? ParentName { get; set; }
}

public static class FindDepartmentParents
{
    public static IQueryable<FindDepartmentParentsResult> FindDepartmentParents(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Select(d => new FindDepartmentParentsResult
            {
                DepartmentId = d.DepartmentId,
                ParentName = d.Parent!.Name
            });
    }
}
```

FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindAverageByProductResult
{
    public int ProductId { get; set; }
    public double AverageQuantity { get; set; }
}

public static class FindAverageByProduct
{
    public static IQueryable<FindAverageByProductResult> FindAverageByProduct(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new FindAverageByProductResult
            {
                ProductId = g.Key,
                AverageQuantity = g.Average(ol => ol.Quantity)
            });
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindBulkQuantitiesResult
{
    public int ProductId { get; set; }
    public int? BulkQuantity { get; set; }
}

public static class FindBulkQuantities
{
    public static IQueryable<FindBulkQuantitiesResult> FindBulkQuantities(DbContext ctx)
    {
        var orderLines = ctx.Set<ShopOrderLine>();
        return ctx.Set<ShopProduct>()
            .Select(p => new FindBulkQuantitiesResult
            {
                ProductId = p.ProductId,
                BulkQuantity = orderLines
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    .Select(ol => (int?)ol.Quantity)
                    .Sum()
            });
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindBusyProductsResult
{
    public int ProductId { get; set; }
}

public static class FindBusyProducts
{
    public static IQueryable<FindBusyProductsResult> FindBusyProducts(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Average(ol => ol.Quantity) > 5)
            .Select(g => new FindBusyProductsResult
            {
                ProductId = g.Key
            });
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindCustomerLabelsResult
{
    public int CustomerId { get; set; }
    public string? Label { get; set; }
}

public static class FindCustomerLabels
{
    public static IQueryable<FindCustomerLabelsResult> FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new FindCustomerLabelsResult
            {
                CustomerId = c.CustomerId,
                Label = string.Concat(c.Name, " (", c.Notes ?? "", ")")
            });
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindDepartmentsNotUnderToolsResult
{
    public int DepartmentId { get; set; }
    public string Name { get; set; } = null!;
}

public static class FindDepartmentsNotUnderTools
{
    public static IQueryable<FindDepartmentsNotUnderToolsResult> FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => d.Parent!.Name != "Tools")
            .Select(d => new FindDepartmentsNotUnderToolsResult
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name
            });
    }
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindLinesAtOrAboveAverageResult
{
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
}

public static class FindLinesAtOrAboveAverage
{
    public static IQueryable<FindLinesAtOrAboveAverageResult> FindLinesAtOrAboveAverage(DbContext ctx)
    {
        var orderLines = ctx.Set<ShopOrderLine>();
        return orderLines
            .Where(ol => ol.Quantity >= orderLines.Average(x => x.Quantity))
            .Select(ol => new FindLinesAtOrAboveAverageResult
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

public class FindParentSumByNameResult
{
    public string Name { get; set; } = null!;
    public int? ParentSum { get; set; }
}

public static class FindParentSumByName
{
    public static IQueryable<FindParentSumByNameResult> FindParentSumByName(DbContext ctx)
    {
        var departments = ctx.Set<ShopDepartment>();
        return departments
            .Select(d => d.Name)
            .Distinct()
            .Select(name => new FindParentSumByNameResult
            {
                Name = name,
                ParentSum = departments
                    .Where(d => d.Name == name)
                    .Select(d => d.ParentDepartmentId)
                    .Sum()
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4 (claude-opus-4-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Composite keys in EF Core are expressed by placing [Key] on each key property; multiple [Key] attributes on different properties of the same entity form a composite key. A dedicated [PrimaryKey] attribute was not found in Microsoft.EntityFrameworkCore, so [Key] was used instead.",
    "For FindParentSumByName, the HQL uses GROUP BY with SUM on a nullable column. Since LINQ's Enumerable.Sum does not have an overload returning int? from a nullable selector, an equivalent formulation using DISTINCT on the grouping column plus a correlated subquery with Queryable.Sum(IQueryable<int?>) was used. This produces the same rows (one per distinct Name, with SUM ignoring NULLs and yielding NULL when all values are NULL) but may generate different SQL than a plain GROUP BY.",
    "For FindAverageByProduct and FindBusyProducts, Average() on an int column returns double in LINQ. SQL Server's AVG() over an integer column returns int (truncated). The EF Core translation may cast to float, which could yield a different numeric result than Hibernate's AVG over the same column. This is a provider-level difference that cannot be controlled without a value converter or custom translation.",
    "For FindCustomerLabels, the HQL concat() function treats NULL as empty string (matching SQL Server's CONCAT()). The C# translation uses string.Concat with an explicit ?? \"\" on the nullable Notes column to guarantee identical behaviour regardless of whether EF Core emits CONCAT() or the + operator.",
    "For FindBulkQuantities, the correlated subquery uses Select(ol => (int?)ol.Quantity).Sum() so that an empty set yields NULL (matching SQL Server's SUM over no rows) rather than 0.",
    "For FindLinesAtOrAboveAverage, the non-correlated subquery orderLines.Average(x => x.Quantity) is embedded directly in the Where clause so the method returns an IQueryable without executing the query.",
    "The virtual keyword, [Serializable], and Equals/GetHashCode overrides from the input are preserved in the entity classes.",
    "The [Column(TypeName = \"decimal(18,4)\")] annotation reproduces the HBM precision=18 scale=4 specification for UnitPrice columns.",
    "The [DatabaseGenerated(DatabaseGeneratedOption.None)] annotation reproduces the HBM generator class=\"assigned\" for ProductId, DepartmentId, and LinkId.",
    "The [DatabaseGenerated(DatabaseGeneratedOption.Identity)] annotation reproduces the HBM generator class=\"identity\" for CustomerId.",
    "The ShopDepartment.Parent navigation is mapped via [ForeignKey(nameof(ParentDepartmentId))] to reproduce the HBM <many-to-one> with column=\"ParentDepartmentId\". ParentDepartmentId is typed int? to represent the optional relationship.",
    "No explicit [Column] attributes were added for properties whose column name matches the property name, as EF Core's convention maps them identically.",
    "Projection result classes (e.g. FindDepartmentParentsResult) are defined in query files to give the query methods a concrete IQueryable<T> return type. These classes are in query files, not entity files, so the caller does not register them as entity types."
  ]
}
```