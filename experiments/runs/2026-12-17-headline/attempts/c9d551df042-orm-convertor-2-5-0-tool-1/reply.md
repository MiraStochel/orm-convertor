FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopCustomer
{
    public required int CustomerId { get; set; }

    public required string Name { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopOrder
{
    public required int CompanyId { get; set; }

    public required int OrderId { get; set; }

    public required int CustomerId { get; set; }

    public required DateTime PlacedAt { get; set; }

    public required bool IsCancelled { get; set; }

}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopOrderLine
{
    public required int CompanyId { get; set; }

    public required int OrderId { get; set; }

    public required int LineNumber { get; set; }

    public required int ProductId { get; set; }

    public required string Description { get; set; }

    public required int Quantity { get; set; }

    public required decimal UnitPrice { get; set; }

}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopOrderLineAllocation
{
    public required int CompanyId { get; set; }

    public required int OrderId { get; set; }

    public required int LineNumber { get; set; }

    public required int AllocationId { get; set; }

    public required int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopProduct
{
    public required int ProductId { get; set; }

    public required string ProductName { get; set; }

    public required string Sku { get; set; }

    public required decimal UnitPrice { get; set; }

    public required bool IsDiscontinued { get; set; }

}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopDepartment
{
    public required int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public required string Name { get; set; }

}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopProductLink
{
    public required int LinkId { get; set; }

    public required int FromProductId { get; set; }

    public required int ToProductId { get; set; }

}
```

FILE: CSharpQuery.cs | CSharpQuery
```csharp
public static IQueryable FindListAggregationOverACorrelatedSubquery(DbContext ctx)
{
    return ctx.Set<ShopProduct>()
        .Where(p => p.UnitPrice > 20)
        .Select(p => new { ProductId = p.ProductId, ProductName = p.ProductName, Descriptions = ctx.Set<ShopOrderLine>().Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 2).GroupBy(ol => 1).Select(g => string.Join("; ", g.OrderBy(ol => ol.LineNumber).Select(ol => ol.Description))).Max() });
}
```

REPORT:
```json
{
  "model": "tool 2.5.0",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Convention (ShopProduct, query FindListAggregationOverACorrelatedSubquery, unit FindListAggregationOverACorrelatedSubquery.sql, artifact CSharpQuery): No entity was mapped to table '{{schema}}.ShopProducts', so the entity name 'ShopProduct' was derived from it.",
    "Convention (ShopOrderLine, query FindListAggregationOverACorrelatedSubquery, unit FindListAggregationOverACorrelatedSubquery.sql, artifact CSharpQuery): No entity was mapped to table '{{schema}}.ShopOrderLines', so the entity name 'ShopOrderLine' was derived from it."
  ]
}
```
