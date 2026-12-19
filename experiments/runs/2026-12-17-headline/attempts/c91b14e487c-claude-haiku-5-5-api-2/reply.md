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

FILE: FindCountOverDistinctValues.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCountOverDistinctValuesQueries
{
    public static IQueryable FindCountOverDistinctValues(DbContext ctx)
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
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names in plural: ShopCustomers, ShopOrders, ShopOrderLines (confirmed by the SQL text), ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Column names equal the Java field names, as the resultMap column and property names indicate, so no [Column] attributes are written.",
    "Java Integer and BigDecimal fields are nullable in the database and map to int? and decimal?, except primary key columns, which are non-nullable and map to int. Java String maps to string?, Java LocalDateTime to DateTime?, and Java boolean and int primitives to bool and int.",
    "Single-column primary keys carry [Key]; composite primary keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use [PrimaryKey] with nameof of their key properties. Database-generated options are not specified, so no [DatabaseGenerated] attribute is written.",
    "No MaxLength, precision or scale attributes are written, because the input gives no sizes; the existing schema is not changed.",
    "The resultMap definitions are represented only by the entity classes; the mapper XML contains no other query apart from FindCountOverDistinctValues.",
    "The query is written in LINQ, so no SqlQuery file is needed. It groups ShopOrderLines by ProductId, including the NULL group, and counts distinct OrderId values, which EF Core is expected to translate to GROUP BY with COUNT(DISTINCT ...); the translated SQL was not run or inspected.",
    "The projection is an anonymous type with members ProductId and Orders, so the method returns the non-generic IQueryable type; Orders is an int, the type of COUNT.",
    "The query class is named FindCountOverDistinctValuesQueries, because a static class cannot share the name of its method.",
    "The Java resultType ShopOrderLine is used as the source entity; only ProductId and OrderId are read by the query, as the projection requires.",
    "The schema placeholder {{schema}} is written in every Table attribute as required."
  ]
}
```