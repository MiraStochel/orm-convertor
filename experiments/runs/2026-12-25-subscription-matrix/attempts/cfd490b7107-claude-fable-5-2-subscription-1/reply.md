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
using System;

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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            WITH Ranked AS (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
                FROM {{schema}}.ShopOrderLines AS ol)
            SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
            FROM Ranked AS r
            WHERE r.RowNumber = 1
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's account email address - ignored, not used in the translation.",
    "A system prompt from the interface describing the agent identity, the model name, the working directory, platform, shell, OS version and the current date - used only to name the model in this report, otherwise ignored."
  ],
  "assumptions": [
    "ShopMapper.xml holds only result maps whose column names equal the property names; Dapper maps columns to properties by name, so it is translated into the seven entity classes and has no file of its own.",
    "Entity properties are typed after the table columns: NOT NULL columns become non-nullable C# types (int, decimal, bool, DateTime, string) even where the Java field is the wrapper type Integer; nullable columns become int? or string?.",
    "Non-nullable string properties are initialised with string.Empty to compile cleanly with nullable reference types enabled; Java leaves such fields null until they are set.",
    "DATETIME2(3) / java.time.LocalDateTime is mapped to System.DateTime.",
    "The query findResult is exposed as the method FindResult (Pascal case, as the caller names it) in the static class FindResultMapper, named after the source mapper; the class cannot be called FindResult because a C# member may not have the name of its enclosing type.",
    "FindResult returns List<dynamic> because the caller states that the query returns a projection (ProductId, LineNumber, Quantity), although the source declares resultType ShopOrderLine.",
    "The SQL text is kept as the source writes it, with the table qualified as {{schema}}.ShopOrderLines (unbracketed, as in the input), assuming the placeholder is replaced by a regular identifier.",
    "No command timeout and no transaction are set in the method; the caller's environment is left unchanged.",
    "The explicit using directives for System.Collections.Generic and System.Linq repeat the caller's implicit usings on purpose, so the query file also compiles without them."
  ]
}
```