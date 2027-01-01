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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    public sealed class FindResultRow
    {
        public int Lines { get; set; }

        public int? Quantity { get; set; }
    }

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        const string sql = """
        SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.Quantity > 5
        """;

        return ctx.Database.SqlQueryRaw<FindResultRow>(sql);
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
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names in plural: ShopCustomers, ShopOrders, ShopOrderLines (confirmed by the SQL text), ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks; all in schema {{schema}}.",
    "Column names equal the property names; no [Column] attributes are used, and no column lengths or decimal precisions are known, so the default SQL Server mappings apply.",
    "The input gives no keys. Primary keys were chosen from the names: CustomerId, ProductId, DepartmentId, LinkId as single keys; (CompanyId, OrderId) for ShopOrders; (CompanyId, OrderId, LineNumber) for ShopOrderLines; (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocations. Entity Framework Core needs a key on every registered class, so these are required for the model to build.",
    "Single-column keys are marked DatabaseGenerated None, so no identity column is assumed; composite keys carry no generation attribute.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; Entity Framework Core treats them as required because of their non-nullable annotation.",
    "FindResult is written as SqlQueryRaw with the SQL text, not as LINQ. A LINQ GROUP BY over a constant returns no row when nothing matches, while the SQL aggregate without GROUP BY always returns one row; the raw SQL keeps the source's result.",
    "Lines is int (COUNT(*)); Quantity is int? because SUM over no rows yields NULL.",
    "The row type FindResultRow is nested in the static class FindResultQuery, so the query file keeps a single class and the row type is not an entity type; it is not registered.",
    "The method name FindResult is kept; its class is named FindResultQuery because a member may not share the name of its enclosing type.",
    "The SQL text is repeated in the C# raw string literal with the {{schema}} placeholder, and the SqlQuery file carries the same statement.",
    "The original Dapper mapping code is not part of the input, so the mapping above is inferred from the class and property names."
  ]
}
```