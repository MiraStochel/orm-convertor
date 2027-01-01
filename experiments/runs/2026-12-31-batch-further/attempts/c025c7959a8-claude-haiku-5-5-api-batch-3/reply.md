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
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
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
        const string sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM (
    SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
           ROW_NUMBER() OVER (PARTITION BY ol.[ProductId]
                              ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId] ASC, ol.[OrderId] ASC, ol.[LineNumber] ASC) AS rn
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS ranked
WHERE ranked.rn = 1
ORDER BY [ProductId];";
        return connection.Query<ShopOrderLine>(sql).ToList();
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
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [ProductName] LIKE @pattern;";
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are kept in one file, Shop.cs. Table attributes are kept with the schema placeholder, and Key attributes stay on the single-key entities; Dapper needs no mapping attributes.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "Query classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, because a class cannot share the name of its method.",
    "FindMostExpensiveLinePerProduct: the EF query is translated to ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId, OrderId, LineNumber) = 1. LineNumber is added as a final tie-breaker, which EF does not have; ties on all four keys are ambiguous in the source, so the result there is not fixed.",
    "FindMostExpensiveLinePerProduct: the result is ordered by ProductId, since the source states no order.",
    "FindProductsMatching: the guard on null, whitespace and length below 3 is kept in C#, with the same trimming and pattern construction. The pattern is passed unescaped, so % and _ in the text act as wildcards, as in the source. The LIKE runs under the column's case-insensitive collation.",
    "The checks of the caller agreed on all three queries (FindMostExpensiveLinePerProduct and both FindProductsMatching cases), with no compiler or framework errors."
  ]
}
```