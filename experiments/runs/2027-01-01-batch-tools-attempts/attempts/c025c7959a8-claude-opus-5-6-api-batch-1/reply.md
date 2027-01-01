FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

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
            SELECT r.[CompanyId], r.[OrderId], r.[LineNumber], r.[ProductId], r.[Description], r.[Quantity], r.[UnitPrice]
            FROM (
                SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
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
  "model": "Claude (made by Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindMostExpensiveLinePerProduct: the source orders by UnitPrice descending, CompanyId and OrderId only, so the line it picks is undefined when one order holds several lines of the same product at the same highest price. The translation adds LineNumber as a last sort key to make the choice deterministic; the row it returns is always one the source ordering permits.",
    "FindMostExpensiveLinePerProduct returns void in the source; the translation returns the list the source materializes, as the task requires.",
    "Neither source query orders its result, so the order of the returned rows is unspecified and no ORDER BY was added.",
    "FindProductsMatching: the guard is kept as written, with the length tested before trimming. Wildcards (%, _, [) in the text are not escaped, because the source does not escape them either.",
    "The mapping attributes of Entity Framework Core (Table, Key, PrimaryKey) were dropped, because Dapper does not use them; the schema and table names stand in the SQL texts.",
    "Non-nullable string properties are initialized with null! only to avoid nullable warnings of the compiler."
  ]
}
```