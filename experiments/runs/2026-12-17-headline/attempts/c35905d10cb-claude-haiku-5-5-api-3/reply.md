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
    public string Description { get; set; } = null!;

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

FILE: FindQuantifiedComparisonOverAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindQuantifiedComparisonOverAllQuery
{
    public static IQueryable<ShopDepartment> FindQuantifiedComparisonOverAll(DbContext ctx)
    {
        IQueryable<ShopDepartment> departments = ctx.Set<ShopDepartment>();

        return departments.Where(d =>
            !departments.Any(c =>
                c.DepartmentId > d.DepartmentId &&
                (c.ParentDepartmentId == null || d.DepartmentId >= c.ParentDepartmentId)));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL 'd.DepartmentId < all (subquery)' follows SQL ALL semantics: the row qualifies only if every subquery value is non-null and greater than d.DepartmentId, and an empty subquery qualifies. It is translated as NOT EXISTS over the subquery rows where c.DepartmentId > d.DepartmentId and (c.ParentDepartmentId IS NULL OR d.DepartmentId >= c.ParentDepartmentId). This reproduces the NULL behaviour of SQL ALL, where a NULL ParentDepartmentId excludes the row.",
    "The correlated subquery uses a local IQueryable variable (departments) instead of calling ctx.Set inside the lambda, to keep the query root a plain query source for EF Core.",
    "The query class is named FindQuantifiedComparisonOverAllQuery because a C# class cannot share the name of its method.",
    "All entity classes are in one file, Shop.cs, mirroring the single input file. The virtual modifiers of the NHibernate proxies are dropped because EF Core does not need them.",
    "Non-nullable reference properties are initialised with null! so that the nullable-enabled build has no warnings for them. The required-ness of the columns is declared with [Required], and the nullable properties match the NULL columns.",
    "Every table is mapped with [Table(..., Schema = \"{{schema}}\")] and the placeholder is left unchanged.",
    "ShopCustomers.CustomerId is an identity column and is mapped with DatabaseGenerated Identity. ShopProducts.ProductId, ShopDepartments.DepartmentId and ShopProductLinks.LinkId are assigned keys and are mapped with DatabaseGenerated None.",
    "The composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations are declared with the class-level [PrimaryKey] attribute, listing the key properties in the order of the NHibernate composite-id.",
    "Column types follow the DDL through explicit TypeName values: datetime2(3) for PlacedAt, decimal(18,4) for the UnitPrice columns, and varchar(32) for Sku. String length limits are given with [MaxLength].",
    "No navigation properties and no fluent configuration were added, since the input defines none and the query does not use them. The foreign keys of the database are therefore not modelled as EF Core relationships.",
    "The rows are compared without regard to order, as the task states, so the query adds no OrderBy.",
    "The input contains no SQL-based query, so no SqlQuery file was produced."
  ]
}
```