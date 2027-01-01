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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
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

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact model version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no query, so it yields no query file; its column-to-property mapping is covered by the entity classes, since Dapper maps columns to properties by name.",
    "The Java entity classes map to C# entity classes with the same names and property names. Property types follow the SQL column types and nullability: NOT NULL INT becomes int, NULL INT becomes int?, NVARCHAR/VARCHAR becomes string (string? when the column is nullable), DECIMAL(18,4) becomes decimal, BIT becomes bool, DATETIME2(3) becomes DateTime.",
    "Non-nullable string properties are initialised to string.Empty so the file compiles without nullable-reference warnings; nullable string columns are declared string?.",
    "The entity classes carry no table or schema attribute. The input has none, the role requires plain classes, and the table is named in the SQL text, which uses {{schema}}.",
    "The findResult query has resultType ShopDepartment in the source. Per the caller's specification, the translation returns a projection with the columns DepartmentId, Name and Depth as dynamic rows, so it does not return ShopDepartment objects.",
    "The SQL is copied from the source with three changes: the HTML entity &gt;= is decoded to >=, which is the operator the SQL needs; the unbracketed {{schema}}.ShopDepartments references are written as [{{schema}}].[ShopDepartments], which names the same table; and the text is placed in a C# raw string literal. The CTE logic, the anchor, the recursive member and the final filter Depth >= 2 are unchanged.",
    "The query file is named FindResult.cs and its static class is named FindResultQuery, because the method FindResult cannot share the name of its enclosing class. The method signature is FindResult(IDbConnection connection) with return type List<dynamic>, as the caller's specification requires.",
    "The query uses connection.Query<dynamic>(sql) without parameters, because the source query takes no parameters. The result is materialised with ToList, which relies on the implicit System.Linq using.",
    "The ShopDepartments table has a self-referencing foreign key and the recursive CTE has no cycle guard, as in the source. The translation assumes the data holds no cycle, so the recursion terminates as it does in the source."
  ]
}
```