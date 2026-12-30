FILE: Shop.cs | CSharpEntity

```csharp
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
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProduct
{
    private const string Sql = @"
SELECT [ol].[CompanyId],
       [ol].[OrderId],
       [ol].[LineNumber],
       [ol].[ProductId],
       [ol].[Description],
       [ol].[Quantity],
       [ol].[UnitPrice]
FROM (
    SELECT [o].[CompanyId],
           [o].[OrderId],
           [o].[LineNumber],
           [o].[ProductId],
           [o].[Description],
           [o].[Quantity],
           [o].[UnitPrice],
           ROW_NUMBER() OVER (
               PARTITION BY [o].[ProductId]
               ORDER BY [o].[UnitPrice] DESC, [o].[CompanyId] ASC, [o].[OrderId] ASC, [o].[LineNumber] ASC
           ) AS [RowNum]
    FROM {{schema}}.[ShopOrderLines] AS [o]
) AS [ol]
WHERE [ol].[RowNum] = 1";

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql, new { }).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsMatching
{
    private const string Sql = @"
SELECT [p].[ProductId],
       [p].[ProductName],
       [p].[Sku],
       [p].[UnitPrice],
       [p].[IsDiscontinued]
FROM {{schema}}.[ShopProducts] AS [p]
WHERE ([p].[ProductName] LIKE @pattern)";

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
  "model": "Claude (Anthropic) — the model reached through this interface; it does not reliably self-report an exact version string, so no more precise version is claimed here.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The five entity classes were kept in the single input file Shop.cs (role CSharpEntity); the EF Core attributes ([Table], [Key], [PrimaryKey]) carry no meaning for Dapper and were dropped — the schema {{schema}} is written directly in the SQL text, and column names match the property names, so Dapper's default mapping binds them.",
    "Non-nullable string properties are initialised with '= null!' so that the file compiles without warnings under nullable reference types; the property names, types and nullability annotations of the input are unchanged.",
    "Each query file holds one public static class whose name equals the query name (the file base name before '.query.cs'), and the single public static method inside carries that same name, taking the open IDbConnection first and then the source parameters (text for FindProductsMatching).",
    "FindMostExpensiveLinePerProduct: EF Core's GroupBy(...).Select(g => g.OrderByDescending(UnitPrice).ThenBy(CompanyId).ThenBy(OrderId).First()) was translated as a ROW_NUMBER() window over ShopOrderLines partitioned by ProductId, ordered by UnitPrice DESC, CompanyId ASC, OrderId ASC, filtered to RowNum = 1, which returns exactly one line per product with the highest unit price. LineNumber ASC was added as a final tiebreak to make the choice deterministic; if two lines shared ProductId, UnitPrice, CompanyId and OrderId the source query's pick would itself be non-deterministic.",
    "FindProductsMatching: the source's guard (null/whitespace text or length < 3 returns an empty list) is kept verbatim in C#, and EF.Functions.Like(p.ProductName, pattern) became a plain T-SQL 'LIKE @pattern' parameter, with the pattern built as \"%\" + text.Trim() + \"%\". Case-insensitivity comes from the database collation SQL_Latin1_General_CP1_CI_AS, as in the source. No LIKE ESCAPE clause was added, matching EF.Functions.Like's behaviour of passing the pattern through.",
    "No type handlers, type maps or SqlMapper.Settings changes are made: BIT maps to bool, DECIMAL(18,4) to decimal and DATETIME2(3) to DateTime by Dapper's defaults, and MatchNamesWithUnderscores stays false (all column names already match property names exactly).",
    "The queries are read-only; no DDL, no transaction management and no connection handling is added — the method uses only the connection it is given."
  ]
}
```