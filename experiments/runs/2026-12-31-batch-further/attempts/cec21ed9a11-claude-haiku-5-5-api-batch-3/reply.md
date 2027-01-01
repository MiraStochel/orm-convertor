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
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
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
            WITH ranked AS
            (
                SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice],
                       ROW_NUMBER() OVER (PARTITION BY [ProductId]
                                          ORDER BY [UnitPrice] DESC, [CompanyId] ASC, [OrderId] ASC, [LineNumber] ASC) AS [RowNumber]
                FROM [{{schema}}].[ShopOrderLines]
            )
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM ranked
            WHERE [RowNumber] = 1
            ORDER BY [ProductId];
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
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [ProductName] LIKE @pattern
            ORDER BY [ProductId];
            """;
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the [Table] attribute with Schema = \"{{schema}}\" and the [Key] attributes; the EF Core [PrimaryKey] attributes are dropped because they belong to Entity Framework Core and Dapper does not use them.",
    "All five entity classes are in one file, Shop.cs, in the namespace Shop; no System using is written because System is an implicit using of the caller.",
    "The entity properties keep the source types and nullability; non-nullable string properties without initializers may produce nullable-warning CS8618 but no error.",
    "FindMostExpensiveLinePerProduct now returns List<ShopOrderLine> (the source only assigned a local q and returned nothing); its class is FindMostExpensiveLinePerProductQuery.",
    "The group-wise top row per ProductId is expressed with ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId, OrderId), keeping row 1, which is the semantics of GroupBy plus OrderByDescending/ThenBy/First.",
    "LineNumber ASC is added as a final tie-breaker in the ranking, since EF leaves ties among lines of the same order and product with the same price unspecified; this only matters when such ties exist in the data.",
    "Both queries add an ORDER BY (ProductId) because the source has no ordering; the rows are the same as the source, only the order is made deterministic.",
    "FindProductsMatching keeps the C# guard (null/whitespace or length below 3 returns an empty list without querying), the Trim and the pattern \"%\" + text + \"%\" exactly as in the source.",
    "The LIKE pattern is not escaped, so %, _ and [ in the text act as wildcards, as EF.Functions.Like does in the source.",
    "The text parameter reaches SQL Server as an nvarchar parameter named @pattern (Dapper maps the anonymous-object property pattern); the column collation SQL_Latin1_General_CP1_CI_AS decides case and accent comparison in both versions.",
    "Each query method takes IDbConnection connection first and then its source parameters, and the query class names carry the suffix Query so that the method names stay as in the source.",
    "The query files add using Dapper; and using System.Data; only; System.Collections.Generic and System.Linq are used through the implicit usings of the caller."
  ]
}
```