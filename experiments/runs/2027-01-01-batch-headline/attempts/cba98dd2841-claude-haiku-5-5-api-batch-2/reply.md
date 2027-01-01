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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopDepartment> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>().Where(d =>
            ctx.Set<ShopDepartment>().Any(c =>
                c.ParentDepartmentId == d.DepartmentId &&
                d.ParentDepartmentId < c.DepartmentId));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopDepartments appears in the input as a table name. The other table names are assumed to be the plural of the class names: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopProductLinks. The schema is {{schema}} everywhere.",
    "Column names equal the Java property names, so no [Column] attributes are written.",
    "The namespace Shop comes from the Java package Shop.",
    "Key columns are non-nullable (int). Java Integer, String, BigDecimal and LocalDateTime non-key fields are nullable (int?, string?, decimal?, DateTime?). Java primitive int and boolean fields are non-nullable (int, bool).",
    "Primary keys follow the id elements of the resultMaps in ShopMapper.xml: ShopCustomer (CustomerId); ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopProduct (ProductId); ShopDepartment (DepartmentId); ShopProductLink (LinkId). Composite keys use [PrimaryKey] on the class.",
    "No DatabaseGenerated, MaxLength, Required or TypeName attributes are written, because the input gives no identity, length, precision or nullability information. Reads do not depend on these attributes.",
    "ShopMapper.xml contains no SQL statements, only resultMaps, so it produces no query file. Its mappings are represented by the entity attributes.",
    "The FindResult SQL (SELECT * ... WHERE d.ParentDepartmentId < SOME (SELECT c.DepartmentId ... WHERE c.ParentDepartmentId = d.DepartmentId)) is written in LINQ, not as FromSqlRaw, so no SqlQuery file is produced. The SOME subquery is equivalent to an EXISTS with the comparison inside the predicate. A NULL ParentDepartmentId gives unknown in both forms and the row is excluded in both.",
    "The method FindResult takes only DbContext ctx, as the caller requires. It returns IQueryable<ShopDepartment>, so the rows are whole ShopDepartment entities.",
    "The query class is named FindResultQuery, since the public class name was not specified. The file names are my choice; only their extensions are fixed by the role.",
    "The entity classes contain no behaviour beyond the mapping, and no Java getters or setters are translated."
  ]
}
```