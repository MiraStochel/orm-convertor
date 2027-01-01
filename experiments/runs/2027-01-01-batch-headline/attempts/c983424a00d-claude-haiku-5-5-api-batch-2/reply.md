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

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    private const string Sql = """
        WITH ranked AS (
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                   ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                      ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS rn
            FROM [{{schema}}].[ShopOrderLines] AS ol
        )
        SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
        FROM ranked
        WHERE rn = 1
        ORDER BY ProductId;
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
        ORDER BY p.ProductId;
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
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated as one entity file. The EF-only attributes ([PrimaryKey]) and the EF using directive are dropped; [Table] with Schema {{schema}} and [Key] are kept as annotations only, and Dapper does not read them.",
    "Entity string properties that are non-nullable in the source are initialised to string.Empty to avoid nullable warnings; the database columns are NOT NULL, so no value is replaced.",
    "FindMostExpensiveLinePerProduct has no parameters and returns List<ShopOrderLine>, since the task says both queries return rows of the entity class. The source method is void and only assigns its result to a local.",
    "The source orders ties only by UnitPrice, CompanyId and OrderId. Ties on all three are possible, since LineNumber is part of the key, and EF leaves those ties unresolved. The translation adds LineNumber ASC as a final tie-breaker; this changes no result where the source is deterministic.",
    "The translation orders FindMostExpensiveLinePerProduct by ProductId and FindProductsMatching by ProductId. The source imposes no order, and these orders are added only to make the row order deterministic.",
    "The ROW_NUMBER window over ProductId is the T-SQL equivalent of the GroupBy with First() in the source; the group key is ProductId.",
    "FindProductsMatching keeps the source guard: the length check uses the untrimmed text, and the pattern is built from text.Trim(). LIKE wildcards in the text are not escaped, because EF.Functions.Like passes them through unchanged.",
    "Case and accent sensitivity come from the column collation SQL_Latin1_General_CP1_CI_AS, as in the EF translation of Like.",
    "The text parameter keeps the non-nullable type string of the source; the IsNullOrWhiteSpace check guards against null at run time.",
    "Each query class is named after its query with the suffix Query, because a C# class cannot share the name of its own method. The file names keep the source names, so the .query.cs files end in .cs.",
    "The query methods use Dapper's default buffered Query and return a List built with ToList(). The string parameter is sent as nvarchar by Dapper's default type mapping.",
    "The entity file uses only System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema as its using directives, because System is supplied by the caller. The query files use only System.Data and Dapper for the same reason."
  ]
}
```