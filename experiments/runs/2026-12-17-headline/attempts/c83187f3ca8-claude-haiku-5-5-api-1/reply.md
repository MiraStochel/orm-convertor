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

FILE: FindCountOverDistinctValues.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCountOverDistinctValuesQuery
{
    public static List<dynamic> FindCountOverDistinctValues(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], COUNT(DISTINCT [OrderId]) AS [Orders]
            FROM [{{schema}}].[ShopOrderLines]
            GROUP BY [ProductId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated here; I cannot verify it)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are plain classes with no Dapper or EF attributes, because Dapper maps by column name and the table name lives in the SQL text.",
    "Each input entity class becomes its own CSharpEntity file, named after the class.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; nullable columns use string? and int?.",
    "The projection in FindCountOverDistinctValues is translated to COUNT(DISTINCT [OrderId]) grouped by [ProductId], which is what EF Core translates the LINQ GroupBy/Distinct/Count into. OrderId is counted without the CompanyId, as the source does.",
    "The column aliases ProductId and Orders match the names the caller reads, so the dynamic rows carry exactly those keys.",
    "The query takes no parameters, so the method takes only IDbConnection connection.",
    "The query method returns List<dynamic> via Dapper's non-generic Query(sql) followed by ToList(); System.Linq comes from the implicit usings, so it is not repeated.",
    "The wrapper class is named FindCountOverDistinctValuesQuery because a member cannot share the name of its enclosing class.",
    "Schema placeholder {{schema}} is written unchanged in every SQL text and was not replaced by me.",
    "The raw string literal for SQL requires C# 11 or later, which the C# 14 build supports."
  ]
}
```