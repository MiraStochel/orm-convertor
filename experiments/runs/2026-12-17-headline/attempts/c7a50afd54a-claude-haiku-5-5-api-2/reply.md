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

FILE: FindOrderingByAnAggregate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindOrderingByAnAggregateQuery
{
    public static IQueryable FindOrderingByAnAggregate(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new { ProductId = g.Key, Lines = g.LongCount() })
            .OrderByDescending(x => x.Lines)
            .ThenBy(x => x.ProductId);
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not confirmed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are placed in one file, Shop.cs, in namespace Shop. Every class carries [Table(..., Schema = \"{{schema}}\")]; column names equal property names, so no [Column] name is given.",
    "No navigation properties are declared, because the input has none and fluent configuration is not allowed. Foreign keys exist only in the database and do not affect the mapping of these entities.",
    "ShopCustomer.CustomerId is a single identity key ([Key] with DatabaseGeneratedOption.Identity). ShopProduct, ShopDepartment and ShopProductLink have assigned single keys ([Key] with DatabaseGeneratedOption.None), matching the 'assigned' generators.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey] in the order of the NHibernate composite-id. Each key property is marked DatabaseGeneratedOption.None so that no identity is assumed.",
    "Column types are fixed explicitly to match the database: Sku as varchar(32) (NHibernate AnsiString), UnitPrice as decimal(18,4), PlacedAt as datetime2(3). String lengths are given with [MaxLength] and NOT NULL strings with [Required]. Nullable columns use nullable reference types.",
    "The NHibernate 'virtual' modifiers are dropped, because no lazy loading or proxies are used. Non-nullable string properties are initialised with null! to satisfy nullable reference types.",
    "The query returns a projection, so the method returns the non-generic IQueryable, and each element is an anonymous type with members ProductId and Lines.",
    "The HQL count(*) is an Int64 in NHibernate, so the translation uses LongCount() to produce the same value type. Ordering is count descending, then ProductId ascending, as in the HQL. The HQL is a LINQ-expressible query, so no SqlQuery file is written.",
    "The query class is named FindOrderingByAnAggregateQuery because a class cannot have the same name as its own method. The method name FindOrderingByAnAggregate is kept as the source query name.",
    "The schema placeholder {{schema}} is written unchanged in every table annotation, as required."
  ]
}
```