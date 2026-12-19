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
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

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
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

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
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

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

FILE: FindDistinctProjection.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDistinctProjectionQuery
{
    public sealed class ProductIdRow
    {
        public int? ProductId { get; set; }
    }

    public static IQueryable<ProductIdRow> FindDistinctProjection(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new ProductIdRow { ProductId = ol.ProductId })
            .Distinct();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only ShopOrderLines is named in the input SQL. The other table names are assumed to follow the same plural pattern: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Every table is placed in the schema {{schema}} through the Schema argument of the Table attribute.",
    "Column names equal the property names, as the MyBatis resultMaps map them one to one, so no Column attributes are needed.",
    "Java int maps to C# int and Java boolean to bool (non-nullable). Java Integer, String, BigDecimal and LocalDateTime map to nullable C# types (int?, string?, decimal?, DateTime?), since the database nullability is unknown and nullable CLR types read NULL safely.",
    "Primary keys follow the MyBatis id elements: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Single keys are CustomerId, ProductId, DepartmentId, LinkId. Key properties are non-nullable int.",
    "Composite keys use [PrimaryKey] with the id order of the MyBatis resultMaps. Single keys use [Key].",
    "No DatabaseGenerated attribute is added, so EF Core applies its default key generation. This does not affect the read queries.",
    "BigDecimal columns use EF Core's default decimal mapping, since the precision and scale of the database columns are unknown. Reading values is not affected.",
    "No navigation properties or foreign keys are defined; the MyBatis mappers contain no associations.",
    "The query is written in LINQ, not as raw SQL, so no SqlQuery file is produced. It returns SELECT DISTINCT ProductId from ShopOrderLines, projected onto the nested public class ProductIdRow (int? ProductId), which is needed because an anonymous type cannot be named in the method signature.",
    "The nested class ProductIdRow sits inside the static class FindDistinctProjectionQuery. The method name FindDistinctProjection is kept as the source query name.",
    "The result type of the source query is ShopOrderLine, but only ProductId is selected, so the projection contains only ProductId.",
    "No tool, search, file access or external source was used. No context beyond this message was supplied."
  ]
}
```