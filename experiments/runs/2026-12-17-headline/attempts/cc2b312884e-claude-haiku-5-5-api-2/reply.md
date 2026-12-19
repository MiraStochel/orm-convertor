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

FILE: FindIntermediateResultReadTwice.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindIntermediateResultReadTwiceMapper
{
    public static List<dynamic> FindIntermediateResultReadTwice(IDbConnection connection)
    {
        const string sql = """
            WITH LineCount AS (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.CompanyId, ol.OrderId)
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
            FROM [{{schema}}].[ShopOrders] AS o
            JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
            WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount AS m)
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model made by Anthropic (exact version not stated to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no queries; Dapper maps columns to properties by name, so no file was produced for it and its resultMaps are not translated into code.",
    "Entity classes were produced for the seven Java classes; property names are kept as in the Java source and the types follow the SQL columns (DECIMAL to decimal, DATETIME2 to DateTime, BIT to bool, INT to int).",
    "Nullability of entity properties follows the database: Notes and ParentDepartmentId are nullable (string? and int?); all other columns are NOT NULL, even where the Java source uses Integer.",
    "String properties that are NOT NULL in the database are initialised to string.Empty to satisfy nullable reference types.",
    "The source query has resultType ShopOrder, but its columns CompanyId, OrderId and Lines are returned as a dynamic projection as the task requires, so the query returns the three columns and not full ShopOrder objects.",
    "The source placeholder {{schema}} is written inside square brackets as [{{schema}}] for every table in the SQL text; the placeholder is replaced before compilation.",
    "The SQL is kept as T-SQL inside a C# raw string literal with no parameters; the method takes only the connection, as the task specifies.",
    "The query class is named FindIntermediateResultReadTwiceMapper after the source mapper, since a class cannot share its name with its method.",
    "The namespace Shop is used for entity and query files, matching the Java package and the namespace named in the task.",
    "No data attributes such as Table or Column were added to the entity classes, because Dapper maps by column name and the task asks for plain classes.",
    "The query's row order is not guaranteed by the SQL, since it has no ORDER BY; the task states the order is not compared."
  ]
}
```