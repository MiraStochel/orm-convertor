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

FILE: FindLikeWithAnAnchoredPatternQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLikeWithAnAnchoredPatternQuery
{
    public static List<ShopProduct> FindLikeWithAnAnchoredPattern(IDbConnection connection)
    {
        const string sql = "SELECT * FROM {{schema}}.ShopProducts AS p WHERE p.ProductName LIKE 'W%'";
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer, String, BigDecimal and LocalDateTime were mapped to nullable C# types (int?, string?, decimal?, DateTime?), since they are reference or wrapper types in Java; primitive int and boolean were mapped to non-nullable int and bool. Column nullability is not stated in the input, so this choice was made.",
    "The entity classes carry no table annotations. The input names only one table, ShopProducts, and no table names for the other entities, so none were invented; the only table reference written is in the SQL of the query, as {{schema}}.ShopProducts.",
    "ShopMapper.xml contains only resultMap definitions and no statements, so it produces no file. Its mappings are covered by the entity classes, because Dapper maps columns to properties by name. Its composite id declarations are not represented, since Dapper does not need keys.",
    "The query class is named FindLikeWithAnAnchoredPatternQuery, because a class and a method cannot share the name FindLikeWithAnAnchoredPattern in C#. The method keeps the query name FindLikeWithAnAnchoredPattern and takes only IDbConnection connection, since the source query has no parameters.",
    "The query returns List<ShopProduct>, since it reads whole entities. SELECT * is kept verbatim; Dapper ignores result columns that have no matching property by default.",
    "The SQL text is kept as in the source, including the case-sensitive-looking LIKE 'W%'. Whether the match is case-sensitive depends on the database collation, which is the same for the source and the translation.",
    "The implicit usings System, System.Collections.Generic and System.Linq are not repeated in the file. The file therefore uses only the using directives System.Data and Dapper.",
    "The namespace Shop is taken from the Java package Shop. The MyBatis namespaces (Shop.ShopMapper and Shop.FindLikeWithAnAnchoredPatternMapper) are not carried over, since they have no counterpart in Dapper."
  ]
}
```