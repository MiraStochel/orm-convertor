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

[Table("ShopOrders", Schema = "{{schema}}")]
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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
public static IQueryable FindResult(DbContext ctx)
{
    return ctx.Set<ShopOrder>()
        .Where(o => o.CustomerId > 0)
        .GroupBy(o => new { PlacedYear = o.PlacedAt.Year, o.CompanyId, KeyAccount = (o.CustomerId == 1 ? 1 : 0) })
        .Select(g => new { PlacedYear = g.Key.PlacedYear, CompanyId = g.Key.CompanyId, KeyAccount = g.Key.KeyAccount, OrderCount = g.Count() });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Convention (ShopOrder, unit FindResult.sql): The source maps the entity to no table; it was mapped to '{{schema}}.ShopOrders', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264)."
  ]
}
```
