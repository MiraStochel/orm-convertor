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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        string sql = @"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the query findResult in FindResultMapper.xml is a query; ShopMapper.xml contains resultMaps only, so it produces no query file. Its resultMaps are reflected only by the entity classes.",
    "Every Java entity file becomes one C# entity class in namespace Shop with the same class and property names.",
    "Java Integer maps to int?, BigDecimal to decimal?, LocalDateTime to DateTime?, and String to string?, since the Java fields are nullable. Java primitives int and boolean map to non-nullable int and bool.",
    "The query class is named FindResultQuery, not FindResult, because a member cannot share the name of its enclosing class in C#. The method keeps the name FindResult and the file is FindResultQuery.cs.",
    "FindResult returns List<dynamic> via the non-generic Dapper Query(sql) overload, because the result is a projection with columns LineNumber and Total.",
    "The SQL text is kept as in the source, with {{schema}} written as the schema of the table ShopOrderLines, which is the table the SQL reads.",
    "The table name ShopOrderLines (plural) is used as written in the SQL, not the entity name ShopOrderLine.",
    "Dapper matches column names to properties by exact name (case-insensitive by default), and no table annotation or mapping attribute is needed, so none is written.",
    "The MyBatis resultType ShopOrderLine cannot hold the column Total, which the source ignores. The translation follows the specified dynamic-row result instead.",
    "The entity files use no using directives, because DateTime and the other types come from the implicit System using supplied by the caller. The query file uses only System.Data and Dapper; List and ToList come from the implicit System.Collections.Generic and System.Linq.",
    "No command timeout, type handler, or type map is set, so the defaults and the caller's environment apply."
  ]
}
```