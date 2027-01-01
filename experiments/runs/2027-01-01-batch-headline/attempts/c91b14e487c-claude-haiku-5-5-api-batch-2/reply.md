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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Orders = g.Select(ol => ol.OrderId).Distinct().Count()
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table of ShopOrderLine is {{schema}}.ShopOrderLines, as the SQL of findResult names it. The other tables are not named anywhere in the input, so I assumed the class name plus 's': ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. The column names are assumed to equal the property names, as the MyBatis result maps state.",
    "The mapper XML files contain no SQL except findResult. Their resultMaps are translated into the entity classes: the id columns into key properties, the result columns into ordinary properties. ShopMapper.xml has no role of its own and gets no file.",
    "Keys: a single id becomes [Key]; a composite id becomes [PrimaryKey] on the class, in the order the resultMap lists the ids. Key properties are int, because a key cannot be null.",
    "Java Integer, String, LocalDateTime and BigDecimal fields are reference types, so they are nullable in C#: int?, string?, DateTime?, decimal?. Java int and boolean become int and bool.",
    "No type name, length or precision is given, because the column types are unknown. Entity Framework Core's default mappings apply: DateTime to datetime2, decimal to decimal(18,2) for parameters, string to nvarchar(max).",
    "Database-generated options are not set; the defaults of Entity Framework Core apply. No navigation properties are declared, so the context creates no relationships, and the foreign-key-like properties are plain columns.",
    "The findResult query is written in LINQ, not as FromSqlRaw, so no SqlQuery file is supplied. The grouping by ProductId keeps the NULL group, as the SQL GROUP BY does. Orders is COUNT(DISTINCT OrderId) per group, and OrderId alone is counted, not the pair CompanyId and OrderId, as in the SQL.",
    "The projection method returns the non-generic IQueryable, because an anonymous type cannot be named in a signature. The ProductId member is int? and Orders is int.",
    "The resultType ShopOrderLine of findResult is not used for the projection; the query returns the two members ProductId and Orders only."
  ]
}
```