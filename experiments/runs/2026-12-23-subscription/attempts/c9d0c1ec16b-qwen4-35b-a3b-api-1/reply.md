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
            SELECT x.CompanyId, x.OrderId, x.LineNumber, x.ProductId, x.Description, x.Quantity, x.UnitPrice
            FROM (
                SELECT ol.CompanyId,
                       ol.OrderId,
                       ol.LineNumber,
                       ol.ProductId,
                       ol.Description,
                       ol.Quantity,
                       ol.UnitPrice,
                       ROW_NUMBER() OVER (
                           PARTITION BY ol.ProductId
                           ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC
                       ) AS RowNumber
                FROM {{schema}}.ShopOrderLines AS ol
            ) AS x
            WHERE x.RowNumber = 1";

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
            FROM {{schema}}.ShopProducts AS p
            WHERE p.ProductName LIKE @text";

        return connection.Query<ShopProduct>(sql, new { text = pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen (Qwen3-Coder)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input query files show only method bodies inside an unnamed class, so the two static classes were named after their files: FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery; the input file names (Shop.cs, FindMostExpensiveLinePerProduct.query.cs, FindProductsMatching.query.cs) and the method and parameter names were kept unchanged.",
    "The source method FindMostExpensiveLinePerProduct is declared void and only ends with .ToList(); following the required answer form it was translated as public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection), returning the rows of the ShopOrderLine entity, which is what the source projection produces. It takes no parameter, as in the source.",
    "GroupBy(ol => ol.ProductId).Select(g => g.OrderByDescending(UnitPrice).ThenBy(CompanyId).ThenBy(OrderId).First()) was translated as ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId ASC, OrderId ASC) = 1, which yields exactly one row per ProductId - the one .First() selects. Where two lines tie on ProductId, UnitPrice, CompanyId and OrderId (differing only in LineNumber) the source .First() is itself non-deterministic, so the translation is equally non-deterministic there; LineNumber was deliberately not added as a tiebreaker so that the ordering mirrors the source exactly.",
    "EF.Functions.Like was translated to a plain T-SQL LIKE with the pattern passed as a parameter (new { text = pattern }); the pattern is not escaped for % and _ in either the source or the translation, and matching stays case-insensitive under the database collation SQL_Latin1_General_CP1_CI_AS.",
    "The guard (blank or fewer than 3 characters => empty result, no query executed) is kept in C# so the translated behaviour matches the source exactly.",
    "The entity classes carry no mapping attributes: Dapper maps result columns to properties by name and the schema {{schema}} appears only in the SQL text, where every table of the input is qualified with it.",
    "The query file for FindProductsMatching selects the five columns of ShopProducts explicitly rather than SELECT *, so the mapped rows are unchanged; ShopCustomer, ShopOrder and ShopOrderLineAllocation are mapped as entities although no input query reads them.",
    "Non-nullable reference properties (string Name, string Description, ...) are kept as in the input; with nullable reference types enabled they only produce compiler warnings, no behavioural change."
  ]
}
```