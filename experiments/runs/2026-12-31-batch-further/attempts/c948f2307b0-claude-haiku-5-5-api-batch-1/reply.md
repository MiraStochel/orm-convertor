FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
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
SELECT ranked.CompanyId, ranked.OrderId, ranked.LineNumber, ranked.ProductId,
       ranked.Description, ranked.Quantity, ranked.UnitPrice
FROM (
    SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId,
           ol.Description, ol.Quantity, ol.UnitPrice,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                              ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS RowNumber
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS ranked
WHERE ranked.RowNumber = 1
ORDER BY ranked.ProductId;";

        return connection.Query<ShopOrderLine>(sql).ToList();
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
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Both tables and the entity mapping use the schema placeholder {{schema}} in the Table attribute and in every SQL text.",
    "Entity classes are plain classes in one file, Shop.cs. The EF attributes Key and PrimaryKey were dropped because Dapper does not use them and the EF package is not available. The Table attribute was kept, since it comes from the BCL.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings. NOT NULL columns never yield null, so the values are unaffected.",
    "FindMostExpensiveLinePerProduct has a void signature and no return value in the source. The translation returns List<ShopOrderLine> with the rows the source query would compute, since the caller compares rows.",
    "The source has no explicit tie-breaker beyond UnitPrice DESC, CompanyId, OrderId. The translation adds LineNumber ASC as a final tie-breaker so the result is deterministic. Where two lines of the same product share UnitPrice, CompanyId and OrderId, the source's choice is unspecified, so the translated choice may differ from it.",
    "The ROW_NUMBER formulation reproduces the EF GroupBy followed by OrderByDescending, ThenBy, ThenBy and First, one row per ProductId.",
    "Both queries have an ORDER BY added (ProductId) for a deterministic order. The EF source had no ordering, so the set of rows is the same and only the order is pinned.",
    "FindProductsMatching keeps the source logic: the null, whitespace and length-below-3 check, the Trim, and the '%' wrapping. The pattern is not escaped, so LIKE wildcards in the text act as in EF.Functions.Like.",
    "The text parameter is typed string and sent by Dapper as NVARCHAR. The SQL_Latin1_General_CP1_CI_AS collation makes the LIKE case-insensitive in both the source and the translation.",
    "Column names in the SQL match the property names exactly, so Dapper's default name-based mapping is sufficient and no type map or MatchNamesWithUnderscores setting is needed.",
    "The query methods take the connection and do not dispose it, since the caller owns it. The methods begin no transaction, and the caller's default command timeout applies.",
    "The source's ctx parameter and DbContext are replaced by the IDbConnection parameter. No repository, configuration or connection string was created.",
    "The query class names FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery were chosen so they do not clash with the method names."
  ]
}
```