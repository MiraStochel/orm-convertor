FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindArithmeticInAProjection.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindArithmeticInAProjectionMapper
{
    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        const string sql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM [{{schema}}].[ShopOrderLines] AS ol";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic; the exact version is not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are generated for all seven Java classes; property names are the Java field names, which match the column names.",
    "Java Integer fields mapped to NOT NULL columns are translated as int; the nullable column Notes (ShopCustomer, ShopOrderLineAllocation) becomes string?, and the nullable column ParentDepartmentId becomes int?.",
    "Java BigDecimal maps to decimal, LocalDateTime to DateTime, boolean and the BIT columns to bool, String NOT NULL to string initialised with string.Empty so that nullable reference type warnings are avoided; Dapper overwrites these values.",
    "The entity files need no using directives, because DateTime and the other types used come from the implicit System using supplied by the caller.",
    "ShopMapper.xml contains only resultMaps and no query, so it produces entity classes only and no query file.",
    "FindArithmeticInAProjectionMapper.xml contains one query, FindArithmeticInAProjection, which produces the query file FindArithmeticInAProjection.cs; the static class is named FindArithmeticInAProjectionMapper after the source mapper.",
    "The query returns a projection, so the method returns List<dynamic> as the task requires, even though the source declares resultType ShopOrderLine; the Total column is kept in the result and is not mapped to a ShopOrderLine property.",
    "The source query has no WHERE clause, so the translation returns every row of ShopOrderLines, with Total computed in SQL as Quantity * UnitPrice.",
    "The method takes only the connection, because the source query has no parameters, and calls connection.Query<dynamic>(sql) with no parameter object.",
    "The schema placeholder is written inside square brackets, as in the DDL, as [{{schema}}].[ShopOrderLines]; the input's unbracketed {{schema}}.ShopOrderLines is treated as the same table.",
    "The System.Linq extension ToList() relies on the implicit System.Linq using supplied by the caller, so no explicit using for System.Linq is written."
  ]
}
```