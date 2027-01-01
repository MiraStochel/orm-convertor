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

[NotMapped]
public class FindResultRow
{
    public int Lines { get; set; }
    public int? Quantity { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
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
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the entity classes and FindResult.sql were supplied; no Dapper query code was present, so FindResult is the only query translated.",
    "Table names other than ShopOrderLines are not given in the input. They are inferred from the pattern of ShopOrderLines: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks, all in {{schema}}.",
    "Column names are assumed to equal the property names of the classes.",
    "Primary keys: ShopCustomer.CustomerId, ShopProduct.ProductId, ShopDepartment.DepartmentId and ShopProductLink.LinkId are single keys marked [Key]; ShopOrder uses (CompanyId, OrderId); ShopOrderLine uses (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId). Composite keys use [PrimaryKey].",
    "No database-generated option is set on keys because the translated code only reads; the input does not state identity columns.",
    "decimal properties are mapped to decimal(18,2) because the input gives no precision. This affects only the declared type, not the values read.",
    "Nullability follows the input: non-nullable reference properties without initializers produce compiler warning CS8618, not an error.",
    "ParentDepartmentId is a plain column; no navigation or foreign key is modelled because the input has none.",
    "FindResult is written as SqlQueryRaw with the SQL of FindResult.sql, not as LINQ. An aggregate without GROUP BY returns one row (0 and NULL) on an empty table, while a LINQ GroupBy would return no rows.",
    "FindResultRow is a public class marked [NotMapped], so the caller does not register it as an entity type. It is used as an unmapped result type of SqlQueryRaw, which EF Core 8 and later support.",
    "Lines is int because COUNT(*) returns int. Quantity is int? because SUM over no rows returns NULL.",
    "The SQL text is repeated as a C# string literal in FindResult.cs with {{schema}} kept for replacement, identical in content to FindResult.sql.",
    "The static class holding the method is named FindResultQuery, because a member cannot carry the same name as its enclosing class.",
    "The query method is non-generic IQueryable because it returns a projection."
  ]
}
```