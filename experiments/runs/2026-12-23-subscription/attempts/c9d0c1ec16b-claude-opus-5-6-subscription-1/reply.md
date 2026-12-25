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

FILE: FindMostExpensiveLinePerProductQuery.cs | CSharpQuery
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
            SELECT r.CompanyId, r.OrderId, r.LineNumber, r.ProductId, r.Description, r.Quantity, r.UnitPrice
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (
                           PARTITION BY ol.ProductId
                           ORDER BY ol.UnitPrice DESC, ol.CompanyId, ol.OrderId) AS RowNum
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS r
            WHERE r.RowNum <= 1";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (a Claude agent built on the Claude Agent SDK) supplied a system prompt with environment details (working directory, platform, shell, OS version, current date, model name) and general instructions; none of it was used for the translation, except the model name for this report.",
    "The interface supplied the user's account email address as context; it was not used for the translation."
  ],
  "assumptions": [
    "FindMostExpensiveLinePerProduct is void in the source and only materialises its result in a local variable; the translation returns that result as List<ShopOrderLine>.",
    "The source orders the lines of a product by UnitPrice descending, CompanyId and OrderId, but not by LineNumber. If two lines of the same order tie on product and price, the source leaves the choice between them undefined; the translation keeps the same ordering and adds no tie-breaker.",
    "Neither source query orders its final result, so the translation adds no ORDER BY and the order of the returned rows is undefined.",
    "FindProductsMatching keeps the guard of the source: null, blank or shorter than 3 characters (measured before trimming) returns an empty list without querying the database.",
    "The wildcards %, _ and [ in text are not escaped, because the source passes them unescaped to EF.Functions.Like.",
    "The pattern is passed as a Unicode string parameter, the default of Dapper, which matches the NVARCHAR column ProductName.",
    "Each query is placed in a static class named after the query with the suffix Query, as in the worked example, in the namespace Shop.",
    "Non-nullable string properties are kept as in the source without initialisers; the resulting nullable warnings are assumed not to be treated as errors, as in the worked example."
  ]
}
```