FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Maps [{{schema}}].[ShopCustomers]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

// Maps [{{schema}}].[ShopOrders]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Maps [{{schema}}].[ShopOrderLines]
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

// Maps [{{schema}}].[ShopOrderLineAllocations]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

// Maps [{{schema}}].[ShopProducts]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

// Maps [{{schema}}].[ShopDepartments]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

// Maps [{{schema}}].[ShopProductLinks]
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
SELECT [ol].[ProductId] AS [ProductId],
       COUNT(DISTINCT [ol].[OrderId]) AS [Orders]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
GROUP BY [ol].[ProductId]";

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
    "The interface attached a system reminder with the user's account email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity); it was ignored apart from naming the model in this report."
  ],
  "assumptions": [
    "The query method is named FindResult, after the query name the caller uses, and sits in a public static class named FindResultQuery, because a C# method cannot share the name of its enclosing class; the source fragment's method name Query was not kept.",
    "The query file keeps the input file name FindResult.query.cs, and the entity classes stay together in one file Shop.cs, as in the input.",
    "The distinct count is over OrderId alone within each ProductId group, exactly as the source LINQ is written, not over the pair (CompanyId, OrderId); it is written as COUNT(DISTINCT [OrderId]), which returns INT, so Orders is read as an Int32 like the source's Count().",
    "The EF Core mapping attributes ([Table], [Key], [PrimaryKey]) were removed, because Dapper does not use them and the entities are required to be plain classes; the table and the {{schema}} placeholder appear in the SQL text and in a comment above each entity class.",
    "Non-nullable string properties are initialised to string.Empty so that the file compiles without nullable warnings; the columns are NOT NULL, so Dapper always overwrites the value.",
    "No command timeout and no transaction are passed to Dapper; both are left to the caller's environment.",
    "No ORDER BY is emitted, because the source query has none and the order of the rows is not compared."
  ]
}
```