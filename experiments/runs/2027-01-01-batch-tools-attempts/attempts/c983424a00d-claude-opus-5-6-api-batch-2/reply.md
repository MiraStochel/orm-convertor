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
```

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    private const string Sql = """
        SELECT [r].[CompanyId], [r].[OrderId], [r].[LineNumber], [r].[ProductId],
               [r].[Description], [r].[Quantity], [r].[UnitPrice]
        FROM (
            SELECT [g].[ProductId]
            FROM [{{schema}}].[ShopOrderLines] AS [g]
            GROUP BY [g].[ProductId]
        ) AS [p]
        LEFT JOIN (
            SELECT [n].[CompanyId], [n].[OrderId], [n].[LineNumber], [n].[ProductId],
                   [n].[Description], [n].[Quantity], [n].[UnitPrice]
            FROM (
                SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
                       [ol].[Description], [ol].[Quantity], [ol].[UnitPrice],
                       ROW_NUMBER() OVER (
                           PARTITION BY [ol].[ProductId]
                           ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId], [ol].[OrderId]
                       ) AS [RowNumber]
                FROM [{{schema}}].[ShopOrderLines] AS [ol]
            ) AS [n]
            WHERE [n].[RowNumber] <= 1
        ) AS [r] ON [p].[ProductId] = [r].[ProductId]
        """;

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    private const string Sql = """
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE [p].[ProductName] LIKE @pattern
        """;

    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";
        return connection.Query<ShopProduct>(Sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it had no effect on the translation."
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct is void in the source and discards its list; the translation returns that list as List<ShopOrderLine>.",
    "The source orders by UnitPrice descending, CompanyId, OrderId only. If two lines of the same order tie for a product, the row chosen is not defined by the source; the translation keeps the same ordering and adds no LineNumber tie-breaker. The SQL follows the shape I expect EF Core to generate, which was not checked by running it.",
    "Neither source query orders its result, so no ORDER BY was added and the order of the returned rows is unspecified.",
    "The characters %, _ and [ in text act as LIKE wildcards, as in the source, because EF.Functions.Like is called there without escaping.",
    "The length check in FindProductsMatching applies to the untrimmed text, as in the source.",
    "Dapper needs no table or key mapping, so the mapping attributes were dropped; table and schema names stand in the SQL texts.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings.",
    "The static classes carry the suffix Query because a C# class cannot contain a method with its own name.",
    "The code was neither compiled nor run."
  ]
}
```