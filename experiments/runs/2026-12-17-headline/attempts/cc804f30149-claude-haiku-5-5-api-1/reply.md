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
    [Column(TypeName = "decimal(18,2)")]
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
    [Column(TypeName = "decimal(18,2)")]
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

FILE: FindBestRowPerGroupRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindBestRowPerGroupRow
{
    public int ProductId { get; set; }
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
}
```

FILE: FindBestRowPerGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBestRowPerGroupQuery
{
    public static IQueryable FindBestRowPerGroup(DbContext ctx)
    {
        const string sql = """
        SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
        FROM (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                   ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
            FROM {{schema}}.ShopOrderLines AS ol) AS r
        WHERE r.RowNumber = 1
        """;

        return ctx.Database.SqlQueryRaw<FindBestRowPerGroupRow>(sql);
    }
}
```

FILE: FindBestRowPerGroup.sql | SqlQuery
```sql
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM {{schema}}.ShopOrderLines AS ol) AS r
WHERE r.RowNumber = 1
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names in plural with an 's' suffix (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks); ShopOrderLines is given by the SQL text. All tables are in schema {{schema}}.",
    "Primary keys are inferred: single-column keys CustomerId, ProductId, DepartmentId, LinkId; composite keys (CompanyId, OrderId) for ShopOrder, (CompanyId, OrderId, LineNumber) for ShopOrderLine, and (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation. The input states no keys.",
    "Columns use the property names as column names; no [Column] name mapping was needed. Nullability follows the input: string? and int? are nullable columns, the other reference types are non-nullable. The CS8618 warnings for non-nullable string properties without initializers were left as in the input.",
    "decimal properties (UnitPrice) are mapped to decimal(18,2) with [Column(TypeName)], because the true precision is unknown.",
    "The SQL was rewritten from a top-level CTE into an equivalent derived table, because EF Core wraps raw SQL in a subquery and SQL Server rejects WITH inside a subquery. The result set and the ROW_NUMBER ordering are unchanged.",
    "The query is a SqlQueryRaw<FindBestRowPerGroupRow> over the SQL text in the C# method, and the result class is marked [NotMapped] so the caller does not register it as an entity. This relies on EF Core 8+ accepting unmapped result types in SqlQueryRaw.",
    "The query class is named FindBestRowPerGroupQuery, because a C# member cannot carry the name of its enclosing type. The method keeps the name FindBestRowPerGroup.",
    "The method returns the non-generic IQueryable, because the query returns a projection.",
    "ROW_NUMBER ties (same Quantity and LineNumber for one ProductId across orders) are resolved arbitrarily, as in the source SQL; the result for such ties may differ between runs."
  ]
}
```