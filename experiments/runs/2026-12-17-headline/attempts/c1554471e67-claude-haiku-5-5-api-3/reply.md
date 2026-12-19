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

FILE: FindRecursiveDescentOfAHierarchy.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRecursiveDescentOfAHierarchyQuery
{
    private const string Sql = @"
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
WHERE t.Depth >= 2";

    public static List<dynamic> FindRecursiveDescentOfAHierarchy(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query in the input is the select findRecursiveDescentOfAHierarchy; the resultMap elements in ShopMapper.xml are not queries, so only one CSharpQuery file is produced.",
    "The seven Java classes are translated one-to-one into C# entity classes with the same class and property names as the Java fields, typed after the database columns: NOT NULL INT is int, NULL INT is int?, NVARCHAR/VARCHAR is string (string? for nullable columns), DECIMAL is decimal, BIT is bool, DATETIME2 is DateTime.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference type warnings do not arise; the database has no default for them, and Dapper overwrites them on read.",
    "The Java class property types (Integer, int, boolean, BigDecimal, LocalDateTime) were replaced by the C# types derived from the database columns, because the rows are read from the database and not from the Java classes.",
    "The MyBatis resultType ShopDepartment of the query is replaced by a dynamic projection, as the specification requires: the method returns List<dynamic> and the rows carry the columns DepartmentId, Name and Depth.",
    "The SQL is kept as written, with the XML entity &gt;= decoded to >=, and with no parameters, so the query method takes only the connection. The table references are written as [{{schema}}].[ShopDepartments] with brackets, which is the same table.",
    "The SQL is held in a verbatim string constant; the statement contains no double quotes and no parameter markers, so the verbatim string needs no escaping.",
    "The recursive CTE is kept without a MAXRECURSION option, so the recursion limit of SQL Server (the default of 100 levels) applies as it does in the source query.",
    "The implicit usings System, System.Collections.Generic and System.Linq supply List<T> and ToList(), so the query file carries only the using directives for Dapper and System.Data; the namespace Shop is file-scoped as in the entity files.",
    "The query class is named FindRecursiveDescentOfAHierarchyQuery, because the class name is free and the method keeps the name of the source query.",
    "The entity files are named after their classes (ShopCustomer.cs and so on) with the .cs extension required for the CSharpEntity role; no repository class, configuration or connection string is produced."
  ]
}
```