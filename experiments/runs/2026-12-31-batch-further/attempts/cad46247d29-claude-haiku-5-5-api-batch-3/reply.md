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
    public string Name { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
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

    [Required]
    [MaxLength(200)]
    public string Description { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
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

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; }

    [Required]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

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
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                ParentName = d.Parent != null ? d.Parent.Name : null
            });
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
                AverageQuantity = (double)(g.Sum(ol => (long)ol.Quantity) / g.Count())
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
                    .Sum(ol => (long?)ol.Quantity)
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
            .Where(g => g.Sum(ol => (long)ol.Quantity) / g.Count() > 5)
            .Select(g => new
            {
                ProductId = g.Key
            });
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
                Label = c.Name + " (" + c.Notes + ")"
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
            .Where(d => d.Parent != null && d.Parent.Name != "Tools")
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name
            });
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
            .Where(ol => ol.Quantity >= ctx.Set<ShopOrderLine>().Sum(x => (long?)x.Quantity) / ctx.Set<ShopOrderLine>().Count())
            .Select(ol => new
            {
                LineNumber = ol.LineNumber,
                Quantity = ol.Quantity
            });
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
                ParentSum = g.Sum(d => (long?)d.ParentDepartmentId)
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every [Table] annotation carries Schema = '{{schema}}' as the placeholder requires.",
    "Entities keep the input names. The virtual modifiers, the Equals and GetHashCode overrides and the Serializable attributes are dropped, because EF Core tracks entities by key and needs no proxies.",
    "Composite keys use [PrimaryKey] with the key order of the NHibernate composite-id. Single keys use [Key]. ShopCustomers.CustomerId is identity; the assigned keys ProductId, DepartmentId and LinkId are marked DatabaseGenerated None.",
    "Decimal columns carry decimal(18,4) and DateTime carries datetime2(3), so EF does not fall back to its default decimal(18,2). Sku is mapped to varchar(32) (AnsiString in the mapping).",
    "Nullability follows the nullable reference types: non-nullable strings are NOT NULL and string? is nullable; [Required] and [MaxLength] restate the same facts. Non-nullable reference properties without initialiser give the same CS8618 warnings the input has.",
    "ShopDepartment.Parent is mapped by [ForeignKey] on ParentDepartmentId; no other navigations are added, since no query needs them and the table foreign keys are not required for queries.",
    "Projections return the non-generic IQueryable, as in the example; the element type is an anonymous type whose member names are the HQL aliases.",
    "Select-clause implicit join d.Parent.Name is taken as LEFT OUTER JOIN in NHibernate, so departments without a parent give ParentName NULL in FindDepartmentParents. The where-clause implicit join in FindDepartmentsNotUnderTools excludes such rows either way, and the translation guards them with d.Parent != null.",
    "concat in FindCustomerLabels is taken as the NHibernate SQL Server dialect emitting the + operator, which yields NULL when Notes is NULL under CONCAT_NULL_YIELDS_NULL ON. If the dialect instead emits CONCAT(), Label would be the name followed by a space and empty parentheses for a NULL Notes; the translation follows the + reading.",
    "NHibernate passes avg through to SQL Server, where avg of an int column is an int and truncates. The translation reproduces this as an integer division of a bigint sum by the count, converted to double, in FindAverageByProduct, FindBusyProducts (having avg > 5 becomes truncated average > 5) and FindLinesAtOrAboveAverage (threshold is the truncated average over all lines).",
    "NHibernate sum over an int argument returns Int64, so sums are long? and use a nullable cast; this keeps the sum NULL for an empty set instead of the 0 that EF Core returns for non-nullable sums. FindBulkQuantities gives NULL where no line matches; FindParentSumByName gives NULL where all parent ids of a group are NULL.",
    "In FindLinesAtOrAboveAverage an empty ShopOrderLines table makes the threshold NULL, so no rows come back, as the NHibernate comparison with NULL gives.",
    "Equality and grouping on strings use the database collation SQL_Latin1_General_CP1_CI_AS in both NHibernate and EF Core, so Name and Tools comparisons and the group by Name behave alike.",
    "The HQL queries have no order-by, so the translations have none; the rows are compared as sets.",
    "Each query class is named after its HQL file with a Query suffix, and its method keeps the file stem as name; each query file is named after its class.",
    "All translations are LINQ, so no SqlQuery file is needed. No context class, configuration or connection string is written."
  ]
}
```