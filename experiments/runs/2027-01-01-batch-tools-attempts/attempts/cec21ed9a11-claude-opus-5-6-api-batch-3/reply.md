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
                       ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId], ol.[OrderId], ol.[LineNumber]
                   ) AS [RowNum]
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS r
        WHERE r.[RowNum] = 1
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
  "contextUsed": [
    "A system instruction supplied with the conversation about how to state time estimates (my writing speed); it had no bearing on the translation and was not used."
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct: the source orders by UnitPrice descending, CompanyId and OrderId only, so lines of the same product in the same order with the same price are tied and the source leaves the choice between them undefined. The translation adds LineNumber as a last sort key, which makes the choice deterministic and always yields a row the source is allowed to return.",
    "FindMostExpensiveLinePerProduct returns void in the source and discards its list; the translation returns that list as List<ShopOrderLine>.",
    "Neither source query orders its final result, so the translation has no outer ORDER BY and the row order is undefined, as in the source.",
    "FindProductsMatching: the length check applies to the untrimmed text, as in the source, and the characters %, _ and [ in the text keep acting as LIKE wildcards because the source does not escape them.",
    "The pattern is sent as an nvarchar parameter, Dapper's default for strings, which matches the NVARCHAR column ProductName.",
    "The mapping attributes of the source (Table, Key, PrimaryKey) are dropped: Dapper does not use them, and PrimaryKey needs an EF Core package that is not referenced. Table and schema names stand in the SQL text.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings.",
    "The static classes carry the suffix Query because a C# class cannot contain a method with its own name; the method names are unchanged."
  ]
}
```