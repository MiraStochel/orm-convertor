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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            WITH Ranked AS (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
                FROM [{{schema}}].[ShopOrderLines] AS ol)
            SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
            FROM Ranked AS r
            WHERE r.RowNumber = 1
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "One entity class is translated for each of the seven Java classes, with the class name, property names and column-derived types kept as in the input.",
    "Property types follow the database columns, not the Java boxed types: NOT NULL INT becomes int, NULL INT becomes int?, NOT NULL NVARCHAR/VARCHAR becomes string, NULL NVARCHAR becomes string?, BIT becomes bool, DECIMAL(18,4) becomes decimal, DATETIME2(3) becomes DateTime.",
    "Non-nullable string properties are initialised to string.Empty so that the classes compile without nullable warnings.",
    "The input contains no query other than findResult; the resultMap elements in ShopMapper.xml are represented by the entity classes and produce no query file.",
    "The ShopOrderLine type named as resultType in FindResultMapper.xml is not used by the translated query, which returns dynamic rows as the task requires.",
    "FindResult returns List<dynamic> built from Query<dynamic>; the dynamic rows carry the columns ProductId, LineNumber and Quantity, with column names matching the SELECT aliases.",
    "The query class is named FindResultQuery and is stored in FindResult.cs; it holds only the one public static method FindResult, with the SQL as a local constant.",
    "The schema placeholder is written as [{{schema}}] in the SQL text, with brackets as in the DDL, and is replaced before compilation.",
    "The SQL text is kept as in the source, including the CTE and the ROW_NUMBER ordering; the row order is not compared, so no ORDER BY was added.",
    "Entity files carry no using directives because they use no type outside the implicit namespaces and the C# built-in types.",
    "Dapper maps the columns by name with its default settings, so no column attributes are needed on the entity classes."
  ]
}
```