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
```

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    private const string Sql = @"
SELECT [t].[CompanyId], [t].[OrderId], [t].[LineNumber], [t].[ProductId],
       [t].[Description], [t].[Quantity], [t].[UnitPrice]
FROM (
    SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
           [ol].[Description], [ol].[Quantity], [ol].[UnitPrice],
           ROW_NUMBER() OVER (
               PARTITION BY [ol].[ProductId]
               ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber]
           ) AS [rn]
    FROM [{{schema}}].[ShopOrderLines] AS [ol]
) AS [t]
WHERE [t].[rn] = 1
ORDER BY [t].[ProductId];";

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).AsList();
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
    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[ProductName] LIKE @pattern;";

    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        var parameter = new DbString
        {
            Value = pattern,
            IsAnsi = false,
            IsFixedLength = false,
            Length = pattern.Length <= 4000 ? 4000 : -1
        };

        return connection.Query<ShopProduct>(Sql, new { pattern = parameter }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a user email address as account context (not repeated here); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, date, model name); none of it was used in the translation apart from the model name for this report."
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct returns List<ShopOrderLine>, one row per ProductId, chosen as the first row by UnitPrice DESC, CompanyId ASC, OrderId ASC, matching EF Core's ROW_NUMBER() OVER (PARTITION BY ProductId ...) translation; since every group has at least one row, EF's LEFT JOIN of distinct keys to the ranked rows equals the simple rn = 1 filter.",
    "LineNumber ASC was added as a final tie-breaker so the result is deterministic; where EF would pick an arbitrary row among lines with equal UnitPrice, CompanyId and OrderId, this picks the lowest LineNumber, which is one of the rows EF may return.",
    "An ORDER BY ProductId was added to the first query for a stable row order; the source specifies no ordering, so rows are assumed to be compared as a set or in any order.",
    "FindProductsMatching keeps the source guard exactly (null/whitespace or untrimmed length < 3 returns an empty list without touching the database) and builds the same pattern '%' + text.Trim() + '%'.",
    "The pattern is passed unescaped, as EF.Functions.Like does, so '%', '_' and '[' in the input act as LIKE wildcards in both versions.",
    "The pattern is sent as a Unicode nvarchar parameter (nvarchar(4000), or nvarchar(max) beyond 4000 characters), so it is not truncated and compares against the NVARCHAR ProductName column under the column's collation, as with EF Core.",
    "The query methods live in static classes named <MethodName>Query because C# forbids a member with the same name as its enclosing type.",
    "Entity classes carry no mapping attributes, since Dapper maps by column name; the schema placeholder {{schema}} is written in every SQL text instead.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; Dapper overwrites them with the column values."
  ]
}
```