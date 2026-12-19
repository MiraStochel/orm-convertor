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

public static class FindScalarSubqueryMapper
{
    public static List<ShopOrderLine> FindScalarSubquery(IDbConnection connection)
    {
        const string sql = "SELECT * FROM {{schema}}.ShopOrderLines AS ol WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 1)";
        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me with certainty",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java field types map as: Integer to int?, int to int, BigDecimal to decimal?, String to string?, boolean to bool, LocalDateTime to DateTime?. Java wrapper types are treated as nullable because they can hold null.",
    "Each Java property is translated to a C# property with a public getter and setter, keeping its name.",
    "Column names are assumed to equal the property names, as the MyBatis resultMaps and the resultType of the query imply.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces no query file. Its mappings are covered by the entity classes, and Dapper maps columns to properties by name, so the id/result distinction has no effect in the translation.",
    "The table names of the entities other than ShopOrderLines and ShopProducts are not given in the input. No table names or table attributes are written in the entity classes, because Dapper has no built-in table mapping and no other package is allowed.",
    "The query has no parameters, so FindScalarSubquery takes only the IDbConnection. The SQL text is kept as in the source, with the > operator and the {{schema}} placeholder for both tables.",
    "SELECT * returns the columns of ShopOrderLines. Dapper matches columns to properties case-insensitively and ignores any extra column, which gives the same rows and fields as MyBatis resultType mapping.",
    "The query class is named FindScalarSubqueryMapper, after the source mapper, and the query file is named FindScalarSubquery.cs. The method name is FindScalarSubquery, as in the source.",
    "The connection is assumed to be open when it is passed in, as the caller guarantees. The method returns a List created with ToList() from the implicit System.Linq using."
  ]
}
```