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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.[Description] AS [Text],
       o.[CustomerId]   AS [CustomerId]
FROM [{{schema}}].[ShopOrderLines] AS ol
INNER JOIN [{{schema}}].[ShopOrders] AS o
    ON o.[CompanyId] = ol.[CompanyId]
   AND o.[OrderId] = ol.[OrderId]
WHERE o.[CustomerId] > 0;";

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
    "The interface automatically attached a context note with the user's account e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); none of it was used in the translation, apart from the model name reported above."
  ],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart file: its mapping is carried by the entity classes in Shop.cs, whose property names equal the column names, and by the table names written in the SQL text.",
    "All seven entity classes are kept in one file, Shop.cs, as in the input.",
    "The 'virtual' modifier was dropped, because Dapper needs no proxies.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable warnings; the mapped columns are NOT NULL.",
    "The static class that holds the query method is named FindResultQuery; the method is named FindResult, as the query is.",
    "The implicit theta join of the HQL is written as an equivalent INNER JOIN on CompanyId and OrderId; it returns the same rows.",
    "The projection is returned as Dapper's dynamic rows with the columns Text and CustomerId, in that order.",
    "The method sets no command timeout and opens no transaction, because the caller supplies that environment."
  ]
}
```