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

FILE: FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS x
            WHERE x.rn = 1
            ORDER BY x.ProductId;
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
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductName LIKE @pattern
            ORDER BY p.ProductId;
            """;

        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();
        var pattern = "%" + text.Trim() + "%";
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are all in one file, Shop.cs, as plain classes without data annotations, since Dapper does not use them; the EF Table, Key and PrimaryKey attributes are dropped. Non-nullable string properties are initialized to string.Empty to avoid nullable warnings.",
    "The table schema {{schema}} appears only in the SQL text of the two queries, as [{{schema}}].[TableName].",
    "The class names FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery differ from the method names, because a member cannot have the name of its enclosing type.",
    "FindMostExpensiveLinePerProduct is declared void in the source and discards its result; the translation returns the list of ShopOrderLine rows that the source computes, as the task requires.",
    "FindMostExpensiveLinePerProduct: the EF ordering is UnitPrice descending, then CompanyId and OrderId ascending. LineNumber ascending was added as a final tie-breaker so the choice is deterministic. If two lines of one product share UnitPrice, CompanyId and OrderId, the source leaves the choice unspecified, so the translation may differ from it only in that case.",
    "FindMostExpensiveLinePerProduct returns rows ordered by ProductId; the source specifies no order.",
    "FindProductsMatching keeps the source's guard on the untrimmed text (null, whitespace or length below 3 returns an empty list without querying) and the same pattern construction with Trim.",
    "FindProductsMatching returns rows ordered by ProductId; the source specifies no order. This adds no rows and only fixes the order.",
    "The pattern is passed unescaped, as EF.Functions.Like does, so LIKE wildcards inside the text keep their meaning in both versions.",
    "Matching of ProductName uses LIKE under the database collation SQL_Latin1_General_CP1_CI_AS in both versions, so case and accent behavior is the same.",
    "The pattern parameter is named @pattern, matching the anonymous-object property; Dapper infers its SQL type as nvarchar, while EF sends nvarchar(4000). Comparisons against NVARCHAR(100) give the same result.",
    "Dapper maps NULL to null for Notes, and DECIMAL(18,4), DATETIME2(3) and BIT to decimal, DateTime and bool, as the entity types declare.",
    "The methods take an already open connection and do not open, close or enclose it in a transaction, as the caller specifies."
  ]
}
```