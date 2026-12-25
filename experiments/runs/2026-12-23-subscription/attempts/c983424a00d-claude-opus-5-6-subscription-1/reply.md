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
        SELECT [r].[CompanyId], [r].[OrderId], [r].[LineNumber], [r].[ProductId], [r].[Description], [r].[Quantity], [r].[UnitPrice]
        FROM (
            SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId], [ol].[Description], [ol].[Quantity], [ol].[UnitPrice],
                ROW_NUMBER() OVER (
                    PARTITION BY [ol].[ProductId]
                    ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId], [ol].[OrderId]) AS [RowNumber]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
        ) AS [r]
        WHERE [r].[RowNumber] = 1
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
        SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE [p].[ProductName] LIKE @pattern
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct is declared void in the source and keeps its result in a local variable; the translation returns that result as List<ShopOrderLine>.",
    "The source orders the lines of a product by UnitPrice descending, CompanyId and OrderId, but not by LineNumber. If one order holds several lines of the same product at the same highest price, the source does not define which of them is returned. The translation keeps exactly the source ordering and adds no tie-breaker, so the choice is equally undefined there.",
    "Neither source query orders its final result, so the translation adds no ORDER BY and the order of the returned rows is unspecified.",
    "In FindProductsMatching the wildcard characters %, _ and [ in text stay active, because the source passes them to EF.Functions.Like without escaping. The length check is applied to the untrimmed text, as in the source.",
    "The pattern is sent as Dapper's default Unicode string parameter (nvarchar), which matches the nvarchar column ProductName.",
    "The mapping attributes of the source (Table, Key, PrimaryKey) were dropped: Dapper does not use them, and PrimaryKey would need an Entity Framework package. The schema and table names stand in the SQL texts.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings; this does not change the rows read.",
    "The query classes carry the suffix Query, because a C# class cannot contain a method with the name of the class itself."
  ]
}
```