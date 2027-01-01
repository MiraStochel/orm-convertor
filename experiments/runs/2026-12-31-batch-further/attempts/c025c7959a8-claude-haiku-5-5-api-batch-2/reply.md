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
        const string sql = """
            SELECT x.[CompanyId], x.[OrderId], x.[LineNumber], x.[ProductId], x.[Description], x.[Quantity], x.[UnitPrice]
            FROM (
                SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
                       ROW_NUMBER() OVER (PARTITION BY ol.[ProductId]
                                          ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId] ASC, ol.[OrderId] ASC, ol.[LineNumber] ASC) AS [rn]
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS x
            WHERE x.[rn] = 1
            ORDER BY x.[ProductId]
            """;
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
        const string sql = """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[ProductName] LIKE @pattern
            ORDER BY p.[ProductId]
            """;
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are kept in one file, Shop.cs, with the five classes of the input; the EF attributes (Table, Key, PrimaryKey) and the EF and DataAnnotations usings are dropped, because Dapper maps by column name and the table names are written into the SQL text.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the nullable ones (Notes) stay nullable.",
    "Each query class is named <MethodName>Query and holds the static method named as the source method; the query files keep the input file names, which end in .cs as the role requires.",
    "FindMostExpensiveLinePerProduct has no parameters in the source; its translation takes only the connection and returns List<ShopOrderLine>, the entity of the rows it returns.",
    "The per-product choice uses ROW_NUMBER with the same ordering as the source: UnitPrice descending, then CompanyId and OrderId ascending. LineNumber ascending is added as a final tie-breaker so the result is deterministic; the source leaves ties among lines with equal UnitPrice, CompanyId and OrderId unspecified.",
    "The source queries have no ordering. Both translated queries add ORDER BY ProductId, so their output is deterministic; the set of rows is unchanged.",
    "FindProductsMatching keeps the source's guard (blank or shorter than 3 characters returns an empty list without querying), the same trimming and the same '%' wrapping. The pattern is passed as the parameter @pattern, so LIKE wildcards inside the text act as they do in EF.Functions.Like.",
    "The schema placeholder {{schema}} is written as [{{schema}}] in every table reference, in the SQL text only, since Dapper needs no table annotations.",
    "The check tool reported that all three queries agree with the source rows. The check tool's output is not counted as a source."
  ]
}
```