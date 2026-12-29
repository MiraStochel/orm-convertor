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
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = """
            SELECT [r].[CompanyId], [r].[OrderId], [r].[LineNumber], [r].[ProductId], [r].[Description], [r].[Quantity], [r].[UnitPrice]
            FROM (
                SELECT [g].[ProductId]
                FROM [{{schema}}].[ShopOrderLines] AS [g]
                GROUP BY [g].[ProductId]
            ) AS [k]
            LEFT JOIN (
                SELECT [n].[CompanyId], [n].[OrderId], [n].[LineNumber], [n].[ProductId], [n].[Description], [n].[Quantity], [n].[UnitPrice]
                FROM (
                    SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId], [ol].[Description], [ol].[Quantity], [ol].[UnitPrice],
                        ROW_NUMBER() OVER (PARTITION BY [ol].[ProductId] ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId], [ol].[OrderId]) AS [row]
                    FROM [{{schema}}].[ShopOrderLines] AS [ol]
                ) AS [n]
                WHERE [n].[row] <= 1
            ) AS [r] ON [k].[ProductId] = [r].[ProductId]
            """;

        return connection.Query<ShopOrderLine>(sql).AsList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[ProductName] LIKE @pattern
            """;

        return connection.Query<ShopProduct>(sql, new { pattern }).AsList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK), including general instructions and a note on output speed; not used for the translation",
    "Environment information supplied by the interface: working directory, operating system, shell, current date, model name; only the model name was used, for this report",
    "The user's email address, supplied by the interface as a context reminder; not used"
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct returns void in the source and only fills a local list; the translation returns that list as List<ShopOrderLine>, as the task says both queries return entity rows.",
    "The source ordering of FindMostExpensiveLinePerProduct (UnitPrice descending, CompanyId, OrderId) does not include LineNumber. If one order holds several lines of the same product at the same highest price, the chosen line is not determined by the source. The ordering was kept as written, without an added tie-breaker, and the SQL follows the shape EF Core is expected to generate (grouped keys left-joined to a ROW_NUMBER subquery).",
    "Neither source query orders its result, so no ORDER BY was added and the order of the returned rows is unspecified.",
    "In FindProductsMatching the wildcard characters %, _ and [ in text are not escaped, because the source does not escape them. The length check runs on the untrimmed text, as in the source.",
    "The pattern is passed as a Dapper string parameter, which is sent as nvarchar, as EF Core does for a string property without further configuration.",
    "The column names equal the property names, since the source configures no other column names.",
    "The entity classes carry no mapping attributes, because Dapper does not read them; the table and schema names stand in the SQL texts. The keys of the source are therefore not expressed in the classes.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings; this does not change the rows read.",
    "The static classes have the suffix Query, because a C# class cannot contain a method with its own name; the method names are unchanged.",
    "The code was neither compiled nor run."
  ]
}
```