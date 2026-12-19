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
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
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

FILE: FindAggregateOverTheWholeResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAggregateOverTheWholeResultQuery
{
    public sealed class Row
    {
        public int Lines { get; set; }
        public int? Quantity { get; set; }
    }

    private const string Sql =
        "SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5";

    public static IQueryable FindAggregateOverTheWholeResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Row>(Sql);
    }
}
```

FILE: FindAggregateOverTheWholeResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 5
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the plural of the class names (ShopCustomers, ShopOrders, ShopProducts, ShopDepartments, ShopProductLinks, ShopOrderLineAllocations). ShopOrderLines is confirmed by the SQL; the other names are assumed.",
    "Column names equal the property names.",
    "Primary keys are assumed: single keys on the first Id property of ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink; composite keys (CompanyId, OrderId) on ShopOrder, (CompanyId, OrderId, LineNumber) on ShopOrderLine and (CompanyId, OrderId, LineNumber, AllocationId) on ShopOrderLineAllocation.",
    "Nullability follows the input: non-nullable reference types are NOT NULL columns and nullable ones are NULL columns. Non-nullable string properties are initialised to string.Empty only to avoid compiler warnings.",
    "No column type is given for decimal properties, so the SQL Server provider default (decimal(18,2)) applies. The real precision is not known.",
    "FindAggregateOverTheWholeResult is implemented with SqlQueryRaw over the same SQL text, not with LINQ. A LINQ GroupBy would return no row on an empty match, while the SQL aggregate without GROUP BY always returns one row (0 and NULL). Quantity is therefore int? because SUM over no rows is NULL.",
    "The result class Row is nested in the static query class, so it is not an entity type and is not registered by the caller.",
    "The method returns the non-generic IQueryable, as the specification asks for a projection.",
    "The SQL is embedded as a string constant in the C# file as well as in the .sql file; the {{schema}} placeholder is written literally inside the C# string so that it is replaced before compilation.",
    "The C# query class is named FindAggregateOverTheWholeResultQuery because a C# member cannot have the same name as its enclosing type; the method keeps the required name FindAggregateOverTheWholeResult.",
    "The entity file Shop.cs keeps the input file name and namespace Shop."
  ]
}
```