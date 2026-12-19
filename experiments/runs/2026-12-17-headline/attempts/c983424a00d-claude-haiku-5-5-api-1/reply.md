FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
SELECT x.CompanyId, x.OrderId, x.LineNumber, x.ProductId, x.Description, x.Quantity, x.UnitPrice
FROM (
    SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                              ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS rn
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS x
WHERE x.rn = 1
ORDER BY x.ProductId;";

        return connection.Query<ShopOrderLine>(sql, new { }).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using System.Data;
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
WHERE p.ProductName LIKE @pattern
ORDER BY p.ProductId;";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain classes in one file Shop.cs without attributes; Dapper maps result columns to properties by name, so the table names and the schema are carried only in the SQL text as [{{schema}}].[Table].",
    "Non-nullable string properties are initialized to string.Empty to keep nullable reference types warning-free; nullable columns (Notes) are typed string?.",
    "FindMostExpensiveLinePerProduct: the source EF query (GroupBy ProductId, first row by UnitPrice descending, then CompanyId and OrderId ascending) is translated to a ROW_NUMBER window over ShopOrderLines partitioned by ProductId. LineNumber ascending is added as a final tie-breaker, because the source leaves rows tied on price, CompanyId and OrderId in undefined order.",
    "ORDER BY ProductId is added to FindMostExpensiveLinePerProduct and ORDER BY ProductId to FindProductsMatching so that the result order is deterministic; the source specifies no order. ProductId is unique in both result sets.",
    "FindProductsMatching keeps the source guard (null, empty, whitespace or shorter than 3 characters returns an empty list), the length check on the untrimmed text, and the pattern built as '%' + Trim() + '%'. The pattern is not escaped, as in the source, so % and _ inside the text remain wildcards. LIKE follows the database collation, as EF.Functions.Like does.",
    "The query parameter keeps the source name text; the SQL parameter is named @pattern, the local variable passed to Dapper.",
    "Query methods are public static methods in public static classes (FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery) because the form requires a static class per query file; the method names are those of the source.",
    "The first query has no parameters; its method takes only the IDbConnection and is called with an empty anonymous object, which Dapper accepts.",
    "System.Linq is not written as a using directive because the caller supplies it as an implicit using; ToList() relies on it.",
    "The translation is written but not compiled or executed; the equivalence of rows rests on the reasoning above and is not verified against the database."
  ]
}
```