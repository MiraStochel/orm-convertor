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

FILE: FindInListWithABoundValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindInListWithABoundValueQuery
{
    public static List<ShopOrderLine> FindInListWithABoundValue(IDbConnection connection, int extra)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.ProductId IN (1, 2, @extra)
            """;

        return connection.Query<ShopOrderLine>(sql, new { extra }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact name and version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (1, 2, :extra)' is translated to a SELECT over [{{schema}}].[ShopOrderLines] with WHERE ProductId IN (1, 2, @extra); the placeholder {{schema}} is written as-is in the SQL text and replaced before compilation.",
    "The table is ShopOrderLines and its columns are CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice, as given in Shop.hbm.xml; the SELECT names these columns so Dapper maps them to the entity properties by name.",
    "The query returns whole ShopOrderLine entities and has no ORDER BY, since the HQL has none and row order is not compared.",
    "The Shop.hbm.xml mapping has no file role of its own; its table, schema, column and composite-key information is carried into the SQL text and the entity classes, since Dapper needs no mapping file.",
    "Each entity class is in its own file, named after the class; the virtual modifiers of the NHibernate entities are dropped because no proxies are needed.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) keep the nullable types string? and int?.",
    "The query class is named FindInListWithABoundValueQuery because a member cannot share the name of its enclosing class; the public static method is FindInListWithABoundValue(IDbConnection connection, int extra).",
    "The anonymous parameter object new { extra } matches the @extra placeholder in the SQL text.",
    "The Sku column, mapped as AnsiString in the source, is read into a string property; Dapper maps varchar values to string without further configuration.",
    "The schema name in the placeholder is a plain identifier that can be bracket-quoted as [schema] in T-SQL.",
    "The connection is supplied already open by the caller, so the method does not open or close it."
  ]
}
```