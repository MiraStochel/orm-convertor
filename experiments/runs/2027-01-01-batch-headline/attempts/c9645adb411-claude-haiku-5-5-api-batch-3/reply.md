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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            WITH Ranked AS (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
                FROM {{schema}}.ShopOrderLines AS ol)
            SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
            FROM Ranked AS r
            WHERE r.RowNumber = 1
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic; the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query in the input is findResult in FindResultMapper.xml; it is translated to one CSharpQuery file, FindResultQuery.cs, with a public static class FindResultQuery and the method FindResult(IDbConnection connection).",
    "The query returns a projection, so the method returns List<dynamic> built from connection.Query(sql).ToList(), with Dapper's default buffered behaviour. It takes no parameters because the source query has none.",
    "The SQL text is kept as written in the source, with the table as {{schema}}.ShopOrderLines, and it is placed in a C# raw string literal so no escaping is needed.",
    "ShopMapper.xml contains only resultMap definitions and no queries. Those maps are not turned into files, because the roles allowed are only CSharpEntity and CSharpQuery. Dapper maps columns to entity properties by name, as the default type map does, so the entity classes carry the property names of the resultMaps.",
    "Each of the seven Java classes is translated to a CSharpEntity file with the same name and the same property names, in the namespace Shop.",
    "Java Integer maps to int?, String to string?, LocalDateTime to DateTime?, BigDecimal to decimal?, boolean to bool, and primitive int to int. Nullable types are chosen for the Java reference types because the source columns may hold NULL.",
    "The entity files use no using directives, because they need only the implicit usings and built-in type names.",
    "The command timeout is not set by the method, because its signature takes only the connection. Dapper therefore uses its default command timeout (the provider default) and not the 120 seconds named in the environment description; the caller may set it on the connection if needed.",
    "The query file names its usings explicitly (System.Data and Dapper), and relies on the caller's implicit System.Linq for ToList and on System.Collections.Generic for List<dynamic>."
  ]
}
```