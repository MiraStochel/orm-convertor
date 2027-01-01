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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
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
  "model": "Claude (Anthropic); exact version not verifiable from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input has one query, findResult in FindResultMapper.xml; it becomes FindResultQuery.cs with method FindResult, which takes only the connection and returns List<dynamic> (projection DepartmentId, Name, Depth), as the caller specified. The class is named FindResultQuery because a class cannot share the name of its member method.",
    "ShopMapper.xml holds only resultMaps and no queries, so it yields no query file. Its column-to-property mappings are already reflected by the property names of the entity classes, and Dapper maps by name case-insensitively with the default settings, so no mapping file is needed. Both XML files are therefore translated into the files above and no file is emitted for ShopMapper.xml.",
    "Each Java class becomes a C# class with the same name, in namespace Shop, with one auto-property per Java field under the same name.",
    "Java Integer, String, LocalDateTime and BigDecimal (reference types, nullable in Java) become int?, string?, DateTime? and decimal?. Java primitives int and boolean become int and bool, so a NULL in a non-nullable column raises an error in Dapper, as a null for a primitive would in the source.",
    "The source names no table for the entity classes other than ShopDepartments (used in findResult), so no table annotations or schema attributes are written on the entity classes; the only place {{schema}} appears is the table reference in the findResult SQL text.",
    "The SQL text of findResult is kept as written, including the recursive CTE written without the RECURSIVE keyword, which is correct for T-SQL. Its default recursion limit of 100 is kept, and no MAXRECURSION option is added, so a cyclic hierarchy fails the same way in both versions.",
    "The query has no parameters, so the Dapper call passes no parameter object.",
    "The SQL is a raw string literal so that the {{schema}} placeholder is kept as literal text; it is not an interpolated string.",
    "The entity files are emitted without using directives because they need none, and the query file carries only using Dapper and using System.Data, since System.Collections.Generic and System.Linq are supplied by the caller."
  ]
}
```