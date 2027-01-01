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
    public virtual string Sku { get; set; } = null!;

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
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => (int)p.UnitPrice > 100)
            .Select(p => new
            {
                ProductId = p.ProductId,
                Label = "#" + p.ProductId.ToString() + " " + p.ProductName
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not verified by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are placed in one file, Shop.cs, in the namespace Shop; the mapping is done with attributes only, as the rules require.",
    "Every table name is given with Schema = \"{{schema}}\" in a [Table] attribute.",
    "ShopCustomer.CustomerId is an identity column (NHibernate generator 'identity'), so it carries [Key] and DatabaseGeneratedOption.Identity.",
    "ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId use the 'assigned' generator, so they carry [Key] and DatabaseGeneratedOption.None; without this EF Core would treat them as identity columns.",
    "Composite keys are declared with the class-level [PrimaryKey] attribute in the order of the NHibernate composite-id; each key property carries DatabaseGeneratedOption.None.",
    "The NHibernate mapping gives no string lengths, so no [MaxLength] or [Column(TypeName)] is written; string columns use the EF Core defaults.",
    "ShopProduct.Sku is mapped as AnsiString (varchar) in NHibernate; no column type is written for it because its length is unknown. Reads are unaffected; only parameter typing in comparisons could differ, and the FindResult query does not compare Sku.",
    "Decimal properties have no store type; EF Core applies its default decimal(18,2) store type when it builds the model, which may log a warning. Reading values and the cast used by FindResult are not affected by the declared store type.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; EF Core overwrites them when it materialises entities.",
    "Properties keep the 'virtual' modifier from the input; no proxies are used, so it has no effect.",
    "The HQL cast(p.UnitPrice as int) is translated as (int)p.UnitPrice, which EF Core renders as CAST(... AS int); both truncate the fraction, so the filter keeps the same rows.",
    "The HQL concat('#', cast(p.ProductId as string), ' ', p.ProductName) is translated as a string concatenation with ProductId.ToString(), which EF Core renders as a conversion to nvarchar; ProductName is NOT NULL, so NULL handling is the same.",
    "FindResult returns the non-generic IQueryable with an anonymous type carrying ProductId and Label, because the rules name no DTO class and a projection cannot be named as a generic return type here.",
    "The query class is named FindResultQuery in file FindResult.cs; the method is FindResult and takes only DbContext ctx, since the source query has no parameters.",
    "No SqlQuery file is written because the query is expressed in LINQ.",
    "Row order is not compared, so the query has no OrderBy."
  ]
}
```