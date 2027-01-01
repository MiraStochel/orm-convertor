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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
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
    "Java Integer maps to int?, String to string?, LocalDateTime to DateTime?, BigDecimal to decimal?; primitive int and boolean map to non-nullable int and bool, since Java boxed/reference types are nullable and primitives are not.",
    "Entity classes are plain classes with auto-properties; no table annotations, mapping attributes or Dapper.Contrib are used, so {{schema}} appears only in the SQL text of the query.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces no query file; Dapper maps result columns to properties by name, which covers the resultMap column-to-property mappings, and the id/result distinction has no Dapper counterpart.",
    "The findResult query takes no parameters, so FindResult has only the IDbConnection parameter and calls connection.Query<dynamic>(sql) without an anonymous parameter object.",
    "The query returns a projection, so its method returns List<dynamic>, as the caller specification requires; the resultType ShopProduct of the source is not used for the rows.",
    "The XML escape &gt; is written as the C# and SQL operator >, which is the same comparison.",
    "The SQL text is kept as written, with its line breaks and indentation normalized by the C# raw string literal; whitespace is not significant in the SQL.",
    "The class holding the query method is named FindResultMapper, after the mapper namespace, in namespace Shop; this does not clash with any other name in the translation.",
    "The outer query has no ORDER BY; the caller does not compare row order, so none is added.",
    "NULL values in the dynamic rows (for example Descriptions when no line matches) are read by Dapper as null, matching the NULL of the source query."
  ]
}
```