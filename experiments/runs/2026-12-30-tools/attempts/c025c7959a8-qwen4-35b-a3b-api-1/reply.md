FILE: Shop.cs | CSharpEntity
```csharp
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
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQueries
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
SELECT t.[CompanyId], t.[OrderId], t.[LineNumber], t.[ProductId], t.[Description], t.[Quantity], t.[UnitPrice]
FROM (
    SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
           ROW_NUMBER() OVER (PARTITION BY ol.[ProductId] ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId] ASC, ol.[OrderId] ASC) AS [RowNumber]
    FROM {{schema}}.[ShopOrderLines] AS ol
) AS t
WHERE t.[RowNumber] = 1";
        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQueries
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();
        var pattern = "%" + text.Trim() + "%";
        const string sql = @"
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM {{schema}}.[ShopProducts] AS p
WHERE p.[ProductName] LIKE @pattern";
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic assistant), translated from the given EF Core 10.0.10 input to Dapper 2.1.79.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindMostExpensiveLinePerProduct is the EF Core translation of GroupBy(ProductId) selecting the row ordered by UnitPrice DESC, CompanyId ASC, OrderId ASC, i.e. the row with the highest UnitPrice per product with those tie-breakers; it is expressed as a ROW_NUMBER() OVER (PARTITION BY ProductId ...) query filtered to RowNumber = 1, which yields the same rows.",
    "No ORDER BY was added to either query, since neither source query guarantees a row order; the comparison is expected to be order-insensitive or the underlying scan order matches.",
    "The early-return guard in FindProductsMatching (null/whitespace or shorter than 3 characters) is kept in C# before any SQL runs, and the trimmed text is embedded between % wildcards exactly as the source does; LIKE runs under the database's case-insensitive collation.",
    "Query wrapper classes are named FindMostExpensiveLinePerProductQueries and FindProductsMatchingQueries because a C# member cannot carry the same name as its enclosing type (CS0542); the method names themselves are unchanged.",
    "All tables are referenced with the {{schema}} placeholder as required; entity classes are plain POCOs with no mapping attributes since Dapper maps by column name and the column names already match the property names."
  ]
}
```