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
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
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
    public sealed class Result
    {
        public int Lines { get; set; }
        public int? Quantity { get; set; }
    }

    public static IQueryable<Result> FindAggregateOverTheWholeResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<Result>(
            "SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5");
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
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names: ShopOrderLines is given by the SQL; the other tables are assumed to be named by the class name plus 's' (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks). All live in schema {{schema}}.",
    "Primary keys were not given. Single-column keys use [Key] on the id property. Composite keys were assumed: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Composite keys are declared with [PrimaryKey].",
    "No navigation properties or foreign-key relationships were added; the input has none and the queries do not need them.",
    "Column names equal property names and default EF Core SQL Server type mappings apply (decimal as decimal(18,2), DateTime as datetime2, string as nvarchar(max)); no precision or length was given.",
    "Non-nullable reference properties without initializers were kept as in the input; they may produce CS8618 nullable warnings but no errors.",
    "All entity classes are in one file, Shop.cs, which carries the using directives for System, DataAnnotations, DataAnnotations.Schema and Microsoft.EntityFrameworkCore.",
    "FindAggregateOverTheWholeResult: a LINQ GroupBy or aggregate cannot return one row when no line matches, but the SQL always returns exactly one row (COUNT 0, SUM NULL). Therefore the query is written with SqlQueryRaw using the same SQL.",
    "SUM over an empty set returns NULL, so Quantity is declared int? in the projection class; Lines is int because COUNT(*) returns int. SUM of int returns int in SQL Server, so the overflow behaviour matches the source.",
    "The projection class Result is nested in the static query class and is not an entity type; it is not in an entity file, so the caller does not register it. The query class is named FindAggregateOverTheWholeResultQuery because a class cannot share the name of its own method.",
    "The SQL text is also embedded in the C# file so the query does not read the .sql file at runtime; both carry {{schema}}."
  ]
}
```