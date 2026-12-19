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

FILE: FindListAggregationOverACorrelatedSubqueryMapper.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryMapper
{
    public static List<dynamic> FindListAggregationOverACorrelatedSubquery(IDbConnection connection)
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
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are translated from the Java classes as plain classes with no table annotation, because the input names no table for them and the entity files are specified as plain classes.",
    "Java Integer maps to int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?, boolean to bool and int to int, so the nullability of the Java reference types is kept.",
    "The entity class names and property names are kept as in the Java input; the namespace is Shop, taken from the package of the input.",
    "The query method is named FindListAggregationOverACorrelatedSubquery, as the query is named in the task. The enclosing class is named FindListAggregationOverACorrelatedSubqueryMapper, because a C# member cannot have the same name as its enclosing type.",
    "The query has no parameters, so the method takes only the IDbConnection and calls Query<dynamic> without a parameter object.",
    "The source resultType is ShopProduct, but the SQL returns only ProductId, ProductName and Descriptions, so the method returns List<dynamic>, as the task specifies for projections.",
    "The SQL text is kept as written in the mapper, with the XML escape &gt; turned into >, and both table names (ShopProducts and ShopOrderLines) are written with the {{schema}} placeholder. The table name ShopOrderLines is kept as in the SQL even though the entity class is ShopOrderLine.",
    "The result maps in ShopMapper.xml are not translated into code: Dapper maps columns to properties by name, so the id and result declarations are represented by the entity properties alone.",
    "The SQL is written as a C# raw string literal, which requires C# 11 or later and is compatible with the stated C# 14 build.",
    "The query runs with Dapper's default buffered reading, and the result is converted with ToList(), which comes from the implicit System.Linq using."
  ]
}
```