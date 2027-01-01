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
[PrimaryKey("CompanyId", "OrderId")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => (int)p.UnitPrice > 100)
            .Select(p => new
            {
                ProductId = p.ProductId,
                Label = "#" + p.ProductId.ToString() + " " + p.ProductName
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not determined by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are all placed in one file, Shop.cs, in namespace Shop; each class is mapped with [Table] and schema {{schema}}, with scalar properties only; no navigation properties or relationship configuration are added, so the foreign keys of the database are not mapped.",
    "Composite keys are declared with [PrimaryKey] on the class, in the order of the source composite-id; the composite-key entities carry no identity generation, as in the source.",
    "ShopCustomer.CustomerId is an identity column; ShopProduct, ShopDepartment and ShopProductLink have assigned keys, so their key is marked DatabaseGenerated None.",
    "Column types are stated explicitly where the database type differs from the default mapping: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku (non-Unicode, as AnsiString in the source).",
    "Non-nullable string properties are initialised with null! and marked Required, so that the nullable reference type warnings are avoided and the NOT NULL columns are mapped as required; nullable columns use string? with MaxLength.",
    "The HQL cast(p.UnitPrice as int) is taken to equal the SQL Server CAST to int, which truncates toward zero; the C# explicit conversion (int) is translated by Entity Framework Core to the same CAST.",
    "The HQL concat of '#', the integer ProductId as string, a space and ProductName is taken to produce the same text as the C# string concatenation with int.ToString(); ProductName is NOT NULL, so no null handling differs.",
    "FindResult returns the non-generic IQueryable of an anonymous type with members ProductId and Label, because the output is a projection and the caller reads it by these names; the query class is FindResultQuery, since the method name FindResult is fixed by the source query name.",
    "The query is written in LINQ, so no SqlQuery file is needed; no DbContext class, configuration or connection string is included.",
    "The input's Notes column in ShopCustomers and ShopOrderLineAllocations is mapped as nullable with MaxLength 400 and 400 respectively, as in the table definitions."
  ]
}
```