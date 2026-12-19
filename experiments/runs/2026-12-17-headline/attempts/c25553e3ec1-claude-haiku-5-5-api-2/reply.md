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
    public string Name { get; set; }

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
    public string Description { get; set; }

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
    public string ProductName { get; set; }

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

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
    public string Name { get; set; }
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

FILE: FindBestRowPerGroup.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBestRowPerGroupQuery
{
    public static IQueryable FindBestRowPerGroup(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();

        return lines
            .Where(ol => !lines.Any(o => o.ProductId == ol.ProductId
                && (o.Quantity > ol.Quantity
                    || (o.Quantity == ol.Quantity && o.LineNumber < ol.LineNumber))))
            .Select(ol => new { ol.ProductId, ol.LineNumber, ol.Quantity })
            .Distinct();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written in every Table attribute as given; no other schema name was used.",
    "Entity classes carry no navigation properties; foreign keys are not mapped as relationships because no query uses them.",
    "Column types are fixed explicitly: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku, and MaxLength for the nvarchar lengths.",
    "ShopCustomers.CustomerId is the only identity column; the other primary keys are declared DatabaseGenerated None.",
    "Composite primary keys use the class-level PrimaryKey attribute with nameof arguments in key order.",
    "FindBestRowPerGroup was translated to LINQ, not to FromSqlRaw or SqlQueryRaw, so no SqlQuery file was written.",
    "The LINQ selects the row pair (Quantity descending, LineNumber ascending) per product by excluding every row for which a better row exists in the same product, then applies Distinct to the projected (ProductId, LineNumber, Quantity). This yields one row per product, equal to the ROW_NUMBER = 1 result, because rows tied on Quantity and LineNumber project to identical values.",
    "The query method returns the non-generic IQueryable because its element is an anonymous type.",
    "The source's row order is not preserved; the source also has no defined order, and the caller does not compare order.",
    "Non-nullable string properties without initializers produce nullable-reference warnings, not errors; they were kept as in the input.",
    "The using directive for System in Shop.cs and System.Linq in the query file duplicate the implicit usings; they are kept for self-containment and are expected to produce at most a hidden diagnostic."
  ]
}
```