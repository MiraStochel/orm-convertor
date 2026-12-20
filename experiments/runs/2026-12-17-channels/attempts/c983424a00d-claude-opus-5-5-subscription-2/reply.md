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
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
SELECT [t].[CompanyId], [t].[OrderId], [t].[LineNumber], [t].[ProductId],
       [t].[Description], [t].[Quantity], [t].[UnitPrice]
FROM (
    SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
           [ol].[Description], [ol].[Quantity], [ol].[UnitPrice],
           ROW_NUMBER() OVER (
               PARTITION BY [ol].[ProductId]
               ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber]
           ) AS [row]
    FROM [{{schema}}].[ShopOrderLines] AS [ol]
) AS [t]
WHERE [t].[row] <= 1
ORDER BY [t].[ProductId];";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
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

        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[ProductName] LIKE @pattern;";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system context entry containing the user's email address; it was ignored, not used in the translation and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "All five entity classes stay in one entity file Shop.cs, mirroring the input; EF Core mapping attributes ([Table], [Key], [PrimaryKey]) are dropped because Dapper maps by column name and the package set allows no EF Core reference; the table and schema mapping lives in the SQL texts as [{{schema}}].[TableName].",
    "Non-nullable string properties are initialised with null! so the files compile without nullable warnings; the database columns are NOT NULL, so no null is ever materialised into them.",
    "Each query method is placed in a public static class named after the query with the suffix 'Query' (FindMostExpensiveLinePerProductQuery, FindProductsMatchingQuery), because a class cannot contain a method of its own name.",
    "FindMostExpensiveLinePerProduct is void in the source; the translation returns List<ShopOrderLine>, the rows the source query's ToList() produces. It takes no parameters besides the connection.",
    "The GroupBy/First pattern is translated as EF Core 10 translates it: ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId, OrderId) filtered to row <= 1. LineNumber ascending is added as a final tie-breaker; in the source the choice among lines with equal UnitPrice, CompanyId and OrderId is undefined, so this only makes the result deterministic.",
    "The source query has no outer ordering; the translation orders the result by ProductId for stability, assuming the rows are compared as a set or the ordering is irrelevant.",
    "FindProductsMatching keeps the source's client-side guard exactly: null, empty or whitespace text, or text shorter than 3 characters before trimming, returns an empty list without querying; the pattern is '%' + text.Trim() + '%' using .NET Trim.",
    "As in the source (EF.Functions.Like with an unescaped parameter), LIKE wildcard characters inside text are not escaped and act as wildcards; no ESCAPE clause is used. Dapper sends the string as nvarchar(4000), or nvarchar(max) beyond that length, like EF Core, so collation and comparison behaviour are the column's own."
  ]
}
```