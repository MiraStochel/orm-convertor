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
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report, and the rest was ignored."
  ],
  "assumptions": [
    "The column names equal the property names and the column types are the EF Core defaults for the property types (int, bit, datetime2, decimal(18,2), nvarchar), so Dapper's default name-based mapping reads them without type handlers.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings; the corresponding columns are assumed NOT NULL, as EF Core treats them as required.",
    "The mapping attributes ([Table], [Key], [PrimaryKey]) were dropped because Dapper does not use them and the build references no package that defines [PrimaryKey]; the table and schema names are written in the SQL text as [{{schema}}].[Table].",
    "FindMostExpensiveLinePerProduct reproduces the SQL shape EF Core generates for GroupBy + OrderBy + First (GROUP BY subquery left-joined to a ROW_NUMBER() subquery filtered to row <= 1), written from memory of EF Core's SQL Server translation.",
    "The source ordering (UnitPrice DESC, CompanyId, OrderId) does not include LineNumber, so when two lines of one order tie for the top price of a product, the source's pick is not deterministic. The translation deliberately keeps the same ORDER BY without an extra tie-breaker, so that SQL Server is most likely to choose the same row as for the source query.",
    "The source method FindMostExpensiveLinePerProduct is declared void; the translation returns List<ShopOrderLine>, as the task states that both queries return rows of the entity class.",
    "Neither query has an ORDER BY in the source, so the order of the returned rows is unspecified in both source and translation; the comparison is assumed not to depend on row order.",
    "FindProductsMatching keeps the client-side guard (empty list for null, whitespace-only or shorter-than-3 text) and the trimmed '%text%' pattern. The pattern is passed as a Dapper string parameter (nvarchar(4000)), matching the EF Core parameter; no ESCAPE clause is used, as in the source, so LIKE wildcards in the text keep their wildcard meaning.",
    "The static classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, because a C# class cannot contain a method with its own name; the method names are those of the source queries.",
    "The real schema name substituted for {{schema}} is assumed to be valid inside square brackets (it contains no ']' character).",
    "No command timeout is set in the code; the caller's environment governs it."
  ]
}
```