FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = default!;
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
    public string Description { get; set; } = default!;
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
    public string ProductName { get; set; } = default!;
    public string Sku { get; set; } = default!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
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
                [t].[CompanyId],
                [t].[OrderId],
                [t].[LineNumber],
                [t].[ProductId],
                [t].[Description],
                [t].[Quantity],
                [t].[UnitPrice]
            FROM (
                SELECT
                    [ol].[CompanyId],
                    [ol].[OrderId],
                    [ol].[LineNumber],
                    [ol].[ProductId],
                    [ol].[Description],
                    [ol].[Quantity],
                    [ol].[UnitPrice],
                    ROW_NUMBER() OVER (
                        PARTITION BY [ol].[ProductId]
                        ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId], [ol].[OrderId]
                    ) AS [rn]
                FROM [{{schema}}].[ShopOrderLines] AS [ol]
            ) AS [t]
            WHERE [t].[rn] = 1;
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System;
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
                [p].[ProductId],
                [p].[ProductName],
                [p].[Sku],
                [p].[UnitPrice],
                [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[ProductName] LIKE @pattern;
            """;

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source GroupBy/OrderBy/First query is translated with ROW_NUMBER partitioned by ProductId, ordered by UnitPrice descending, CompanyId ascending and OrderId ascending, selecting row number 1.",
    "Output ordering is left unspecified for the grouped query because the source query has no explicit outer ordering."
  ]
}
```