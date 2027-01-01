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
    public int CustomerId { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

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
    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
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

    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    public string ProductName { get; set; } = null!;

    [Required]
    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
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
  "model": "Claude (Anthropic), large language model; exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains only entity classes and one SQL statement (FindResult.sql); no Dapper query code exists beyond that statement.",
    "Table names for classes other than ShopProduct were not given in the input; they are assumed to be the class names in plural form (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks). ShopProduct maps to ShopProducts as the SQL statement states.",
    "All tables are in schema {{schema}}, written as the Schema argument of each [Table] attribute.",
    "Composite keys are declared with [PrimaryKey] at class level: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Single keys use [Key] on the property named in the input.",
    "Key columns keep Entity Framework Core's default value generation; the input does not state whether they are identity columns. No [DatabaseGenerated] attribute is written.",
    "Non-nullable string properties are marked [Required]; nullable string and int properties are left optional. No [MaxLength] is set because column lengths are unknown.",
    "Decimal properties (ShopOrderLine.UnitPrice, ShopProduct.UnitPrice) carry [Column(TypeName = \"decimal(18,2)\")], an assumed precision that only affects the model, not the rows read.",
    "Column names equal property names, and no foreign keys or navigation properties are declared, because the input has no navigations.",
    "Non-nullable properties are initialised with null! to avoid nullable warnings; Entity Framework Core sets them on load.",
    "FindResult is written in LINQ with EF.Functions.Like(p.ProductName, \"W!_%\", \"!\"), which produces LIKE N'W!_%' ESCAPE N'!' on SQL Server. No FromSqlRaw is used, so no SqlQuery file is emitted. The rows equal those of the SQL statement, which uses the same pattern and escape character.",
    "The method name FindResult equals the input's query name, so the enclosing class is named FindResultQuery, because a C# member cannot have the name of its enclosing type.",
    "The entity classes are in one file, Shop.cs, which carries its own using directives, including System for DateTime and Microsoft.EntityFrameworkCore for [PrimaryKey].",
    "No entity class is marked [Owned], [ComplexType] or [NotMapped]; every class is a mapped entity type.",
    "The query file relies on the implicit System.Linq using for IQueryable and Where, and carries its own using for Microsoft.EntityFrameworkCore for DbContext and EF.Functions."
  ]
}
```