FILE: Shop.cs | CSharpEntity
```csharp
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
```

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
WITH ranked AS (
    SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
           ROW_NUMBER() OVER (PARTITION BY ol.[ProductId]
                              ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId] ASC, ol.[OrderId] ASC, ol.[LineNumber] ASC) AS rn
    FROM [{{schema}}].[ShopOrderLines] AS ol
)
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM ranked
WHERE rn = 1;";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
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
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[ProductName] LIKE @pattern;";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The five entity classes are kept in one file, Shop.cs, as in the input; they are plain classes with no attributes and need no using directive.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes) are typed string?.",
    "{{schema}} is written as [{{schema}}] in every SQL text, since the SQL refers to the tables directly and Dapper has no table mapping.",
    "Dapper maps result columns to properties by name, case-insensitively, with no underscore matching; the SQL selects columns under their table names, so the mapping is one to one.",
    "FindMostExpensiveLinePerProduct: EF's First() over a group ordered by UnitPrice descending, CompanyId and OrderId ascending is translated to ROW_NUMBER() partitioned by ProductId with the same ordering.",
    "The source orders ties only by CompanyId and OrderId; a tie on all three is undefined in EF. LineNumber ascending was added as a final tie-breaker so the result is deterministic. Rows that tie on UnitPrice, CompanyId, OrderId and ProductId may therefore differ from an arbitrary EF choice.",
    "FindMostExpensiveLinePerProduct returns a List<ShopOrderLine> because the translation must return rows; the source method returns void and discards its query result. It takes only the connection, because the source has no parameters.",
    "The row order of both queries is not specified, because the source applies no ordering to its output apart from the ranking inside the first query. No ORDER BY was added to the output of either query.",
    "FindProductsMatching keeps the source's guard on the untrimmed text (null, whitespace or length below 3 returns an empty list) and its trimming and pattern construction ('%' + trimmed text + '%') in C#.",
    "The LIKE pattern is not escaped, matching EF.Functions.Like, which passes the pattern through unchanged; characters % _ and [ in the input act as wildcards in both versions.",
    "The LIKE comparison uses the database collation SQL_Latin1_General_CP1_CI_AS, so case-insensitive and accent-sensitive matching is the same in EF and Dapper.",
    "The pattern is passed as the Dapper parameter @pattern, an anonymous-object member named pattern, not as a parameter named text; the method parameter text is the caller-facing name required by the task.",
    "Query class names (FindMostExpensiveLinePerProductQuery, FindProductsMatchingQuery) are my choice; the method names match the source methods.",
    "Decimal columns DECIMAL(18,4) map to decimal and BIT columns to bool; DATETIME2(3) maps to DateTime with unspecified kind, as EF does.",
    "No Dapper configuration, type handler or DbString is used; the default string parameter type is used for the pattern."
  ]
}
```