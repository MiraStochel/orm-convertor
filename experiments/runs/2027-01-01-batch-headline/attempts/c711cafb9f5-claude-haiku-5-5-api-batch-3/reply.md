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
    public string Description { get; set; } = string.Empty;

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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQueries
{
    public static IQueryable<ShopProduct> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, "W!_%", "!"));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains only entity classes and the FindResult.sql query; the translation maps the seven classes to the seven tables in {{schema}}, with [Table(..., Schema = \"{{schema}}\")] on each class.",
    "All entity classes are in one entity file, Shop.cs, with the file-scoped namespace Shop. The entity file names its own usings: System, the DataAnnotations namespaces and Microsoft.EntityFrameworkCore (for [PrimaryKey]).",
    "Composite keys use [PrimaryKey] on the class: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId).",
    "Single-column keys use [Key]. ShopCustomer.CustomerId is IDENTITY and is marked DatabaseGeneratedOption.Identity. All other key columns are not identity and are marked DatabaseGeneratedOption.None, so that EF Core's default int-key value generation does not apply.",
    "Column types are set explicitly to match the database: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku. String lengths come from MaxLength. Non-nullable strings are marked [Required]; nullable strings are declared with string?.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings. This does not change the mapping.",
    "No navigation properties are added, because the input has none and the queries do not need them. Foreign keys are in the database; the entity classes do not declare them.",
    "The query FindResult is translated to LINQ, so no SqlQuery file is produced. The source's LIKE pattern 'W!_%' with escape '!' becomes EF.Functions.Like(p.ProductName, \"W!_%\", \"!\"). Case sensitivity follows the database collation SQL_Latin1_General_CP1_CI_AS in both versions.",
    "The query class is named FindResultQueries, because a class and a method cannot both be named FindResult in C#. The method keeps the name FindResult and returns IQueryable<ShopProduct> (whole entities) from ctx.Set<ShopProduct>() without executing it.",
    "The query file and the entity file keep the file names FindResult.cs and Shop.cs, chosen by me.",
    "The implicit usings System, System.Collections.Generic and System.Linq are supplied by the caller, so the query file needs only Microsoft.EntityFrameworkCore. The entity file keeps using System; as a harmless duplicate."
  ]
}
```