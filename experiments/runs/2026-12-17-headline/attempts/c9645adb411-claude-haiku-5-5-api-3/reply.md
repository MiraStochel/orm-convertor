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

FILE: FindBestRowPerGroupMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindBestRowPerGroupMapper
{
    public static List<dynamic> FindBestRowPerGroup(IDbConnection connection)
    {
        const string sql = @"
WITH Ranked AS (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM {{schema}}.ShopOrderLines AS ol)
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM Ranked AS r
WHERE r.RowNumber = 1";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains no statements, only resultMaps; its mappings are represented by the entity classes, so it produces no separate file.",
    "Each Java entity class is translated to a C# class with the same name and property names, in namespace Shop.",
    "Java Integer, String, LocalDateTime and BigDecimal are translated to nullable C# types (int?, string?, DateTime?, decimal?), because the Java fields may hold null; Java primitives int and boolean are translated to non-nullable int and bool.",
    "Dapper maps columns to properties by name, so no column attributes or table attributes are written; the only table named in the input is ShopOrderLines, referenced in the SQL text with the schema placeholder.",
    "The query FindBestRowPerGroup takes no parameters, so its method takes only the IDbConnection and no anonymous parameter object is passed to Dapper.",
    "The method uses the non-generic Dapper Query(sql) overload, which returns dynamic rows, and materialises them with ToList() into List<dynamic>; the columns are named by the SQL aliases ProductId, LineNumber and Quantity.",
    "The static class is named FindBestRowPerGroupMapper, because a class cannot share its name with a member method; the method keeps the name FindBestRowPerGroup.",
    "The SQL text is kept as in the source, with only the table schema replaced by the {{schema}} placeholder; it is a constant verbatim string, so no parameters or escaping are involved.",
    "The using directives Dapper and System.Data are written in the query file; System, System.Collections.Generic and System.Linq are relied on from the implicit usings supplied by the caller.",
    "The ShopOrderLine entity class is translated although the query returns dynamic rows, because it is an input file and the MyBatis resultType refers to it."
  ]
}
```