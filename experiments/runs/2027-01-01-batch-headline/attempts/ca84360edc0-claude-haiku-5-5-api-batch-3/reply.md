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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol";
        return connection.Query(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table ShopOrderLines in {{schema}} has the columns LineNumber, Quantity and UnitPrice, as the source SQL states; the SQL text is kept verbatim apart from the schema placeholder.",
    "The findResult query has no parameters, so the method takes only the connection and passes an empty anonymous object to Dapper.",
    "FindResult returns List<dynamic> because it is a projection (LineNumber, Total); the entity ShopOrderLine is not used by it.",
    "Entity properties are named as the Java fields. Integer maps to int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?; int maps to int and boolean to bool. Nullability follows the Java boxed types, since the database nullability is not given.",
    "Each Java entity class becomes one C# entity file with public get/set properties; no constructors, attributes or mapping code are needed because Dapper maps by column name with the default settings.",
    "ShopMapper.xml contains only resultMap definitions and no query, so it yields no query file. Its resultMaps are not translated: Dapper has no equivalent of the id/result distinction, and column-to-property mapping is by name.",
    "In MyBatis, Total is not a property of ShopOrderLine, so it would be ignored there; the Dapper translation returns it as a dynamic column, as the caller's comparison requires.",
    "The query class is named FindResultMapper (matching the source mapper namespace) and its file is FindResultMapper.cs; the method is named FindResult as in the source.",
    "The query file relies on the caller's implicit usings System.Collections.Generic and System.Linq for List<dynamic> and ToList(); it declares only Dapper and System.Data.",
    "The SQL multiplication Quantity * UnitPrice is evaluated by SQL Server, so the type of Total (decimal for an int times decimal) is whatever the server returns; no conversion is added in C#."
  ]
}
```