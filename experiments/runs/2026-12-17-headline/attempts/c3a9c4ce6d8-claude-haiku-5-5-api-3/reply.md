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
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
    public string Name { get; set; } = string.Empty;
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

FILE: ShopOrderLineAggregate.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class ShopOrderLineAggregate
{
    public int Lines { get; set; }

    public int? Quantity { get; set; }
}
```

FILE: FindAggregateOverTheWholeResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAggregateOverTheWholeResultQuery
{
    public static IQueryable<ShopOrderLineAggregate> FindAggregateOverTheWholeResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<ShopOrderLineAggregate>(
            "SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.Quantity > 5");
    }
}
```

FILE: FindAggregateOverTheWholeResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.Quantity > 5
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not reported by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The aggregate query is written with SqlQueryRaw instead of LINQ. A SQL aggregate without GROUP BY always returns exactly one row (Lines = 0 when nothing matches), while a LINQ GroupBy over an empty filter returns zero rows.",
    "SUM over no matching rows yields NULL, so the Quantity property of the result class is int? to avoid a mapping failure on NULL. Lines is int, matching COUNT(*).",
    "The result class ShopOrderLineAggregate is in its own entity file and marked [NotMapped], so the caller does not register it as an entity type; it is used only as the unmapped result type of SqlQueryRaw.",
    "The query class is named FindAggregateOverTheWholeResultQuery because a member cannot carry the name of its enclosing class; the public static method keeps the name FindAggregateOverTheWholeResult.",
    "The SQL statement is embedded as a string literal in the C# file, because the compiled code cannot read the .sql file at run time; the .sql file holds the same statement with the schema placeholder.",
    "The composite primary keys are declared with [PrimaryKey] on the class, using string literal names, because nameof cannot resolve the member names in an attribute placed on the type declaration.",
    "ShopCustomers.CustomerId is an identity column and is mapped as DatabaseGeneratedOption.Identity. All other keys are not generated in the database and are mapped as DatabaseGeneratedOption.None, so EF Core does not treat the int keys as identities.",
    "Column types follow the DDL: nvarchar lengths via MaxLength, varchar(32) for Sku via Column TypeName, decimal(18,4) for prices and datetime2(3) for PlacedAt. Nullable columns map to nullable reference or value types.",
    "Navigation properties and foreign-key relationships are not mapped, because the input declares none and the queries do not use them; the database foreign keys stay as they are.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable warnings; EF Core overwrites them when materialising rows.",
    "Every table is mapped with Schema = \"{{schema}}\" in its Table attribute and every table reference in SQL text uses [{{schema}}]."
  ]
}
```