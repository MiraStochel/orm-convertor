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
SELECT lc.[Lines] AS [Lines], COUNT_BIG(*) AS [Orders]
FROM (
    SELECT ol.[CompanyId] AS [CompanyId], ol.[OrderId] AS [OrderId], COUNT_BIG(*) AS [Lines]
    FROM [{{schema}}].[ShopOrderLines] AS ol
    GROUP BY ol.[CompanyId], ol.[OrderId]
) AS lc
WHERE lc.[CompanyId] > 1
GROUP BY lc.[Lines];";

        return connection.Query(sql).ToList();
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
    "The interface attached a system reminder carrying the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored apart from the model name reported here."
  ],
  "assumptions": [
    "The static class holding the query is named FindResultQuery, because C# does not allow a method to carry the name of its enclosing type; the method keeps the name FindResult.",
    "Hibernate's SQL Server dialect renders count(...) as count_big(...) and returns java.lang.Long, so both counts use COUNT_BIG and the dynamic rows carry Lines and Orders as System.Int64 (bigint).",
    "count(ol) over an entity whose composite primary key columns are all NOT NULL equals COUNT_BIG(*) within each group.",
    "The nested @IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: Dapper has no notion of an id class, and the key columns are plain properties of the entity classes.",
    "Java Integer on NOT NULL columns maps to int, Integer on the nullable ParentDepartmentId to int?, BigDecimal to decimal, LocalDateTime to DateTime, boolean to bool, String on nullable columns to string? and on NOT NULL columns to string initialised with string.Empty.",
    "The query method sets no command timeout and begins no transaction; it uses the connection as the caller gives it.",
    "The literal {{schema}} stands in a non-interpolated verbatim string, so that it is replaced textually before compilation as the task describes."
  ]
}
```