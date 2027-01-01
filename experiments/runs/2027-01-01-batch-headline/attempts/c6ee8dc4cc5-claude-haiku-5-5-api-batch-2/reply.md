FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? CustomerId { get; set; }
    public DateTime? PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? ProductId { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal? UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int? DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string? Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int? LinkId { get; set; }
    public int? FromProductId { get; set; }
    public int? ToProductId { get; set; }
}
```

FILE: FindResultMapper.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            WITH LineCount AS (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM {{schema}}.ShopOrderLines AS ol
                WHERE ol.ProductId IN @ids
                GROUP BY ol.CompanyId, ol.OrderId)
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
            FROM {{schema}}.ShopOrders AS o
            JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
            """;

        return connection.Query<dynamic>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model made by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every Java entity class becomes a C# entity class with the same name and property names. Integer maps to int?, int to int, boolean to bool, BigDecimal to decimal?, LocalDateTime to DateTime?, and String to string?. The input gives no column nullability, so nullable types were chosen where the Java type is a boxed type.",
    "The only query is findResult. Its source returns ShopOrder, so the translated method returns List<dynamic> with the projection columns CompanyId, OrderId and Lines, as the task specifies.",
    "MyBatis maps the result to ShopOrder, which has no Lines property, so the source rows carry no Lines value. The translation exposes Lines in each dynamic row, as the task requires. The caller must account for this difference when comparing rows.",
    "The list parameter is written as 'IN @ids', which Dapper expands to one parameter per element. Dapper expands an empty list to a query that returns no rows. MyBatis would emit 'IN ()', which is a syntax error. The two differ for an empty ids list, and the translation assumes the caller does not pass one.",
    "The query class is named FindResultMapper, the same as the source interface, and the method is named FindResult, as the source names it. The file is named FindResultMapper.query.cs, following the source file name.",
    "The table names are ShopOrderLines and ShopOrders, as the source SQL gives them, in the schema placeholder {{schema}}. The SQL is written as a C# raw string literal, which contains no interpolation.",
    "The method takes List<int> ids as a non-null list. The caller is assumed to pass a non-null list.",
    "No using directive beyond Dapper and System.Data is needed. The entity files need none, because System is an implicit using. The namespace is Shop, as in the source Java packages."
  ]
}
```