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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql =
        "SELECT ol.[LineNumber] AS [LineNumber], " +
        "CASE WHEN ol.[Quantity] > 10 THEN 'bulk' " +
        "ELSE CASE WHEN ol.[Quantity] > 5 THEN 'several' ELSE 'single' END " +
        "END AS [Volume] " +
        "FROM [{{schema}}].[ShopOrderLines] AS ol";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder carrying the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The static class holding the query method is named FindResultQuery, because C# does not allow a member to carry the name of its enclosing type (CS0542); the method keeps the name FindResult and the file is FindResult.cs.",
    "The Java @IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated into separate C# types, because Dapper has no identity concept; the key columns are plain properties of the entity classes.",
    "Entity property types follow the columns: INT NOT NULL -> int, INT NULL -> int?, NVARCHAR/VARCHAR NOT NULL -> string (initialised to string.Empty), nullable NVARCHAR -> string?, DECIMAL(18,4) -> decimal, BIT -> bool, DATETIME2(3) -> DateTime.",
    "The string literals of the CASE expression are written as plain varchar literals ('bulk', 'several', 'single'); the Volume column reaches the caller as a .NET string either way.",
    "The projection row is Dapper's dynamic row, with the columns LineNumber (int) and Volume (string) in that order; no ORDER BY is added because the source query has none and row order is not compared.",
    "The placeholder {{schema}} is written inside an ordinary (non-interpolated) string constant, so that the textual replacement before compilation yields a valid bracketed schema name."
  ]
}
```