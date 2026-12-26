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
    private const string Sql = @"
SELECT ol.[CompanyId],
       ol.[OrderId],
       ol.[LineNumber],
       ol.[ProductId],
       ol.[Description],
       ol.[Quantity],
       ol.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[ProductId] IN (
    SELECT ol2.[ProductId]
    FROM [{{schema}}].[ShopOrderLines] AS ol2
    INNER JOIN [{{schema}}].[ShopOrders] AS o
        ON o.[CompanyId] = ol2.[CompanyId]
       AND o.[OrderId] = ol2.[OrderId]
    WHERE o.[CustomerId] > 1
);";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached account context containing the user's email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (primary working directory, platform, shell, OS version, current date, model name); it was ignored for the translation, apart from the model name reported above."
  ],
  "assumptions": [
    "The static class holding the query method is named FindResultQuery, because a C# member cannot have the same name as its enclosing type; the method itself keeps the name FindResult.",
    "The nested JPA @IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: they are persistence-provider plumbing with no role in Dapper, and the composite key columns are kept as plain properties on the entities.",
    "Java Integer fields mapped to NOT NULL columns are translated to non-nullable int; only ShopDepartment.ParentDepartmentId (a NULL column) is int?. Nullable string columns (Notes) are string?, and non-nullable strings are initialised to string.Empty to satisfy nullable reference types.",
    "BigDecimal maps to decimal, LocalDateTime (DATETIME2(3)) maps to DateTime, and boolean (BIT) maps to bool.",
    "The private Java fields are exposed as public get/set properties with the same names, which also match the column names, so Dapper's default name-based mapping is used.",
    "The JPQL entity join with an ON clause is translated to a T-SQL INNER JOIN inside the IN subquery; no DISTINCT is added, matching the source query, which returns each matching order line once.",
    "No command timeout or transaction is set in the query method; the connection and the Dapper defaults of the caller are used as given.",
    "The literal {{schema}} is written in a non-interpolated verbatim string so that it remains as the placeholder until the caller replaces it."
  ]
}
```