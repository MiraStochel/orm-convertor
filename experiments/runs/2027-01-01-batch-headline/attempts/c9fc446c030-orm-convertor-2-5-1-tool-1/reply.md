FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Keyless]
public class ShopCustomer
{
    [Column("CustomerId")]
    public int? CustomerId { get; set; }

    [Column("Name")]
    public string? Name { get; set; }

    [Column("Notes")]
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
    [Column("CompanyId")]
    public int? CompanyId { get; set; }

    [Column("OrderId")]
    public int? OrderId { get; set; }

    [Column("CustomerId")]
    public int? CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime? PlacedAt { get; set; }

    [Column("IsCancelled")]
    public required bool IsCancelled { get; set; }

}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[Keyless]
public class ShopOrderLine
{
    [Column("CompanyId")]
    public int? CompanyId { get; set; }

    [Column("OrderId")]
    public int? OrderId { get; set; }

    [Column("LineNumber")]
    public int? LineNumber { get; set; }

    [Column("ProductId")]
    public int? ProductId { get; set; }

    [Column("Description")]
    public string? Description { get; set; }

    [Column("Quantity")]
    public required int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal? UnitPrice { get; set; }

}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[Keyless]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    public int? CompanyId { get; set; }

    [Column("OrderId")]
    public int? OrderId { get; set; }

    [Column("LineNumber")]
    public int? LineNumber { get; set; }

    [Column("AllocationId")]
    public int? AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public required int AllocatedQuantity { get; set; }

    [Column("Notes")]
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
    [Column("ProductId")]
    public int? ProductId { get; set; }

    [Column("ProductName")]
    public string? ProductName { get; set; }

    [Column("Sku")]
    public string? Sku { get; set; }

    [Column("UnitPrice")]
    public decimal? UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [Column("DepartmentId")]
    public int? DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
    public string? Name { get; set; }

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
    [Column("LinkId")]
    public int? LinkId { get; set; }

    [Column("FromProductId")]
    public int? FromProductId { get; set; }

    [Column("ToProductId")]
    public int? ToProductId { get; set; }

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
public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
{
    return ctx.Set<ShopOrderLine>()
        .Where(ol => ctx.Set<ShopOrderLineAllocation>().Join(ctx.Set<ShopOrder>(), a => new { a.CompanyId, a.OrderId }, o => new { o.CompanyId, o.OrderId }, (a, o) => new { a, o }).Where(t => t.a.CompanyId == ol.CompanyId && t.a.CompanyId != null && t.a.OrderId == ol.OrderId && t.a.OrderId != null && t.a.LineNumber == ol.LineNumber && t.a.LineNumber != null && t.o.CustomerId > 1).Any());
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
    "Incompleteness (ShopCustomer, unit ShopMapper.xml, artifact XML): The source marks CustomerId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrder, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrderLine, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId, LineNumber as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrderLineAllocation, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId, LineNumber, AllocationId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopProduct, unit ShopMapper.xml, artifact XML): The source marks ProductId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopDepartment, unit ShopMapper.xml, artifact XML): The source marks DepartmentId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopProductLink, unit ShopMapper.xml, artifact XML): The source marks LinkId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Convention (ShopOrder, unit FindResultMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.ShopOrders', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (ShopOrderLine, unit FindResultMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.ShopOrderLines', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (ShopOrderLineAllocation, unit FindResultMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.ShopOrderLineAllocations', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Loss (query findResult, unit FindResultMapper.xml, artifact XML): The statement states resultType=\"ShopOrderLine\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table."
  ]
}
```
