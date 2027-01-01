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
    private const string Sql = """
        SELECT r.[CompanyId], r.[OrderId], r.[LineNumber], r.[ProductId], r.[Description], r.[Quantity], r.[UnitPrice]
        FROM (
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
                   ROW_NUMBER() OVER (
                       PARTITION BY ol.[ProductId]
                       ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId], ol.[OrderId], ol.[LineNumber]) AS [RowNumber]
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS r
        WHERE r.[RowNumber] = 1
        """;

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).AsList();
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
        return connection.Query<ShopProduct>(Sql, new { pattern }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindMostExpensiveLinePerProduct: the source orders by UnitPrice descending, CompanyId and OrderId only, so lines of one order with the same product and price tie and the source leaves the choice between them open. LineNumber was added as the last sort key to make the result deterministic; it always picks a row the source query is allowed to return.",
    "FindMostExpensiveLinePerProduct is declared void in the source and discards its list; the translation returns that list as List<ShopOrderLine>.",
    "Neither source query orders its final result, so the translation adds no ORDER BY and the order of the returned rows is unspecified.",
    "FindProductsMatching: as in the source, the length check applies to the untrimmed text, and the characters %, _ and [ in the text are not escaped and act as LIKE wildcards.",
    "The mapping attributes of the input (Table, Key, PrimaryKey) were dropped because Dapper does not read them; the schema and table names stand in the SQL texts.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings."
  ]
}
```