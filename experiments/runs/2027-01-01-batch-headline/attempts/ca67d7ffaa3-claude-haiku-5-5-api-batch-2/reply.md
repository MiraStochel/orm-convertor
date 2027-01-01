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
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no query, so it yields no query file; its resultMaps are not translated because Dapper matches columns to properties by name, and the column names equal the property names.",
    "Entity classes are produced for all seven Java classes, typed after the table columns: NOT NULL columns map to non-nullable C# types, NULL columns map to nullable ones (Notes, ParentDepartmentId), and non-nullable strings are initialised to string.Empty to avoid nullable warnings.",
    "Java LocalDateTime maps to DateTime (DATETIME2(3)); no time-zone conversion is applied, as the server and the process both run in UTC.",
    "Java BigDecimal maps to decimal (DECIMAL(18,4)); Java boolean maps to bool (BIT).",
    "The only query, findResult, is translated to FindResultQuery.FindResult, which takes only the IDbConnection, has no parameters, returns List<dynamic> as the specification requires, and keeps the source SQL text (with the schema placeholder in each table reference) and its semantics: STRING_AGG with WITHIN GROUP ordered by LineNumber, the Quantity > 2 filter in the subquery, and the UnitPrice > 20 filter.",
    "Because LineNumber is unique only within one (CompanyId, OrderId) pair, the order of concatenated descriptions for lines with equal LineNumber across different orders is not determined by the query; the translation keeps the source semantics unchanged.",
    "The query file names are FindResult.cs and the class is FindResultQuery; the entity files are named after their classes.",
    "Entity files carry no using directives, because they need only the implicit namespaces of System.",
    "The query file carries the using directives System.Data and Dapper; the entity and query files use the file-scoped namespace Shop, the namespace of the input.",
    "The schema placeholder {{schema}} is written as-is in the SQL text and is not replaced by the translation."
  ]
}
```