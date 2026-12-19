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
    public string Name { get; set; } = string.Empty;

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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
    public string Name { get; set; } = string.Empty;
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

FILE: FindQuantifiedComparisonOverAny.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindQuantifiedComparisonOverAnyMapper
{
    public static IQueryable<ShopDepartment> FindQuantifiedComparisonOverAny(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>().Where(d =>
            ctx.Set<ShopDepartment>().Any(c =>
                c.ParentDepartmentId == d.DepartmentId
                && d.ParentDepartmentId < c.DepartmentId));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java classes are translated to C# entity classes in namespace Shop with the property names kept as given; the Java package Shop maps to the namespace Shop.",
    "The {{schema}} placeholder is written literally as the Schema of every [Table] attribute; it is not replaced by the translation.",
    "Only scalar properties are mapped; no navigation properties are declared, so the foreign keys of the database are not modelled as relationships.",
    "Single-column primary keys that are not identity columns are marked DatabaseGenerated(None), so Entity Framework Core does not treat them as generated; ShopCustomers.CustomerId is the only identity column.",
    "Composite primary keys are declared with [PrimaryKey] in the column order of the database primary key, and their key properties are also marked DatabaseGenerated(None).",
    "Nullable columns map to nullable types: ShopDepartments.ParentDepartmentId is int?, Notes columns are string?; NOT NULL string columns map to non-nullable string with an empty default.",
    "Column types are given explicitly where the SQL Server type differs from the default mapping: DATETIME2(3) as datetime2(3), DECIMAL(18,4) as decimal(18,4), VARCHAR(32) as varchar(32).",
    "ShopMapper.xml contains only resultMap definitions and no queries; they are represented by the entity attributes and no query file is produced from them.",
    "The only query, FindQuantifiedComparisonOverAny, is written in LINQ, so no SqlQuery file is needed. The method returns whole ShopDepartment entities, which carry exactly the columns of SELECT *.",
    "The correlated subquery 'ParentDepartmentId < SOME (SELECT DepartmentId ... WHERE ParentDepartmentId = d.DepartmentId)' is rewritten as an Any over the child departments with the condition d.ParentDepartmentId < c.DepartmentId. An SQL comparison that is UNKNOWN (for example when ParentDepartmentId is NULL) is excluded by WHERE, and the Any version excludes it in the same way, so the rows are the same.",
    "The query helper class is named FindQuantifiedComparisonOverAnyMapper to match the source mapper; it is not registered as an entity type.",
    "The translation was not compiled or run against the database; the equivalence of the rows is argued from the semantics above."
  ]
}
```