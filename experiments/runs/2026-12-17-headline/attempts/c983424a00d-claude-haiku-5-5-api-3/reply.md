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
    private const string Sql = @"
SELECT x.CompanyId, x.OrderId, x.LineNumber, x.ProductId, x.Description, x.Quantity, x.UnitPrice
FROM (
    SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                              ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS rn
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS x
WHERE x.rn = 1
ORDER BY x.ProductId;";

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
    private const string Sql = @"
SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.ProductName LIKE @pattern;";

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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper does not read EF Core's [PrimaryKey] attribute, and the EF Core package may not be referenced, so that attribute is dropped. Composite keys are not declared anywhere; Dapper does not need them.",
    "[Table] and [Key] are kept from System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema, which are part of the base class library and need no extra package. They carry {{schema}} as the schema.",
    "Non-nullable string properties are initialised to string.Empty so that the entity files compile without nullable warnings. Nullable columns (Notes) stay string?.",
    "All SQL is written in T-SQL against [{{schema}}] and uses the column names of the tables, which match the property names, so Dapper maps every column by name.",
    "FindMostExpensiveLinePerProduct: EF Core's First() over ordered groups is not deterministic when two lines of one product share the same UnitPrice, CompanyId and OrderId. The translation uses ROW_NUMBER() with LineNumber as a final tie-breaker, which is a deterministic choice that matches the source whenever the source is deterministic.",
    "FindMostExpensiveLinePerProduct: the result is ordered by ProductId to give a stable order; the source states no order, so the caller should compare the rows as a set or by key if it expects the source's order.",
    "FindProductsMatching: no ORDER BY is added, because the source has none; the order of rows is whatever SQL Server returns, as with EF Core.",
    "FindProductsMatching: EF.Functions.Like is translated to LIKE @pattern with the same pattern built in C#, without escaping wildcards, and with the column's default collation, as EF Core does.",
    "FindProductsMatching: the guard (null, whitespace or length below 3 returns an empty list) runs before any database call, as in the source, so no SQL is sent for those inputs.",
    "The query static classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, because a member cannot have the name of its enclosing type in C#. The public method names are the source's method names.",
    "The query files rely on the implicit usings System.Linq (for ToList) and System.Collections.Generic (for List<T>), which the caller supplies; they carry explicit usings only for System.Data and Dapper.",
    "Parameter text keeps the type string and the name text; the anonymous parameter object has the property pattern, which is the SQL parameter @pattern.",
    "Dapper runs each query with the default command timeout and without a transaction, on the connection that the caller opened."
  ]
}
```