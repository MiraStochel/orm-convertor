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

FILE: FindGroupingByAnExpression.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindGroupingByAnExpressionQueries
{
    public static IQueryable FindGroupingByAnExpression(DbContext ctx)
    {
        return ctx.Set<ShopOrder>()
            .Where(o => o.CustomerId > 0)
            .GroupBy(o => new
            {
                PlacedYear = o.PlacedAt.Value.Year,
                o.CompanyId,
                KeyAccount = o.CustomerId == 1 ? 1 : 0
            })
            .Select(g => new
            {
                g.Key.PlacedYear,
                g.Key.CompanyId,
                g.Key.KeyAccount,
                OrderCount = g.Count()
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input names no tables except ShopOrders (in the SQL text). The other tables are assumed to be ShopCustomers, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks, in the schema {{schema}}.",
    "Column names equal the property names, as the MyBatis resultMap column/property pairs state.",
    "Java Integer and BigDecimal and String and LocalDateTime fields that are not keys are mapped to nullable CLR types (int?, decimal?, string?, DateTime?), because the input gives no nullability. Java primitives (boolean, int) are mapped to bool and int, which are non-nullable.",
    "Key properties are non-nullable. Single-column keys use [Key]; composite keys use [PrimaryKey] with the key properties in the order of the MyBatis id elements.",
    "No DatabaseGenerated attribute is written, so Entity Framework Core's conventions apply to key generation. This affects inserts only, not the queries.",
    "No column type is given for the decimal properties, so Entity Framework Core's default decimal mapping applies. This affects schema generation only, not reads.",
    "The MyBatis resultMap elements are not used by any query except through their entity types, so each becomes an entity class with the same mapping; no navigation properties are added. ParentDepartmentId is kept as a plain scalar.",
    "The query FindGroupingByAnExpression is translated to LINQ, not to FromSqlRaw, so no SqlQuery file is written. Its projection is an anonymous type, so the method returns the non-generic IQueryable.",
    "PlacedYear uses PlacedAt.Value.Year, which Entity Framework Core translates to DATEPART(year, ...), the same value as SQL Server's YEAR(). KeyAccount uses a conditional expression that Entity Framework Core translates to CASE WHEN ... END. The filter CustomerId > 0 excludes NULL CustomerId values, as the SQL does.",
    "The grouping by a CASE expression that contains parameters is assumed to be translated into a valid SQL Server GROUP BY; this was not verified by running the code.",
    "The namespace Shop is used for all files, as the input package states. The query class name FindGroupingByAnExpressionQueries is chosen to be distinct from the method name."
  ]
}
```