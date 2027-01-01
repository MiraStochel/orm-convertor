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
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is findResult in FindResultMapper.xml. It becomes FindResult.cs, with the class FindResultQuery and the method FindResult(IDbConnection connection). It has no parameters, so Dapper is called without an anonymous parameter object.",
    "The MyBatis XML escape &gt; is read as the SQL operator >, so the translated SQL text uses > literally.",
    "The SQL text is kept as written, with {{schema}} in front of ShopOrderLines and ShopProducts. SELECT * is kept, so the returned columns are those of ShopOrderLines. The seven columns are assumed to be CompanyId, OrderId, LineNumber, ProductId, Description, Quantity and UnitPrice, in that order, as the fields list for FindResult gives them. Any extra table columns are ignored by Dapper's default name mapping.",
    "ShopMapper.xml contains only resultMap definitions and no queries. Dapper has no mapping files, and it maps result columns to properties by name, case-insensitively. So ShopMapper.xml produces no file. Its resultMap id and result entries are covered by the entity properties, which have the same names.",
    "Each Java class becomes one entity class with the same name and namespace Shop. Each Java field keeps its name as the property name.",
    "Java Integer maps to int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?, and the primitive int and boolean map to int and bool without nullability. Nullable reference types are enabled, so the nullable annotations on reference properties keep the build free of warnings.",
    "The entity classes for ShopCustomer, ShopOrder, ShopOrderLineAllocation, ShopProduct, ShopDepartment and ShopProductLink are translated although no query uses them, because the task asks for every input file to be translated.",
    "The Java classes have no table annotations. The table names used in the SQL are ShopOrderLines and ShopProducts, both in {{schema}}. No table names are given for the other entities, so none are written in the code.",
    "The query file and the entity files use only the using directives they need: Dapper and System.Data in FindResult.cs. The List and ToList calls rely on the implicit usings System.Collections.Generic and System.Linq, which the caller supplies."
  ]
}
```