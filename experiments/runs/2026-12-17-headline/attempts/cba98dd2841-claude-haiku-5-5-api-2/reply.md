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

    public System.DateTime? PlacedAt { get; set; }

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

    [Column(TypeName = "decimal(18, 2)")]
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

    [Column(TypeName = "decimal(18, 2)")]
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

FILE: FindQuantifiedComparisonOverAny.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindQuantifiedComparisonOverAnyMapper
{
    public static IQueryable<ShopDepartment> FindQuantifiedComparisonOverAny(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => ctx.Set<ShopDepartment>()
                .Where(c => c.ParentDepartmentId == d.DepartmentId)
                .Select(c => c.DepartmentId)
                .Any(x => d.ParentDepartmentId < x));
    }
}
```

REPORT:

```json
{
  "model": "Claude, an AI model by Anthropic (exact version not stated in my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input names only the table ShopDepartments. The table names of the other six entities were inferred as ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts and ShopProductLinks, following the class names.",
    "All tables are in the schema {{schema}}, written as the Schema argument of each [Table] attribute.",
    "Column names equal the Java field names, as the MyBatis resultMaps map them, so no [Column] name arguments are needed.",
    "Key properties are the id elements of the resultMaps: CustomerId, DepartmentId, ProductId, LinkId are single keys ([Key]); ShopOrder uses (CompanyId, OrderId), ShopOrderLine uses (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId), each through [PrimaryKey].",
    "Java Integer non-key fields map to nullable C# types (int?, string?), so that reads succeed whether or not the columns allow NULL. Java primitives int and boolean map to non-nullable int and bool, which assumes NOT NULL columns.",
    "Java LocalDateTime maps to System.DateTime?, BigDecimal to decimal? with [Column(TypeName = \"decimal(18, 2)\")], which is an assumed SQL Server type; it does not change the values read.",
    "No [DatabaseGenerated] attribute is written: the identity behaviour of the keys is unknown and matters only for inserts, not for the queries.",
    "The entity files write System.DateTime fully qualified, so they need no using directive for System.",
    "The only query, findQuantifiedComparisonOverAny, is written in LINQ rather than FromSqlRaw, so no SqlQuery file is needed. The LINQ form is ctx.Set<ShopDepartment>() filtered by an Any over the children of each department with the predicate d.ParentDepartmentId < child.DepartmentId, which is the EXISTS form of the < SOME comparison. A NULL ParentDepartmentId yields no match, as in the source SQL.",
    "The other resultMaps have no queries, so the translation has one query file only.",
    "The static class holding the query method is named FindQuantifiedComparisonOverAnyMapper, after the mapper it comes from. The method name FindQuantifiedComparisonOverAny is kept as the source query id.",
    "The query file relies on the implicit System.Linq using supplied by the caller for IQueryable and the Any extension method."
  ]
}
```