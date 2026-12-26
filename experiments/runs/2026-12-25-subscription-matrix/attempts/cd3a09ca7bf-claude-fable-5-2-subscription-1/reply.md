FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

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
WHERE ol.[Quantity] > 1
  AND ol.[ProductId] IN (
        SELECT l2.[ToProductId]
        FROM [{{schema}}].[ShopProductLinks] AS l2
        WHERE l2.[FromProductId] = 3
           OR l2.[FromProductId] IN (
                SELECT l1.[ToProductId]
                FROM [{{schema}}].[ShopProductLinks] AS l1
                WHERE l1.[FromProductId] = 3))";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).AsList();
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
    "The interface automatically attached the user's account email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report, and the rest was ignored."
  ],
  "assumptions": [
    "Shop.hbm.xml has no counterpart file in Dapper: its table, schema and column mapping is carried by the entity classes in Shop.cs (property names equal column names) and by the SQL text of the query, so no separate file is emitted for it.",
    "All seven entity classes are kept in one file, Shop.cs, as in the input; the 'virtual' modifiers that NHibernate needs for proxies are dropped because Dapper needs plain properties.",
    "Non-nullable string properties are initialised with string.Empty only to avoid nullable-reference warnings; Dapper overwrites them from the NOT NULL columns.",
    "A C# member cannot have the name of its enclosing type, so the static class is named FindResultQuery and the method keeps the query name FindResult; the caller is assumed to locate the method by its name.",
    "The HQL query has no parameters, so the method takes only the connection; the literals 3 and 1 stay inline in the SQL as in the source.",
    "The token {{schema}} is written inside brackets in a regular (non-interpolated) verbatim string and is assumed to be replaced textually before compilation.",
    "The query selects exactly the mapped columns of ShopOrderLines, the same columns NHibernate selects for 'from ShopOrderLine'; no ORDER BY is added since the source has none and row order is not compared."
  ]
}
```