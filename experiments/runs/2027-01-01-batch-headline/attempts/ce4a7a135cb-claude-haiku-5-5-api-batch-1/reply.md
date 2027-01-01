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

public static class ShopOrderQueries
{
    public static List<ShopOrder> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.PlacedAt > '2025-01-01'
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class; the entity properties keep the names and types of the input, with NHibernate's 'virtual' keyword dropped because Dapper needs no proxies.",
    "Non-nullable string properties get a string.Empty initializer only to avoid nullable-reference warnings; the database columns are NOT NULL, so Dapper overwrites the value on every row.",
    "The only query is FindResult.hql, translated to a single SELECT over {{schema}}.ShopOrders, with the five columns in the order the caller reads them.",
    "The HQL string literal '2025-01-01' is kept as a SQL literal, not turned into a DateTime parameter, so SQL Server converts it exactly as the NHibernate-generated SQL would; the comparison result therefore matches the source query.",
    "FindResult takes no parameters, so no anonymous parameter object is passed to Dapper.",
    "The query class is named ShopOrderQueries, since the input names no query class; the method is FindResult and returns List<ShopOrder>.",
    "The schema placeholder is written unbracketed as {{schema}}.ShopOrders, assuming it is replaced by a plain identifier.",
    "Dapper maps columns to properties by case-insensitive name with default settings, so the explicit column list needs no aliases.",
    "ShopCustomer, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment and ShopProductLink are translated as entities although the single query does not use them, as the task asks to translate every input class.",
    "The using directives for System and System.Collections.Generic and System.Linq are taken from the implicit usings of the caller, so ToList and List need no explicit directive in the query file; DateTime is covered by an explicit using System in ShopOrder.cs."
  ]
}
```