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

public static class FindJoinOverTwoColumnsQueries
{
    private const string Sql = """
        SELECT ol.Description AS Text, o.CustomerId AS CustomerId
        FROM {{schema}}.ShopOrderLines AS ol
        INNER JOIN {{schema}}.ShopOrders AS o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
        WHERE o.CustomerId > 0
        """;

    public static List<dynamic> FindJoinOverTwoColumns(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    "Entity classes were produced for all seven Java model classes, including those not used by the one query.",
    "Java Integer, String, LocalDateTime and BigDecimal properties were mapped to nullable C# types (int?, string?, DateTime?, decimal?) because they are reference types that may hold null; Java primitives int and boolean were mapped to non-nullable int and bool. Actual column nullability in SQL Server was not known, so this is a choice.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produced no query file; its mappings are covered by the entity classes and Dapper's name-based mapping.",
    "The only query, findJoinOverTwoColumns, has no parameters, so the method takes only the IDbConnection.",
    "The query's resultType is ShopOrderLine, but its columns are Text and CustomerId, which are not properties of that class; following the calling contract, the method returns List<dynamic> whose rows carry the columns Text and CustomerId.",
    "The XML entity &gt; in the WHERE clause was decoded to > in the SQL text.",
    "The SQL text was kept exactly as in the source, with no ORDER BY added, since the row order is not compared.",
    "The table names {{schema}}.ShopOrderLines and {{schema}}.ShopOrders were written with the placeholder {{schema}} as required.",
    "The query class is named FindJoinOverTwoColumnsQueries rather than FindJoinOverTwoColumnsMapper, to avoid a clash with the mapper namespace name Shop.FindJoinOverTwoColumnsMapper.",
    "Dapper's Query<dynamic> returns DapperRow objects whose members are accessed by the column alias names Text and CustomerId.",
    "The method does not open or close the connection; the caller supplies an open connection.",
    "Only the usings not provided implicitly were written in the query file (System.Data and Dapper)."
  ]
}
```