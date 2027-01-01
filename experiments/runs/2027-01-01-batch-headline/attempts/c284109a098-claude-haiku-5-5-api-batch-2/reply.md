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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        WITH LineCount AS (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.ProductId IN @ids
            GROUP BY ol.CompanyId, ol.OrderId)
        SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
        FROM [{{schema}}].[ShopOrders] AS o
        JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
        """;

    public static List<dynamic> FindResult(IDbConnection connection, List<int> ids)
    {
        return connection.Query<dynamic>(Sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMaps and no statements, so it yields no query file; its resultMaps are represented by the entity classes, whose properties match the column names so Dapper's default name mapping applies.",
    "The seven Java classes become seven entity classes with the same names and properties; types follow the NOT NULL/NULL columns: NOT NULL INT -> int, NOT NULL NVARCHAR/VARCHAR -> string initialised to string.Empty, NULL NVARCHAR -> string?, DECIMAL(18,4) -> decimal, BIT -> bool, DATETIME2(3) -> DateTime, nullable INT -> int?.",
    "The Java field types Integer and int both map to int, since every mapped column is NOT NULL except those noted above.",
    "FindResult is the only query. Its MyBatis resultType ShopOrder is not used; the method returns dynamic rows with the columns CompanyId, OrderId and Lines, as the brief requires, so no entity is used for it.",
    "The query class is named FindResultQuery because a C# member cannot carry the name of its enclosing type; the method itself is named FindResult.",
    "The MyBatis foreach over ids is translated to Dapper list expansion: 'IN @ids' with a List<int> parameter named ids, which Dapper expands to a parenthesised list of individual parameters.",
    "With an empty ids list, MyBatis would emit 'IN ()' and fail with a SQL syntax error; Dapper emits a query that returns no rows. This is the only behavioural difference I expect, and it arises only for an empty input.",
    "The schema placeholder {{schema}} is written in square brackets in every table reference of the SQL text, and it is the only thing the caller must replace.",
    "Column aliases match the names the brief requires, so the dynamic rows carry CompanyId, OrderId and Lines.",
    "Only the using directives Dapper and System.Data are written, since System, System.Collections.Generic and System.Linq are implicit usings supplied by the caller; the entity files need no using directives.",
    "The SQL is a raw string literal (C# 11 and later), and it contains no interpolation, so the braces of the placeholder remain literal until the caller replaces them.",
    "Dapper's default command timeout and settings are used; the caller's 120-second timeout is assumed to apply to the connection as the brief states."
  ]
}
```