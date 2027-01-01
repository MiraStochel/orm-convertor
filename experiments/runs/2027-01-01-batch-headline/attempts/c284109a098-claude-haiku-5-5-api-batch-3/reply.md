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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            WITH LineCount AS (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM {{schema}}.ShopOrderLines AS ol
                WHERE ol.ProductId IN @ids
                GROUP BY ol.CompanyId, ol.OrderId)
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
            FROM {{schema}}.ShopOrders AS o
            JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
            """;

        return connection.Query<dynamic>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model; the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes mirror the Java fields, with C# types: Integer and int become int (int? for the nullable ParentDepartmentId), String becomes string (string? for nullable NVARCHAR columns), LocalDateTime becomes DateTime, boolean becomes bool, and BigDecimal becomes decimal. Non-nullable string properties are initialised to string.Empty.",
    "FindResult returns List<dynamic> because the query is a projection. The ShopOrder entity is not used for it, since the Lines column has no property there.",
    "The ids parameter is a List<int>, passed to Dapper as new { ids }. The SQL uses 'IN @ids', which Dapper expands into a parameter list.",
    "Difference on empty input: MyBatis's foreach over an empty collection emits '()', which SQL Server rejects with a syntax error. Dapper expands an empty list to a subquery that returns no rows, so the translation returns an empty list where the source fails. The two cannot be matched exactly, and I chose the no-row behaviour.",
    "The SQL keeps the original schema qualification style ({{schema}}.Table) and the same CTE, grouping and join logic as the MyBatis statement.",
    "The query file is named FindResultMapper.cs and holds a static class of the same name, since no repository class is requested.",
    "Nothing was run, searched or read. The answer is written from the given input only."
  ]
}
```