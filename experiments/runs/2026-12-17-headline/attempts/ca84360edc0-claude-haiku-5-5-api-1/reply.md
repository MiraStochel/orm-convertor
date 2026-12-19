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

FILE: FindArithmeticInAProjection.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindArithmeticInAProjectionQuery
{
    private const string Sql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol";

    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only one statement exists in the input: the select findArithmeticInAProjection in FindArithmeticInAProjectionMapper.xml. It yields one query file. ShopMapper.xml contains only resultMap definitions and no statements, so it produces no query file.",
    "The resultMap definitions in ShopMapper.xml (identity, column and property mappings) are not translated into code. Dapper maps by column name to property name, and the entity property names match the column names.",
    "Each Java class becomes one entity file with the same name. Every property keeps the Java name, since the Java field names match the column names.",
    "Java Integer maps to int?, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?, primitive int to int and primitive boolean to bool. Reference-type Java fields are treated as nullable, and primitive fields as non-nullable.",
    "ShopOrderLine is a plain entity. The query does not return it, because the projection is dynamic and carries LineNumber and Total only.",
    "The query method returns List<dynamic> built with connection.Query<dynamic>(sql).ToList(). Its signature takes only IDbConnection connection, as the caller specifies.",
    "The SQL text is kept as in the source, with {{schema}} written in place of the schema of ShopOrderLines. Identifiers are unquoted, since none of them needs quoting in T-SQL. The SQL contains no parameters, so Dapper receives no parameter object.",
    "The Total column is the product of Quantity (int) and UnitPrice (decimal). Its value follows the SQL Server result type, which Dapper returns as a dynamic value.",
    "The query class is named FindArithmeticInAProjectionQuery, because the method cannot share the name of its class. The file name is FindArithmeticInAProjection.cs.",
    "The entity files and the query file contain no using directives beyond what they need. System.Data is referenced only in the query file, and DateTime and decimal are available without extra usings."
  ]
}
```