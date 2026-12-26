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
using System;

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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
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
WHERE t.Depth >= 2;";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context note with the user's email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored and not used in the translation."
  ],
  "assumptions": [
    "The code was not compiled or run; the translation is written from the message and prior knowledge only.",
    "The static class holding the query is named FindResultQuery, because a C# member cannot have the same name as its enclosing type; the method keeps the name FindResult (the source id findResult in Pascal case, as the caller names it).",
    "The query returns List<dynamic> (Dapper rows with the columns DepartmentId, Name, Depth) rather than ShopDepartment, because the task states that the result is a projection and ShopDepartment has no Depth property.",
    "ShopMapper.xml contains only result maps and no query; it is translated by the entity classes, whose property names equal the column names, so Dapper's default name matching replaces the result maps and no separate file is emitted for it.",
    "Entity properties are typed after the table columns: NOT NULL INT columns become int (although the Java fields are Integer), nullable columns become int? or string?, DATETIME2(3) becomes DateTime, DECIMAL(18,4) becomes decimal, BIT becomes bool.",
    "Non-nullable string properties are initialised with string.Empty to compile without warnings under nullable reference types.",
    "The table is written as [{{schema}}].[ShopDepartments], with brackets as in the DDL, on the assumption that the replacement value for {{schema}} carries no brackets of its own.",
    "The XML entity &gt;= of the source is written as >= in the SQL text.",
    "The default recursion limit of SQL Server (MAXRECURSION 100) is kept, as in the source query; no OPTION clause is added.",
    "No command timeout and no transaction are set in the method; the caller's environment supplies them.",
    "The using directives for System.Collections.Generic and System.Linq are left out of the query file because the caller supplies them as implicit usings; System.Data and Dapper are written in the file."
  ]
}
```