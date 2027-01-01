FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    public string? Name { get; set; }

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

    public int? CustomerId { get; set; }

    public DateTime? PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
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

    public int? ProductId { get; set; }

    public string? Description { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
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
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? Sku { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? UnitPrice { get; set; }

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
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string? Name { get; set; }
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
    public int LinkId { get; set; }

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx, int extra)
    {
        var productIds = new List<int?> { 1, 2, extra };

        return ctx.Set<ShopOrderLine>()
            .Where(ol => productIds.Contains(ol.ProductId));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table of ShopOrderLine is {{schema}}.ShopOrderLines, taken from the SQL of FindResultMapper.xml.",
    "The other table names are not in the input; they are guessed as the plural of the class name (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks). Only FindResult is run by the caller, so these guesses do not affect its rows.",
    "Column names equal the Java field names, as the resultMap column and property attributes show; no [Column] name is needed.",
    "Key columns are the resultMap id elements: (CompanyId, OrderId) for ShopOrder; (CompanyId, OrderId, LineNumber) for ShopOrderLine; (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation; one key for ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink. Composite keys use [PrimaryKey] on the class; single keys use [Key].",
    "Java Integer, String, BigDecimal and LocalDateTime non-key fields are mapped to nullable C# types (int?, string?, decimal?, DateTime?). Java primitives (int, boolean) map to non-nullable types, and the columns are assumed NOT NULL. Quantity, IsCancelled and the key columns rely on this assumption; a NULL in such a column would make EF Core throw, whereas MyBatis would leave the primitive at its default.",
    "The decimal columns are given TypeName decimal(18,2) because the input states no precision or scale. This affects only the model; values read from the database are unchanged.",
    "FindResult is written in LINQ, not FromSqlRaw, so no SqlQuery file is produced. The SQL predicate ProductId IN (1, 2, @extra) is reproduced by a List<int?>.Contains; both give the same rows because no list element is NULL.",
    "A List<int?> is used instead of an array so that the C# 14 first-class span overload resolution does not pick MemoryExtensions.Contains, which cannot be translated into an expression tree.",
    "The query class is named FindResultQuery because a class named FindResult with a method named FindResult would be invalid C#.",
    "The Java package Shop is used as the C# namespace Shop.",
    "No navigation properties are defined, so EF Core infers no relationships; the self-reference of ShopDepartment.ParentDepartmentId is a plain scalar column.",
    "The resultMaps of ShopMapper.xml are not used by any query in the input, so they produce no query files; their types are translated as entity classes.",
    "Int single keys use the EF Core default conventions; this affects only inserts and updates, which the translation does not perform.",
    "The SELECT * of the source is replaced by entity materialization of all seven mapped columns, which is the same column set as the entity class."
  ]
}
```