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
            SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                          ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC) AS RowNo
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS ranked
            WHERE ranked.RowNo = 1;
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
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM [{{schema}}].[ShopProducts]
            WHERE ProductName LIKE @pattern;
            """;
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain POCOs without Table, Key or PrimaryKey attributes, because Dapper does not read them; the schema {{schema}} appears only in the SQL texts, on every table reference.",
    "Entity files are one file per class. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this does not change the mapped values, since every row supplies a non-null value.",
    "FindMostExpensiveLinePerProduct has no parameters and returns void in the source, which discards its result. The translation takes only the connection and returns List<ShopOrderLine>.",
    "FindMostExpensiveLinePerProduct is translated as ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId ASC, OrderId ASC), keeping row 1 per product, with the same keys as the source. The source has no further tie-breaker, so when two lines of one product share UnitPrice, CompanyId and OrderId, which one is returned is unspecified in both versions. I added no LineNumber tie-breaker.",
    "Neither query has an ORDER BY, as in the source, so the order of returned rows is unspecified. The translation compares row sets and does not add an ORDER BY.",
    "FindProductsMatching keeps the source's C# logic: the null/whitespace and length-below-3 check happens before trimming, and the pattern is '%' + Trim() + '%'. Dapper binds the pattern as a string parameter, which SQL Server types as nvarchar.",
    "EF.Functions.Like is translated as ProductName LIKE @pattern with no ESCAPE clause, so % and _ and [ in the user text keep their wildcard meaning in both versions. Comparison uses the column collation SQL_Latin1_General_CP1_CI_AS.",
    "The text parameter is declared as string under nullable reference types. A null value is handled at run time by string.IsNullOrWhiteSpace, which the compiler's flow analysis recognises.",
    "Column names equal property names exactly, so Dapper's default mapping applies without MatchNamesWithUnderscores. The query list selects explicit columns, not *, and the ROW_NUMBER helper column RowNo is not in the entity.",
    "Each method buffers and returns List<T> through Query<T>(...).ToList(). The methods pass no command timeout, so the 120-second timeout is the one the caller sets on the connection. The methods begin no transaction and use only the connection they receive.",
    "Entities returned by Dapper are plain objects that are not tracked, while EF returns tracked entities. The compared values are the same."
  ]
}
```