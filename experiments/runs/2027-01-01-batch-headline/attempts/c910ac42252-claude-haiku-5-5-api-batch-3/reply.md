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
}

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
}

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
    [MaxLength(32)]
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        IQueryable<int> expensiveProductIds = ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 100)
            .Select(p => p.ProductId);

        return ctx.Set<ShopOrderLine>()
            .Where(ol => expensiveProductIds.Contains(ol.ProductId));
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not confirmed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are placed in one file, Shop.cs, in the namespace Shop; each has its table mapped with [Table] and Schema = \"{{schema}}\".",
    "Composite keys are declared with the class-level [PrimaryKey] attribute of Microsoft.EntityFrameworkCore; the key properties are marked DatabaseGenerated None, since composite keys are not identity columns.",
    "ShopCustomer.CustomerId is an identity key; ShopProduct, ShopDepartment and ShopProductLink use assigned keys (DatabaseGenerated None), matching the 'assigned' generators of the mapping.",
    "Sku is VARCHAR(32) in the database, so it is mapped with Column TypeName varchar(32) and MaxLength(32), not the default nvarchar.",
    "Decimal columns are mapped with TypeName decimal(18,4) to match the table, instead of the EF Core default precision.",
    "PlacedAt is DATETIME2(3) and is mapped with TypeName datetime2(3).",
    "Non-nullable string properties are declared with the null-forgiving initializer '= null!' to avoid nullable warnings and are marked [Required]; nullable columns use string? without [Required].",
    "No navigation properties are defined; the foreign keys of the database are not mapped as EF Core relationships, because the query and the requested rows need only the scalar columns.",
    "The query class is named FindResultQuery (the file is FindResult.cs) and its method is FindResult(DbContext ctx) returning IQueryable<ShopOrderLine>; the HQL 'in (subquery)' is written as a captured IQueryable<int> used with Contains, which EF Core translates to an IN subquery.",
    "The only using directive in the query file is Microsoft.EntityFrameworkCore, needed for the DbContext type; the LINQ extension methods come from the implicit System.Linq import.",
    "No SqlQuery file is produced, because the query is written in LINQ rather than as SQL through FromSqlRaw or SqlQueryRaw.",
    "The 'virtual' modifiers of the input properties are kept; they are harmless because no lazy loading is used."
  ]
}
```