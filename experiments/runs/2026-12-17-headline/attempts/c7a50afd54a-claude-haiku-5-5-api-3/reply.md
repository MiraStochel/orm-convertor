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
  "model": "Claude (Anthropic large language model; exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml is not written as a file: its mapping is carried entirely by the data annotations and the [PrimaryKey] attribute of Shop.cs.",
    "All seven entity classes are kept in one file, Shop.cs, in namespace Shop; each carries [Table(..., Schema = \"{{schema}}\")].",
    "Composite keys use [PrimaryKey] on the class with nameof of the key members, in the order of the hbm composite-id; their key members are marked DatabaseGenerated None.",
    "ShopCustomer.CustomerId is an identity key, marked DatabaseGenerated Identity. ShopProduct, ShopDepartment and ShopProductLink keys are assigned, marked DatabaseGenerated None.",
    "Column types follow the SQL script: NVARCHAR lengths via MaxLength, Sku as varchar(32) via TypeName, DECIMAL(18,4) and DATETIME2(3) via TypeName. NOT NULL strings are [Required]; nullable columns are nullable C# types.",
    "The 'virtual' modifiers of the input were dropped, since no lazy-loading proxies are used. Non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "No navigation properties were added and no foreign keys were mapped as relationships; the foreign keys exist only in the database and do not affect the queries.",
    "The HQL count(*) is NHibernate Int64, so Lines is produced with LongCount() to yield a 64-bit value, matching the source result type.",
    "The query returns a projection with an anonymous type, so the method returns the non-generic IQueryable; the class holding the method is named FindOrderingByAnAggregateQuery, because a member cannot share the name of its enclosing class.",
    "The HQL group by and ordering (count(*) descending, then ProductId ascending) are expressed as GroupBy, OrderByDescending and ThenBy, which EF Core translates to COUNT_BIG and ORDER BY on the same columns.",
    "The query is written in LINQ, so no SqlQuery file is produced.",
    "The entity files use only the implicit usings System, System.Collections.Generic and System.Linq, which are not repeated, so no duplicate using directives are written."
  ]
}
```