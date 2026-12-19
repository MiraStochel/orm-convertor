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

FILE: FindCollectionParameterOverAnIntermediateResultMapper.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCollectionParameterOverAnIntermediateResultMapper
{
    public static List<dynamic> FindCollectionParameterOverAnIntermediateResult(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            WITH LineCount AS (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.ProductId IN @ids
                GROUP BY ol.CompanyId, ol.OrderId)
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
            FROM [{{schema}}].[ShopOrders] AS o
            JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
            """;

        return connection.Query<dynamic>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml holds only resultMaps and no queries; its mappings are carried by the entity classes (same property names and column-derived types), so it has no separate translated file.",
    "Entity classes are plain classes with no Dapper or table attributes; Dapper maps columns to properties by name, and the table names are used only in the SQL text.",
    "The Java mapper interface name is used as the name of the query's public static class; the file is named after it with the .cs extension.",
    "The query's source resultType is ShopOrder, but the source query returns a projection with CompanyId, OrderId and Lines, so the translation returns List<dynamic> as the specification requires.",
    "Type mapping from the database: INT to int (int? where nullable), NVARCHAR/VARCHAR to string (string? where nullable, otherwise initialised to string.Empty), DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime. Java types are ignored where they differ, since the database defines nullability and types.",
    "The IN list is expanded by Dapper from the List<int> parameter named ids (written as IN @ids), which matches the MyBatis foreach over ids.",
    "An empty ids list is not an input MyBatis can run (it produces IN () and invalid SQL). Dapper expands an empty list to a set that matches no rows, so an empty list returns zero rows here; this difference is assumed acceptable.",
    "The schema placeholder is written as a bracketed identifier, [{{schema}}].[Table], in the SQL text, with the table names unchanged.",
    "COUNT(*) yields an int, so Lines is read as a dynamic int value.",
    "The query uses the open connection as given and does not open, commit, or close a transaction.",
    "Dapper's dynamic rows are read by the column aliases CompanyId, OrderId and Lines, in that order as the specification gives, and the row order is not guaranteed."
  ]
}
```