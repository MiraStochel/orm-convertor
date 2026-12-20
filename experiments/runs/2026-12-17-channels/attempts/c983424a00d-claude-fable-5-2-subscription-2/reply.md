FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

/// <summary>Row of the table [{{schema}}].[ShopCustomers].</summary>
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

/// <summary>Row of the table [{{schema}}].[ShopOrders].</summary>
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

/// <summary>Row of the table [{{schema}}].[ShopOrderLines].</summary>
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

/// <summary>Row of the table [{{schema}}].[ShopOrderLineAllocations].</summary>
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

/// <summary>Row of the table [{{schema}}].[ShopProducts].</summary>
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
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
    private const string Sql = """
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
                       ROW_NUMBER() OVER (PARTITION BY [s0].[ProductId] ORDER BY [s0].[UnitPrice] DESC, [s0].[CompanyId], [s0].[OrderId]) AS [row]
                FROM [{{schema}}].[ShopOrderLines] AS [s0]
            ) AS [s2]
            WHERE [s2].[row] <= 1
        ) AS [s3] ON [s1].[ProductId] = [s3].[ProductId]
        """;

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).AsList();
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
    private const string Sql = """
        SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [s]
        WHERE [s].[ProductName] LIKE @pattern
        """;

    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        return connection.Query<ShopProduct>(Sql, new { pattern }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached system reminder holding a 'userEmail' entry (the user's e-mail address). It was ignored: it is not used anywhere in the translation and is not reproduced here.",
    "Environment information in the system prompt (working directory, platform, shell, OS version, current date, model identity). Only the model identity was used, to fill in the 'model' field; the rest was ignored."
  ],
  "assumptions": [
    "The entity classes stay in the single file Shop.cs, as in the input, in the namespace Shop. They are plain classes without mapping attributes, because Dapper maps columns to properties by name; the EF Core attributes ([Table], [Key], [PrimaryKey]) are dropped and the table is named in a doc comment and in the SQL text with the schema {{schema}}.",
    "Non-nullable string properties are initialised with string.Empty only to avoid nullable warnings; the columns are NOT NULL, so the values read are unaffected.",
    "Each query method stands in a public static class named <MethodName>Query, because a C# class cannot contain a member with its own name; the method names and parameter names are those of the input.",
    "FindMostExpensiveLinePerProduct returns List<ShopOrderLine> (the source method is void, but its query materialises a list of ShopOrderLine, and the task states both queries return rows of the entity class).",
    "The SQL of FindMostExpensiveLinePerProduct follows the shape EF Core generates for GroupBy(...).Select(g => g.OrderBy...First()): the grouped keys LEFT JOINed to a ROW_NUMBER() subquery with row <= 1, ordered by UnitPrice DESC, CompanyId, OrderId. No extra tie-breaker (such as LineNumber) was added, so that ties are resolved by the same SQL as in the source. If two lines of one product share UnitPrice, CompanyId and OrderId, the row chosen is undefined in the source and in the translation alike.",
    "Neither source query has an ORDER BY, so the order of the returned rows is undefined in both; it is assumed the comparison does not depend on row order.",
    "FindProductsMatching keeps the client-side guard exactly as in the source (null/whitespace, or untrimmed length below 3, returns an empty list without touching the database) and builds the pattern as '%' + text.Trim() + '%' without escaping LIKE wildcards, as the source does.",
    "The pattern is passed as a Dapper string parameter (nvarchar(4000)), which corresponds to the Unicode parameter EF Core sends for the NVARCHAR column ProductName; the LIKE runs under the column's collation in both cases.",
    "The parameter 'text' is declared as non-nullable string, as in the source signature; a null argument is still handled by the guard at run time.",
    "The SQL texts are C# raw string literals (not interpolated), so the {{schema}} placeholder is replaced textually before compilation without any brace escaping.",
    "No tool, search or external source was used; the EF Core SQL shape is written from prior knowledge and was not verified by running code."
  ]
}
```