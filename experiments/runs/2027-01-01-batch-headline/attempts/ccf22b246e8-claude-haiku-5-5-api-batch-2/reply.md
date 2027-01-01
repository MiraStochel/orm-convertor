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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId,
                   ol.Description, ol.Quantity, ol.UnitPrice
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE EXISTS (
                SELECT a.AllocationId
                FROM {{schema}}.ShopOrderLineAllocations AS a
                WHERE a.CompanyId = ol.CompanyId
                  AND a.OrderId = ol.OrderId
                  AND a.LineNumber = ol.LineNumber)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class, with the class name and property names kept from the input.",
    "The 'virtual' modifiers are dropped because the entities are plain classes with no NHibernate proxying.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; nullable columns (Notes) are typed string?, and ParentDepartmentId is int?.",
    "Entity classes carry no table attributes or mapping metadata; the table and schema appear only in the SQL text, as {{schema}}.ShopOrderLines and {{schema}}.ShopOrderLineAllocations.",
    "The query class is named FindResultQuery; its method is FindResult(IDbConnection connection) and returns List<ShopOrderLine>.",
    "The HQL 'from ShopOrderLine ol where exists (...)' is translated to SELECT of the seven ShopOrderLines columns in the order the caller reads them, with a correlated EXISTS subquery on CompanyId, OrderId and LineNumber; the subquery selects AllocationId as the HQL does.",
    "The query has no parameters, so the Dapper call passes no parameter object.",
    "Dapper maps columns to properties by case-insensitive name, as the default settings provide; column names equal property names, so no aliasing is needed.",
    "The SQL is written as a raw string literal without interpolation, so the {{schema}} placeholder is preserved for the later replacement.",
    "Composite keys, identity and assigned generators from the mapping file have no equivalent in Dapper and are not reproduced; the translated code performs no inserts or updates.",
    "Shop.hbm.xml has no separate translated file because the mapping is expressed through the SQL text and the plain entity classes."
  ]
}
```