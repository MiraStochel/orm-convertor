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
    public string Name { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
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

    public string Name { get; set; }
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

FILE: FindDepartmentParentsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Join(ctx.Set<ShopDepartment>(),
                d => d.ParentDepartmentId,
                p => (int?)p.DepartmentId,
                (d, p) => new { d, p })
            .Select(x => new { x.d.DepartmentId, ParentName = x.p.Name });
    }
}
```

FILE: FindAverageByProductQuery.cs | CSharpQuery
```csharp
using System.Linq;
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
                AverageQuantity = g.Average(x => x.Quantity)
            });
    }
}
```

FILE: FindBulkQuantitiesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                ProductId = p.ProductId,
                BulkQuantity = ctx.Set<ShopOrderLine>()
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    .Select(ol => (int?)ol.Quantity)
                    .Sum()
            });
    }
}
```

FILE: FindBusyProductsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Average(x => x.Quantity) > 5)
            .Select(g => new { ProductId = g.Key });
    }
}
```

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System.Linq;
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
                Label = string.Concat(c.Name, " (", c.Notes, ")")
            });
    }
}
```

FILE: FindDepartmentsNotUnderToolsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Join(ctx.Set<ShopDepartment>(),
                d => d.ParentDepartmentId,
                p => (int?)p.DepartmentId,
                (d, p) => new { d, p })
            .Where(x => x.p.Name != "Tools")
            .Select(x => new { x.d.DepartmentId, x.d.Name });
    }
}
```

FILE: FindLinesAtOrAboveAverageQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= ctx.Set<ShopOrderLine>().Average(x => x.Quantity))
            .Select(ol => new { ol.LineNumber, ol.Quantity });
    }
}
```

FILE: FindParentSumByNameQuery.cs | CSharpQuery
```csharp
using System.Linq;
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
                ParentSum = g.Sum(x => x.ParentDepartmentId)
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopDepartment keeps the NHibernate shape: ParentDepartmentId is kept as a scalar FK property AND bound to the Parent navigation with [ForeignKey(nameof(ParentDepartmentId))], reproducing the hbm read-only property plus many-to-one on the same column. No navigation properties were added for the other FK columns (ShopOrder.CustomerId, ShopOrderLine.ProductId, ShopProductLink.From/ToProductId) because the input classes have none; they stay plain columns.",
    "NHibernate-specific Equals/GetHashCode overrides, [Serializable] and 'virtual' were dropped; EF Core identifies entities by key. Nullability of string columns is carried by nullable reference types (string vs string?) like the worked example, so [Required] was not added; it does not affect these SELECT queries.",
    "String column lengths/types (nvarchar/varchar) and decimal precision/scale were not annotated (no [Column]/[MaxLength]); the tables already exist, no schema is generated or validated, and the queries only select existing columns. This mirrors the worked example.",
    "FindDepartmentParents and FindDepartmentsNotUnderTools: assumed NHibernate renders the implicit association path d.Parent.Name as an INNER JOIN (NHibernate's default for a many-to-one path), so an explicit inner self-join is used and departments with a null ParentDepartmentId are excluded. A plain navigation (d.Parent.Name) would emit a LEFT JOIN, so it was avoided.",
    "FindBulkQuantities: the correlated SUM is projected as nullable (int?) because SQL SUM over an empty set yields NULL; assumed NHibernate returns NULL (not 0) for products with no qualifying lines. The element cast to int? exists only so an empty group materializes as null.",
    "FindCustomerLabels: assumed HQL concat(...) and EF string.Concat both render to SQL Server CONCAT, which treats NULL as the empty string (so a NULL Notes yields 'Name ()'). Note CONCAT_NULL_YIELDS_NULL only affects the '+' operator, not CONCAT.",
    "Aggregates rely on SQL Server AVG/SUM over the same columns as NHibernate: AverageQuantity is a double (avg of int), BulkQuantity/ParentSum are integer-valued; ParentSum is int? so a group whose ParentDepartmentId values are all NULL materializes as null, matching SUM semantics.",
    "Every source query is a projection, so each method returns non-generic IQueryable whose elements are anonymous types named after the select-list aliases; even the single-column FindBusyProducts is wrapped in a one-member anonymous type { ProductId } so the alias name is preserved.",
    "Query classes/methods are named <HqlBaseName>Query / <HqlBaseName> (files <HqlBaseName>Query.cs), following the worked example's naming pattern, since the inputs are .hql files without an existing C# name."
  ]
}
```