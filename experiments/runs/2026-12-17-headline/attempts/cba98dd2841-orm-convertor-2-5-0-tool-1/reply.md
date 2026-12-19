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

FILE: CSharpQuery.cs | CSharpQuery
```csharp
public static IQueryable<ShopDepartment> FindQuantifiedComparisonOverAny(DbContext ctx)
{
    return ctx.Set<ShopDepartment>()
        .Where(d => ctx.Set<ShopDepartment>().Where(c => c.ParentDepartmentId == d.DepartmentId && c.ParentDepartmentId != null).Select(c => c.DepartmentId).Any(v => d.ParentDepartmentId < v));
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
    "Incompleteness (ShopCustomer, unit ShopMapper.xml, artifact XML): The source marks CustomerId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrder, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrderLine, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId, LineNumber as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrderLineAllocation, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId, LineNumber, AllocationId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopProduct, unit ShopMapper.xml, artifact XML): The source marks ProductId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopDepartment, unit ShopMapper.xml, artifact XML): The source marks DepartmentId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopProductLink, unit ShopMapper.xml, artifact XML): The source marks LinkId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Loss (query findQuantifiedComparisonOverAny, unit FindQuantifiedComparisonOverAnyMapper.xml, artifact XML): The statement states resultType=\"ShopDepartment\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Convention (ShopDepartment, query findQuantifiedComparisonOverAny, unit FindQuantifiedComparisonOverAnyMapper.xml, artifact CSharpQuery): No entity was mapped to table '{{schema}}.ShopDepartments', so the entity name 'ShopDepartment' was derived from it.",
    "Convention (ShopDepartment, query findQuantifiedComparisonOverAny, unit FindQuantifiedComparisonOverAnyMapper.xml, artifact CSharpQuery): No entity was mapped to table '{{schema}}.ShopDepartments', so the entity name 'ShopDepartment' was derived from it."
  ]
}
```
