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
    public DateTime PlacedAt { get; set; }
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
    public decimal UnitPrice { get; set; }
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
    public decimal UnitPrice { get; set; }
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.Description AS Text, o.CustomerId AS CustomerId
            FROM {{schema}}.ShopOrderLines AS ol
            INNER JOIN {{schema}}.ShopOrders AS o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
            WHERE o.CustomerId > 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int?, primitive int to int, boolean to bool, String to string?, BigDecimal to decimal and LocalDateTime to DateTime; nullability follows the Java types.",
    "Entity classes carry no table attributes: Dapper maps by name and the input has no table annotations. The {{schema}} placeholder appears only in the SQL text.",
    "ShopMapper.xml contains only resultMaps and no statements. Its column-to-property mappings are covered by the entity classes and Dapper's name-based mapping, so it produces no separate file.",
    "FindResultMapper.xml has one statement, findResult, translated as FindResult in the class FindResultQuery. It returns List<dynamic> with the columns Text and CustomerId, as the caller specifies. The resultType ShopOrderLine of the source is not used, because the specified projection replaces it.",
    "The column alias Text is not a reserved word in SQL Server 2022 and is used unquoted, as in the source.",
    "The source's XML escape &gt; is read as the operator >.",
    "The SQL is held in a raw string literal, and the query is run with connection.Query<dynamic>(sql) in buffered mode with the driver's default command timeout, as the caller's environment states.",
    "The query takes no parameters, so no anonymous parameter object is passed.",
    "No query uses the other entity classes. They are translated as entity files only and have no query file."
  ]
}
```