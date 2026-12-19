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
using Dapper;
using System.Data;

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

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not specified in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer, String, BigDecimal and LocalDateTime fields were mapped to nullable C# types (int?, string?, decimal?, DateTime?) because they are boxed or reference types in Java; Java int and boolean were mapped to int and bool.",
    "Entity classes carry no table or key attributes, because Dapper needs none and the input defines no table annotations; the schema placeholder appears only in the SQL text of the query.",
    "The ShopMapper.xml file contains only resultMap definitions and no queries, so it produces no query file; Dapper maps result columns to properties by name, so the resultMaps are covered by the entity classes.",
    "The table names in the SQL text were kept as written (ShopOrderLines and ShopProducts), even though the Java entity for order lines is named ShopOrderLine.",
    "The SQL text was copied from the XML with the escaped greater-than entities restored to the > character; the constants 2 and 20 were kept as literals, and the query takes no parameters.",
    "The query has no parameters, so the method signature takes only the connection; it returns List<dynamic> via connection.Query(sql).ToList(), because the query returns a projection.",
    "The query class and its file are named FindListAggregationOverACorrelatedSubqueryMapper after the source mapper; the method name is the PascalCase form of the query id.",
    "The SQL is held in a C# raw string literal; STRING_AGG with WITHIN GROUP is kept as in the source, and Descriptions is null where no line matches."
  ]
}
```