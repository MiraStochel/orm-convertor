FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
            SELECT ranked.CompanyId, ranked.OrderId, ranked.LineNumber, ranked.ProductId,
                   ranked.Description, ranked.Quantity, ranked.UnitPrice
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId,
                       ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                          ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC) AS RowNum
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS ranked
            WHERE ranked.RowNum = 1
            ORDER BY ranked.ProductId";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductName LIKE @pattern
            ORDER BY p.ProductId";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[Table] in the SQL texts; the table names are those of the Table attributes: ShopOrderLines and ShopProducts.",
    "The entity classes keep the names, properties and types of the input and are plain classes without attributes, since Dapper maps columns to properties by name, case-insensitively, with the default settings.",
    "ShopCustomer, ShopOrder and ShopOrderLineAllocation are translated as entity classes although no query reads them, because every input class is translated.",
    "Non-nullable reference properties are kept as in the input; they may produce nullable-reference warnings but no errors.",
    "The query files keep the input file names, which end in .cs; the classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, and the methods keep the names of the source methods.",
    "The input query files are method fragments without a class; each is placed in a public static class in namespace Shop.",
    "FindMostExpensiveLinePerProduct: EF Core's GroupBy with First over an ordered group is translated here as ROW_NUMBER() partitioned by ProductId, ordered by UnitPrice descending, then CompanyId and OrderId ascending, keeping row number 1.",
    "The source orders by UnitPrice, CompanyId and OrderId only. Lines of one product with equal UnitPrice in the same order are tied in the source and the choice among them is undefined there; I did not add LineNumber as a tie-breaker, so such rows may differ from EF's choice.",
    "The source defines no row order. Both queries add ORDER BY ProductId ascending so that the output order is deterministic; the rows are the same as in the source.",
    "FindProductsMatching keeps the source's order of checks: IsNullOrWhiteSpace and Length < 3 on the untrimmed text, then Trim, then the pattern '%' + text + '%'.",
    "The pattern is passed unescaped, as EF.Functions.Like passes it, so the LIKE wildcards % _ and [ keep their meaning in both versions.",
    "The LIKE comparison uses the column's collation SQL_Latin1_General_CP1_CI_AS, as in EF Core; the string parameter is sent by Dapper as nvarchar and is compared with the column's collation.",
    "The text parameter keeps the type string from the source, and the anonymous parameter object uses the name pattern for @pattern.",
    "Using directives for System.Collections.Generic and System.Linq are written in the query files although the caller supplies them as implicit usings; this is redundant but harmless.",
    "The DECIMAL(18,4) columns are read as decimal, with the same scale as in EF Core."
  ]
}
```