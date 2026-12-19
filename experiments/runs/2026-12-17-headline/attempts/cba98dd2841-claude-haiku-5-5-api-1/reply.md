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

public static class FindQuantifiedComparisonOverAnyQuery
{
    public static IQueryable<ShopDepartment> FindQuantifiedComparisonOverAny(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => ctx.Set<ShopDepartment>()
                .Any(c => c.ParentDepartmentId == d.DepartmentId
                          && d.ParentDepartmentId < c.DepartmentId));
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
    "Only the table ShopDepartments is named in the input. The tables for the other six entities (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopProductLinks) were guessed by following the naming pattern of ShopDepartments; they must be checked against the real database.",
    "Column names are taken to equal the Java property names; no [Column] name mapping is used.",
    "Nullability: Java Integer, String, BigDecimal and LocalDateTime map to nullable C# types (int?, string?, decimal?, DateTime?); Java primitives int and boolean map to non-nullable int and bool; key columns are non-nullable int.",
    "Composite keys follow the id elements of the resultMaps: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Single keys are CustomerId, ProductId, DepartmentId and LinkId.",
    "No precision or length is given for decimal or string columns, so no TypeName or MaxLength is set; this affects only schema generation, not reads.",
    "LocalDateTime is mapped to DateTime (datetime2 in SQL Server).",
    "The MyBatis resultMap definitions are not translated as separate artifacts; the entity classes cover their columns and properties.",
    "The only query in the input is findQuantifiedComparisonOverAny, which is rewritten in LINQ. Its SQL predicate 'd.ParentDepartmentId < SOME (subquery)' is equivalent in a WHERE clause to EXISTS over the subquery with the conjunction of the correlation and the comparison, because a row is kept only when the comparison is TRUE under SQL three-valued logic. Therefore no SqlQuery file is needed.",
    "The query method returns whole ShopDepartment entities; the caller reads them by property, so SELECT * is equivalent to reading the mapped columns.",
    "No entity is marked [Owned], [ComplexType] or [NotMapped]; all seven classes are registered by the caller as entity types.",
    "The query class name FindQuantifiedComparisonOverAnyQuery is chosen to avoid a clash with the method name; the method name follows the input exactly."
  ]
}
```