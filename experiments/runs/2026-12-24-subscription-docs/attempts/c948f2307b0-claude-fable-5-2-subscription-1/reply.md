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
            SELECT [s3].[CompanyId], [s3].[OrderId], [s3].[LineNumber], [s3].[Description], [s3].[ProductId], [s3].[Quantity], [s3].[UnitPrice]
            FROM (
                SELECT [s].[ProductId]
                FROM [{{schema}}].[ShopOrderLines] AS [s]
                GROUP BY [s].[ProductId]
            ) AS [s1]
            LEFT JOIN (
                SELECT [s2].[CompanyId], [s2].[OrderId], [s2].[LineNumber], [s2].[Description], [s2].[ProductId], [s2].[Quantity], [s2].[UnitPrice]
                FROM (
                    SELECT [s0].[CompanyId], [s0].[OrderId], [s0].[LineNumber], [s0].[Description], [s0].[ProductId], [s0].[Quantity], [s0].[UnitPrice], ROW_NUMBER() OVER(PARTITION BY [s0].[ProductId] ORDER BY [s0].[UnitPrice] DESC, [s0].[CompanyId], [s0].[OrderId]) AS [row]
                    FROM [{{schema}}].[ShopOrderLines] AS [s0]
                ) AS [s2]
                WHERE [s2].[row] <= 1
            ) AS [s3] ON [s1].[ProductId] = [s3].[ProductId]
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
            SELECT [s].[ProductId], [s].[IsDiscontinued], [s].[ProductName], [s].[Sku], [s].[UnitPrice]
            FROM [{{schema}}].[ShopProducts] AS [s]
            WHERE [s].[ProductName] LIKE @pattern
            """;

        return connection.Query<ShopProduct>(sql, new { pattern }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system-supplied note carrying the user's account email address; ignored, not used and not reproduced here.",
    "System-supplied environment information (working directory, platform, shell, OS version, current date, model name); ignored for the translation, used only to name the model in this report."
  ],
  "assumptions": [
    "The three input files are translated into three files with the same names: Shop.cs holds all five entity classes, and each query file holds one static class with one method.",
    "The static query classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, because a C# class cannot contain a member with its own name; the method names are those of the source.",
    "The entity classes are plain classes without mapping attributes: Dapper does not read [Table], [Key] or [PrimaryKey], and [PrimaryKey] belongs to EF Core, which the caller does not reference. The table and the schema {{schema}} are written in the SQL texts.",
    "Non-nullable string properties are initialised with null! so the files compile without nullable warnings; Dapper overwrites them from the NOT NULL columns.",
    "FindMostExpensiveLinePerProduct returns List<ShopOrderLine> and takes only the connection, since the source query has no parameter.",
    "FindMostExpensiveLinePerProduct reproduces the statement shape I recall EF Core generating for GroupBy(...).Select(g => g.OrderBy...First()): a GROUP BY subquery left-joined to a ROW_NUMBER() subquery filtered on row <= 1. It returns one row per ProductId that has an order line.",
    "The source orders within a product by UnitPrice DESC, CompanyId, OrderId only, so two lines of the same order with the same product and price are an undefined tie in the source. I added no tie-breaker (such as LineNumber), so that SQL Server gets the same statement and most likely the same plan and the same choice as the source; a tie can still differ.",
    "The source specifies no order of the result rows, so neither query has an outer ORDER BY; I assume the caller compares rows independently of order.",
    "FindProductsMatching keeps the client-side logic of the source exactly: the null/whitespace check and the Length < 3 check on the untrimmed text return an empty list without querying, and the pattern is '%' + text.Trim() + '%'.",
    "EF.Functions.Like translates to a plain LIKE without ESCAPE, so the characters %, _ and [ in text act as wildcards, as in the source; they are not escaped.",
    "The pattern is passed as an ordinary .NET string (nvarchar parameter), which matches the NVARCHAR column ProductName; no DbString is needed. The comparison uses the column collation SQL_Latin1_General_CP1_CI_AS, as in the source.",
    "The token {{schema}} stands in non-interpolated raw string literals, so it is replaced textually before compilation and is not read as a Dapper literal replacement or a C# interpolation.",
    "The SQL was written from memory of EF Core's SQL Server translation and was not executed."
  ]
}
```