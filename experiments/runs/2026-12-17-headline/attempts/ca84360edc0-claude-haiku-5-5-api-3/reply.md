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

FILE: FindArithmeticInAProjectionQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindArithmeticInAProjectionQuery
{
    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        const string sql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to C# int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?; Java boolean maps to bool and Java int maps to int (non-nullable), since the input gives no nullability information.",
    "Java package Shop maps to the file-scoped namespace Shop; all entity classes are emitted, one file each, with public get/set properties named as in the Java fields.",
    "ShopMapper.xml contains only resultMap definitions and no statements, so it yields no query methods; its resultMaps are represented only by the entity classes.",
    "The only query is findArithmeticInAProjection, translated as FindArithmeticInAProjection in the class FindArithmeticInAProjectionQuery; it takes only the connection, since the source query has no parameters.",
    "The source resultType ShopOrderLine is treated as a projection, because the query returns only LineNumber and Total; the method therefore returns List<dynamic> and does not use the ShopOrderLine entity.",
    "The SQL text is kept verbatim (including the aliases and the T-SQL multiplication) except that the table is written as {{schema}}.ShopOrderLines, as the rules require.",
    "Dapper maps the dynamic columns by the names given in the aliases, LineNumber and Total; the Total column is assumed to be a decimal because Quantity is int and UnitPrice is a decimal column.",
    "The table and column types of the database are assumed to match the Java field types; the query relies on Dapper's default case-insensitive column mapping.",
    "No attributes, connection strings, repository classes or packages other than Dapper are added, as the specification requires."
  ]
}
```