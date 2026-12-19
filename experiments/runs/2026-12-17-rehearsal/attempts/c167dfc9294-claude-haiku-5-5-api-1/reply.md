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
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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

[NotMapped]
public class FindAggregateOverTheWholeResultRow
{
    public int Lines { get; set; }
    public int? Quantity { get; set; }
}
```

FILE: FindAggregateOverTheWholeResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAggregateOverTheWholeResultQuery
{
    public static IQueryable FindAggregateOverTheWholeResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindAggregateOverTheWholeResultRow>(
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
  "model": "Claude, by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is written as SQL through SqlQueryRaw rather than LINQ. A LINQ GroupBy on a constant returns no row when no line matches, whereas the source aggregate without GROUP BY returns one row (Lines = 0, Quantity = NULL). SqlQueryRaw is used so the empty-result behaviour matches.",
    "Quantity in the result row is int? because SUM over an empty set yields NULL in SQL Server; Lines is int because COUNT(*) never yields NULL.",
    "The result row class FindAggregateOverTheWholeResultRow is placed in Shop.cs and marked [NotMapped], so the caller does not register it as an entity type. SqlQueryRaw maps it ad hoc by column name (Lines, Quantity). This relies on Entity Framework Core 8 or later ad hoc mapping of unmapped types, which EF Core 10 provides.",
    "The query method returns the non-generic IQueryable because it returns a projection, as the input form allows.",
    "Table names for the entities other than ShopOrderLines are assumed to be the plural of the class names (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks). Only ShopOrderLines is confirmed by the input SQL.",
    "Primary keys are assumed: the single Id property for ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink; the composite (CompanyId, OrderId) for ShopOrder; (CompanyId, OrderId, LineNumber) for ShopOrderLine; (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation.",
    "Column names are assumed to equal the property names, so no [Column] attributes are needed except none; no column types, lengths, identity options or nullability overrides are declared beyond what the input types imply. Decimal columns use the Entity Framework Core default precision.",
    "No navigation properties or foreign key relationships are added, since the input declares none.",
    "Non-nullable reference properties were kept exactly as in the input, so the compiler may emit CS8618 warnings for them; these are warnings, not errors.",
    "The schema placeholder {{schema}} is written as the schema of every table, in the Table attributes and in the SQL text of both the .cs query file and the .sql file."
  ]
}
```