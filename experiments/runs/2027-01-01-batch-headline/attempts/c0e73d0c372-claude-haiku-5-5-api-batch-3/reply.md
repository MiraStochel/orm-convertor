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
    public int CompanyId { get; set; }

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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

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
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class FindResultRow
{
    public int LineNumber { get; set; }

    public string Volume { get; set; } = null!;
}

public static class FindResultQuery
{
    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new FindResultRow
            {
                LineNumber = ol.LineNumber,
                Volume = ol.Quantity > 10 ? "bulk" : ol.Quantity > 5 ? "several" : "single"
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are translated into one entity file, also named Shop.cs, with the namespace Shop.",
    "Table and schema mapping uses [Table(..., Schema = \"{{schema}}\")] on every entity, as the input's hbm.xml gives each class its own table.",
    "Composite keys use [PrimaryKey] on the class, with the key properties listed in the order of the hbm.xml composite-id.",
    "Single keys: ShopCustomer.CustomerId is identity; ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId are assigned (DatabaseGeneratedOption.None).",
    "The input has no navigation properties, so the foreign keys of the database are not mapped as EF Core relationships; the translation adds none.",
    "Column types are given explicitly where the database type is not the EF Core default: datetime2(3) for PlacedAt, decimal(18,4) for the UnitPrice properties, and varchar(32) for Sku (AnsiString in the mapping).",
    "String lengths are given with MaxLength to match the NVARCHAR lengths; non-nullable strings are marked Required and initialised with null! to keep nullable reference types warning-free.",
    "The virtual modifiers of the input are dropped, since no lazy-loading proxies are used.",
    "FindResult is a projection: a public sealed class FindResultRow (not registered as an entity, being outside the entity files) carries LineNumber and Volume, and the method returns IQueryable<FindResultRow> rather than the non-generic IQueryable.",
    "The query class is named FindResultQuery because a class cannot share the name of its method (FindResult).",
    "The HQL nested case is translated to nested conditional expressions, which EF Core translates to a nested SQL CASE WHEN; the result strings are 'bulk', 'several' and 'single'.",
    "No SqlQuery file is produced because the query is written in LINQ.",
    "The DateTime property uses the using System implicit import supplied by the caller, so no explicit System directive is written."
  ]
}
```