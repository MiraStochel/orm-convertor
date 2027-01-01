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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultMapper
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>().Where(ol =>
            ctx.Set<ShopOrderLineAllocation>().Any(a =>
                a.CompanyId == ol.CompanyId && a.OrderId == ol.OrderId && a.LineNumber == ol.LineNumber &&
                ctx.Set<ShopOrder>().Any(o =>
                    o.CompanyId == a.CompanyId && o.OrderId == a.OrderId && o.CustomerId > 1)));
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
    "The input names tables only for ShopOrderLines, ShopOrderLineAllocations and ShopOrders. The tables for ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink are not named; I mapped them to ShopCustomers, ShopProducts, ShopDepartments and ShopProductLinks, following the plural pattern of the known tables. These names are guesses and must be checked against the database.",
    "Column names equal the Java property names in every table, since the input gives no column mapping beyond the MyBatis result maps.",
    "Key columns (the ids of the result maps) are non-nullable int and are not database-generated; no identity column is assumed.",
    "Java Integer, String, BigDecimal and LocalDateTime properties that are not key columns are mapped as nullable (int?, string?, decimal?, DateTime?), so that NULL values in the database do not fail the read. Java primitives int and boolean are mapped as non-nullable int and bool.",
    "Column types and precisions are not given in the input; no TypeName or precision is configured, so EF Core uses its defaults (decimal as decimal(18,2) for writes only; reads return the stored value).",
    "Java LocalDateTime is mapped to DateTime, which SQL Server stores as datetime2 by default.",
    "Composite keys use the class-level [PrimaryKey] attribute of Microsoft.EntityFrameworkCore; single keys use [Key].",
    "No navigation properties are mapped; ShopDepartment.ParentDepartmentId is a plain column, not a self-reference navigation.",
    "FindResult is written in LINQ, so no SqlQuery file is needed. The EXISTS with an inner join is translated as nested Any subqueries, which is equivalent because the join only adds rows that satisfy the same key equalities and the condition o.CustomerId > 1.",
    "The query class is named FindResultMapper (the name of the source mapper file), and the query method is named FindResult as in the source.",
    "The queries assume that the CompanyId, OrderId and LineNumber columns are NOT NULL, because they are used as key columns and in join conditions.",
    "The entity files use the namespace Shop, as the input's package Shop indicates."
  ]
}
```