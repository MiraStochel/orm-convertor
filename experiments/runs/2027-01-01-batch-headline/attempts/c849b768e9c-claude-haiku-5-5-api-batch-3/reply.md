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
    private const string Sql = """
        SELECT ol.*
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM [{{schema}}].[ShopProducts] AS p WHERE p.UnitPrice > 1)
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no statements, so no query file is produced for it; its resultMaps are reflected by the entity properties, which Dapper maps by name.",
    "FindResultMapper.xml contains one query, findResult, with no parameters, so the method takes only the connection.",
    "The MyBatis query text is translated as written, with the escaped greater-than sign read as '>'. SELECT * is written as SELECT ol.* because the query has no join; the returned columns and their order are the same.",
    "Table references are written as [{{schema}}].[TableName], with {{schema}} in brackets, and the unqualified table name in the source is treated as the table in the input schema.",
    "Entity types follow the Java types and the column nullability: Integer and int become int, BigDecimal becomes decimal, boolean becomes bool, LocalDateTime becomes DateTime, and String becomes string, or string? where the column is NULL. Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings.",
    "Entity classes are produced for all seven Java classes of the input, although only ShopOrderLine is used by the query.",
    "The query file has only the using directives Dapper and System.Data; List<T> and the LINQ ToList call come from the implicit usings the caller supplies.",
    "The query method does not set a command timeout; it relies on the caller's 120-second configuration, as the environment section describes.",
    "Dapper maps columns to properties by case-insensitive name without underscore matching, which matches the column names of the table exactly."
  ]
}
```