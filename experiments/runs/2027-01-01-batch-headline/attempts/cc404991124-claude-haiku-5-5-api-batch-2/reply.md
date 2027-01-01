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
[PrimaryKey("CompanyId", "OrderId")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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

public static class FindResultQueries
{
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        var departments = ctx.Set<ShopDepartment>();

        return departments.Where(d =>
            !departments.Any(c =>
                c.DepartmentId > d.DepartmentId
                && !(c.ParentDepartmentId.HasValue && d.DepartmentId < c.ParentDepartmentId.Value)));
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL 'd.DepartmentId < all (subquery)' is taken to mean the SQL ALL quantifier. A row qualifies when every ParentDepartmentId value of the subquery is non-null and greater than d.DepartmentId; an empty subquery qualifies the row. NULL values in the subquery therefore disqualify the row, as in SQL ALL.",
    "The translation expresses this as a correlated NOT EXISTS: a department is returned when no other department with a greater DepartmentId has a ParentDepartmentId that is NULL or not greater than d.DepartmentId. The explicit HasValue check prevents EF Core's All translation from treating NULL as a pass.",
    "The query returns whole ShopDepartment entities as IQueryable and does not materialize them; the caller compiles and runs it.",
    "The query is written in LINQ, so no SqlQuery file is needed.",
    "Column names equal property names in every mapping, so no column-name attributes are written.",
    "Schema placeholder {{schema}} is written literally in every Table attribute.",
    "Composite keys use [PrimaryKey] with literal property names and DatabaseGenerated None on each key property. ShopCustomer.CustomerId is identity. ShopProduct, ShopDepartment and ShopProductLink use assigned keys, marked DatabaseGenerated None.",
    "NHibernate default column types are assumed: Decimal as decimal(19,5), DateTime as datetime, Boolean as bit. AnsiString Sku as varchar(255). The input gives no string lengths, so strings keep EF Core defaults and no length is set.",
    "Non-nullable reference properties are initialized with null! to avoid nullable warnings. Virtual modifiers are kept, though no proxies are used.",
    "Entity classes are kept in one file, Shop.cs, in namespace Shop, with only the using directives they need.",
    "The input's 'virtual' modifiers and property names are kept unchanged."
  ]
}
```