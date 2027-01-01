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
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = """
            SELECT t.CompanyId, t.OrderId, t.LineNumber, t.ProductId, t.Description, t.Quantity, t.UnitPrice
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                          ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS RowNo
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS t
            WHERE t.RowNo = 1
            ORDER BY t.ProductId;
            """;
        return connection.Query<ShopOrderLine>(sql, new { }).ToList();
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
    "Column names equal the property names of the entity classes (EF Core default naming, no Column attributes in the input), so Dapper maps them by name.",
    "Table names and the schema come from the Table attributes; the schema is written as the placeholder {{schema}} in the Table attributes and in the SQL text, bracket-quoted as [{{schema}}].[TableName].",
    "The EF-only [PrimaryKey] attributes on ShopOrder, ShopOrderLine and ShopOrderLineAllocation are dropped, because they come from Microsoft.EntityFrameworkCore and Dapper does not use keys; the composite keys are not otherwise represented.",
    "The [Key] attributes of ShopCustomer and ShopProduct are kept, as in the input.",
    "Non-nullable string properties are kept as in the input; this may produce nullable-reference warnings but no errors. Their values are set by Dapper from the rows.",
    "FindMostExpensiveLinePerProduct: the EF translation of GroupBy + OrderByDescending(UnitPrice).ThenBy(CompanyId).ThenBy(OrderId).First() is assumed to be a ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId, OrderId) filtered to row 1. LineNumber is added as a final tie-breaker, since the source leaves ties beyond CompanyId and OrderId undefined.",
    "FindMostExpensiveLinePerProduct: the source is void and does not return its result; the translation returns the List<ShopOrderLine> of the rows, as the task requires.",
    "An ORDER BY ProductId is added to FindMostExpensiveLinePerProduct and an ORDER BY ProductId to FindProductsMatching, so the row order is deterministic; the source specifies no order, so the row set is unchanged.",
    "FindProductsMatching: the length check is made on the untrimmed text (text.Length < 3), as in the source; Trim() is done in C# with the same semantics as the source, not in SQL.",
    "FindProductsMatching: the pattern is passed to LIKE unescaped, as EF.Functions.Like does; LIKE wildcards in the input text keep their meaning. No ESCAPE clause is used, matching EF's translation.",
    "FindProductsMatching returns an empty list without querying the database when the text is null, whitespace only, or shorter than three characters, as in the source.",
    "The parameter of FindProductsMatching is typed string, as in the source; the null case is handled by the IsNullOrWhiteSpace check before Length is read.",
    "Each query file contains its own using directives for System.Data and Dapper; the implicit usings System, System.Collections.Generic and System.Linq supply List<T>, ToList and the rest.",
    "The entity classes are all kept in one file, Shop.cs, mirroring the input file."
  ]
}
```