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

FILE: FindCorrelatedExistsWithAJoin.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCorrelatedExistsWithAJoinQuery
{
    public static IQueryable<ShopOrderLine> FindCorrelatedExistsWithAJoin(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();
        var allocations = ctx.Set<ShopOrderLineAllocation>();
        var orders = ctx.Set<ShopOrder>();

        return lines.Where(ol => allocations.Any(a =>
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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input names no tables for ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink. Their tables are assumed to be ShopCustomers, ShopProducts, ShopDepartments and ShopProductLinks, following the plural pattern of ShopOrders, ShopOrderLines and ShopOrderLineAllocations.",
    "Composite keys are taken from the id elements of the resultMaps: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). The other four entities have a single key (CustomerId, ProductId, DepartmentId, LinkId).",
    "Single-key entities use [Key] and composite keys use [PrimaryKey]. No DatabaseGenerated attribute is set, so EF Core applies its conventions; this affects only inserts, not the reads the caller checks.",
    "Java boxed types (Integer, String, LocalDateTime, BigDecimal) are mapped to nullable C# types (int?, string?, DateTime?, decimal?), except key columns, which are non-nullable. Java primitives (int, boolean) are mapped to non-nullable int and bool. The database is assumed to be consistent with this.",
    "BigDecimal maps to decimal with no explicit TypeName, so the SQL Server default decimal(18,2) convention applies. The reads return the values stored in the column whatever its precision.",
    "LocalDateTime maps to DateTime and boolean maps to bool (bit). Java field names equal the column names, so no [Column] attributes are needed.",
    "The entity classes map every column of their tables. The query uses SELECT * in the source; the translation reads only the mapped properties, which is assumed to equal the table's columns.",
    "The query is written with nested Any calls instead of an explicit INNER JOIN inside EXISTS. For EXISTS, the join and the nested Any give the same set of rows, because the join only adds multiplicity that EXISTS ignores. The correlation of ol, a and o matches the source WHERE clause, and o.CustomerId > 1 on a nullable int keeps the same behaviour (NULL is not greater than 1).",
    "The query method is named FindCorrelatedExistsWithAJoin and returns IQueryable<ShopOrderLine>, so the rows are whole ShopOrderLine entities. The class around it is named FindCorrelatedExistsWithAJoinQuery.",
    "The resultMaps of ShopMapper.xml are not queries. They are represented only by the entity classes, and no separate query methods are generated for them, since the input has no statements that use them.",
    "The query is written in LINQ, so no SqlQuery file was produced. Table references use the literal {{schema}} placeholder in the Table attributes."
  ]
}
```