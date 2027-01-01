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
    public virtual string Name { get; set; } = null!;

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

    [Column(TypeName = "datetime")]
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
    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    [Column(TypeName = "decimal(19,5)")]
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

    public virtual string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int ProductId { get; set; }

    [Required]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(255)")]
    public virtual string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(19,5)")]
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
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are in one file, Shop.cs, in the file-scoped namespace Shop; each class is mapped with Table, Key or PrimaryKey, and Column/DatabaseGenerated attributes. Every public class is registered by the caller, since none is marked Owned, ComplexType or NotMapped.",
    "{{schema}} is written literally as the schema of every table in the Table attributes.",
    "ShopCustomer.CustomerId is an identity column (NHibernate generator 'identity'), so it is marked DatabaseGeneratedOption.Identity.",
    "ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId use the 'assigned' generator, so they are marked DatabaseGeneratedOption.None.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with the PrimaryKey class attribute in the mapping's key order, and each key property is marked DatabaseGeneratedOption.None.",
    "Column types follow the NHibernate defaults, which I could not check against the existing tables: PlacedAt as datetime, UnitPrice as decimal(19,5), Sku as varchar(255) for the AnsiString mapping. Other strings and the int, bool and nullable types use the Entity Framework Core defaults.",
    "Non-nullable reference properties are initialized with null! to avoid nullable warnings; the required ones carry the Required attribute; Notes is nullable because the mapping has no not-null for it.",
    "The mapping defines no associations, so the entity classes have no navigation properties and no foreign keys are configured.",
    "The source property modifiers (virtual) are kept.",
    "The HQL query FindResult is translated to LINQ, so no SqlQuery file is needed. The subquery is built as a separate IQueryable<int> and used with Contains, which translates to an IN subquery matching the HQL semantics. The ProductId column is not nullable, so the result does not depend on null semantics.",
    "The query class is named FindResultQuery because a class cannot have a member with the same name as itself; the method keeps the name FindResult and takes only DbContext ctx, as the caller requires.",
    "The query returns whole ShopOrderLine entities with default tracking, which matches the caller's configuration."
  ]
}
```