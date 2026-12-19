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
    public string Description { get; set; } = null!;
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

public static class FindAggregateOverTheWholeResultQueries
{
    public static IQueryable FindAggregateOverTheWholeResult(DbContext ctx)
    {
        const string sql = """
            SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 5
            """;
        return ctx.Database.SqlQueryRaw<FindAggregateOverTheWholeResultRow>(sql);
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
  "model": "Claude (Anthropic language model); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table of ShopOrderLine is ShopOrderLines, as the SQL states; the tables of the other six classes are assumed to be ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks, following the same naming pattern.",
    "Each property maps to a column with the same name; the input has no mapping attributes.",
    "Primary keys are inferred: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId are single keys; ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId) are composite keys declared with [PrimaryKey].",
    "No store types, lengths or precisions are specified; the decimal properties use the provider default, and the nullability of string and int? properties follows their declared annotations.",
    "Each class is mapped with [Table] and the schema placeholder; no DatabaseGenerated attribute is added, since the translated code only reads.",
    "The query is written as SqlQueryRaw with the SQL text embedded as a constant in the C# file; the .sql file carries the same statement. The method returns the non-generic IQueryable, as the role rule for projections states.",
    "The projection class FindAggregateOverTheWholeResultRow is placed in the entity file marked [NotMapped], so the caller does not register it as an entity type; its Quantity is int? because SUM over an empty set yields NULL, and the statement without GROUP BY always returns one row.",
    "Class names of the query file (FindAggregateOverTheWholeResultQueries) are chosen so that they do not clash with the method name; the input has no name for that class.",
    "The entity file uses a single file for all entity classes, named Shop.cs as the input file."
  ]
}
```