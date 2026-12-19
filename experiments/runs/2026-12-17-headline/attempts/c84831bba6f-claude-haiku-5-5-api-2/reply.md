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

FILE: FindLikeWithAnAnchoredPatternMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindLikeWithAnAnchoredPatternMapper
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
  "model": "Claude, a large language model made by Anthropic; the exact version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int?, String to string?, LocalDateTime to DateTime?, BigDecimal to decimal?; primitive int maps to int and boolean to bool, as the Java primitives are non-nullable.",
    "The entity classes are the translation of the Java entity files, with the same property names and one file per class.",
    "ShopMapper.xml contains only resultMap declarations and no query, so it produces no file. Dapper maps columns to properties by name, so the resultMaps are not needed. The id/result distinctions and the composite keys have no Dapper counterpart and are not enforced.",
    "The only query is findLikeWithAnAnchoredPattern. It is translated as a static method taking only IDbConnection, with the source SQL kept as written except that the schema placeholder is written as {{schema}}.",
    "The SQL keeps SELECT *, as in the source. Dapper maps columns to properties case-insensitively and ignores extra columns, which matches MyBatis resultType behaviour for this query.",
    "The table ShopProducts is assumed to have the columns ProductId, ProductName, Sku, UnitPrice and IsDiscontinued.",
    "The LIKE 'W%' comparison depends on the database collation, which is unchanged from the source.",
    "The query class is named FindLikeWithAnAnchoredPatternMapper, after the mapper namespace, so that its name differs from the method name FindLikeWithAnAnchoredPattern.",
    "The query returns a List<ShopProduct>, which is empty when no row matches.",
    "The Query call passes no parameters because the source query takes none."
  ]
}
```