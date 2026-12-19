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

FILE: FindRecursiveDescentOfAHierarchyMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRecursiveDescentOfAHierarchyMapper
{
    private const string Sql = """
        WITH DepartmentTree AS (
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE d.ParentDepartmentId IS NULL
            UNION ALL
            SELECT c.DepartmentId, c.Name, t.Depth + 1
            FROM [{{schema}}].[ShopDepartments] AS c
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
  "model": "Claude, a large language model by Anthropic (exact version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces no query file; its mappings are covered by the entity classes.",
    "Each Java class maps to a C# entity class with the same name and property names; the Java Integer/int/boolean/BigDecimal/LocalDateTime types map to int/int?, int, bool, decimal and DateTime.",
    "Java Integer properties are non-nullable int in C# where the table column is NOT NULL; ShopDepartment.ParentDepartmentId (nullable column) is int? and ShopOrderLineAllocation.Notes and ShopCustomer.Notes (nullable columns) are string?.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types.",
    "Entity classes carry no table or column attributes; the schema placeholder appears only in the SQL text of the query, written as [{{schema}}].[ShopDepartments].",
    "The query's SQL is kept as the T-SQL of the source (recursive CTE, depth filter Depth >= 2), with the XML escape &gt;= turned into >=; the SQL is written as a raw string literal.",
    "The query method returns List<dynamic> via connection.Query<dynamic>(Sql).ToList(), so the rows carry the columns DepartmentId, Name and Depth; the MyBatis resultType ShopDepartment is not kept because the specification requires dynamic rows.",
    "The query class is named FindRecursiveDescentOfAHierarchyMapper after the source mapper, and the method keeps the name findRecursiveDescentOfAHierarchy in PascalCase.",
    "Only the usings that the files need beyond the implicit ones are written; System.Linq and System.Collections.Generic come from the implicit usings.",
    "The recursive CTE is assumed to terminate on the data, as in the source, since no cycle guard is present in the source query."
  ]
}
```