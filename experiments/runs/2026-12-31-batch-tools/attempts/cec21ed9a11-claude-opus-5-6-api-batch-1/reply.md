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

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    private const string Sql = """
        SELECT [t].[CompanyId], [t].[OrderId], [t].[LineNumber], [t].[ProductId], [t].[Description], [t].[Quantity], [t].[UnitPrice]
        FROM (
            SELECT [k].[ProductId]
            FROM [{{schema}}].[ShopOrderLines] AS [k]
            GROUP BY [k].[ProductId]
        ) AS [g]
        LEFT JOIN (
            SELECT [r].[CompanyId], [r].[OrderId], [r].[LineNumber], [r].[ProductId], [r].[Description], [r].[Quantity], [r].[UnitPrice]
            FROM (
                SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId], [ol].[Description], [ol].[Quantity], [ol].[UnitPrice],
                    ROW_NUMBER() OVER (PARTITION BY [ol].[ProductId] ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId], [ol].[OrderId]) AS [row]
                FROM [{{schema}}].[ShopOrderLines] AS [ol]
            ) AS [r]
            WHERE [r].[row] <= 1
        ) AS [t] ON [g].[ProductId] = [t].[ProductId]
        """;

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it had no bearing on the translation."
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct is void in the source and discards its result; the translation returns the materialized list as List<ShopOrderLine>.",
    "The source orders each product group by UnitPrice descending, CompanyId and OrderId only. If two lines of the same order tie on product and unit price, the chosen line is not determined by the source. No LineNumber tie-breaker was added; the SQL follows the shape I expect EF Core to generate (grouped keys left-joined to a ROW_NUMBER subquery), so that ties are likely, but not guaranteed, to resolve the same way.",
    "Neither source query orders its final result, so no ORDER BY was added and the row order is unspecified.",
    "In FindProductsMatching the length check applies to the untrimmed text, as in the source, and the characters %, _ and [ in the text keep their wildcard meaning because the source does not escape them.",
    "The pattern is sent as Dapper's default Unicode string parameter (nvarchar), which matches the NVARCHAR column ProductName.",
    "The static classes carry the suffix Query because a C# class cannot contain a method with its own name.",
    "The mapping and key attributes were dropped because Dapper does not use them; the table names and the schema stand in the SQL texts.",
    "Non-nullable string properties are initialized with null! only to avoid nullable warnings.",
    "Entity classes for tables that no query reads (ShopCustomer, ShopOrder, ShopOrderLineAllocation) were translated as well."
  ]
}
```