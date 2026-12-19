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
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public virtual int CustomerId { get; set; }

    [Required]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;

    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [Required]
    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Required]
    [Column("PlacedAt")]
    public virtual DateTime PlacedAt { get; set; }

    [Required]
    [Column("IsCancelled")]
    public virtual bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    [Required]
    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public virtual string Description { get; set; } = null!;

    [Required]
    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Required]
    [Column("UnitPrice")]
    [Precision(18, 2)]
    public virtual decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    [Column("AllocationId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int AllocationId { get; set; }

    [Required]
    [Column("AllocatedQuantity")]
    public virtual int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public virtual string Sku { get; set; } = null!;

    [Required]
    [Column("UnitPrice")]
    [Precision(18, 2)]
    public virtual decimal UnitPrice { get; set; }

    [Required]
    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [Required]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LinkId { get; set; }

    [Required]
    [Column("FromProductId")]
    public virtual int FromProductId { get; set; }

    [Required]
    [Column("ToProductId")]
    public virtual int ToProductId { get; set; }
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
        var departments = ctx.Set<ShopDepartment>();

        // d.DepartmentId < ALL (subquery) keeps d when no subquery row c fails
        // the comparison: c.ParentDepartmentId is NULL (comparison unknown) or
        // d.DepartmentId >= c.ParentDepartmentId (comparison false).
        return departments.Where(d => !departments.Any(c =>
            c.DepartmentId > d.DepartmentId &&
            (c.ParentDepartmentId == null || d.DepartmentId >= c.ParentDepartmentId)));
    }
}
```

REPORT:
```json
{
  "model": "Claude, Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes are kept in one entity file, Shop.cs, in namespace Shop; each class has its own [Table] with Schema set to the placeholder {{schema}}.",
    "ShopCustomer.CustomerId is an identity column (NHibernate generator identity); ShopProduct, ShopDepartment and ShopProductLink use assigned keys, and all composite-key members are assigned, so every key property is marked DatabaseGenerated None except CustomerId.",
    "Composite keys use the class-level PrimaryKey attribute of Microsoft.EntityFrameworkCore with the key properties in the order of the NHibernate composite-id.",
    "decimal properties carry Precision(18, 2) because the input gives no precision or scale; the precision does not change the rows read or the comparison results of this query.",
    "AnsiString Sku is mapped as an ordinary string (nvarchar by default) without a length or varchar annotation, since the input gives no length; reads are unaffected.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; the virtual modifiers of the input are kept.",
    "The HQL query d.DepartmentId < ALL (subquery) is translated as NOT EXISTS over the same subquery rows, reproducing SQL three-valued logic: a row is excluded when some subquery row has a NULL ParentDepartmentId or a ParentDepartmentId not greater than d.DepartmentId. Empty subqueries keep the row, as ALL does.",
    "The query method is in class FindQuantifiedComparisonOverAllQuery because a member cannot share the name of its enclosing class in C#.",
    "The query is written in LINQ, so no SqlQuery file is needed.",
    "The translation was not compiled or run against the database; the equivalence of rows is argued from SQL semantics, not measured."
  ]
}
```