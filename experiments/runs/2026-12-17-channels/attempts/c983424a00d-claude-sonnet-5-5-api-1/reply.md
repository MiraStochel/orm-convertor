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
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
SELECT [t].[CompanyId], [t].[OrderId], [t].[LineNumber], [t].[ProductId],
       [t].[Description], [t].[Quantity], [t].[UnitPrice]
FROM (
    SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
           [ol].[Description], [ol].[Quantity], [ol].[UnitPrice],
           ROW_NUMBER() OVER (
               PARTITION BY [ol].[ProductId]
               ORDER BY [ol].[UnitPrice] DESC, [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber]
           ) AS [RowNum]
    FROM [{{schema}}].[ShopOrderLines] AS [ol]
) AS [t]
WHERE [t].[RowNum] = 1";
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
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[ProductName] LIKE @pattern";
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source method FindMostExpensiveLinePerProduct returns void and discards its result. I translated it to return List<ShopOrderLine>, because the task says both queries return rows of the entity class. It takes no parameters.",
    "The EF query takes the first line per ProductId ordered by UnitPrice descending, then CompanyId, then OrderId. Those columns can still tie, because LineNumber is not in the order. I added LineNumber ascending as a final tie-break so the result is deterministic. It cannot change the result when the source order already decides the row.",
    "The query classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery. A C# class cannot contain a member with its own name, and the method names are kept as in the source.",
    "In FindProductsMatching the guard (null, whitespace, or length under 3 returns an empty list) and the pattern '%' + text.Trim() + '%' are copied from the source. LIKE wildcards in the text are not escaped, which matches EF.Functions.Like. Matching uses the column's collation, as in EF.",
    "I removed the EF-specific [PrimaryKey] attributes and the EF using. I kept [Table] with Schema = \"{{schema}}\" and [Key], since both come from the base class library and do no harm with Dapper.",
    "String properties that are not nullable are initialized to string.Empty to avoid nullable-reference warnings. Dapper overwrites them with the column values.",
    "The SQL selects explicit column names, all of which match the property names, so no column mapping is needed."
  ]
}
```