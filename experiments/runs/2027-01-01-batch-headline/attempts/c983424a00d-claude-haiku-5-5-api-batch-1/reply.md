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
using Dapper;
using System.Data;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
WITH ranked AS (
    SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description,
           ol.Quantity, ol.UnitPrice,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                              ORDER BY ol.UnitPrice DESC, ol.CompanyId, ol.OrderId, ol.LineNumber) AS rn
    FROM [{{schema}}].[ShopOrderLines] AS ol
)
SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
FROM ranked
WHERE rn = 1;";
        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
WHERE p.ProductName LIKE @pattern;";
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (made by Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain classes in one file, Shop.cs, in namespace Shop. The EF-only [PrimaryKey] attribute is dropped, and the [Table] attributes are dropped because Dapper does not use them; the schema {{schema}} appears in every SQL text instead.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no CS8618 warning. Nullable columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes) are typed string?.",
    "Dapper maps result columns to properties by name, case-insensitively, as its default type map does; the SQL selects the columns under the property names.",
    "FindMostExpensiveLinePerProduct: the source method is void and discards its result; the translation returns the list of rows, as the brief requires. It takes only the connection.",
    "FindMostExpensiveLinePerProduct: the source's EF ordering (UnitPrice descending, CompanyId, OrderId) does not break ties within one ProductId. Such ties make the EF result arbitrary, so LineNumber is added as a final tiebreak. This changes nothing where the source is deterministic.",
    "FindMostExpensiveLinePerProduct: the GroupBy/First is expressed as ROW_NUMBER() OVER (PARTITION BY ProductId ...) with WHERE rn = 1, which returns one row per ProductId, as EF does.",
    "FindProductsMatching: the short-input and null/whitespace guard is kept in C#, and it returns an empty list without querying the database, as the source does. Length is tested on the untrimmed text, as in the source.",
    "FindProductsMatching: the pattern is built in C# exactly as in the source ('%' + Trim() + '%') and bound as a string parameter @pattern to LIKE. Like EF.Functions.Like, no escaping is applied to '%' or '_' inside the text. Case-insensitivity comes from the database collation SQL_Latin1_General_CP1_CI_AS.",
    "Neither query has an ORDER BY, because the source has none. The row order is therefore unspecified, as it is for the EF source.",
    "Query class names are FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, and the method names and the parameter name 'text' are kept from the source."
  ]
}
```