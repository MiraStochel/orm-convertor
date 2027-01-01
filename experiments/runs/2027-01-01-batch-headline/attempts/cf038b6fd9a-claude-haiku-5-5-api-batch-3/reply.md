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

[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
[Table("ShopOrders", Schema = "{{schema}}")]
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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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

public static class FindResultQueries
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
  "model": "Claude (Anthropic), version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input file Shop.cs is translated to one entity file Shop.cs holding all seven classes, each with its own using directives; every class is mapped to its table in the schema {{schema}} through [Table].",
    "Single-column identity key: ShopCustomer.CustomerId is DatabaseGenerated Identity, as IDENTITY(1,1) in the table. All other keys are DatabaseGenerated None, because their columns have no IDENTITY.",
    "Composite keys use the class-level [PrimaryKey] attribute with the key property names in the order of the primary key constraint.",
    "Non-nullable reference properties are declared with '= null!' to avoid nullable-reference warnings; [Required] and [MaxLength] give the NOT NULL and length constraints.",
    "Column types are set with TypeName where the EF Core default differs from the table: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku.",
    "Foreign keys are not modeled: no navigation properties are added, so the foreign key constraints in the database are not mapped. The FindResult query does not need them.",
    "FindResult.sql is translated to a LINQ query, not to FromSqlRaw, so no SqlQuery file is written. The query keeps the parameter names skip and take and returns whole ShopOrderLine entities.",
    "The ordering is kept exactly as the source: ORDER BY LineNumber ASC only, with no tie-breaker. Rows that share a LineNumber across different orders have no defined order in the source, so their order in the page may differ between runs.",
    "Negative skip or non-positive take values are not guarded. The resulting error or empty result depends on the translation of EF Core and may differ from the error the source SQL raises.",
    "The SELECT * of the source and the column list of EF Core differ in form only; the rows are read by property, so the result is the same set of columns.",
    "The query class is named FindResultQueries, because a member cannot have the same name as its enclosing class, and the method is named FindResult as in the source."
  ]
}
```