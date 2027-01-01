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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    private const string FindResultSql = """
        SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
        FROM (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                   ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
            FROM {{schema}}.ShopOrderLines AS ol) AS r
        WHERE r.RowNumber = 1
        """;

    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(FindResultSql);
    }

    public sealed class FindResultRow
    {
        public int ProductId { get; set; }

        public int LineNumber { get; set; }

        public int Quantity { get; set; }
    }
}
```

FILE: FindResult.sql | SqlQuery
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
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input names only the table ShopOrderLines (in the SQL). The other six tables are assumed to be named by the class name plus a plural 's' (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), all in {{schema}}.",
    "Primary keys are inferred from the names: single keys CustomerId, ProductId, DepartmentId, LinkId; composite keys (CompanyId, OrderId) for ShopOrder, (CompanyId, OrderId, LineNumber) for ShopOrderLine, and (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation. The input states no keys.",
    "Columns have the names of the properties. Nullability follows the C# types: string? and int? are nullable columns, other types are non-nullable. No string lengths are set because the input gives none.",
    "decimal properties carry no explicit precision or scale and use the provider default mapping. DateTime maps to datetime2 by default. Key generation is left to the Entity Framework Core conventions; it does not affect the queries.",
    "Non-nullable reference properties are initialised with null! to avoid compiler warnings; this does not change the mapping.",
    "The FindResult query is kept as raw SQL (SqlQueryRaw), because the source is raw SQL and ROW_NUMBER with a per-partition first-row selection has no direct LINQ form that yields the same rows.",
    "The source SQL uses a WITH (CTE) clause. EF Core embeds raw SQL as a subquery, where a WITH clause is not valid on SQL Server, so the CTE is rewritten as an equivalent derived table in both the .sql file and the C# constant. The semantics are the same.",
    "The SQL text is repeated inside FindResult.cs because a .cs file cannot read the .sql file at compile time; the two copies are identical.",
    "The projection type FindResultRow is nested inside the static class FindResultQuery, so the query file holds one public static class. The method returns the non-generic IQueryable, as the projection rule of the task states, and the element type is FindResultRow with the members ProductId, LineNumber and Quantity.",
    "The ordering (Quantity DESC, LineNumber ASC) does not make the row choice unique: LineNumber is unique only within an order and company, and the partition is by ProductId alone. When two rows of the same product tie on Quantity and LineNumber, which one is returned is not fixed by the SQL, and the source and the translation may pick different tied rows. The translation uses the same SQL and therefore the same selection rule.",
    "The query and the entity classes are intended for a session with the listed defaults; nothing in the translation sets or changes those settings.",
    "No tool, search, file access or external source was used, and no memory or context beyond this message was supplied."
  ]
}
```