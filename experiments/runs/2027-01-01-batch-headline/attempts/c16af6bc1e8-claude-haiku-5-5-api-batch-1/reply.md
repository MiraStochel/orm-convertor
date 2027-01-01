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
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
            FROM {{schema}}.ShopProducts AS p
            WHERE p.UnitPrice > 20
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no query. Dapper maps columns to properties by name, so the resultMaps need no counterpart. Its entity classes are produced from the Java files, and no file was produced for it, because the allowed roles are only CSharpEntity and CSharpQuery and it defines no query.",
    "Java Integer, String, LocalDateTime and BigDecimal map to nullable C# types (int?, string?, DateTime?, decimal?), because Java reference types can hold null. Java int and boolean map to non-nullable int and bool.",
    "Property names are kept exactly as the Java fields spell them (PascalCase). Dapper matches them case-insensitively to the column names, and the default MatchNamesWithUnderscores setting is not used.",
    "The entity classes carry no table or column attributes, because the input names no table for them and Dapper needs none. No table annotation was written, so {{schema}} appears only in the SQL text.",
    "The SQL is kept as T-SQL with the table names as written in the input (ShopOrderLines, ShopProducts), each qualified with {{schema}}. The XML escape &gt; is written as >, since C# source needs no escaping.",
    "The query's resultType ShopProduct is replaced by a dynamic row, as the caller's specification requires. MyBatis would drop the Descriptions column, which is not a ShopProduct property; the dynamic rows keep it.",
    "The query class is named FindResultQuery, in file FindResultQuery.cs, and the method is named FindResult as the specification requires. The query takes no parameters, so no anonymous parameter object is passed to Dapper.",
    "No using directive for System.Linq or System.Collections.Generic was added, because the caller supplies them as implicit usings. The file contains only using System.Data and using Dapper.",
    "The SQL is a constant raw string literal; the ORDER BY inside STRING_AGG is kept as written, and the outer query has no ORDER BY, which matches the source."
  ]
}
```