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
        const string sql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no query, so it produces no query file; its resultMaps are not translated as code because Dapper maps columns to properties by name and the entity property names equal the column names.",
    "The only query is findArithmeticInAProjection in FindArithmeticInAProjectionMapper.xml; it is translated as one query file with the spec-given method signature taking only IDbConnection and returning List<dynamic>.",
    "The source's resultType ShopOrderLine for the projection is not used as the row type, because the spec requires dynamic rows with the columns LineNumber and Total.",
    "One entity file is produced for each of the seven Java classes, so the entity set matches the input files and the tables in the database.",
    "Column nullability decides the C# types: NOT NULL columns are non-nullable (int, bool, decimal, DateTime, string), NULL columns are nullable (string? Notes, int? ParentDepartmentId). Java Integer and boolean/int fields are mapped to the types their columns require.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings.",
    "DateTime (from DATETIME2(3)) and decimal (from DECIMAL(18,4)) are used for PlacedAt, UnitPrice and the projected Total; Total is returned by Dapper as a dynamic value of the SQL Server result type decimal(29,4) of Quantity * UnitPrice.",
    "The SQL text keeps the input's schema form {{schema}}.ShopOrderLines, unqualified by brackets, as the input writes it; the placeholder is replaced before compilation.",
    "The DateTime type relies on the implicit System using named by the caller, so no using directive is written in the entity files, which contain no other imports.",
    "The method does not open, close or dispose the connection; it uses the connection it is given, as the spec requires.",
    "The static class is named FindArithmeticInAProjectionMapper because a class and a method cannot share the name FindArithmeticInAProjection inside the same namespace.",
    "The query file name is FindArithmeticInAProjection.cs and the entity file names follow the Java class names with the .cs extension, as the form requires."
  ]
}
```