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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
    private const string Sql = "SELECT * FROM {{schema}}.ShopProducts AS p WHERE p.ProductName LIKE 'W%'";

    public static List<ShopProduct> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface and not verified",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java class becomes one entity class in namespace Shop with the same name and property names as the Java fields.",
    "Java Integer maps to int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?; Java primitives int and boolean map to int and bool.",
    "Java primitive columns (int Quantity, int AllocatedQuantity, boolean IsCancelled, boolean IsDiscontinued) are assumed NOT NULL in SQL Server; Dapper throws on NULL into a non-nullable value type, whereas MyBatis skips the setter and keeps the default.",
    "The only table named in the input is ShopProducts, so only ShopProduct carries a TableAttribute annotation with Schema {{schema}}; Dapper does not use it. Other tables are not named in the input, so no annotation is written for them.",
    "The query keeps SELECT * as in the source. Its columns are assumed to be ProductId, ProductName, Sku, UnitPrice and IsDiscontinued; Dapper maps by name case-insensitively and ignores extra columns, as MyBatis auto-mapping does.",
    "The source query has no parameters, so FindResult takes only the IDbConnection. Its class is named FindResultQuery, which is my choice since the input names none.",
    "The SQL literal 'W%' is kept as written; case-insensitive matching comes from the database collation SQL_Latin1_General_CP1_CI_AS in both versions.",
    "The MyBatis XML mapper files (ShopMapper.xml and FindResultMapper.xml) have no role among the allowed outputs and are not emitted. Their resultMaps have no Dapper equivalent; the id and result columns equal the property names, so Dapper's default name-based mapping covers them and no explicit mapping is written.",
    "The resultMap 'id' elements (composite keys) have no Dapper effect and are not reproduced.",
    "Query<T> is buffered by default and is materialised with ToList(), giving a List<ShopProduct>.",
    "Nullable reference types are respected: all string properties are string?, so no compile warnings arise from uninitialised non-nullable strings."
  ]
}
```