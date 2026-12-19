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

FILE: FindQuantifiedComparisonOverAnyQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindQuantifiedComparisonOverAnyQuery
{
    public static IQueryable<ShopDepartment> FindQuantifiedComparisonOverAny(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => ctx.Set<ShopDepartment>().Any(c =>
                c.ParentDepartmentId == d.DepartmentId && d.ParentDepartmentId < c.DepartmentId));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table names ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts and ShopProductLinks are inferred from the pattern of ShopDepartments, the only table name given in the input.",
    "Column names equal property names, as the resultMap column and property attributes show.",
    "Primary keys follow the resultMap id elements: single key for ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink; composite keys for ShopOrder, ShopOrderLine and ShopOrderLineAllocation, declared with [PrimaryKey] on the class.",
    "Java Integer maps to int? for non-key columns and to int for key columns; Java primitive int maps to int and boolean to bool; Java String maps to string?; Java BigDecimal maps to decimal?; Java LocalDateTime maps to DateTime?.",
    "The column types, lengths and precisions are unknown, so no MaxLength, Column or DatabaseGenerated attributes are written; the entities are used for reading only, so value generation is not needed.",
    "The data type of PlacedAt is assumed to be a date-time column that EF Core reads into DateTime; IsCancelled is assumed to be a bit column; UnitPrice is assumed to be a decimal column.",
    "The ShopMapper.xml result maps are translated into the entity attributes; ShopMapper.xml defines no query of its own.",
    "The query < SOME over a correlated subquery is equivalent to an Any over the same correlated subquery with the comparison as its predicate; rows whose ParentDepartmentId is NULL are excluded in both forms, and DepartmentId is assumed non-null as a primary key.",
    "The query is written in LINQ, so no SqlQuery file is produced.",
    "The static query class FindQuantifiedComparisonOverAnyQuery is not an entity type, and only the seven public entity classes are meant to be registered.",
    "The {{schema}} placeholder is used as the schema of every table annotation, as required."
  ]
}
```