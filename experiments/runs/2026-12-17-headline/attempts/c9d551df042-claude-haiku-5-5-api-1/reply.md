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

[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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

[NotMapped]
public class ShopProductDescription
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string? Descriptions { get; set; }
}
```

FILE: FindListAggregationOverACorrelatedSubquery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryQuery
{
    private const string Sql = "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 20";

    public static IQueryable<ShopProductDescription> FindListAggregationOverACorrelatedSubquery(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<ShopProductDescription>(Sql);
    }
}
```

FILE: FindListAggregationOverACorrelatedSubquery.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated with Database.SqlQueryRaw<ShopProductDescription> and the SQL text given in the input, not with LINQ, because LINQ string.Join may not guarantee the WITHIN GROUP (ORDER BY LineNumber) ordering of STRING_AGG; the SQL keeps the source semantics exactly.",
    "ShopProductDescription is a new class added to Shop.cs with [NotMapped], so it is not registered as an entity type; it carries the result fields ProductId, ProductName and Descriptions of the projection.",
    "Table names of the classes not used by the query are not given in the input: they are assumed to be the class names in plural form (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks). ShopOrderLines and ShopProducts come from the SQL text.",
    "Primary keys are assumed: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId as single keys; ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId) as composite keys. Keys do not affect the query results.",
    "Column names are assumed to equal the property names; no [Column], [MaxLength], [Required] or [DatabaseGenerated] attributes are added because the input gives no information about them and they do not change query results.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; nullability of the database columns is inferred from the C# nullable annotations as given in the input.",
    "No navigation properties or foreign keys are added, since the input has none and the caller forbids fluent configuration.",
    "The SQL text is embedded as a constant in the query file; the SqlQuery file carries the same statement with {{schema}} for the schema placeholder.",
    "The query class is named FindListAggregationOverACorrelatedSubqueryQuery because a class cannot have a member with its own name (CS0542); the method keeps the source query name."
  ]
}
```