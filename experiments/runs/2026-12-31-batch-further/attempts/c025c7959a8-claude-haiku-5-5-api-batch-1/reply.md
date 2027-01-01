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
    private const string Sql = """
        SELECT ranked.CompanyId, ranked.OrderId, ranked.LineNumber, ranked.ProductId,
               ranked.Description, ranked.Quantity, ranked.UnitPrice
        FROM (
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId,
                   ol.Description, ol.Quantity, ol.UnitPrice,
                   ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                      ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS rn
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS ranked
        WHERE ranked.rn = 1
        """;

    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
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
    private const string Sql = """
        SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.ProductName LIKE @pattern
        """;

    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();
        var pattern = "%" + text.Trim() + "%";
        return connection.Query<ShopProduct>(Sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not verified",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain public classes: the EF Core attributes ([Table], [Key], [PrimaryKey]) and the EF using directives are dropped, because Dapper maps by column name and the property names equal the column names.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; their types otherwise follow the input.",
    "FindMostExpensiveLinePerProduct is translated to a ROW_NUMBER window over ShopOrderLines partitioned by ProductId, ordered by UnitPrice descending, then CompanyId, OrderId ascending, keeping row 1. The source orders only by UnitPrice, CompanyId and OrderId; I added LineNumber ascending as a final tie-breaker so the result is deterministic. This only matters if two lines of one product share UnitPrice, CompanyId and OrderId.",
    "No ORDER BY is added to either SQL text, matching the unordered results of the source queries.",
    "FindProductsMatching keeps the guard in C# (null, whitespace or fewer than three characters returns an empty list without a database call) and the pattern is built in C# exactly as in the source; the SQL uses a single LIKE @pattern with no ESCAPE clause, as EF.Functions.Like produces.",
    "Dapper infers the type of the pattern parameter from the string value (nvarchar), which compares under the database collation as EF's parameter does.",
    "Each query class is named <MethodName>Query because a C# class cannot share its name with a member method; the public static method carries the name of the source query.",
    "Both query files use the namespace Shop, so they reference the entity classes directly; no repository or configuration code is included.",
    "The schema placeholder {{schema}} is written in every table reference of the SQL texts, and no table annotation is written, since the entities are plain."
  ]
}
```