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
    public System.DateTime? PlacedAt { get; set; }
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

FILE: FindCollectionParameterOverAnIntermediateResultMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCollectionParameterOverAnIntermediateResultMapper
{
    public static List<dynamic> FindCollectionParameterOverAnIntermediateResult(IDbConnection connection, List<int> ids)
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
  "model": "Claude (Anthropic); the exact model version is not available to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are taken from the SQL text: {{schema}}.ShopOrderLines and {{schema}}.ShopOrders. The Java class names do not determine table names.",
    "Java Integer maps to int?, String to string?, LocalDateTime to System.DateTime?, BigDecimal to decimal?, boolean to bool and int to int. Reference-type Java fields are made nullable so that SQL NULLs map without error.",
    "The entity files use fully qualified System.DateTime instead of a using directive, because System is an implicit using of the caller.",
    "ShopMapper.xml contains no queries, so it produces no file. Its resultMaps are replaced by Dapper's default case-insensitive mapping of columns to property names. The id/result distinction (key declarations) has no Dapper equivalent and is not carried over.",
    "The ShopMapper.xml namespace 'Shop.ShopMapper' is not used. The C# namespace is Shop, from the Java package.",
    "The query method returns List<dynamic> because the query is a projection; the entity ShopOrder is still translated as an entity file.",
    "The query class is named FindCollectionParameterOverAnIntermediateResultMapper, keeping the name of the Java mapper interface. The file is named after the same class.",
    "The MyBatis foreach over ids becomes Dapper list expansion: 'IN @ids' with an anonymous object new { ids }. Dapper emits the parenthesised value list itself.",
    "Difference for an empty ids list: MyBatis would emit 'IN ()', which SQL Server rejects with a syntax error. Dapper 2.1.79 expands an empty list to a set that matches no row, so the translation returns an empty result instead of failing.",
    "The ids list is List<int>, so null elements are not representable. A Java List<Integer> containing null would produce 'IN (NULL)' in MyBatis, which matches no row, and is not passed through here.",
    "The raw string literal contains {{schema}} unchanged. It is replaced with the real schema before compilation, as the task requires.",
    "The method takes the connection as given and does not open or close it. Dapper uses the connection's current state."
  ]
}
```