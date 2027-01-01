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
[Serializable]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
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
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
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

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => d.Parent != null)
            .Select(d => new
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

public static class FindAverageByProductQuery
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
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

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = (long?)lines
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    .Sum(ol => (int?)ol.Quantity)
            });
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
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => (int)g.Average(x => x.Quantity) > 5)
            .Select(g => new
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

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = c.Name + " (" + c.Notes + ")"
            });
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
        return ctx.Set<ShopDepartment>()
            .Where(d => d.Parent != null && d.Parent!.Name != "Tools")
            .Select(d => new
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

public static class FindLinesAtOrAboveAverageQuery
{
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return lines
            .Where(ol => ol.Quantity >= (int)lines.Average(x => x.Quantity))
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

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = (long?)g.Sum(x => x.ParentDepartmentId)
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "HQL implicit joins through d.Parent (in select and where) are inner joins in NHibernate; so departments without a parent are excluded from FindDepartmentParents and FindDepartmentsNotUnderTools, and the translations filter on Parent != null.",
    "NHibernate emits HQL avg as a plain SQL avg with no cast. On int columns SQL Server returns an int, so the average is truncated. The translations truncate with an (int) cast and then cast to double, because HQL avg yields a double. This applies to FindAverageByProduct, FindBusyProducts and FindLinesAtOrAboveAverage.",
    "HQL sum over integer values yields Int64 in NHibernate. The translations keep the SQL int sum (so SQL int overflow behaviour is kept) and cast the result to long?.",
    "A scalar subquery sum with no matching rows yields NULL, not 0. The translation sums a nullable int so that EF Core does not coalesce the result to 0.",
    "NHibernate's concat for SQL Server is the + operator, so the result is NULL when Notes is NULL (CONCAT_NULL_YIELDS_NULL is on). The translation uses + and does not add null handling.",
    "Grouping and comparisons use the database collation SQL_Latin1_General_CP1_CI_AS as the SQL does; no client-side comparison is introduced.",
    "Query methods return the non-generic IQueryable, because the projections are anonymous types that cannot appear in a public IQueryable<T> signature. Query classes are named with the suffix Query because the class name cannot equal the method name, which is the query name.",
    "Entity classes carry the schema {{schema}} in their Table attributes. Composite keys use the class-level PrimaryKey attribute and their key properties are marked DatabaseGenerated None. ShopCustomer.CustomerId is Identity. The assigned integer keys (ShopProduct, ShopDepartment, ShopProductLink) are marked DatabaseGenerated None.",
    "Column types are given with TypeName where the SQL type is not the provider default: varchar(32) for Sku, decimal(18,4) for the UnitPrice properties, datetime2(3) for PlacedAt. String lengths are given with MaxLength, so the other strings are nvarchar with the stated length.",
    "The virtual modifiers of the input were removed, since EF Core needs no virtual members without lazy-loading proxies.",
    "Non-nullable reference properties without an initializer in the input are initialised with null! so that the code compiles warning-free under nullable reference types.",
    "Only ShopDepartment.Parent is modelled as a navigation (self-reference through ParentDepartmentId, with the ForeignKey attribute). The other foreign keys of the database have no navigation in the input and are not modelled; no query uses them.",
    "The entity classes ShopOrderLineAllocation, ShopProductLink and the others not used by queries are translated and registered as entity types, as the input defines them.",
    "The Equals and GetHashCode overrides of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are kept unchanged. EF Core identity resolution does not use them.",
    "All queries are expressible in LINQ, so no FromSqlRaw or SqlQuery file was needed."
  ]
}
```