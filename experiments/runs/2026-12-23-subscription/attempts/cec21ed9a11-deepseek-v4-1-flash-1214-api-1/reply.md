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
        const string sql = """
            SELECT
                [Ranked].[CompanyId],
                [Ranked].[OrderId],
                [Ranked].[LineNumber],
                [Ranked].[ProductId],
                [Ranked].[Description],
                [Ranked].[Quantity],
                [Ranked].[UnitPrice]
            FROM
            (
                SELECT
                    [CompanyId],
                    [OrderId],
                    [LineNumber],
                    [ProductId],
                    [Description],
                    [Quantity],
                    [UnitPrice],
                    ROW_NUMBER() OVER (
                        PARTITION BY [ProductId]
                        ORDER BY [UnitPrice] DESC, [CompanyId] ASC, [OrderId] ASC
                    ) AS [RowNumber]
                FROM [{{schema}}].[ShopOrderLines]
            ) AS [Ranked]
            WHERE [Ranked].[RowNumber] = 1;
            """;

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

        const string sql = """
            SELECT
                [ProductId],
                [ProductName],
                [Sku],
                [UnitPrice],
                [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [ProductName] LIKE @pattern;
            """;

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (GPT-5 class; exact build not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input query snippets had no containing class names, so the static container classes FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery were chosen.",
    "EF.Functions.Like is translated directly to SQL Server LIKE with the same trimmed, percent-delimited parameter.",
    "The GroupBy/ordered-First query is translated with ROW_NUMBER partitioned by ProductId and ordered by UnitPrice DESC, CompanyId ASC, OrderId ASC; ties on the final ordering column remain unspecified as in the source query.",
    "Entity Framework table and key attributes are unnecessary for Dapper mapping, so the entity classes are plain classes and the schema is written only in the SQL text."
  ]
}
```