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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductName] AS [ProductName],
       ol.[Description] AS [Description]
FROM [{{schema}}].[ShopProducts] AS p
LEFT OUTER JOIN [{{schema}}].[ShopOrderLines] AS ol
    ON ol.[ProductId] = p.[ProductId]
   AND p.[ProductId] IN (
        SELECT l.[ProductId]
        FROM [{{schema}}].[ShopOrderLines] AS l
        WHERE l.[Quantity] > 5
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
    "The interface automatically attached a note with the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored, except the model name, which is used only in this report."
  ],
  "assumptions": [
    "The query method is named FindResult after the source query; because a C# member cannot have the name of its enclosing type, the static class is named FindResultQuery.",
    "The JPQL left join with an ON clause is translated literally: the IN-subquery condition stays in the ON clause of the LEFT OUTER JOIN and is not moved to WHERE, so every product is returned, and products with no matching order line, or not in the subquery, get a NULL Description.",
    "The query returns a projection, so it uses the non-generic connection.Query(sql), whose rows are dynamic and carry the column names ProductName and Description in this order.",
    "The nested JPA @IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) were not translated, because Dapper has no concept of primary keys or identifier classes; the key columns are plain properties of the entity classes.",
    "Java Integer fields over NOT NULL columns are mapped to int; only ParentDepartmentId (nullable column) is int?. Nullable NVARCHAR columns are string?, NOT NULL string columns are string initialised to string.Empty. BigDecimal is mapped to decimal, LocalDateTime to DateTime, boolean to bool.",
    "No command timeout, transaction or other setting is configured in the query method; these are left to the caller's environment.",
    "The explicit using directives for System.Collections.Generic and System.Linq repeat the caller's implicit usings; this is harmless and keeps the file self-contained."
  ]
}
```