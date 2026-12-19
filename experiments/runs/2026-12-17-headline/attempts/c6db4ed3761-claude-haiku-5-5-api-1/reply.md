FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

FILE: FindInListWithABoundValueMapper.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindInListWithABoundValueMapper
{
    public static IQueryable<ShopOrderLine> FindInListWithABoundValue(DbContext ctx, int extra)
        => ctx.Set<ShopOrderLine>().Where(ol => new[] { 1, 2, extra }.Contains(ol.ProductId));
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped to its own entity with [Table(name, Schema = \"{{schema}}\")]; table names are the names in the DDL (ShopCustomers, ShopProducts, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks), and the entity class names are the Java class names.",
    "Composite primary keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are declared with [PrimaryKey] on the class; the primary-key properties carry no [Key].",
    "ShopCustomers.CustomerId is an IDENTITY column and is marked [DatabaseGenerated(Identity)]; the single-column integer keys of ShopProducts, ShopDepartments and ShopProductLinks are not identity in the DDL and are marked [DatabaseGenerated(None)] so that EF Core does not treat them as generated.",
    "Column types are set explicitly where EF Core's default would differ: datetime2(3) for PlacedAt, decimal(18,4) for UnitPrice columns, varchar(32) for Sku; NVARCHAR lengths are set with [MaxLength]. Non-nullable NVARCHAR columns are required (non-nullable C# strings with [Required]), nullable ones are C# nullable strings or int?.",
    "Java Integer columns that the DDL declares NOT NULL are mapped to int; ParentDepartmentId, which is NULL in the DDL, is mapped to int?. The Java boolean fields are mapped to bool (BIT).",
    "No navigation properties and no fluent configuration are added: the foreign keys of the DDL are not modelled, because the queries only read scalar columns of a single table.",
    "The MyBatis resultMap elements in ShopMapper.xml only map columns to properties; they are represented by the entity attributes and produce no query file. The MyBatis select in FindInListWithABoundValueMapper.xml (SELECT * with IN (1, 2, #{extra})) is translated as a LINQ query, so no SqlQuery file is needed.",
    "The IN list is written as a LINQ Contains over an array holding the constants 1 and 2 and the parameter extra; EF Core translates it to an SQL IN list over ShopOrderLines.ProductId, which returns the same rows as the MyBatis statement.",
    "The method returns IQueryable<ShopOrderLine> without an ordering, since the source query has no ORDER BY and the order of rows is not compared.",
    "The namespace Shop is kept for all files, as in the Java package; the query class is named FindInListWithABoundValueMapper, the Java interface name, in the file FindInListWithABoundValueMapper.cs.",
    "Java field names are kept as C# property names (CompanyId, OrderId, and so on), since the input names them that way and no spelling change is required by EF Core."
  ]
}
```