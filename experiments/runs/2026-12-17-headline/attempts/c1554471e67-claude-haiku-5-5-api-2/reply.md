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
    public System.DateTime PlacedAt { get; set; }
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
  "model": "Claude, a model made by Anthropic (exact version not confirmed by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes take their property types from the SQL columns, not from the Java types: NOT NULL INT maps to int, NULL NVARCHAR maps to string?, NOT NULL NVARCHAR/VARCHAR maps to string (initialised to string.Empty), DECIMAL(18,4) maps to decimal, BIT maps to bool, DATETIME2(3) maps to System.DateTime, and the nullable ParentDepartmentId maps to int?.",
    "The entity files use System.DateTime fully qualified and carry no using directives, because the entity shape names no implicit usings.",
    "The resultMap definitions in ShopMapper.xml are not queries; they are represented only by the entity classes, which keep the property names of the Java classes.",
    "The only query is findRecursiveDescentOfAHierarchy. It is translated to the class FindRecursiveDescentOfAHierarchyMapper with the method FindRecursiveDescentOfAHierarchy(IDbConnection connection), as the task specifies, and returns List<dynamic>.",
    "The projection returns only DepartmentId, Name and Depth, as the task specifies. The MyBatis resultType ShopDepartment would not carry Depth, so the translation deliberately differs from the source's entity mapping and does not return ParentDepartmentId.",
    "The query takes no parameters, so Dapper is called with the SQL text alone.",
    "The {{schema}} placeholder is written in bracketed form, [{{schema}}].[ShopDepartments], to match the DDL; the source wrote it unbracketed. The SQL is kept as a C# raw string literal, which Dapper receives unchanged after placeholder replacement.",
    "The SQL is T-SQL for SQL Server 2022 and is kept as the source has it, including the recursive common table expression, the depth filter and the column aliases.",
    "The caller's connection is open, so the method does not open or close it, and no transaction is used.",
    "The class name FindRecursiveDescentOfAHierarchyMapper is derived from the source mapper name FindRecursiveDescentOfAHierarchyMapper.xml.",
    "The entity files use the namespace Shop, as the input's Java package does."
  ]
}
```