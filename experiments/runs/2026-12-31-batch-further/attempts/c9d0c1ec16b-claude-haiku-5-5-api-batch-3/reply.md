FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
            SELECT ranked.CompanyId, ranked.OrderId, ranked.LineNumber, ranked.ProductId, ranked.Description, ranked.Quantity, ranked.UnitPrice
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC) AS RowNumber
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS ranked
            WHERE ranked.RowNumber = 1";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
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

        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductName LIKE @pattern";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder is written as [{{schema}}] in every SQL text, with brackets around the table name; the translation contains no other table reference.",
    "No table annotations or attributes are needed in Dapper, so the entity classes carry none; the five entity classes of the input (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct) are all translated, with the same property names and types and the same nullability as the input.",
    "Dapper maps columns to properties by name with default settings; each SQL text lists its columns explicitly, with the same names as the entity properties, and no alias is needed for them.",
    "FindMostExpensiveLinePerProduct: the source returns no value and discards its result; the translation returns the list of the per-product top lines, which is the only meaningful result and matches the source's query result.",
    "The EF GroupBy with First() is translated as ROW_NUMBER() partitioned by ProductId and ordered by UnitPrice DESC, CompanyId ASC, OrderId ASC, keeping row number 1. This gives the same row per group, except for ties.",
    "Ties on UnitPrice, CompanyId and OrderId (two lines of the same order with the same product and price, differing only in LineNumber) are not resolved by the source ordering. Neither the source nor the translation defines which line is picked; no LineNumber tie-breaker was added, to keep the source semantics.",
    "Class names of the query files are my choice, since the input has no class: FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, each holding the method with the name of the source query. The file names of the input are kept.",
    "FindProductsMatching: the parameter keeps the type string and the name text; the null and short-text checks, the Trim, the pattern construction and the empty result without a query are kept as in the source.",
    "EF.Functions.Like without an ESCAPE clause is translated as LIKE @pattern without ESCAPE, so the wildcard handling of % and _ and [ is the same as in the source.",
    "The pattern is passed as a string parameter; Dapper sends it as nvarchar, which is compared with the nvarchar column under the collation SQL_Latin1_General_CP1_CI_AS, the same case-insensitive comparison that EF produces.",
    "The entity files use the same nullable annotations as the input; non-nullable reference properties without initializers may give nullable warnings (CS8618) in the compilation, as they do in the input, but they do not affect the mapping."
  ]
}
```