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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
WHERE t.Depth >= 2";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the model itself)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no select, insert, update or delete statements, so it yields no query file. Its resultMaps are not translated because Dapper maps columns to properties by name and the column names equal the property names.",
    "One entity file is produced for each of the seven Java classes, in namespace Shop, with properties named as the Java fields.",
    "Entity property types follow the database column types: INT to int, NVARCHAR and VARCHAR to string, DATETIME2 to DateTime, BIT to bool, DECIMAL(18,4) to decimal. Nullable columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes, ShopDepartments.ParentDepartmentId) become nullable types. Java Integer and int fields on NOT NULL columns become non-nullable C# types.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings.",
    "The query class is named FindResultQuery, in file FindResultQuery.cs, with the method FindResult taking only IDbConnection connection, as the calling rules require.",
    "FindResult returns List<dynamic> through connection.Query<dynamic>(sql).ToList(), because the query returns a projection and the spec asks for dynamic rows. The source's resultType ShopDepartment is not used, since the Depth column has no property on that entity.",
    "The SQL text is the source SQL with the XML entity &gt;= decoded to >=, and the unqualified {{schema}}.ShopDepartments reference written as [{{schema}}].[ShopDepartments]. All other SQL text is unchanged.",
    "The query has no parameters, so no anonymous parameter object is passed to Query.",
    "Dapper's default buffered query is used, and the caller's command timeout applies as configured.",
    "The Java class declarations carry no table or column annotations, so none are added; the tables are referenced only inside the SQL text."
  ]
}
```