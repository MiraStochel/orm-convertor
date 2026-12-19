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

FILE: FindRecursiveDescentOfAHierarchy.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRecursiveDescentOfAHierarchyMapper
{
    private const string Sql = """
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

    public static List<dynamic> FindRecursiveDescentOfAHierarchy(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int?, String to string?, LocalDateTime to DateTime?, BigDecimal to decimal?, boolean to bool and primitive int to int, so nullability follows the Java declarations.",
    "Each Java entity class is translated to a C# entity class with the same name and property names; the MyBatis resultMap ids are not enforced, because Dapper has no composite-key mapping and maps columns to properties by name.",
    "ShopMapper.xml contains only resultMaps and no query, so it yields no query file; its resultMaps are covered by the entity classes.",
    "The input gives no table annotations and no table names beyond the one in the single query, so the entity files carry no table attribute. The only table named in the SQL is {{schema}}.ShopDepartments, which is written as the placeholder.",
    "The query FindRecursiveDescentOfAHierarchy has no parameters, so it is called with Query<dynamic> and no parameter object.",
    "The query returns a projection, so it returns List<dynamic> as the task requires; the resultType ShopDepartment of the source is not used, since the result also carries Depth, which ShopDepartment lacks.",
    "The query file is named FindRecursiveDescentOfAHierarchy.cs and its class keeps the MyBatis mapper name FindRecursiveDescentOfAHierarchyMapper; the method keeps the query name.",
    "The XML entity escape &gt;= is written as >= in the SQL text, which is the same SQL.",
    "The SQL text is kept verbatim as a raw string literal; the SQL is T-SQL for SQL Server 2022, and the recursive CTE is kept as in the source.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied on and not repeated; the file carries only using Dapper and using System.Data.",
    "The namespace Shop.ShopMapper and the mapper namespace of the query file are dropped, because C# has no counterpart to the MyBatis mapper namespace beyond the class name.",
    "No row ordering is imposed, since the task states that the order of the rows is not compared."
  ]
}
```