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

FILE: FindCaseNestedInAnElseInAProjection.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCaseNestedInAnElseInAProjectionQuery
{
    public static IQueryable FindCaseNestedInAnElseInAProjection(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new
            {
                LineNumber = ol.LineNumber,
                Volume = ol.Quantity > 10
                    ? "bulk"
                    : ol.Quantity > 5
                        ? "several"
                        : "single"
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not identified by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are in one file, Shop.cs, with namespace Shop; the schema placeholder {{schema}} is written in every [Table] attribute.",
    "Table names, column names and property names are taken from the hbm.xml mapping; each column has the same name as its property, so no [Column] name is needed.",
    "ShopCustomer.CustomerId is an identity key ([DatabaseGenerated(Identity)]); ShopProduct, ShopDepartment and ShopProductLink have assigned keys ([DatabaseGenerated(None)]), because EF Core would otherwise treat their int keys as identity.",
    "Composite keys are declared with the class-level [PrimaryKey] attribute of Microsoft.EntityFrameworkCore, listing the key properties in the order of the hbm.xml composite-id.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; properties that the mapping declares not-null carry [Required].",
    "Sku is mapped with the EF Core default string type (nvarchar) and no TypeName, although NHibernate's AnsiString suggests varchar in the database; the query does not compare it, so reading is unaffected. Decimal and DateTime properties also have no explicit TypeName, so EF Core defaults (decimal without declared precision, datetime2) apply; only the stored values are read by the translated code.",
    "The query returns a non-generic IQueryable because its element type is an anonymous type; the members are named LineNumber and Volume as the source projection names them.",
    "The HQL nested case becomes nested C# conditional expressions, which EF Core translates to nested SQL CASE WHEN expressions with the same branch order (Quantity > 10, then Quantity > 5, then 'single').",
    "The query class is named FindCaseNestedInAnElseInAProjectionQuery because a class cannot share the name of its method; the method keeps the source query name.",
    "No SqlQuery file is produced because the query is written in LINQ.",
    "No tool, source or external context was used; the answer relies only on the input given in the message."
  ]
}
```