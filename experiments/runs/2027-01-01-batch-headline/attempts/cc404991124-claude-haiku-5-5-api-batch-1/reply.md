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
    public virtual int CompanyId { get; set; }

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
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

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
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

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
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        var departments = ctx.Set<ShopDepartment>();

        return departments.Where(d =>
            !departments.Any(c => c.DepartmentId > d.DepartmentId
                && (c.ParentDepartmentId == null || d.DepartmentId >= c.ParentDepartmentId)));
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written as the schema of every table annotation, and is otherwise left untouched.",
    "Composite keys follow the order of the key-property elements in the mapping file, given through [PrimaryKey] on each class.",
    "ShopCustomer.CustomerId is an identity column, mapped with DatabaseGeneratedOption.Identity; ShopProduct, ShopDepartment and ShopProductLink use assigned keys, mapped with DatabaseGeneratedOption.None.",
    "Column types are declared only where the mapping file fixes a type: DateTime as datetime, decimal as decimal(19,5) (NHibernate's SQL Server default, since the mapping gives no precision), and AnsiString Sku as varchar(255). The mapping declares no string lengths, so the other strings carry no length and use the Entity Framework Core default. None of this changes the values read.",
    "Non-nullable reference properties are initialised with null! and, where the mapping says not-null, marked [Required]. The virtual modifiers are kept from the input.",
    "The mapping declares no associations, so no navigation properties or foreign keys are added.",
    "The HQL query 'd.DepartmentId < all (subquery)' is translated by its SQL meaning. A row is kept exactly when no subquery row has a NULL ParentDepartmentId or a ParentDepartmentId not greater than d.DepartmentId, because a NULL in the subquery makes ALL yield UNKNOWN and an empty subquery makes it TRUE. The LINQ form is !Any(c => c.DepartmentId > d.DepartmentId && (c.ParentDepartmentId == null || d.DepartmentId >= c.ParentDepartmentId)).",
    "The query uses LINQ only, so no SqlQuery file was needed.",
    "The translation was not run or checked against a database; it was derived from the input text alone."
  ]
}
```