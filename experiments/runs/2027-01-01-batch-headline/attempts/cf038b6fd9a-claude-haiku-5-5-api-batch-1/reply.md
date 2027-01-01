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
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx, int skip, int take)
    {
        return ctx.Set<ShopOrderLine>()
            .OrderBy(ol => ol.LineNumber)
            .Skip(skip)
            .Take(take);
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult.sql is translated to LINQ (OrderBy LineNumber, Skip skip, Take take) rather than FromSqlRaw, so no SqlQuery file is written; the generated SQL has the same shape as the source (ORDER BY ... OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY).",
    "The ordering is by LineNumber only, as in the source. LineNumber is not unique across orders, so the relative order of rows with equal LineNumber is not defined by either the source or the translation; no tie-breaker was added so that the query stays identical to the source.",
    "The query method is named FindResult and lives in the class FindResultQuery, because a member cannot have the name of its enclosing class.",
    "The entity file is named Shop.cs and holds all six entity classes, as the input file does.",
    "Navigation properties and foreign-key relationships are not added, because the input classes have none and the task forbids changing the shape of the classes; the foreign-key columns are mapped as plain columns.",
    "Primary keys that are not identity columns in the DDL (ShopProducts, ShopDepartments, ShopProductLinks, and all composite keys) carry DatabaseGenerated(None), since the convention would otherwise generate integer keys. ShopCustomers.CustomerId carries DatabaseGenerated(Identity) to match its IDENTITY column.",
    "Composite keys are declared with [PrimaryKey] in the order of the DDL primary key constraints.",
    "Column types are declared explicitly where the default mapping differs: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku; NVARCHAR lengths are given by MaxLength.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; nullable columns are declared as string? and int?.",
    "The schema placeholder {{schema}} is written literally in every [Table] attribute, as required."
  ]
}
```