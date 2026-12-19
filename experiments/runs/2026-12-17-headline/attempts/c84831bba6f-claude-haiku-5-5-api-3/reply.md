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
    public DateTime PlacedAt { get; set; }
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

FILE: FindLikeWithAnAnchoredPattern.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindLikeWithAnAnchoredPatternQuery
{
    private const string Sql = "SELECT * FROM {{schema}}.ShopProducts AS p WHERE p.ProductName LIKE 'W%'";

    public static List<ShopProduct> FindLikeWithAnAnchoredPattern(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int? and boolean maps to bool; Java int maps to int; BigDecimal maps to decimal?; LocalDateTime maps to DateTime; String maps to string?. Nullable reference types are enabled, so the Java Integer and String fields are treated as nullable.",
    "Column nullability is unknown; the nullable choices follow the Java boxed types and primitive fields are kept non-nullable.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it yields no query file. Its resultMaps are covered by the entity classes, whose property names match the column names, so Dapper maps them by name.",
    "The FindLikeWithAnAnchoredPattern query keeps the source SQL text, including SELECT * and the table name ShopProducts, with the schema placeholder. The table is assumed to have the columns ProductId, ProductName, Sku, UnitPrice and IsDiscontinued; any extra columns are ignored by Dapper.",
    "The query method takes only the open IDbConnection, as the task specifies, and does not open or close the connection; Dapper leaves the connection state as it found it.",
    "The query file's class name FindLikeWithAnAnchoredPatternQuery is chosen so that it does not clash with the method name FindLikeWithAnAnchoredPattern.",
    "The source uses a LIKE pattern with a single-quoted literal; the same literal is kept in the C# string, which is valid because it uses double quotes."
  ]
}
```