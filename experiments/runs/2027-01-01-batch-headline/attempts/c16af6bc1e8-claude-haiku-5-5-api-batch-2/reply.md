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
using Dapper;
using System.Data;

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
  "model": "Claude, developed by Anthropic (exact model version not stated in my context; not verified)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no select, insert, update or delete statements, so it yields no query file; its resultMap types are covered by the entity classes.",
    "Entity classes were produced for all seven Java model classes, in namespace Shop, with one public property per Java field, keeping the Java names.",
    "Java Integer maps to int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?; Java boolean and int map to non-nullable bool and int, following the Java primitive types.",
    "Column names are assumed to equal the property names, so Dapper's default name matching (MatchNamesWithUnderscores = false) maps them without attributes or type maps.",
    "The findResult SQL is kept as written, with the XML entity &gt; decoded to >, and with {{schema}} used as the schema of both ShopProducts and ShopOrderLines.",
    "The SQL has no parameters, so FindResult takes only IDbConnection connection, as the caller specifies.",
    "The method returns List<dynamic> via connection.Query<dynamic>(sql).ToList(); the dynamic rows carry ProductId, ProductName and Descriptions.",
    "The source MyBatis resultType ShopProduct would map only ProductId and ProductName; Descriptions has no property there and MyBatis would ignore it. The translation keeps all three columns, as the caller's specification requires.",
    "The query class is named FindResultQuery, which is a name choice; the method name FindResult is kept from the source.",
    "The STRING_AGG ... WITHIN GROUP ordering and the UnitPrice and Quantity comparisons are left unchanged, so the same rows are produced under the stated session settings.",
    "Implicit usings System, System.Collections.Generic and System.Linq are relied on for List<T> and ToList(), as the caller names them; the file declares only System.Data and Dapper.",
    "No repository class, configuration or connection string was produced, as the rules require."
  ]
}
```