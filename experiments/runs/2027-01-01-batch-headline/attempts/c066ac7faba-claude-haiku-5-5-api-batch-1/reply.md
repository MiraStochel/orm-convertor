FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductName AS ProductName, ol.Description AS Description
FROM {{schema}}.ShopProducts AS p
LEFT JOIN {{schema}}.ShopOrderLines AS ol
    ON ol.ProductId = p.ProductId
   AND p.ProductId IN (SELECT l.ProductId FROM {{schema}}.ShopOrderLines AS l WHERE l.Quantity > 5)";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class, with the same namespace Shop; the virtual modifiers are dropped because Dapper does not need NHibernate proxies.",
    "Non-nullable string properties are initialised to string.Empty so that the files compile without nullable warnings; this does not affect the mapping.",
    "ShopOrder.cs carries its own using System; for DateTime, because the entity files are not given implicit usings.",
    "The entity classes carry no table annotation and no mapping attribute; the table names appear only in the SQL text, as {{schema}}.<table>.",
    "The HQL left join with a 'with' clause is translated to a SQL LEFT JOIN whose ON clause holds both the join condition ol.ProductId = p.ProductId and the non-correlated condition p.ProductId IN (subquery), preserving the HQL semantics: every product is returned, joined to all order lines of that product only when the product has some order line with Quantity > 5, and otherwise once with NULL Description.",
    "The IN subquery is kept as written; it is not correlated with ol. ProductId is NOT NULL in ShopOrderLines, so the IN comparison has no NULL edge cases.",
    "The query is not deduplicated and no ORDER BY is added, since the order of rows is not compared.",
    "FindResult is a projection, so it returns List<dynamic> through connection.Query<dynamic>(sql).ToList() with no parameters; the class holding the method is named FindResultQuery because a member may not share its enclosing type's name.",
    "The table names are written with the {{schema}} placeholder in the SQL text, as required, and no table is created, altered or dropped.",
    "Dapper's default settings are assumed, so the dynamic columns carry the names ProductName and Description as written in the aliases."
  ]
}
```