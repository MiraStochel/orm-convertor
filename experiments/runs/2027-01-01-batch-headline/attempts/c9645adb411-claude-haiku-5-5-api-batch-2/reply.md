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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
WITH Ranked AS (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM {{schema}}.ShopOrderLines AS ol)
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM Ranked AS r
WHERE r.RowNumber = 1";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact model name and version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMaps and no queries, so no query file is produced for it; Dapper maps result columns to entity properties by name, which replaces the resultMaps with the default configuration (no type maps, no type handlers).",
    "Each Java class becomes a C# entity in namespace Shop with the same class and property names; the input has no table annotations, so none are written, and the only table named in the input is ShopOrderLines in the FindResult SQL.",
    "Java reference types (Integer, String, LocalDateTime, BigDecimal) map to nullable C# types (int?, string?, DateTime?, decimal?); Java primitives (int, boolean) map to non-nullable int and bool.",
    "The FindResult SQL keeps the table name ShopOrderLines exactly as written in the source, prefixed with {{schema}}, and keeps the CTE, ROW_NUMBER partitioning and ordering unchanged.",
    "FindResult takes only the IDbConnection and has no parameters; it returns List<dynamic> built with connection.Query<dynamic>(sql).ToList(), and the row fields are ProductId, LineNumber and Quantity.",
    "The query class is named FindResultMapper (after the source mapper's namespace) and holds the public static method FindResult.",
    "The ordering ties in ROW_NUMBER (same ProductId and Quantity, differing LineNumber is resolved by LineNumber, but identical keys are not) are left as in the source; any nondeterminism of SQL Server for rows tied on both keys is the same in both versions.",
    "Implicit usings System, System.Collections.Generic and System.Linq are relied on for List<T> and ToList, so they are not repeated in the query file; only Dapper and System.Data are declared.",
    "The SQL is a verbatim C# string literal, which contains no interpolation, so {{schema}} is written literally for the later replacement."
  ]
}
```