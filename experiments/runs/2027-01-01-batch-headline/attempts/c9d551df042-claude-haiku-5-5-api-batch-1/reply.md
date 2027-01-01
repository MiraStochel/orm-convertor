FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(18,2)")]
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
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

[NotMapped]
public class FindResultRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Descriptions { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice > 20
        """;

    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(Sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names in plural form, as the source SQL confirms for ShopProducts and ShopOrderLines: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks; all are in the schema {{schema}}.",
    "Column names equal the property names, as Dapper maps them by default; no [Column] name mapping is needed.",
    "Single-column keys (CustomerId, ProductId, DepartmentId, LinkId) are marked [Key] and use the EF Core convention for generated values; the translated code only reads, so this does not affect the queries.",
    "Composite keys are declared with [PrimaryKey] in the order given by the input properties: (CompanyId, OrderId), (CompanyId, OrderId, LineNumber), (CompanyId, OrderId, LineNumber, AllocationId).",
    "Non-nullable reference properties are NOT NULL columns and nullable ones (string?, int?) are nullable columns, following the nullable annotations of the input.",
    "Decimal columns are decimal(18,2); the source does not state the precision, and reads are not affected by it.",
    "FindResult is implemented as the source SQL executed verbatim through Database.SqlQueryRaw<FindResultRow>, because STRING_AGG ... WITHIN GROUP ordering and the NULL result for an empty set are not reliably reproduced by a LINQ translation. The SQL is repeated in the FindResult.sql file and as a constant in FindResult.cs.",
    "FindResultRow is a public class marked [NotMapped] in Shop.cs, so it is not registered as an entity type; Descriptions is string? because STRING_AGG yields NULL when no line matches; ProductName is string because the column is assumed NOT NULL.",
    "The query class is named FindResultQuery because a member cannot carry the name of its enclosing type; the method is named FindResult, as the source query is. Its return type is the non-generic IQueryable, as the projection rule allows.",
    "All entity classes are in one file, Shop.cs, which keeps the source file layout; the namespace is Shop as in the input."
  ]
}
```