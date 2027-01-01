FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }
}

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

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx, int skip, int take)
    {
        return ctx.Set<ShopOrderLine>().FromSqlRaw(
            "SELECT * FROM {{schema}}.ShopOrderLines AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY",
            new SqlParameter("skip", skip),
            new SqlParameter("take", take));
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT * FROM {{schema}}.ShopOrderLines AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the plural of the class names (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), as the SQL text of FindResult implies for ShopOrderLines.",
    "Column names equal property names, and ShopOrderLines has exactly the seven columns of ShopOrderLine, so SELECT * maps to the entity.",
    "Single-column keys are the id property of each class (CustomerId, ProductId, DepartmentId, LinkId), marked with [Key].",
    "Composite keys: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Declared with [PrimaryKey].",
    "The input has no navigation properties and no foreign key relationships, so none are added; ShopDepartment.ParentDepartmentId is a plain nullable column.",
    "decimal properties carry [Column(TypeName = \"decimal(18, 2)\")] only to avoid the missing-store-type warning; the real precision is unknown and does not change values read by SELECT.",
    "Non-nullable string properties are mapped as NOT NULL and nullable ones as NULL-able; '= null!' is added to non-nullable strings only to silence nullable warnings and does not change mapping.",
    "No DatabaseGenerated attribute is set; key properties use the Entity Framework Core conventions.",
    "FindResult uses FromSqlRaw with the SQL text of FindResult.sql (kept byte-for-byte, including the {{schema}} placeholder) and SqlParameter objects named skip and take, so the SQL and its tie ordering match the source query.",
    "The query class is named FindResultQuery because a class cannot share the name of its own member method FindResult.",
    "All entity classes are in the single entity file Shop.cs; the class names and property names are those of the input.",
    "The input gives no connection or schema details beyond {{schema}}; the schema is written as {{schema}} in every table attribute and SQL text."
  ]
}
```