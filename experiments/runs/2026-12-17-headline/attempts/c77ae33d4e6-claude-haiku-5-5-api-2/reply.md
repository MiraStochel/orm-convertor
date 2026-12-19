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

FILE: FindScalarSubquery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindScalarSubqueryQuery
{
    private const string Sql = "SELECT * FROM {{schema}}.ShopOrderLines AS ol WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 1)";

    public static List<ShopOrderLine> FindScalarSubquery(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity file becomes one C# entity class of the same name in namespace Shop, with the same property names as the Java fields.",
    "Java Integer, BigDecimal, LocalDateTime and String are reference types in Java, so they map to nullable C# types (int?, decimal?, DateTime?, string?). Primitive int and boolean map to int and bool.",
    "Column names are assumed to equal the Java field names. Dapper matches columns to properties case-insensitively.",
    "The query class is named FindScalarSubqueryQuery, because a static class cannot share its name with a member (the method FindScalarSubquery) and the method name is fixed by the source.",
    "The query keeps SELECT * as in the source. Columns of the table that are not properties of ShopOrderLine are ignored by Dapper, as MyBatis ignores them under resultType.",
    "The query has no parameters, so it is run with an empty anonymous object, new { }.",
    "The query returns List<ShopOrderLine> through ToList(). Its row order is not defined, as in the source, which has no ORDER BY.",
    "The SQL text is copied unchanged, with {{schema}} written as the schema of each table. The literal 1 and the scalar subquery are preserved, so rows with an empty subquery result are excluded the same way as in MyBatis.",
    "ShopMapper.xml contains only resultMap definitions and no queries. Dapper maps columns by name, so it produces no file. Its resultMaps are represented by the entity classes.",
    "FindScalarSubqueryMapper.xml is translated into the single query file FindScalarSubquery.cs.",
    "The file-scoped namespace is Shop, from the mapper namespace Shop.ShopMapper and the Java package Shop.",
    "Entity files carry no using directives, because the only types they use (DateTime, string, decimal) come from the implicit System usings or are keywords.",
    "The query file carries only using Dapper and using System.Data. The implicit usings System, System.Collections.Generic and System.Linq are not repeated."
  ]
}
```