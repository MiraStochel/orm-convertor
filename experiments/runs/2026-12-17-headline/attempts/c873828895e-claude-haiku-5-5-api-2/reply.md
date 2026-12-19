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
using Dapper;
using System.Data;

namespace Shop;

public static class FindJoinOverTwoColumnsQuery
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are generated for the seven Java model classes; Java Integer maps to int?, primitive int to int, boolean to bool, BigDecimal to decimal?, LocalDateTime to DateTime?, and String to string? because the columns may be NULL and nullable reference types are enabled.",
    "ShopMapper.xml contains only resultMap definitions and no queries; Dapper maps result columns to properties by name, so it needs no C# file and no query file is produced for it.",
    "Only FindJoinOverTwoColumns is a query; it is translated into one query file, with its SQL taken from the input (the XML entity &gt; is written as >) and {{schema}} written as the schema of both tables.",
    "The query returns a projection with columns Text and CustomerId, so the method returns List<dynamic> from connection.Query<dynamic>(sql) with no parameters, and the class is named FindJoinOverTwoColumnsQuery.",
    "The SQL is held in a C# 11 raw string literal, so no escaping is needed and the text is sent to SQL Server exactly as written.",
    "The Java resultType ShopOrderLine is not applied to the projection because the query returns dynamic rows, as the task specifies."
  ]
}
```