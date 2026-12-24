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
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
            SELECT [s3].[CompanyId], [s3].[OrderId], [s3].[LineNumber], [s3].[ProductId], [s3].[Description], [s3].[Quantity], [s3].[UnitPrice]
            FROM (
                SELECT [s].[ProductId]
                FROM [{{schema}}].[ShopOrderLines] AS [s]
                GROUP BY [s].[ProductId]
            ) AS [s1]
            LEFT JOIN (
                SELECT [s2].[CompanyId], [s2].[OrderId], [s2].[LineNumber], [s2].[ProductId], [s2].[Description], [s2].[Quantity], [s2].[UnitPrice]
                FROM (
                    SELECT [s0].[CompanyId], [s0].[OrderId], [s0].[LineNumber], [s0].[ProductId], [s0].[Description], [s0].[Quantity], [s0].[UnitPrice],
                           ROW_NUMBER() OVER(PARTITION BY [s0].[ProductId] ORDER BY [s0].[UnitPrice] DESC, [s0].[CompanyId], [s0].[OrderId]) AS [row]
                    FROM [{{schema}}].[ShopOrderLines] AS [s0]
                ) AS [s2]
                WHERE [s2].[row] <= 1
            ) AS [s3] ON [s1].[ProductId] = [s3].[ProductId]";

        return connection.Query<ShopOrderLine>(sql).ToList();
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
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        const string sql = @"
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[ProductName] LIKE @pattern";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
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
    "The interface automatically attached the user's e-mail address as account context; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored for the translation, except for the model name reported above."
  ],
  "assumptions": [
    "The static classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, because C# forbids a method with the same name as its enclosing class; the method names and the input file names are kept unchanged.",
    "FindMostExpensiveLinePerProduct is void in the source; it returns List<ShopOrderLine>, the rows that its inner ToList() materialises.",
    "FindMostExpensiveLinePerProduct reproduces, from memory and untested, the shape of the statement EF Core generates for GroupBy + ordered First(): the grouped ProductId values LEFT JOINed to a ROW_NUMBER() subquery filtered on row <= 1. This gives one row per ProductId.",
    "The source ordering (UnitPrice DESC, CompanyId, OrderId) is not total: two lines of the same product in the same order with the same price tie, and the source leaves the choice to SQL Server. No extra tiebreaker such as LineNumber was added, so that the window ordering stays the same as in the source statement; on such ties neither the source nor the translation is deterministic.",
    "Neither source query has an ORDER BY, so the order of the returned rows is unspecified in both source and translation; rows are assumed to be compared independently of order.",
    "FindProductsMatching keeps the client-side logic of the source in C#: the guard uses the untrimmed text (IsNullOrWhiteSpace or Length < 3 returns an empty list without touching the database), and the pattern is '%' + text.Trim() + '%'.",
    "The LIKE has no ESCAPE clause, as in EF.Functions.Like with two arguments, so '%', '_' and '[' in the text act as wildcards exactly as in the source.",
    "Dapper sends the pattern as nvarchar(4000), or nvarchar(max) for longer values, while EF Core types it after the nvarchar(100) column; neither truncates the value, so the LIKE result is assumed to be the same.",
    "The EF Core mapping attributes (Table, Key, PrimaryKey) are dropped, because Dapper maps result columns to properties by name; the schema placeholder {{schema}} is written in bracketed form in every SQL text.",
    "Non-nullable string properties carry '= null!' initialisers only to avoid nullable warnings under the enabled nullable context; Dapper overwrites them with the column values.",
    "The interface used no tool and ran no search by itself; nothing was run or compiled, so the code is untested."
  ]
}
```