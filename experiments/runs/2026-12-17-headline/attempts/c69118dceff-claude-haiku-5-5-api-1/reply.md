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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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

FILE: FindDistinctProjectionMapper.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDistinctProjectionMapper
{
    public sealed class FindDistinctProjectionRow
    {
        public int ProductId { get; set; }
    }

    public static IQueryable<FindDistinctProjectionRow> FindDistinctProjection(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new FindDistinctProjectionRow { ProductId = ol.ProductId })
            .Distinct();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Seven entity classes, one per table, carry the Java names and property names; each maps to its table in schema {{schema}} via [Table] with Schema = \"{{schema}}\".",
    "No navigation properties or foreign-key attributes are added, because the MyBatis input has no associations; the foreign keys exist only in the database and the query does not need them.",
    "Single-column keys use [Key]; the composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations use the class-level [PrimaryKey] attribute, with no [Key] on their properties.",
    "Only ShopCustomers.CustomerId is an identity column; all other key properties are marked DatabaseGenerated None.",
    "NOT NULL string columns are non-nullable C# strings with [Required] and [MaxLength]; NULL columns are nullable C# types (string?, int?).",
    "Java Integer and int fields mapped to NOT NULL columns become int; Java BigDecimal becomes decimal with explicit SQL types decimal(18,4); LocalDateTime becomes DateTime with datetime2(3); the VARCHAR(32) column Sku uses varchar(32) explicitly.",
    "The MyBatis resultMap definitions are represented by the entity classes; they need no separate classes.",
    "The query findDistinctProjection is written in LINQ, so no SqlQuery file is needed. Method name FindDistinctProjection and static class name FindDistinctProjectionMapper follow the mapper file name and PascalCase convention.",
    "The projection is returned as a nested public class FindDistinctProjectionRow with one property ProductId, because an anonymous type cannot appear in a public method signature; the nested class is not an entity type and is not registered.",
    "The query translates to SELECT DISTINCT over ShopOrderLines.ProductId; the source's other ShopOrderLine fields are not part of the projection and are not compared.",
    "The MyBatis SQL schema placeholder is kept literally as {{schema}} in all table annotations, as the rules require.",
    "The file ShopOrder.cs uses the class name ShopOrder, which is the entity for table ShopOrders; the Java class names are used as C# class names unchanged."
  ]
}
```