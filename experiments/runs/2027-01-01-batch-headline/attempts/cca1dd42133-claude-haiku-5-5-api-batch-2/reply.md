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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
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

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated in this session)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query in the input is findResult in FindResultMapper.xml; it is translated as FindResult.cs with the class FindResultQuery, because a static class named FindResult would contain a member with its own name (CS0542).",
    "findResult declares resultType ShopOrder, but its columns (CompanyId, OrderId, Lines) are not the ShopOrder shape; as the caller requires, the method returns List<dynamic> and the rows are read by column name.",
    "ShopMapper.xml contains only resultMap definitions and no query, so it produces no query file. Dapper maps columns to properties by name, so the resultMap ids, result and column declarations have no counterpart and are not translated.",
    "Each Java class gives one C# entity file with the same class and property names. Java boxed types (Integer, String, BigDecimal, LocalDateTime) map to nullable C# types (int?, string?, decimal?, DateTime?), because the Java fields can hold null; Java primitives (int, boolean) map to int and bool, non-nullable.",
    "BigDecimal maps to decimal; LocalDateTime maps to DateTime (the time zone is UTC and is not converted).",
    "The table names ShopOrders and ShopOrderLines are kept as written in the SQL, qualified with {{schema}}. The CTE name LineCount is not schema-qualified, because it is not a table.",
    "The findResult query takes no parameters, so Dapper is called without a parameter object.",
    "The query text is kept as in the source, with the XML entity &gt;= written as >= in the C# raw string literal.",
    "No command timeout, transaction or type handler is set in the translation; the caller supplies them as described."
  ]
}
```