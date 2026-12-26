FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.query.cs | CSharpQuery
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
SELECT [s0].[Lines] AS [Lines], COUNT(*) AS [Orders]
FROM (
    SELECT COUNT(*) AS [Lines]
    FROM [{{schema}}].[ShopOrderLines] AS [s]
    WHERE [s].[CompanyId] > 1
    GROUP BY [s].[CompanyId], [s].[OrderId]
) AS [s0]
GROUP BY [s0].[Lines]";

        return connection.Query(sql).ToList();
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
    "The interface attached the user's account email address as automatic context; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date); it was ignored."
  ],
  "assumptions": [
    "The query method is named FindResult, after the query name given in the task, rather than Query as in the source snippet. It sits in a public static class named FindResultQuery, because a C# member cannot share the name of its enclosing type.",
    "All seven entity classes stay in a single file, Shop.cs, as in the input. The query file keeps the input name FindResult.query.cs.",
    "The EF Core mapping attributes (Table, Key, PrimaryKey) are dropped, because Dapper does not use them and the build references no package that defines them. The {{schema}} placeholder therefore appears only in the SQL text.",
    "Non-nullable string properties get the initializer '= null!' to avoid nullable-reference warnings under the caller's build. Their names and types are unchanged.",
    "The filter CompanyId > 1 is applied before the inner GROUP BY as a WHERE (as EF Core itself translates it). This is equivalent to filtering after grouping, because CompanyId is a grouping key.",
    "Both Lines and Orders come back as SQL Server INT (COUNT(*)), matching the Int32 values of the EF Core projection. Each row is a Dapper dynamic row with the columns Lines and Orders, in that order.",
    "No ORDER BY is emitted, because the source query has none and the row order is not compared."
  ]
}
```