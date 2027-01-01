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
  "model": "Claude, an AI model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity class was translated to a C# entity class of the same name in namespace Shop, with one property per Java field, in the same order.",
    "Property types follow the SQL columns: INT to int, NVARCHAR/VARCHAR to string, BIT to bool, DATETIME2(3) to DateTime, DECIMAL(18,4) to decimal. Nullable columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes, ShopDepartments.ParentDepartmentId) map to nullable types (string?, int?). Non-nullable string properties are initialized to string.Empty to avoid nullable warnings.",
    "The Java primitive int and boolean fields map to non-nullable int and bool; Java Integer fields on NOT NULL columns map to int as well.",
    "The MyBatis resultMap elements have no query of their own in the input, so they produce no query methods; they are represented only by the entity classes.",
    "The only query is findResult. It is translated as a projection returning List<dynamic>, as the task requires, so all three columns DepartmentId, Name and Depth are returned. The MyBatis resultType ShopDepartment would map only DepartmentId and Name onto the entity and ignore Depth; this difference is intentional and follows the task's required result shape.",
    "The XML entity &gt;= in the source is translated to >= in the SQL text.",
    "The schema placeholder is written as [{{schema}}].[ShopDepartments] with brackets, which matches the bracketed form of the DDL and stays valid for any schema name.",
    "The SQL text is kept as written in the source: no ORDER BY, no hints, no added or removed clauses. The recursive CTE and its MAXRECURSION default (100) behave as in the source.",
    "The query class is named FindResultMapper (matching the mapper file) and the method is FindResult, which takes only the IDbConnection parameter because the query has no parameters.",
    "The query uses Dapper's default buffered Query<dynamic> and ToList(), relying on the implicit System.Linq using supplied by the caller.",
    "The file names are the entity class names with .cs, and the query file is named FindResultMapper.cs.",
    "No Dapper attributes, table attributes or mapping configuration were added, because the entities are plain classes and Dapper maps columns by name with the defaults."
  ]
}
```