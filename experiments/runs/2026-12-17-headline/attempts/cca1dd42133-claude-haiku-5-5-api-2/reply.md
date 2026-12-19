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

FILE: FindIntermediateResultReadTwice.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindIntermediateResultReadTwiceQuery
{
    public static List<dynamic> FindIntermediateResultReadTwice(IDbConnection connection)
    {
        const string sql = """
            WITH LineCount AS (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM {{schema}}.ShopOrderLines AS ol
                GROUP BY ol.CompanyId, ol.OrderId)
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
            FROM {{schema}}.ShopOrders AS o
            JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
            WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount AS m)
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMaps and no queries, so it produces no query file; its mappings are carried by the seven entity classes, whose properties follow the Java fields and the resultMap property names.",
    "Each Java class becomes one entity class with the same name and the same property names; the Java private fields have no accessors, so public get/set properties were created for them.",
    "Java Integer maps to int?, String to string?, LocalDateTime to DateTime?, BigDecimal to decimal?, boolean to bool and int to int, so nullable columns read as null without error under nullable reference types.",
    "Dapper has no equivalent of MyBatis resultMap id/result distinction, so the id elements of the resultMaps are not represented in the C# code.",
    "The only query, findIntermediateResultReadTwice, returns a projection of CompanyId, OrderId and Lines, so it returns List<dynamic> as the call contract requires; the source resultType ShopOrder is therefore not used.",
    "The query takes no parameters, so Dapper is called with the SQL text alone and no anonymous parameter object.",
    "The table names are taken as written in the SQL: {{schema}}.ShopOrderLines and {{schema}}.ShopOrders, with the placeholder left in place for replacement before compilation.",
    "The SQL is kept as T-SQL inside a C# raw string literal; the XML entity &gt;= is written as >=, and the CTE is kept unchanged including its reference inside the subquery.",
    "Dapper's default column-to-property mapping is used; no column aliases or type maps were added because the names already match.",
    "The query class is named FindIntermediateResultReadTwiceQuery, since the method name is required to be FindIntermediateResultReadTwice and a class of the same name would clash with it.",
    "Dapper's DapperRow dynamic rows are returned as produced; the order of rows is not specified because the source query has no ORDER BY."
  ]
}
```