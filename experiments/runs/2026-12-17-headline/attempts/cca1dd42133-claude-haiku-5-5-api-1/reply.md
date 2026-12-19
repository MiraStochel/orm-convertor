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

FILE: FindIntermediateResultReadTwiceMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindIntermediateResultReadTwiceMapper
{
    private const string Sql = """
        WITH LineCount AS (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId)
        SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
        FROM {{schema}}.ShopOrders AS o
        JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
        WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount AS m)
        """;

    public static List<dynamic> FindIntermediateResultReadTwice(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query in the input is findIntermediateResultReadTwice in FindIntermediateResultReadTwiceMapper.xml; it is translated to one CSharpQuery file with no parameters, as the calling convention requires.",
    "The resultMap definitions in ShopMapper.xml have no query of their own and no separate file is produced for them; their column-to-property pairs are carried by the entity classes, which Dapper maps by name.",
    "Each Java class becomes one entity file with the same name and the same property names as the Java fields.",
    "Java Integer maps to int?, Java int and boolean map to int and bool, Java BigDecimal maps to decimal?, Java String maps to string?, and Java LocalDateTime maps to DateTime?, so that NULL columns are accepted where Java accepts null.",
    "The query returns a projection, so it returns List<dynamic> (Dapper Query<dynamic>), with the columns CompanyId, OrderId and Lines. The MyBatis resultType ShopOrder is not kept, because the required fields include Lines, which ShopOrder does not have.",
    "The SQL text is kept as in the input, with the XML entity &gt; decoded to >, and each table is written as {{schema}}.TableName.",
    "The SQL is written as a C# raw string literal, which requires the C# 14 compiler named in the build description.",
    "The implicit usings System, System.Collections.Generic and System.Linq are not repeated in the query file; the using directives for Dapper and System.Data are written in it.",
    "The class holding the method is named FindIntermediateResultReadTwiceMapper after the mapper and the file is named after it."
  ]
}
```