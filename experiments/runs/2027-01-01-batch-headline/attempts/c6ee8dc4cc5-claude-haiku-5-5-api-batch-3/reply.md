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

FILE: FindResultMapper.cs | CSharpQuery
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
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java-to-C# type mapping for entity properties: Integer to int?, int to int, boolean to bool, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?. The real column nullability is not given, so the Java types were used as the guide.",
    "Entity classes were written for every Java class (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink). Dapper needs no attributes for them, so none are written and no table name appears in them.",
    "The result maps in ShopMapper.xml have no query of their own, so they produce no query file. Only FindResultMapper.findResult is translated to a query file.",
    "The {{schema}} placeholder is written in front of ShopOrderLines and ShopOrders in the SQL text, as the rules require, and is otherwise left unchanged.",
    "The query class is named FindResultMapper, as the Java interface is, and is in file FindResultMapper.cs. The method is FindResult(IDbConnection connection, List<int> ids) and returns List<dynamic>, because the query returns a projection.",
    "The MyBatis foreach over ids is replaced by Dapper list expansion: the SQL uses 'IN @ids' and the anonymous object is new { ids }. Dapper adds the parentheses itself, so they are not written in the SQL.",
    "Difference for an empty ids list: MyBatis renders 'IN ()', which SQL Server rejects with a syntax error. Dapper expands an empty list to an always-false condition and returns no rows. The translation keeps Dapper's behavior and does not reproduce the error.",
    "The MyBatis resultType is ShopOrder, so MyBatis would map only CompanyId and OrderId to that class and drop Lines. The translation follows the caller's specification, which returns the dynamic columns CompanyId, OrderId and Lines.",
    "The query file writes no using directives for System, System.Collections.Generic or System.Linq, because the caller supplies them as implicit usings. ToList() comes from System.Linq.",
    "The command timeout, transactions and connection handling are left to the caller, as the environment states. Nothing is configured in the translation."
  ]
}
```