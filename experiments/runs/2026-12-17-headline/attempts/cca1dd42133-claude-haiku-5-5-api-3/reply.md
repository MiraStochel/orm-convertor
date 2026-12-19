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
using Dapper;
using System.Data;

namespace Shop;

public static class FindIntermediateResultReadTwiceMapper
{
    public static List<dynamic> FindIntermediateResultReadTwice(IDbConnection connection)
    {
        const string sql = @"
    WITH LineCount AS (
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.CompanyId, ol.OrderId)
    SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
    FROM {{schema}}.ShopOrders AS o
    JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
    WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount AS m)
";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model made by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no statements, so it yields no query file; its property mappings are carried by the entity classes, since Dapper maps columns to properties by name, and the composite id declarations have no Dapper counterpart.",
    "One entity file is produced per Java class (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink). Java Integer maps to int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?, int and boolean to int and bool. The nullable forms follow the Java declared types, since the database column nullability is not given.",
    "No table annotations are written on the entity classes, because the Dapper.Contrib package is not allowed. The {{schema}} placeholder appears only in the SQL text of the query, where the table names are ShopOrderLines and ShopOrders as written in the source.",
    "The query FindIntermediateResultReadTwice takes no parameters beyond the connection and returns List<dynamic> via connection.Query<dynamic>(sql).ToList(). The column names CompanyId, OrderId and Lines are kept as in the source SQL. Lines is COUNT(*), an int on SQL Server.",
    "The source resultType of ShopOrder is not applied, because the spec requires a projection returned as dynamic rows.",
    "The XML entity escape &gt;= is decoded to >= in the C# verbatim string. The LineCount CTE, which is referenced twice, is kept unchanged.",
    "The query class is named FindIntermediateResultReadTwiceMapper, after the source mapper file. The SQL is a verbatim string constant. The file has no using for System.Collections.Generic or System.Linq, since those are implicit in the build.",
    "The generated code does not open, close or transact the connection; it uses the connection passed in."
  ]
}
```