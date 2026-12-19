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

FILE: FindCorrelatedExistsWithAJoin.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCorrelatedExistsWithAJoinQueries
{
    public static IQueryable<ShopOrderLine> FindCorrelatedExistsWithAJoin(DbContext ctx)
    {
        var allocations = ctx.Set<ShopOrderLineAllocation>();
        var orders = ctx.Set<ShopOrder>();

        return ctx.Set<ShopOrderLine>()
            .Where(ol => allocations
                .Join(
                    orders,
                    a => new { a.CompanyId, a.OrderId },
                    o => new { o.CompanyId, o.OrderId },
                    (a, o) => new { a, o })
                .Any(x => x.a.CompanyId == ol.CompanyId
                          && x.a.OrderId == ol.OrderId
                          && x.a.LineNumber == ol.LineNumber
                          && x.o.CustomerId > 1));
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
    "Only ShopOrders, ShopOrderLines and ShopOrderLineAllocations are named in the input SQL; their table names are taken from it. The table names of ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink are not given, so they are assumed to be ShopCustomers, ShopProducts, ShopDepartments and ShopProductLinks.",
    "Column names equal the Java property names, as the MyBatis resultMaps and the SQL imply; no [Column] attributes are needed.",
    "Key columns are non-nullable int. Java wrapper types (Integer, BigDecimal, LocalDateTime, String) that are not keys are mapped to nullable C# types; Java primitives (int, boolean) are mapped to non-nullable C# types. This reflects the assumed column nullability.",
    "LocalDateTime is mapped to DateTime (datetime2 assumed) and boolean to bool (bit assumed).",
    "Composite keys are declared with [PrimaryKey] on ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Single keys use [Key].",
    "No decimal precision or scale is known, so no TypeName is set on the decimal properties; reading values is not affected.",
    "The SELECT * of ShopOrderLines is assumed to return exactly the seven columns of ShopOrderLine, so the entity reads the same rows and fields.",
    "The EXISTS subquery is translated as a correlated Any over an inner join of ShopOrderLineAllocations and ShopOrders on (CompanyId, OrderId). Since ShopOrders is keyed by (CompanyId, OrderId), the join adds no duplicate rows, so EXISTS semantics are preserved. The condition o.CustomerId > 1 keeps the SQL NULL semantics (a NULL CustomerId does not match).",
    "The query is written in LINQ, so no SqlQuery file is needed.",
    "The ShopMapper.xml resultMaps are represented by the entity classes; that file contains no queries of its own.",
    "The query class is named FindCorrelatedExistsWithAJoinQueries, a name chosen here, since the input names no class for the query.",
    "The entity classes keep the input's Java names and live in namespace Shop, as the input's package names it.",
    "No entity class has a navigation property or foreign key configuration, since the input declares no relationships."
  ]
}
```