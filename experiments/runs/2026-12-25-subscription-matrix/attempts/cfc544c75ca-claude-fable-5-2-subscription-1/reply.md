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
using System;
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
SELECT o.[CompanyId] AS [CompanyId],
       o.[OrderId] AS [OrderId],
       DATEADD(day, 30, o.[PlacedAt]) AS [DueAt],
       CAST(DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2), o.[PlacedAt]) AS bigint) AS [HoursFromNewYear]
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS datetime2)) > 0";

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
    "A system reminder from the interface supplying the user's email address; ignored and not used in the translation.",
    "An environment description from the interface (working directory, platform, shell, OS version, current date, model name); only the model name was used, for the model field of this report."
  ],
  "assumptions": [
    "Hibernate ORM 7.4.5 with the SQL Server dialect renders timestampadd(day, 30, x) as dateadd(day, 30, x) and timestampdiff(unit, a, b) as datediff(unit, a, b); the translation therefore keeps the T-SQL DATEDIFF boundary-counting semantics (number of hour/day boundaries crossed, not elapsed whole units).",
    "The JDBC escape literals {ts '...'} are rendered by Hibernate as datetime2 values; they are written here as CAST('yyyy-MM-ddTHH:mm:ss' AS datetime2), a format independent of the session's language and DATEFORMAT.",
    "Hibernate types the result of timestampdiff as Long, so HoursFromNewYear is cast to bigint and reaches the caller as a .NET Int64; the numeric value equals that of DATEDIFF(hour, ...).",
    "DueAt is returned as datetime2(3) (the type of PlacedAt after DATEADD) and reaches the caller as System.DateTime, corresponding to the LocalDateTime of the source.",
    "The static class holding the query method is named FindResultQuery, because C# does not allow a method to have the name of its enclosing type; the method itself is named FindResult, as the query is.",
    "The nested JPA @IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because Dapper has no concept of an id class; the key columns are plain properties of the entity classes.",
    "Java Integer fields that map NOT NULL columns are translated to non-nullable int; only ShopDepartment.ParentDepartmentId (NULL column) is int?. Strings of NOT NULL columns are non-nullable string initialised to string.Empty, strings of NULL columns are string?.",
    "The query sets no command timeout and opens no transaction, leaving both to the caller's environment."
  ]
}
```