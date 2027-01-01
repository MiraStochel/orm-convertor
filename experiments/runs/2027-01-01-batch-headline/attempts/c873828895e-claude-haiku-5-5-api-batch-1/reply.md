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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT ol.Description AS Text, o.CustomerId AS CustomerId
        FROM {{schema}}.ShopOrderLines AS ol
        INNER JOIN {{schema}}.ShopOrders AS o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
        WHERE o.CustomerId > 0
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int?, int to int, boolean to bool, String to string?, LocalDateTime to DateTime? and BigDecimal to decimal?. The nullable forms are used for reference types because Java reference fields can hold null.",
    "One entity file per Java class, with the same class and property names as the input; the resultMap elements add no code because Dapper maps by column name with its default settings.",
    "The resultMap id elements (composite keys) have no Dapper counterpart and are not translated.",
    "The findResult query has resultType ShopOrderLine, but its columns Text and CustomerId are not properties of ShopOrderLine. The translation follows the caller's specification: it returns dynamic rows carrying Text and CustomerId, not ShopOrderLine objects.",
    "The query has no parameters, so the method takes only the connection and Dapper receives no parameter object.",
    "Both table references in the SQL text use {{schema}} as the schema prefix. The SQL keeps the table names exactly as written (ShopOrderLines and ShopOrders, plural), because the SQL is raw text and the entity class names are not used for table mapping.",
    "The XML escape &gt; in the WHERE clause is written as the plain character > in the C# SQL text.",
    "The query class is named FindResultQuery so that it does not share its name with the method FindResult, which C# does not allow inside the same class.",
    "The SQL is a raw string literal so that its line breaks and the {{schema}} placeholder are kept exactly as written.",
    "The query uses Dapper's default buffered Query<dynamic> and converts the result with ToList(), which yields the List<dynamic> the caller expects.",
    "No tool, web source, memory, custom instruction or other context was used; the answer is derived only from the message."
  ]
}
```