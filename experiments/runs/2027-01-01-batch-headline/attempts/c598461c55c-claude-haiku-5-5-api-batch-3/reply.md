FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = """
            SELECT x.CompanyId, x.OrderId, x.LineNumber, x.ProductId, x.Description, x.Quantity, x.UnitPrice
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                          ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS rn
                FROM {{schema}}.ShopOrderLines AS ol
            ) AS x
            WHERE x.rn = 1;
            """;
        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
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
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            WHERE p.ProductName LIKE @pattern;
            """;
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table columns have the same names as the entity properties, so Dapper's default name matching maps them without aliases.",
    "The {{schema}} placeholder is written as the schema of every table in the SQL text; the entity classes carry no table attributes because Dapper does not use them.",
    "FindMostExpensiveLinePerProduct: the EF ordering (UnitPrice descending, then CompanyId, then OrderId ascending) is kept, and LineNumber ascending is added as a final tie-breaker, because the source leaves ties between lines of the same order undefined. Without such ties the result is identical.",
    "The source method is void and discards its result; the translation returns the selected rows as a List<ShopOrderLine>, which is what the caller compares.",
    "No ORDER BY is added to either query, so the row order is unspecified as it is in the EF query; the caller is assumed to compare the rows without regard to order, or to compare sets.",
    "FindProductsMatching keeps the guard on null, whitespace and length below 3 (checked on the untrimmed text) and returns an empty list without querying.",
    "The LIKE pattern is not escaped, so wildcard characters in the text act as wildcards, exactly as with EF.Functions.Like.",
    "The pattern is passed as the Dapper parameter @pattern (anonymous object new { pattern }); the method parameter keeps the name text.",
    "Query class names carry the suffix Query (FindMostExpensiveLinePerProductQuery, FindProductsMatchingQuery) because a member may not have the same name as its enclosing type.",
    "Non-nullable string properties are initialized to string.Empty only to avoid nullable warnings (CS8618); this does not change mapping, since Dapper assigns NULL values to reference properties without error.",
    "Query results are buffered by Dapper's default Query<T> and materialized with ToList().",
    "Each entity class is placed in its own file named after the class, using the namespace Shop in file-scoped form."
  ]
}
```