FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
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
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (
                           PARTITION BY ol.ProductId
                           ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS rn
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS ranked
            WHERE ranked.rn = 1
            ORDER BY ranked.ProductId;
            """;
        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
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
        string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM [{{schema}}].[ShopProducts]
            WHERE ProductName LIKE @pattern
            ORDER BY ProductId;
            """;
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All five entity classes are kept in one entity file, Shop.cs, in namespace Shop, with the same class and property names as the input.",
    "The EF-only [PrimaryKey] attributes are dropped, because they need Microsoft.EntityFrameworkCore, which is not referenced. Dapper needs no key metadata; the composite keys are documented here only.",
    "[Table(..., Schema = \"{{schema}}\")] attributes are kept on the entity classes; Dapper ignores them. [Key] is kept on ShopCustomer.CustomerId and ShopProduct.ProductId.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings. Nullable Notes properties stay string?.",
    "Dapper maps result columns to properties by name, case-insensitively. Each column name equals its property name, so no extra mapping is needed.",
    "The source void method FindMostExpensiveLinePerProduct takes no parameters and discards its result. The translation returns List<ShopOrderLine>, since both queries must return rows of the entity class.",
    "FindMostExpensiveLinePerProduct is translated as a ROW_NUMBER() window function over the product partition, keeping row 1. This matches EF's GroupBy(ProductId) followed by First() with the given ordering.",
    "LineNumber ASC is added as a final tie-breaker, beyond the source's ThenBy(CompanyId) and ThenBy(OrderId). Without it, ties on all source keys would give a result that is not deterministic, even in EF.",
    "Both queries add an ORDER BY (ProductId) so the row order is deterministic. The source has no ordering, so the order it returns is unspecified; this is an assumption about how the caller compares rows.",
    "FindProductsMatching keeps the source's early return for null, whitespace or short text (length checked before trimming, as in the source), and builds the same %text% pattern from the trimmed text.",
    "As with EF.Functions.Like, LIKE wildcards inside text (% and _) are not escaped. The LIKE comparison uses the column's collation in both versions.",
    "The pattern is sent as a Dapper anonymous-object parameter named pattern (@pattern). Dapper sends a .NET string as NVARCHAR, as EF does for a string parameter.",
    "The query methods rely on the caller's implicit System.Linq using for ToList(). No other using directives are added beyond Dapper and System.Data.",
    "Query classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, so the method names stay as in the source.",
    "The caller supplies an open IDbConnection. The methods neither open nor dispose it.",
    "The {{schema}} placeholder is written in each table reference in SQL text and in each Table attribute, as the rules require."
  ]
}
```