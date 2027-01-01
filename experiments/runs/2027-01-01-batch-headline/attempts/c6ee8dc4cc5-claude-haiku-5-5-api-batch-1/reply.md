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
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap declarations and no query. Its column-to-property mappings are not translated into code; Dapper's default name matching maps the columns to the entity properties, which carry the same names as the columns. No file is produced for it because the roles allow only entity and query files.",
    "Dapper core has no table annotation and no other package may be referenced, so the entity classes carry no table attribute. The only tables named in the input are ShopOrderLines and ShopOrders, and both appear in the SQL text as {{schema}}.ShopOrderLines and {{schema}}.ShopOrders.",
    "The Java property types are mapped as follows: Integer to int?, int to int, boolean to bool, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?. Nullable reference types are respected through string? for text columns.",
    "The entity class names and property names are kept as in the input. The entity classes ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink, ShopOrderLineAllocation and ShopOrderLine are translated even though FindResult does not use them, because every input file is to be translated.",
    "The query FindResult is a projection, so it returns List<dynamic>. The rows carry CompanyId, OrderId and Lines. MyBatis with resultType ShopOrder would drop Lines, since ShopOrder has no such property; the translation keeps it because the caller compares that field.",
    "The query file is named FindResultMapper.cs and its class is FindResultMapper, which keeps the name of the Java interface. The method is FindResult(IDbConnection connection, List<int> ids).",
    "The MyBatis foreach over ids is replaced by Dapper list expansion with 'IN @ids' and the anonymous parameter object new { ids }. Dapper expands the list into one parameter per element.",
    "A difference exists for an empty ids list. MyBatis emits 'IN ()', which SQL Server rejects with a syntax error. Dapper expands an empty list to a subquery that returns no rows, so the translation returns an empty list. The caller is assumed to test with non-empty lists.",
    "The raw string literal in the query file keeps the SQL text on one statement. The SQL is T-SQL and runs on SQL Server 2022 under the environment the caller defines.",
    "The using directives are Dapper and System.Data. System.Linq is used for ToList() and is supplied by the caller as an implicit using, so it is not repeated in the file.",
    "Row order is not compared, so the query has no ORDER BY, which is the same as in the input.",
    "The default buffered behaviour of Dapper's Query is used, so the method returns a fully materialised list."
  ]
}
```