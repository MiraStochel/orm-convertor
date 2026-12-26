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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductName] AS [ProductName],
       p.[UnitPrice]   AS [UnitPrice]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[ProductId] IN (
    SELECT ol.[ProductId]
    FROM [{{schema}}].[ShopOrderLines] AS ol
    WHERE ol.[Quantity] > 5
    UNION
    SELECT l.[ToProductId]
    FROM [{{schema}}].[ShopProductLinks] AS l
    WHERE l.[FromProductId] = 4
);";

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
    "The interface automatically attached a context block identifying the user's account (an email address). It was ignored and not used in the translation.",
    "The interface's system prompt supplied environment information (working directory, platform, shell, current date, model name). Only the model name was used, to fill the 'model' field of this report; the rest was ignored."
  ],
  "assumptions": [
    "A C# member cannot carry the name of its enclosing type (CS0542), so the static class is named FindResultQuery and its method keeps the query name FindResult.",
    "The nested @IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: they only describe composite keys for Hibernate, Dapper has no use for them, and no query reads them.",
    "The entity classes carry no mapping attributes, because Dapper maps columns to properties by name and the table and schema names appear only in the SQL text.",
    "Columns that are NOT NULL map to non-nullable C# types (int, decimal, bool, DateTime, string initialised to string.Empty); nullable columns map to nullable types (string?, int?).",
    "DATETIME2(3) / LocalDateTime maps to System.DateTime.",
    "The projection columns are aliased ProductName and UnitPrice so the dynamic rows expose exactly these field names, in this order.",
    "The literals 5 and 4 of the JPQL stay inline in the SQL, since the source query has no parameters.",
    "The method sets no command timeout and opens no transaction, since the caller supplies that environment.",
    "System, System.Collections.Generic and System.Linq come from the implicit usings of the caller, so FindResult.cs does not repeat them."
  ]
}
```