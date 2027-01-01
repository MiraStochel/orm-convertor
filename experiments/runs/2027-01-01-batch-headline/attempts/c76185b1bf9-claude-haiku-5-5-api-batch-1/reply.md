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
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new { ProductId = ol.ProductId })
            .Distinct();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query in the input is findResult in FindResultMapper.xml; the resultMaps in ShopMapper.xml are not queries, so only one query file is produced and no SqlQuery file is needed, because the query is translated to LINQ.",
    "The table of ShopOrderLine is ShopOrderLines, as the SQL of findResult names it. The tables of the other entity classes are not named in the input; they were assumed to be ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks, all in the schema {{schema}}.",
    "The {{schema}} placeholder is written literally in every Table attribute, as the rules require.",
    "Java Integer and boolean-wrapper fields that are not keys are mapped to nullable C# types (int?, DateTime?, decimal?); Java primitive int and boolean fields are mapped to int and bool. Key columns from the resultMap id elements are mapped to non-nullable int.",
    "Composite keys are declared with the PrimaryKey attribute in the key order of the resultMap id elements: (CompanyId, OrderId) for ShopOrder, (CompanyId, OrderId, LineNumber) for ShopOrderLine, and (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation. Single keys use the Key attribute.",
    "Column names are assumed to equal the property names, so no Column attributes are written. Column types, lengths and nullability are not stated in the input, so no MaxLength, Required or TypeName attributes are written; decimal properties use the default mapping.",
    "Key properties are not marked with DatabaseGenerated; the Entity Framework Core conventions apply. This affects only inserts and updates, not the queries here.",
    "The entity classes have no navigation properties, because the input declares none. The self reference ParentDepartmentId is a plain column.",
    "The findResult query selects SELECT DISTINCT ol.ProductId AS ProductId with no WHERE clause. It is translated as Select(new { ProductId }) followed by Distinct(), which produces SELECT DISTINCT over ProductId, so the distinct is applied to the projected column.",
    "The query method returns the non-generic IQueryable, because the projection is an anonymous type that cannot be named in a public signature. Its elements are objects whose member is named ProductId.",
    "The static class holding the method is named FindResultQuery, and the query file is named FindResult.cs. The query class is not registered as an entity, because it is not in an entity file.",
    "The ProductId property is nullable (int?), following the Java Integer type, so the projected value can be NULL and DISTINCT treats NULL as one value, as the source query does."
  ]
}
```