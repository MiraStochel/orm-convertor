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
    private const string Sql = @"
SELECT [r].[CompanyId], [r].[OrderId], [r].[LineNumber], [r].[ProductId], [r].[Description], [r].[Quantity], [r].[UnitPrice]
FROM (
    SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId], [ol].[Description], [ol].[Quantity], [ol].[UnitPrice],
        ROW_NUMBER() OVER (PARTITION BY [ol].[ProductId] ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId], [ol].[OrderId]) AS [RowNum]
    FROM [{{schema}}].[ShopOrderLines] AS [ol]
) AS [r]
WHERE [r].[RowNum] <= 1;";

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
    private const string Sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[ProductName] LIKE @pattern;";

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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The user's email address, supplied automatically by the interface; not used in the translation",
    "A system prompt with general agent instructions and environment information (working directory, operating system, shell, model name, current date); not used in the translation, except the model name for this report"
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct: the source orders only by UnitPrice descending, CompanyId and OrderId. Where two lines of the same order and product tie on the highest price, the source does not determine which LineNumber is returned. The translation keeps exactly that ordering and adds no tie-breaker, so the choice is equally undetermined there.",
    "Neither source query orders its result, so the translated SQL has no outer ORDER BY and the row order is unspecified.",
    "FindMostExpensiveLinePerProduct is declared void in the source and assigns its result to a local variable; the translation returns that result as List<ShopOrderLine>.",
    "FindProductsMatching: the guard is kept as written, so the length is checked before trimming. Wildcard characters (%, _, [) in the text stay active in the LIKE pattern, because the source does not escape them.",
    "The pattern is passed as a plain Dapper string parameter (nvarchar), which matches the NVARCHAR column ProductName.",
    "The mapping attributes of Entity Framework Core were dropped, because Dapper does not read them; the table and schema names stand in the SQL texts. Key information is therefore not expressed in the entity classes.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings.",
    "Each static class is named after its query with the suffix Query, because a C# class cannot contain a method with its own name."
  ]
}
```