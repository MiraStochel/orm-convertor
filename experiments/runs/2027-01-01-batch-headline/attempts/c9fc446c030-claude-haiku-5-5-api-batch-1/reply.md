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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        IQueryable<ShopOrderLine> orderLines = ctx.Set<ShopOrderLine>();
        IQueryable<ShopOrderLineAllocation> allocations = ctx.Set<ShopOrderLineAllocation>();
        IQueryable<ShopOrder> orders = ctx.Set<ShopOrder>();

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
  "model": "Claude (Anthropic large language model); exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input names only ShopOrders, ShopOrderLines and ShopOrderLineAllocations as tables. The tables for ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink are assumed to be ShopCustomers, ShopProducts, ShopDepartments and ShopProductLinks, by analogy with the named tables.",
    "Every column has the name of its Java property, as the resultMap elements state, so no [Column] attribute is written.",
    "Primary keys follow the id elements of the resultMaps: ShopCustomer (CustomerId), ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId), ShopProduct (ProductId), ShopDepartment (DepartmentId), ShopProductLink (LinkId).",
    "Single-column keys carry [Key] with no [DatabaseGenerated]; EF Core conventions apply to value generation. This does not affect reads.",
    "Key properties are typed int, because key columns cannot be NULL. Other Java Integer fields map to int?, Java int and boolean to int and bool, BigDecimal to decimal?, LocalDateTime to DateTime?, and String to string?, since Java objects may hold null. Store types for decimal are left to the EF Core default.",
    "The resultMap elements of ShopMapper.xml are represented by the entity attributes, so no separate file is produced for them. ShopMapper.xml has no query to translate.",
    "FindResult is translated to LINQ rather than FromSqlRaw, so no SqlQuery file is needed. The EXISTS with its inner join becomes nested Any calls; the inner join's matching condition is carried into the nested Any as an existence test, which is equivalent.",
    "The SELECT * of ShopOrderLines is assumed to return exactly the seven fields read by the caller. The entity exposes those seven properties.",
    "The nested queries use local IQueryable variables created from ctx.Set<T>() before the expression, so EF Core treats them as query roots.",
    "The entity classes have no navigation properties or foreign keys, because the input states no relationships.",
    "The ShopCustomer and ShopOrder fields that are not used by FindResult are still mapped, so the entity set matches the Java classes."
  ]
}
```