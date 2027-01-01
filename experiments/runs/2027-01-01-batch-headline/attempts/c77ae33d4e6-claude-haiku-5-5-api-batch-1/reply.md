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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = "SELECT * FROM {{schema}}.ShopOrderLines AS ol WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 1)";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no queries, so it yields no query file. Its resultMaps are reflected in the entity classes, whose property names match the columns; the <id> and <result> distinctions have no Dapper equivalent and are not carried over.",
    "The input's FindResultMapper.xml query is translated as FindResult in FindResult.cs. The class is named FindResultQuery because a class cannot share its name with a member method.",
    "The SQL text is kept as written, with '>' unescaped from '&gt;' and the {{schema}} placeholder written on both table references. It has no parameters, so the method takes only the connection.",
    "The table ShopOrderLines is assumed to have at least the columns CompanyId, OrderId, LineNumber, ProductId, Description, Quantity and UnitPrice. SELECT * may return further columns; Dapper ignores unmapped columns, as MyBatis auto-mapping does.",
    "Type mapping: Java Integer to int?, int to int, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?, boolean to bool. Nullable types are chosen for Java reference types and Integer so that NULL columns do not fail mapping; the true column nullability is not known.",
    "No [Table] or other schema attributes are written on the entity classes, since the input has no table annotation and Dapper does not need one. The schema appears only in the SQL text.",
    "Entity and query files use the namespace Shop, the namespace of the input package. The query file adds only the usings it needs (Dapper and System.Data); System.Collections.Generic and System.Linq are relied on as implicit usings.",
    "Dapper's default case-insensitive, non-underscore property matching is assumed to pair the SELECT * column names with the entity properties, as MyBatis resultType auto-mapping does.",
    "The query is run with default buffered Query<T>, so the returned List<ShopOrderLine> is fully materialized before the connection is used again."
  ]
}
```