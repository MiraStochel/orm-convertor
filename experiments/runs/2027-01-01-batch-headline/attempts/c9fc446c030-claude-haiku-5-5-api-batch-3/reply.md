FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
[PrimaryKey("CompanyId", "OrderId")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultMapper
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        IQueryable<ShopOrderLine> lines = ctx.Set<ShopOrderLine>();
        IQueryable<ShopOrderLineAllocation> allocations = ctx.Set<ShopOrderLineAllocation>();
        IQueryable<ShopOrder> orders = ctx.Set<ShopOrder>();

        return lines.Where(ol =>
            allocations.Any(a =>
                a.CompanyId == ol.CompanyId
                && a.OrderId == ol.OrderId
                && a.LineNumber == ol.LineNumber
                && orders.Any(o =>
                    o.CompanyId == a.CompanyId
                    && o.OrderId == a.OrderId
                    && o.CustomerId > 1)));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input has one query, findResult; it is translated to LINQ, so no SqlQuery file is written. The ShopMapper.xml resultMaps are realized by the attributes of the entity classes and contain no query.",
    "The query method is named FindResult, in the static class FindResultMapper in namespace Shop, and returns IQueryable<ShopOrderLine> built from ctx.Set<...>().",
    "The table names of the entity classes follow the pattern of the names used in the SQL: ShopOrderLines, ShopOrderLineAllocations and ShopOrders are given in the SQL; ShopCustomers, ShopProducts, ShopDepartments and ShopProductLinks are assumed.",
    "Every table is in the schema {{schema}}, written in each Table attribute.",
    "Primary keys come from the id elements of the resultMaps: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); the single-column keys are CustomerId, ProductId, DepartmentId and LinkId. Composite keys use the PrimaryKey attribute with string column names.",
    "Single-column keys are marked DatabaseGenerated(None), because the input does not say whether they are identity columns; this does not affect the rows read by the query.",
    "Java Integer fields that are not keys map to nullable C# types (int?), Java String fields to string?, Java LocalDateTime to DateTime?, Java BigDecimal to decimal?; Java int maps to int and boolean to bool. This follows the nullability of the Java types.",
    "No navigation properties are defined, so no relationships are inferred from the CustomerId, ProductId, ParentDepartmentId, FromProductId and ToProductId columns.",
    "Column names equal property names, so no Column attribute is needed. No MaxLength, precision or TypeName is given because the input gives no column types or lengths.",
    "The query is translated as nested Any subqueries, which yield the same rows as the EXISTS with the inner join, because ShopOrders is joined only to test the existence of a matching order with CustomerId greater than 1; NULL CustomerId values are excluded in both forms.",
    "The name of the query file is FindResult.cs, and the name of the mapper namespace Shop.FindResultMapper is not used as a C# namespace, to avoid a clash with the class of the same name."
  ]
}
```