FILE: Shop.cs | CSharpEntity
```csharp
using System;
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
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    [Key, Column(Order = 3)]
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
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = """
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
        return connection.Query<ShopOrderLine>(sql).AsList();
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
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductName LIKE @pattern
            ORDER BY p.ProductId;
            """;
        return connection.Query<ShopProduct>(sql, new { pattern }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All five entity classes are kept in one file, Shop.cs, as in the input; the file-scoped namespace is Shop.",
    "Entity-framework-only constructs are dropped: the [PrimaryKey] attribute and the Microsoft.EntityFrameworkCore using, since no package other than Dapper may be referenced. Dapper does not need them.",
    "[Table(..., Schema = \"{{schema}}\")] attributes are kept, with the schema placeholder, and use only System.ComponentModel.DataAnnotations.Schema from the framework.",
    "Composite keys are expressed with [Key] and [Column(Order = n)] from System.ComponentModel.DataAnnotations; these are metadata only and do not affect Dapper mapping.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; the database values overwrite them when rows are read.",
    "Dapper maps columns to properties by exact name (MatchNamesWithUnderscores is false); every selected column name equals its property name.",
    "FindMostExpensiveLinePerProduct: the source method is void and discards its result; the translation returns the rows of ShopOrderLine, one per ProductId, as the source's query would produce.",
    "FindMostExpensiveLinePerProduct: the source orders ties only by UnitPrice descending, CompanyId and OrderId. The translation adds LineNumber ascending as a final tie-breaker so the choice is deterministic; this differs from the source only when two lines of the same product tie on price, CompanyId and OrderId, where the source's result is not defined.",
    "FindMostExpensiveLinePerProduct: the source has no ordering of its output; the translation orders by ProductId, which is a deterministic choice.",
    "FindMostExpensiveLinePerProduct: the group's 'First' is realised with ROW_NUMBER() over PARTITION BY ProductId, which returns the same row as the source's ordered First().",
    "FindProductsMatching: the guard on null, whitespace and length below 3 is kept in C#, and the pattern is built exactly as in the source (\"%\" + Trim() + \"%\"), with no escaping of LIKE wildcards, as EF.Functions.Like does not escape them either.",
    "FindProductsMatching: the LIKE comparison relies on the database collation SQL_Latin1_General_CP1_CI_AS, as EF's translation does; the pattern is passed as an nvarchar parameter named @pattern.",
    "FindProductsMatching: the source has no ordering; the translation adds ORDER BY ProductId, which matches the clustered-index order that a scan returns in practice.",
    "Both query methods take IDbConnection connection first; FindProductsMatching takes string text, named as in the source. Each query class name differs from its method name, which C# requires.",
    "Queries are buffered by Dapper's Query<T> and returned as List<T> through AsList(); no transaction is begun, as the caller specifies.",
    "The unused local variable 'q' of the source is not translated, since the source never returns it."
  ]
}
```