FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? CustomerId { get; set; }
    public DateTime? PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? ProductId { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal? UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int? DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string? Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int? LinkId { get; set; }
    public int? FromProductId { get; set; }
    public int? ToProductId { get; set; }
}
```

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            WITH DepartmentTree AS (
                SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
                FROM {{schema}}.ShopDepartments AS d
                WHERE d.ParentDepartmentId IS NULL
                UNION ALL
                SELECT c.DepartmentId, c.Name, t.Depth + 1
                FROM {{schema}}.ShopDepartments AS c
                JOIN DepartmentTree AS t ON c.ParentDepartmentId = t.DepartmentId)
            SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
            FROM DepartmentTree AS t
            WHERE t.Depth >= 2
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (made by Anthropic); exact version not certain from within the conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int?, String to string?, LocalDateTime to DateTime?, BigDecimal to decimal?; primitive int and boolean map to non-nullable int and bool. The input gives no column nullability, so the nullable choice follows the Java types.",
    "Entity classes carry no table annotation or mapping attribute: Dapper needs none, and the input names no table for any entity except ShopDepartments, which appears only in the findResult SQL text.",
    "The {{schema}} placeholder is written as the schema of the ShopDepartments table in the SQL text, the only table reference in the input.",
    "Only findResult is a query. The resultMap elements are mapping definitions, not queries, so they produce no query files; their entity classes are still translated.",
    "FindResult returns List<dynamic> from connection.Query<dynamic>(sql).ToList(), because the source query returns a projection (DepartmentId, Name, Depth) and no parameter class exists.",
    "The query has no parameters, so the call passes no parameter object to Dapper.",
    "The XML entity &gt;= is translated to >= in the SQL text; the CTE is kept unchanged, with its anchor-column aliases and its recursion on ParentDepartmentId.",
    "The query class is named FindResultMapper after the source mapper; the method is named FindResult as in the source.",
    "The SQL is a C# raw string literal, so its line breaks and indentation are kept; the caller's SQL Server session settings apply unchanged.",
    "Integer and other nullable columns use nullable C# types, so NULL values from the database are read without a Dapper type error."
  ]
}
```