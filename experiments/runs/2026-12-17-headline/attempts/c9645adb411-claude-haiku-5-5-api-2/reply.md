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

FILE: FindBestRowPerGroup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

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

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int? and Java int maps to int, because nullability of the SQL Server columns is not given; Java boolean maps to bool, BigDecimal to decimal?, LocalDateTime to DateTime?, String to string?.",
    "Entity properties keep the Java property names, which match the column names in the resultMaps.",
    "The only query is findBestRowPerGroup; its method takes only the IDbConnection, since the source query has no parameters.",
    "The query returns a projection, so it is translated with Query<dynamic> and returns List<dynamic> with the columns ProductId, LineNumber and Quantity.",
    "The SQL text is kept as in the source, with the table written as {{schema}}.ShopOrderLines (the table name in the SQL, not the entity name ShopOrderLine), and it is placed in a verbatim string literal.",
    "ShopMapper.xml holds only resultMaps, which Dapper does not need because it maps columns to properties by name. Its id/result distinctions are dropped, and no separate file is produced for it; its mapping is carried by the entity classes.",
    "FindBestRowPerGroupMapper.xml is translated into FindBestRowPerGroup.cs; the class is named FindBestRowPerGroupMapper after the mapper namespace.",
    "The entity classes need no using directives, since DateTime and decimal are in System and the other types are built in.",
    "The query method buffers its result with the default Dapper behaviour and returns a List, so it is safe to compare the rows after the connection is closed."
  ]
}
```