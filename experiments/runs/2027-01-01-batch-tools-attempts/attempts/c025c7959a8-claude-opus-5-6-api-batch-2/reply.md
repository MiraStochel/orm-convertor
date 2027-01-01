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

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
                       ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId], ol.[OrderId], ol.[LineNumber]) AS [RowNum]
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS r
        WHERE r.[RowNum] = 1
        ORDER BY r.[ProductId]
        """;

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    private const string Sql = """
        SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[ProductName] LIKE @pattern
        """;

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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindMostExpensiveLinePerProduct: the source does not order lines that tie on UnitPrice, CompanyId and OrderId, so its choice among them is unspecified. LineNumber was added as the last sort key to make the choice deterministic; the row chosen is always one the source query may return.",
    "FindMostExpensiveLinePerProduct: the source specifies no order of the result rows; the translation orders them by ProductId for a stable result.",
    "FindMostExpensiveLinePerProduct returns void in the source; the translation returns the list that the source materializes in q.",
    "FindProductsMatching: as in the source, the length check applies to the untrimmed text, and the wildcards %, _ and [ in the text are not escaped. The source specifies no row order, so none was added.",
    "The mapping attributes of the source were dropped because Dapper does not use them; the table names and the schema stand in the SQL texts.",
    "Non-nullable string properties are initialized with null! only to avoid nullable warnings."
  ]
}
```