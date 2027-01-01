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

FILE: FindResultRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindResultRow
{
    public int Lines { get; set; }
    public int? Quantity { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(
            "SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5");
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 5
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the plural of the class names (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), inferred from the table ShopOrderLines used in the SQL; every table is in {{schema}}.",
    "Column names equal the property names; no column names or lengths were given, so no [Column] or [MaxLength] attributes were added.",
    "Non-nullable reference types are NOT NULL columns and nullable ones (string?, int?) are nullable columns, so the nullability of the C# types matches the tables.",
    "Composite keys: ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Single keys are the first Id property of each class, marked with [Key].",
    "No navigation properties or foreign keys are mapped, because the input has none; the relationships between tables are therefore not modelled.",
    "Decimal columns have no precision declared; the translation only reads them, so the default EF Core decimal mapping does not affect the results.",
    "No writes are performed, so the identity/generation behaviour of the key columns is irrelevant and no DatabaseGenerated attribute was added.",
    "FindResult is the Dapper query that returns COUNT(*) and SUM(Quantity) over ShopOrderLines with Quantity > 5. It is translated with SqlQueryRaw rather than LINQ, because a LINQ GROUP BY over an empty set would return no row, while the SQL aggregate returns one row with NULL Quantity.",
    "The result class FindResultRow is marked [NotMapped] so the caller does not register it as an entity type; SqlQueryRaw treats it as an unmapped result type.",
    "FindResult.Lines is int (COUNT) and FindResult.Quantity is int? because SUM over an empty set yields NULL.",
    "The FindResult method returns the non-generic IQueryable, as the specification requires for projections, and the SQL text is written both in the C# method and in FindResult.sql.",
    "The result class name FindResultRow and the static class name FindResultQuery were chosen to avoid a clash with the method name FindResult.",
    "The original input's non-nullable string properties are kept without initializers; they produce nullable-reference warnings but no errors."
  ]
}
```