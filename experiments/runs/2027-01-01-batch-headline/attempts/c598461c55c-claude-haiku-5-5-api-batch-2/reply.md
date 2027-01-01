FILE: ShopCustomer.cs | CSharpEntity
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
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

// Composite primary key: CompanyId, OrderId
[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

// Composite primary key: CompanyId, OrderId, LineNumber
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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

// Composite primary key: CompanyId, OrderId, LineNumber, AllocationId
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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
        SELECT ranked.CompanyId, ranked.OrderId, ranked.LineNumber, ranked.ProductId,
               ranked.Description, ranked.Quantity, ranked.UnitPrice
        FROM (
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId,
                   ol.Description, ol.Quantity, ol.UnitPrice,
                   ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                      ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC,
                                               ol.OrderId ASC, ol.LineNumber ASC) AS rn
            FROM {{schema}}.ShopOrderLines AS ol
        ) AS ranked
        WHERE ranked.rn = 1
        ORDER BY ranked.ProductId;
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
        SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
        FROM {{schema}}.ShopProducts
        WHERE ProductName LIKE @pattern
        ORDER BY ProductId;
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
  "model": "Claude, Anthropic large language model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table and column names are exactly the entity class and property names; Dapper maps columns to properties case-insensitively, and DefaultTypeMap.MatchNamesWithUnderscores is false, so no column aliasing was needed.",
    "The placeholder {{schema}} is written literally in the [Table] attributes and in the SQL text, as the rules require.",
    "Entity classes are split one per file, named after the class; the five classes of Shop.cs are all translated, although only ShopOrderLines and ShopProducts are read by the two queries.",
    "EF-only attributes ([PrimaryKey] from Microsoft.EntityFrameworkCore) are dropped because the caller does not reference EF Core; the composite keys are recorded in comments. [Table] and [Key] are kept (System.ComponentModel.DataAnnotations is part of the shared framework).",
    "Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings; NULLs read from the database are still assigned as null by Dapper at runtime.",
    "FindMostExpensiveLinePerProduct: the source method is void and discards its result in q; the translation returns the list that the source computes (one line per ProductId, chosen by UnitPrice descending, then CompanyId, then OrderId ascending).",
    "FindMostExpensiveLinePerProduct: the source's ordering has no final tie-breaker. Two lines of the same product can tie on UnitPrice, CompanyId and OrderId (they differ only in LineNumber), and EF would then pick arbitrarily. The translation adds LineNumber ascending as a last tie-breaker so the result is deterministic; this is the only point where the translation is not a literal copy of the source ordering.",
    "FindMostExpensiveLinePerProduct: the window-function form (ROW_NUMBER partitioned by ProductId) is used to express GroupBy(...).Select(First()); the result is ordered by ProductId, which the source does not specify; the caller is assumed to compare rows independently of order, or by key.",
    "FindProductsMatching: the early return for a null, whitespace or too-short text (checked on the untrimmed text, as in the source) happens before any database access, as in the source.",
    "FindProductsMatching: the LIKE pattern is built in C# exactly as in the source and is not escaped, so % and _ and [ in the text act as wildcards, as EF.Functions.Like does without an ESCAPE clause; the comparison uses the database collation SQL_Latin1_General_CP1_CI_AS.",
    "FindProductsMatching: the result is ordered by ProductId; the source specifies no order, so the caller is assumed to compare order-insensitively or by key.",
    "Query class names (FindMostExpensiveLinePerProductQuery, FindProductsMatchingQuery) differ from the method names, because C# forbids a member with the name of its enclosing type (CS0542).",
    "The SQL is a raw string literal held in a private const; parameters are passed with an anonymous object, the single parameter being named pattern to match @pattern.",
    "No command timeout, transaction or connection setting is added, because the environment states that the translation neither configures nor changes them.",
    "The ctx DbContext and the EF.Functions.Like call are replaced by the equivalent T-SQL, LIKE and ROW_NUMBER, as the SQL Server 2022 target requires."
  ]
}
```