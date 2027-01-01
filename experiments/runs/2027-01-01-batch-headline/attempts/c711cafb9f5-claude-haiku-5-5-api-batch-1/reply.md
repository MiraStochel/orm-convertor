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
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written unchanged in every [Table] attribute (Schema = \"{{schema}}\").",
    "All six entity classes are kept in one entity file, Shop.cs, which keeps the input file name. Each class maps to the table of the same name with the 'Shop' prefix removed from the class name only where the table name is the plural form (ShopCustomer -> ShopCustomers, and so on).",
    "No navigation properties and no fluent configuration are added. The foreign keys of the database are therefore not modelled by EF Core; this does not change which rows a read returns, since the input has no navigations either.",
    "ShopCustomers.CustomerId is an IDENTITY column and is mapped as [DatabaseGenerated(Identity)]. Every other key column in the DDL is a plain INT NOT NULL without IDENTITY and is mapped as [DatabaseGenerated(None)], so EF Core does not treat it as generated.",
    "Composite keys are declared with the [PrimaryKey] class attribute in the order of the DDL primary key constraints.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; their NOT NULL columns are marked [Required] and their lengths with [MaxLength].",
    "DECIMAL(18,4) columns are mapped with [Column(TypeName = \"decimal(18,4)\")], DATETIME2(3) with [Column(TypeName = \"datetime2(3)\")] and VARCHAR(32) with [Column(TypeName = \"varchar(32)\")], so the types in the model match the tables.",
    "The using directive for System in Shop.cs is kept as in the input; it duplicates the implicit global using of the caller, which is assumed to produce no error.",
    "FindResult is written in LINQ, not as SQL through FromSqlRaw, so no SqlQuery file is produced. The SQL predicate 'LIKE ... ESCAPE !' is translated with EF.Functions.Like(matchExpression, pattern, escapeCharacter) using the escape character '!' and the pattern 'W!_%', which matches names that begin with the two characters 'W' and '_'.",
    "The LIKE comparison uses the collation of the database column (SQL_Latin1_General_CP1_CI_AS), exactly as the source SQL does, so the case-insensitive matching is the same.",
    "The query method returns the ShopProduct entities as tracked instances and does not project columns, which matches the SELECT * of the source.",
    "The query class is named FindResultQueries, because the method is named FindResult and a class with the same name as its method is avoided. The caller registers only the public entity classes, so this class is not registered."
  ]
}
```