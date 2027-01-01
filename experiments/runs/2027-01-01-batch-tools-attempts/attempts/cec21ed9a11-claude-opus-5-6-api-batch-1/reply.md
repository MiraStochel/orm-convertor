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
    private const string Sql = """
        SELECT r.[CompanyId], r.[OrderId], r.[LineNumber], r.[ProductId], r.[Description], r.[Quantity], r.[UnitPrice]
        FROM (
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
                   ROW_NUMBER() OVER (
                       PARTITION BY ol.[ProductId]
                       ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId], ol.[OrderId], ol.[LineNumber]
                   ) AS [RowNum]
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS r
        WHERE r.[RowNum] = 1;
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
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[ProductName] LIKE @pattern;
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction on how to state time estimates (writing speed); it has no bearing on the translation and was not used in it"
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct: the source orders by UnitPrice descending, CompanyId and OrderId only, so which line it returns is undefined when one order holds several lines of the same product at the same highest price. LineNumber was added as the last sort key to make the choice deterministic; the line it picks is always one the source ordering allows.",
    "FindMostExpensiveLinePerProduct: the source method is void and discards its list; the translation returns that list as List<ShopOrderLine>.",
    "Neither source query orders its final result, so the translation adds no outer ORDER BY and the row order is unspecified.",
    "FindProductsMatching: the wildcard characters %, _ and [ in text stay active, because the source calls EF.Functions.Like without escaping. The length check is made on the untrimmed text, as in the source.",
    "The mapping and key attributes of the entity classes were dropped because Dapper does not read them; the table names and the schema stand in the SQL texts.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings.",
    "All five entity classes stay in one file, Shop.cs, as in the input, including those no query uses."
  ]
}
```