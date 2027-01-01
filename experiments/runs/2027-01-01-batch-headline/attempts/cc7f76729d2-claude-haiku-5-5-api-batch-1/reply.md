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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[Description] AS [Text], o.[CustomerId] AS [CustomerId]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            INNER JOIN [{{schema}}].[ShopOrders] AS o
                ON o.[CompanyId] = ol.[CompanyId] AND o.[OrderId] = ol.[OrderId]
            WHERE o.[CustomerId] > 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not verified by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every input Java entity class is translated to one C# entity class in namespace Shop with the same property names; the Java package Shop gives namespace Shop.",
    "Java Integer and int map to C# int, except ShopDepartment.ParentDepartmentId, which is nullable in the table and maps to int?.",
    "Java String maps to string for NOT NULL columns and string? for nullable columns (ShopCustomer.Notes, ShopOrderLineAllocation.Notes). Non-nullable string properties are initialized to string.Empty to avoid nullable warnings.",
    "Java BigDecimal maps to decimal; Java LocalDateTime maps to DateTime; Java boolean maps to bool.",
    "The MyBatis resultMaps in ShopMapper.xml have no query and no Dapper equivalent as a file; Dapper maps columns to properties by name (case-insensitive), so the id/result distinctions are dropped and the types they name are represented by the entity classes. No key attributes or table attributes are added, since the entity classes are plain.",
    "The only query is findResult in FindResultMapper.xml. Its source declares resultType ShopOrderLine, but its columns Text and CustomerId are not properties of ShopOrderLine, so the source returns ShopOrderLine objects with default values. Following the caller's specification, the translation returns the projection as List<dynamic> with the columns Text and CustomerId.",
    "The query class is named FindResultMapper after the mapper namespace, and the method is FindResult, taking only IDbConnection connection, since the source query has no parameters.",
    "Column aliases Text and CustomerId are written in square brackets in the SQL, and the schema placeholder is written as [{{schema}}] in every table reference, matching the bracketed style of the DDL.",
    "The SQL is written as a C# 11+ raw string literal; it contains no C# interpolation, so the braces of the placeholder are literal text.",
    "The query uses Dapper's default buffered Query<dynamic> with no parameters, and the result is materialized with ToList(), relying on the implicit System.Linq using.",
    "Each file carries its own using directives: FindResultMapper.cs carries using System.Data and using Dapper; entity files carry none, since they need only implicit usings."
  ]
}
```