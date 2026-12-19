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

FILE: FindRecursiveDescentOfAHierarchyMapper.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecursiveDescentOfAHierarchyMapper
{
    public static List<dynamic> FindRecursiveDescentOfAHierarchy(IDbConnection connection)
    {
        const string sql = @"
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
";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only one query exists in the input: findRecursiveDescentOfAHierarchy in FindRecursiveDescentOfAHierarchyMapper.xml. It is translated to one query file, FindRecursiveDescentOfAHierarchyMapper.cs, with class FindRecursiveDescentOfAHierarchyMapper and method FindRecursiveDescentOfAHierarchy.",
    "The query returns a projection as the task specifies, so the method returns List<dynamic> and runs connection.Query<dynamic>(sql) without a parameter object, because the source query has no parameters.",
    "The XML entity escape &gt;= in the SQL text was decoded to >= in the C# SQL text.",
    "The SQL text keeps {{schema}}.ShopDepartments as the table reference, as the rules require.",
    "ShopMapper.xml contains only resultMaps and no queries. Its information is carried by the entity classes, so it produces no separate file.",
    "One entity file is produced for each Java class (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink), with the Java field names as property names.",
    "Java Integer maps to int?, Java int and boolean map to int and bool, Java String maps to string?, Java BigDecimal maps to decimal?, and Java LocalDateTime maps to DateTime?. Nullability follows the Java object types, because the database nullability of the columns is not given in the input.",
    "The entity classes carry no table or mapping attributes, because the input has none and Dapper maps columns to properties by name. The table names of the other entities are not given in the input, so none are written.",
    "The DepartmentId, Name and Depth columns in the projection are matched by Dapper to the dynamic row's member names, as the task specifies."
  ]
}
```