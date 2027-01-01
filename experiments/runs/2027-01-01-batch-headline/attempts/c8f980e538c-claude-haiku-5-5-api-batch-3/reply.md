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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        var orderLines = ctx.Set<ShopOrderLine>();
        var allocations = ctx.Set<ShopOrderLineAllocation>();
        var orders = ctx.Set<ShopOrder>();

        return orderLines.Where(ol =>
            allocations.Any(a =>
                a.CompanyId == ol.CompanyId &&
                a.OrderId == ol.OrderId &&
                a.LineNumber == ol.LineNumber &&
                orders.Any(o =>
                    o.CompanyId == a.CompanyId &&
                    o.OrderId == a.OrderId &&
                    o.CustomerId > 1)));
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
    "Only one query exists in the input: findResult in FindResultMapper.xml. It becomes the single CSharpQuery file FindResult.cs, and no SqlQuery file is needed because it is written in LINQ rather than FromSqlRaw.",
    "The resultMap entries in ShopMapper.xml do not define queries; they are represented only by the entity classes, which map the tables directly.",
    "The SELECT * of findResult is read as a whole ShopOrderLine entity with all seven columns of ShopOrderLines.",
    "The EXISTS with the inner join to ShopOrders is rewritten as nested Any calls. Because the join is on the primary key (CompanyId, OrderId) of ShopOrders, the nested Any gives the same rows as the source EXISTS.",
    "The three Set<T>() calls are stored in local IQueryable variables before the query, so that the DbContext is not referenced inside the expression tree.",
    "The query class is named FindResultQuery, and its method is named FindResult as the input query is named.",
    "Navigation properties are not added. Foreign keys are mapped only as scalar properties, and no relationship is configured, because no query needs them and the caller forbids fluent configuration.",
    "Each entity is mapped to its table in the schema placeholder {{schema}} with the Table attribute.",
    "Single-column primary keys of ShopCustomers.CustomerId use identity. All other primary keys are declared DatabaseGenerated None, because the input tables have no identity on them.",
    "Composite primary keys use the PrimaryKey attribute, with the column properties listed in key order.",
    "DECIMAL(18,4) is mapped with the type name decimal(18,4), DATETIME2(3) with datetime2(3), and VARCHAR(32) with varchar(32), so that the mapped types match the database columns rather than the EF Core defaults.",
    "Nullable columns map to nullable C# types (string? and int?). NOT NULL string columns are non-nullable and carry the Required attribute, and their initializers are = null!.",
    "Java Integer and int non-null fields map to C# int, Java boolean maps to bool, Java BigDecimal maps to decimal, and Java LocalDateTime maps to DateTime.",
    "The entity files use the implicit System namespace for DateTime and string types, as the caller supplies System through its implicit usings.",
    "The caller registers every entity class in the entity files, and the query class is not an entity type."
  ]
}
```