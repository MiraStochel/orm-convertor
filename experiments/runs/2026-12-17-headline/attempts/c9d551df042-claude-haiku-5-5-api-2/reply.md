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

FILE: ProductDescriptionRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class ProductDescriptionRow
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

    public static IQueryable FindListAggregationOverACorrelatedSubquery(DbContext ctx)
        => ctx.Database.SqlQueryRaw<ProductDescriptionRow>(Sql);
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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are not given in the input. ShopProduct maps to ShopProducts and ShopOrderLine to ShopOrderLines, as the SQL text uses them. The other entities are assumed to map to plural names: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks.",
    "Primary keys are not given in the input. ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink are assumed to have a single key (CustomerId, ProductId, DepartmentId, LinkId). ShopOrder is assumed to have the composite key (CompanyId, OrderId). ShopOrderLine has (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation has (CompanyId, OrderId, LineNumber, AllocationId).",
    "No foreign keys or navigation properties are mapped, because the input declares none and the queries do not need them.",
    "Column names equal property names, and no column types are declared beyond the EF Core defaults for int, string, decimal, DateTime and bool. Nullability follows the input: string? and int? are nullable, and other reference-type properties are non-nullable.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; EF Core overwrites them on materialisation.",
    "The projection in FindListAggregationOverACorrelatedSubquery cannot be expressed in LINQ with the same semantics: STRING_AGG with WITHIN GROUP ordering yields NULL for an empty set, and LINQ string.Join does not guarantee the ordering. The query is therefore written as raw SQL through Database.SqlQueryRaw, and the SQL text is embedded in the C# file as a constant, because the query file cannot read the .sql file at run time.",
    "The projection type ProductDescriptionRow is placed in its own entity file and marked [NotMapped], so the caller does not register it as an entity type. SqlQueryRaw is assumed to accept an unmapped type. Descriptions is nullable because STRING_AGG returns NULL when no line matches.",
    "The query method returns the non-generic IQueryable, as the spec allows for projections. Its class is named FindListAggregationOverACorrelatedSubqueryQuery, because a class cannot share the name of its method.",
    "The SQL is kept as written, with {{schema}} in place of the schema. No ORDER BY is added to the outer query, because the rows are compared unordered."
  ]
}
```