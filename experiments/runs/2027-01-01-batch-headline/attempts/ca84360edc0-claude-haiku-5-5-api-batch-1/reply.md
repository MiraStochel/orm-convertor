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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not available to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int?, int to int, String to string?, LocalDateTime to DateTime?, boolean to bool, BigDecimal to decimal?. Reference types in Java can be null, so they become nullable in C#; primitives stay non-nullable.",
    "One entity file per Java class (seven files), with the same class names and property names as the Java fields. Entity classes carry no attributes or mapping code, since Dapper maps by column name.",
    "ShopMapper.xml contains only resultMaps and no queries, so it produces no query file. Its id elements have no Dapper equivalent and are not translated; the entity shapes reflect its property-to-column mapping.",
    "FindResult is the only query. Its SQL is kept verbatim, including the {{schema}} placeholder on the table ShopOrderLines, and is run with Dapper's non-generic Query, returning dynamic rows that carry the columns LineNumber and Total.",
    "The query class is named FindResultQuery because a nested method named FindResult inside a class named FindResult would clash with the type name (CS0542).",
    "The MyBatis resultType ShopOrderLine maps only LineNumber into the entity, since Total has no property there. The translation returns dynamic rows with both LineNumber and Total, as the caller's field reading requires.",
    "The method takes no parameters beyond the connection, because the source query has no parameters. It does not open, close or dispose the connection, and it sets no command timeout, so the caller's settings apply.",
    "The file omits the implicit usings System, System.Collections.Generic and System.Linq, which the caller supplies. The file carries System.Data and Dapper.",
    "The entity files and the query file use the namespace Shop, taken from the Java package."
  ]
}
```