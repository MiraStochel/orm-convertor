FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [CompanyId],
    [OrderId],
    [LineNumber],
    [ProductId],
    [Description],
    [Quantity],
    [UnitPrice]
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
WHERE [RowNumber] = 1;";

        return connection.Query<ShopOrderLine>(sql, new { }).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        const string sql = @"
SELECT
    [ProductId],
    [ProductName],
    [Sku],
    [UnitPrice],
    [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [ProductName] LIKE @pattern;";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query wrapper classes were named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery because the input query files do not declare enclosing class names.",
    "The entity classes omit Entity Framework attributes because Dapper does not require them; their property names and types match the corresponding columns.",
    "The grouped First operation is translated using ROW_NUMBER() with the source ordering. If multiple lines tie on ProductId, UnitPrice, CompanyId, and OrderId, the source ordering does not specify a further tie-breaker, so the selected tied row remains database-order dependent.",
    "The early return for null, whitespace, or text shorter than three characters, as well as Trim() before constructing the LIKE pattern, is preserved."
  ]
}
```