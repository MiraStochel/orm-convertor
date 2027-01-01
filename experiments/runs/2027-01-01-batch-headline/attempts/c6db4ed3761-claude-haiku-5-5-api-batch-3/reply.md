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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultMapper
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx, int extra)
    {
        return ctx.Set<ShopOrderLine>()
            .Where(ol => new[] { 1, 2, extra }.Contains(ol.ProductId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are named and namespaced as in the input (namespace Shop); properties keep the Java field names, which match the column names exactly, so no Column name attributes are needed.",
    "Java Integer and int fields map to non-nullable int, because every mapped column is NOT NULL; nullable columns (ShopCustomers.Notes, ShopDepartments.ParentDepartmentId, ShopOrderLineAllocations.Notes) map to nullable C# types.",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types; the NOT NULL string columns carry [Required] and [MaxLength] matching their declared lengths.",
    "ShopCustomers.CustomerId is IDENTITY and is mapped with DatabaseGeneratedOption.Identity; all other keys are not identity columns and are mapped with DatabaseGeneratedOption.None.",
    "Composite primary keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are declared with the [PrimaryKey] attribute of Microsoft.EntityFrameworkCore on the class, and the key properties carry no [Key] attribute.",
    "DATETIME2(3) is mapped to DateTime with TypeName datetime2(3); DECIMAL(18,4) is mapped to decimal with TypeName decimal(18,4); VARCHAR(32) is mapped to string with TypeName varchar(32).",
    "No navigation properties are declared, and no foreign keys are configured. The foreign-key columns are mapped as plain scalar columns, which is sufficient for the query and keeps the model to attributes alone.",
    "The FindResult query is written in LINQ rather than as raw SQL, so no SqlQuery file is produced. The predicate ProductId IN (1, 2, extra) is written as new[] { 1, 2, extra }.Contains(ol.ProductId); ProductId is NOT NULL, so this matches the source's IN semantics. The query returns whole ShopOrderLine entities and does not run until enumerated.",
    "The ShopMapper.xml result maps are not translated to separate files, because they are used by no statement; their column-to-property mapping is carried by the entity attributes and conventions.",
    "The query class is named FindResultMapper to match the source mapper interface; the file name is FindResultMapper.cs.",
    "The schema placeholder {{schema}} is written in every [Table] attribute, as required, and the source's unqualified {{schema}}.ShopOrderLines reference is represented by the table mapping."
  ]
}
```