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
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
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
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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

        return departments.Where(d => !departments.Any(c =>
            c.DepartmentId > d.DepartmentId
            && (c.ParentDepartmentId == null || d.DepartmentId >= c.ParentDepartmentId)));
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The NHibernate mapping file Shop.hbm.xml has no counterpart file; its mappings are expressed as data annotations on the entity classes in Shop.cs, with the schema {{schema}} written in each [Table] attribute.",
    "The ShopCustomers primary key CustomerId is an identity column, mapped with DatabaseGenerated(Identity). The other primary keys are assigned, so they are mapped with DatabaseGenerated(None).",
    "Composite primary keys are declared with the [PrimaryKey] attribute of Microsoft.EntityFrameworkCore on the class, with nameof() for the key properties.",
    "Column types are set explicitly: DECIMAL(18,4) as decimal(18,4), DATETIME2(3) as datetime2(3), VARCHAR(32) as varchar(32). Lengths of NVARCHAR columns are given by MaxLength. Nullable columns are typed as nullable (string?, int?, bool is kept non-nullable because the columns are NOT NULL).",
    "The 'virtual' modifiers of the input properties were dropped, since no lazy loading or proxies are used. The property names and class names are kept.",
    "No navigation properties or foreign-key attributes were added, because the query needs only scalar columns and the required rows are read by their properties.",
    "The HQL 'd.DepartmentId < all (subquery)' is translated with SQL three-valued semantics: a department qualifies when no department c with a greater DepartmentId has a ParentDepartmentId that is NULL or not greater than d.DepartmentId. This keeps NULL parents from being treated as passing, and it keeps departments with no greater DepartmentId (empty subquery, where ALL is true) in the result.",
    "The ctx.Set<ShopDepartment>() source is stored in a local IQueryable variable and reused inside the Any subquery, so that EF Core translates the nested query against the same entity set.",
    "The query needs no SQL text, so no file of role SqlQuery is produced.",
    "The entity file keeps 'using System;' although the caller supplies the implicit usings for query files, because the entity shape names no implicit usings; a duplicate of a global using is at most a hidden diagnostic.",
    "The context type is taken as DbContext, as the task specifies, and the query file names its class FindQuantifiedComparisonOverAllQuery to hold the method FindQuantifiedComparisonOverAll.",
    "The entity classes are not configured for relationships to ShopCustomers, ShopOrderLines or ShopProducts through navigations; the foreign keys are only present in the database and are not required for reading the rows."
  ]
}
```