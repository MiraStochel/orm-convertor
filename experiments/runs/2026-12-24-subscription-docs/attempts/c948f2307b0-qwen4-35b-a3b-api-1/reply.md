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
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProduct
{
    private const string Sql = """
SELECT [t].[CompanyId],
       [t].[OrderId],
       [t].[LineNumber],
       [t].[ProductId],
       [t].[Description],
       [t].[Quantity],
       [t].[UnitPrice]
FROM (
    SELECT [ol].[CompanyId],
           [ol].[OrderId],
           [ol].[LineNumber],
           [ol].[ProductId],
           [ol].[Description],
           [ol].[Quantity],
           [ol].[UnitPrice],
           ROW_NUMBER() OVER (
               PARTITION BY [ol].[ProductId]
               ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId] ASC, [ol].[OrderId] ASC, [ol].[LineNumber] ASC
           ) AS [__row_number__]
    FROM [{{schema}}].[ShopOrderLines] AS [ol]
) AS [t]
WHERE [t].[__row_number__] = 1
ORDER BY [t].[ProductId];
""";

    public static List<ShopOrderLine> FindMostExpensiveLinePerProductQuery(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).AsList();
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
    private const string Sql = """
SELECT [p].[ProductId],
       [p].[ProductName],
       [p].[Sku],
       [p].[UnitPrice],
       [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[ProductName] LIKE @pattern;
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
  "model": "Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The two input query files are method bodies, not methods with a fixed signature; they were translated into public static methods named after the source methods, taking IDbConnection first and then the source parameters. The static class of each file carries the same name as the source method, and the query methods are FindMostExpensiveLinePerProductQuery and FindProductsMatching (the second keeps the source name; the first is suffixed to avoid a name clash with its holding class).",
    "FindMostExpensiveLinePerProduct returns rows of ShopOrderLine, so the translation emits the seven columns of {{schema}}.ShopOrderLine and maps them to ShopOrderLine.",
    "EF Core's GroupBy(ProductId) + First is translated with ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId ASC, OrderId ASC) and a filter on row number 1. A final tiebreaker LineNumber ASC was appended: EF's order is unspecified beyond the three keys given, and without one the chosen line among full ties would be arbitrary.",
    "The source query's result order is unspecified; ORDER BY ProductId was added so the returned list is deterministic, mirroring the order EF typically produces for a grouped query.",
    "EF.Functions.Like(p.ProductName, pattern) was translated to a plain T-SQL LIKE on a parameter, keeping the pattern built in code as '%' + text.Trim() + '%' and the guard that returns an empty list for null/whitespace/shorter-than-3 text. No ESCAPE clause is used, so '[', '_' and '%' inside the text keep wildcard meaning, exactly as in the source.",
    "ProductName is NVARCHAR, so the pattern is sent by Dapper as a Unicode string parameter; no DbString/ANSI handling is needed. Sku (VARCHAR) is only read, never filtered.",
    "Entity classes lost their EF attributes (Table/Key/PrimaryKey) because Dapper needs no mapping attributes; the schema {{schema}} appears in every SQL text, and column names match the property names case-insensitively as the table defines them.",
    "Queries are buffered (Dapper default) and returned as List<T>; command text contains no Dapper-only syntax beyond the named parameter @pattern.",
    "No tool, web access, file access, or context beyond this message was used; the documentation excerpts in the message were read but not treated as external sources."
  ]
}
```