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

FILE: FindJoinOverTwoColumns.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindJoinOverTwoColumnsMapper
{
    public static List<dynamic> FindJoinOverTwoColumns(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.Description AS Text, o.CustomerId AS CustomerId
            FROM {{schema}}.ShopOrderLines AS ol
            INNER JOIN {{schema}}.ShopOrders AS o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
            WHERE o.CustomerId > 0
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The ShopMapper.xml file contains only resultMap elements and no statements, so it yields no query file. Dapper maps columns to properties by name, so the resultMaps are represented by the entity classes; the id/result distinction and the resultMap ids are not carried over.",
    "The FindJoinOverTwoColumns query returns a projection, so it is translated to a List<dynamic> with the columns Text and CustomerId, not to a ShopOrderLine list, even though the source declares resultType ShopOrderLine.",
    "The query method is in the class FindJoinOverTwoColumnsMapper, matching the mapper namespace, in file FindJoinOverTwoColumns.cs.",
    "Java Integer maps to int?, Java int to int, Java boolean to bool, LocalDateTime to DateTime?, BigDecimal to decimal?, and String to string?, assuming the nullable reference types setting in the build.",
    "The SQL text is kept as in the source (aliases, join condition, WHERE clause, table names ShopOrderLines and ShopOrders) with {{schema}} as the schema of both tables. No ORDER BY is added, since row order is not compared.",
    "The query takes no parameters, so it passes an empty anonymous object to Dapper.",
    "The entity classes carry no table or column attributes, because Dapper needs none for name-based mapping and no table annotation was requested.",
    "The column types of the SQL Server tables are assumed to match the Java field types (for example, the bit column for IsCancelled and IsDiscontinued, and the datetime-type column for PlacedAt).",
    "The implicit usings System, System.Collections.Generic and System.Linq supply List<T> and ToList(), so the query file declares only using System.Data and using Dapper."
  ]
}
```