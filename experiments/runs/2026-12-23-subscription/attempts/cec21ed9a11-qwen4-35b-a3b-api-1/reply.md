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

public static class FindMostExpensiveLinePerProductQuery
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

public static class FindProductsMatchingQuery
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
  "model": "Claude (Anthropic), reached through this interface; the interface does not expose an exact version string to me, so no more precise version is claimed here.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "A C# static class may not contain a member with the same name as the class (CS0542), so the wrapper class of each query file is named after the query with the suffix 'Query' ('FindMostExpensiveLinePerProductQuery', 'FindProductsMatchingQuery'); the public static method inside keeps exactly the query's name, takes the open IDbConnection first and then the source parameters (text for FindProductsMatching), and returns List<TRow> of the entity class.",
    "The five entity classes were kept in the single input file Shop.cs (role CSharpEntity); the EF Core attributes ([Table], [Key], [PrimaryKey]) carry no meaning for Dapper and were dropped - the schema {{schema}} is written directly in the SQL text, and every column name matches its property name exactly, so Dapper's default mapping binds them.",
    "Non-nullable string properties are initialised with '= null!' so the file compiles without nullable warnings; the names, types and nullability annotations of the input are unchanged.",
    "FindMostExpensiveLinePerProduct: EF Core's GroupBy(ol => ol.ProductId).Select(g => g.OrderByDescending(ol => ol.UnitPrice).ThenBy(ol => ol.CompanyId).ThenBy(ol => ol.OrderId).First()) was translated as a ROW_NUMBER() window over {{schema}}.[ShopOrderLines] partitioned by ProductId and ordered by UnitPrice DESC, CompanyId ASC, OrderId ASC, filtered to RowNum = 1, which yields one line per product with the highest unit price. LineNumber ASC was added as a final tiebreak to make the pick deterministic; the source query is itself non-deterministic should two lines share ProductId, UnitPrice, CompanyId and OrderId, in which case no translation can be guaranteed to pick the same row.",
    "FindProductsMatching: the source guard (null/whitespace text or text.Length < 3 returns an empty list) is kept verbatim in C#, the pattern is built as \"%\" + text.Trim() + \"%\" and EF.Functions.Like(p.ProductName, pattern) became a plain T-SQL 'LIKE @pattern' parameter; case-insensitivity comes from the database collation SQL_Latin1_General_CP1_CI_AS as in the source. No ESCAPE clause was added, matching EF.Functions.Like, which passes the pattern through unchanged.",
    "No type handlers, type maps or SqlMapper.Settings changes are made: BIT maps to bool, DECIMAL(18,4) to decimal and DATETIME2(3) to DateTime with Dapper's defaults, and DefaultTypeMap.MatchNamesWithUnderscores stays false since all column names already match the property names exactly.",
    "The queries are read-only; no DDL, no transaction management and no connection creation or disposal is added - the methods use only the connection handed to them, and {{schema}} is left as a literal placeholder in every SQL text so the caller can replace it with the real schema."
  ]
}
```