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
            new SqlParameter("@skip", skip),
            new SqlParameter("@take", take));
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the plural of the class names: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. The name ShopOrderLines is taken from the source SQL; the others follow the same pattern.",
    "Every table lives in the schema {{schema}}, written as a literal placeholder in the Table attributes and in the SQL text.",
    "Column names equal the property names, as Dapper's name-based mapping of the source implies and as the SELECT * of the source requires.",
    "Primary keys: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId are single keys; ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId) are composite keys declared with [PrimaryKey] in the order listed.",
    "No foreign keys, navigation properties or relationships are mapped, because the source has none and the task forbids fluent configuration.",
    "Nullability follows the source: string? and int? properties are nullable columns; non-nullable reference properties are NOT NULL columns. Non-nullable string properties carry '= null!' to avoid compiler warnings; EF Core does not use the initializer.",
    "The decimal properties use the EF Core default store type (decimal(18,2)) because the source gives no precision and the task forbids configuration beyond attributes.",
    "FindResult is written with FromSqlRaw and the SQL of FindResult.sql, with @skip and @take bound as SqlParameter values, so that the SQL text matches the source. The SQL is embedded in FindResult.cs because the translation cannot read files.",
    "The ORDER BY is on LineNumber alone, which is not unique across companies and orders. Rows with equal LineNumber may come back in any order, in the source and in the translation alike; the translation does not add a tie-breaker, to keep the result identical to the source.",
    "EF Core wraps the FromSqlRaw statement in a derived table; the ORDER BY and OFFSET inside it stay valid on SQL Server because OFFSET is present. The order of the outer rows is assumed to be preserved in practice, as it is for the source.",
    "The query class is named FindResultQuery because a member cannot share the name of its enclosing type; the method is named FindResult as in the source.",
    "All input entity classes are in the single entity file Shop.cs, with the file-scoped namespace Shop from the input.",
    "Non-key identity behaviour is left to the EF Core conventions (single integer keys are identity columns by convention); this does not affect the read-only queries."
  ]
}
```