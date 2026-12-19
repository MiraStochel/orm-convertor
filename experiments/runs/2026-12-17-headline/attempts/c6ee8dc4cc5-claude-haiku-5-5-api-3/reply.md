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
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?, primitive int to int and boolean to bool, since the Java reference types are nullable.",
    "Entity classes are plain public classes with get/set properties, one file per Java class, in file-scoped namespace Shop; they carry no table or mapping attributes, because Dapper needs none and the schema is written only in the SQL text.",
    "ShopMapper.xml contains only resultMap definitions and no query. Dapper maps result columns by name, so no file is produced for it and its mappings are represented by the entity properties.",
    "The MyBatis mapper interface and its XML select are translated into one query file, class FindCollectionParameterOverAnIntermediateResultMapper, with the method FindCollectionParameterOverAnIntermediateResult.",
    "The query returns a projection, so the method returns List<dynamic>, built with connection.Query<dynamic>(...).ToList(); the columns CompanyId, OrderId and Lines keep their aliased names.",
    "The MyBatis foreach over ids becomes Dapper's list expansion with 'IN @ids' and the anonymous object new { ids }. The ids parameter is List<int>.",
    "An empty ids list makes MyBatis generate 'IN ()', which fails on SQL Server, whereas Dapper expands it to an empty set and returns no rows. A null ids list or null items are not handled by either translation and were not compensated for.",
    "The table names are kept exactly as in the source (ShopOrderLines, ShopOrders) with the {{schema}} placeholder, even though the entity classes are named ShopOrderLine and ShopOrder.",
    "The caller supplies the open connection; the method does not open or close it.",
    "Only the Dapper and System.Data usings are written in the query file, since System, System.Collections.Generic and System.Linq are implicit usings supplied by the caller.",
    "The SQL is kept as a raw string literal, with the same text and layout as the source query and the same parameter name ids."
  ]
}
```