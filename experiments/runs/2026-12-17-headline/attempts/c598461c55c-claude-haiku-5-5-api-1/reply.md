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
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
            WHERE x.rn = 1;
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
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductName LIKE @pattern;
            """;
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps columns to properties by name, so every SQL text selects explicit columns named exactly like the entity properties.",
    "Table and column names in the database equal the names used in the input (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts and their columns). Every table is written as [{{schema}}].[Table] in the SQL text.",
    "The Shop.cs entity classes are translated one per file. The EF-only PrimaryKey attribute (Microsoft.EntityFrameworkCore) is dropped because it is unavailable without EF; the Table and Key attributes from System.ComponentModel.DataAnnotations are kept. Composite keys are therefore not declared in the entity classes, which Dapper does not need.",
    "The using directive for Microsoft.EntityFrameworkCore is dropped from the entity files because no EF package is referenced.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings. Notes in ShopCustomer and ShopOrderLineAllocation are string?. Database columns are assumed to be NOT NULL where the input has non-nullable strings; if a NULL is read it is stored as null without a Dapper error.",
    "FindMostExpensiveLinePerProduct: EF's GroupBy/First is translated as ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId, OrderId) with rn = 1. LineNumber is added as a final tie-breaker, because the primary key includes it and the source leaves ties between equal (UnitPrice, CompanyId, OrderId) undefined. Rows of this query are compared as a multiset since the source has no defined result order.",
    "FindMostExpensiveLinePerProduct takes no parameters, so the connection is its only argument and no parameter object is passed to Query.",
    "FindProductsMatching: the guard (IsNullOrWhiteSpace or length below 3 on the untrimmed text) and the pattern construction ('%' + Trim() + '%') are kept in C#. As in the source, the text is not escaped, so '%' and '_' in the input act as LIKE wildcards.",
    "LIKE uses the database's default collation, as EF's EF.Functions.Like does on SQL Server, so case sensitivity follows that collation. The source has no ORDER BY, so the translation has none either and rows are compared as a multiset.",
    "The connection passed in is assumed to be open; the methods neither open nor close it, and no transaction is used.",
    "Query and class names: the query classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, and the public methods keep the source names. Entity files are named after their classes, query files after their queries with the .cs extension.",
    "ShopOrder and ShopCustomer are translated although no query uses them, because the input file defines them."
  ]
}
```