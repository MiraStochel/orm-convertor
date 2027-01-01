FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId", TypeName="int")]
    public required int CustomerId { get; set; }

    [Column("Name", TypeName="nvarchar")]
    public required string Name { get; set; }

    [Column("Notes", TypeName="nvarchar")]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId", TypeName="int")]
    public required int CompanyId { get; set; }

    [Column("OrderId", TypeName="int")]
    public required int OrderId { get; set; }

    [Column("CustomerId", TypeName="int")]
    public required int CustomerId { get; set; }

    [Column("PlacedAt", TypeName="datetime2")]
    public required DateTime PlacedAt { get; set; }

    [Column("IsCancelled", TypeName="bit")]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId", TypeName="int")]
    public required int CompanyId { get; set; }

    [Column("OrderId", TypeName="int")]
    public required int OrderId { get; set; }

    [Column("LineNumber", TypeName="int")]
    public required int LineNumber { get; set; }

    [Column("ProductId", TypeName="int")]
    public required int ProductId { get; set; }

    [Column("Description", TypeName="nvarchar")]
    public required string Description { get; set; }

    [Column("Quantity", TypeName="int")]
    public required int Quantity { get; set; }

    [Column("UnitPrice", TypeName="decimal")]
    public required decimal UnitPrice { get; set; }

}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId", TypeName="int")]
    public required int CompanyId { get; set; }

    [Column("OrderId", TypeName="int")]
    public required int OrderId { get; set; }

    [Column("LineNumber", TypeName="int")]
    public required int LineNumber { get; set; }

    [Column("AllocationId", TypeName="int")]
    public required int AllocationId { get; set; }

    [Column("AllocatedQuantity", TypeName="int")]
    public required int AllocatedQuantity { get; set; }

    [Column("Notes", TypeName="nvarchar")]
    public string? Notes { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int ProductId { get; set; }

    [Column("ProductName", TypeName="nvarchar")]
    public required string ProductName { get; set; }

    [Column("Sku", TypeName="varchar")]
    public required string Sku { get; set; }

    [Column("UnitPrice", TypeName="decimal")]
    public required decimal UnitPrice { get; set; }

    [Column("IsDiscontinued", TypeName="bit")]
    public required bool IsDiscontinued { get; set; }

}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int DepartmentId { get; set; }

    [Column("ParentDepartmentId", TypeName="int")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name", TypeName="nvarchar")]
    public required string Name { get; set; }

}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int LinkId { get; set; }

    [Column("FromProductId", TypeName="int")]
    public required int FromProductId { get; set; }

    [Column("ToProductId", TypeName="int")]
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
    return ctx.Set<ShopOrderLine>()
        .GroupBy(ol => ol.ProductId)
        .OrderByDescending(g => g.Count())
        .ThenBy(g => g.Key)
        .Select(g => new { ProductId = g.Key, Lines = g.Count() });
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
    "Loss (ShopCustomer.CustomerId, artifact CSharpEntity): EF Core pins an IDENTITY column only through the fluent UseIdentityColumn, which the artifact does not use; the key is generated on add and the provider's default strategy makes the column IDENTITY, but a model-level UseHiLo() or UseKeySequences() would change that (decision 187)."
  ]
}
```
