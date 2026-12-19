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

FILE: FindBestRowPerGroupQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBestRowPerGroupQuery
{
    private const string Sql = """
        SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
        FROM (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                   ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
            FROM {{schema}}.ShopOrderLines AS ol) AS r
        WHERE r.RowNumber = 1
        """;

    public static IQueryable FindBestRowPerGroup(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindBestRowPerGroupRow>(Sql);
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
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names other than ShopOrderLines are not given in the input; they are assumed to be the plural of the class names (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks). ShopOrderLines is taken from the SQL text.",
    "Column names equal property names, so no [Column] names are given.",
    "Keys are inferred from the property names: single keys use [Key]; the composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation use the class-level [PrimaryKey] attribute.",
    "No DatabaseGenerated, column type or precision attributes are added; the decimal columns use the EF Core default mapping, which does not affect the read query.",
    "Nullable warnings for non-nullable reference properties without initializers are kept as in the input; they are warnings, not errors.",
    "FindBestRowPerGroup cannot be expressed reliably in LINQ (ROW_NUMBER partitioned per group), so it is written as raw SQL through Database.SqlQueryRaw, with the SQL text inline in the C# file and identical in the .sql file.",
    "The SQL is rewritten from a top-level CTE into an equivalent derived table, because EF Core wraps raw SQL as a subquery and a CTE is not valid inside a SQL Server derived table. The result set is the same.",
    "The method returns the non-generic IQueryable required for projections; its element type is the [NotMapped] class FindBestRowPerGroupRow with members ProductId, LineNumber and Quantity instead of an anonymous type, because an anonymous type cannot be materialized by SqlQueryRaw.",
    "FindBestRowPerGroupRow is not registered as an entity type because it is marked [NotMapped].",
    "The row order is not compared, so the query has no ORDER BY, as in the input."
  ]
}
```