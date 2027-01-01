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
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = """
            SELECT r.[CompanyId], r.[OrderId], r.[LineNumber], r.[ProductId],
                   r.[Description], r.[Quantity], r.[UnitPrice]
            FROM (
                SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                       ol.[Description], ol.[Quantity], ol.[UnitPrice],
                       ROW_NUMBER() OVER (
                           PARTITION BY ol.[ProductId]
                           ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId], ol.[OrderId], ol.[LineNumber]) AS [RowNum]
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS r
            WHERE r.[RowNum] = 1
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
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
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[ProductName] LIKE @pattern
            """;

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query FindMostExpensiveLinePerProduct does not decide between lines of the same product, price, company and order; LineNumber was added as the last sort key so that the choice is deterministic (lowest line number first).",
    "Neither source query orders its result, so the translated queries have no outer ORDER BY and the order of the returned rows is not defined.",
    "FindMostExpensiveLinePerProduct returns void in the source; the translation returns the list that the source materialises in q.",
    "Wildcard characters (%, _, [) in text are not escaped, and the length check runs before the trim, both exactly as in the source.",
    "The mapping attributes of Entity Framework Core were dropped because Dapper does not read them; the schema and table names stand in the SQL texts.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings of the compiler."
  ]
}
```