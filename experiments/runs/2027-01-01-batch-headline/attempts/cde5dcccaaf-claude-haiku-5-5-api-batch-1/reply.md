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
    private const string Sql = @"
SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId], [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[ProductId] IN @ids";

    public static List<ShopOrderLine> FindResult(IDbConnection connection, List<int> ids)
    {
        return connection.Query<ShopOrderLine>(Sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation and I cannot verify it",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain C# classes whose properties carry the column names (CompanyId, OrderId, ...), so Dapper maps them by name without attributes or a type map.",
    "Nullable columns map to nullable types: Notes (ShopCustomers, ShopOrderLineAllocations) as string?, ParentDepartmentId as int?. NOT NULL string columns are initialised to string.Empty to avoid nullable warnings.",
    "BIT columns map to bool, DECIMAL(18,4) to decimal, DATETIME2(3) to DateTime, INT to int, matching the Java field types.",
    "The composite keys of the Java IdClass classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: Dapper needs no identifier class, and the entity classes hold the key columns as plain properties.",
    "The Java relationships and foreign keys are not modelled as navigation properties, because the input has none and Dapper does not need them.",
    "The Java @Table schema attribute is written as the placeholder {{schema}} inside the SQL text, since the entities carry no table annotation in C#.",
    "The query FindResult is the translation of FindResult.jpql; its class is named FindResultQuery, and its method is named FindResult, as the caller requires.",
    "The parameter ids is a List<int>; Dapper expands IN @ids into a parameter list.",
    "The query selects the seven columns of ShopOrderLines by their names, and the result is mapped to ShopOrderLine, as the caller requires for whole entities.",
    "If the list ids is empty, Dapper's list expansion produces a predicate that matches no row, so the result is empty, as the Hibernate query's result would be.",
    "Bracketed identifiers are used throughout the SQL, and the table alias is ol.",
    "The connection is used as given, with no transaction, no command timeout change and no type handler, as the environment section requires.",
    "No using directive beyond Dapper and System.Data is needed, because System.Collections.Generic and System.Linq are implicit usings of the caller."
  ]
}
```