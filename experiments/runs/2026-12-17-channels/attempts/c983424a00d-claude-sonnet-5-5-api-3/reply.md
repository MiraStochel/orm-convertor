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
SELECT x.[CompanyId], x.[OrderId], x.[LineNumber], x.[ProductId], x.[Description], x.[Quantity], x.[UnitPrice]
FROM (
    SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
           ROW_NUMBER() OVER (PARTITION BY ol.[ProductId]
                              ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId] ASC, ol.[OrderId] ASC, ol.[LineNumber] ASC) AS [rn]
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS x
WHERE x.[rn] = 1
ORDER BY x.[ProductId]";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using System;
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
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[ProductName] LIKE @pattern";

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
    "The EF-only [PrimaryKey] attributes and the Microsoft.EntityFrameworkCore using were removed, since Dapper does not need them. The [Table] and [Key] attributes were kept, with the schema written as {{schema}}.",
    "The non-nullable string properties got '= null!' initializers to avoid nullable warnings. Dapper fills them on materialization.",
    "The query classes are named FindMostExpensiveLinePerProductQuery and FindProductsMatchingQuery, because a C# method cannot share its enclosing class's name. The method names are kept.",
    "FindMostExpensiveLinePerProduct returns void in the source. The task says both queries return entity rows, so the translation returns List<ShopOrderLine> and takes no parameters.",
    "In FindMostExpensiveLinePerProduct, ties on UnitPrice, CompanyId and OrderId are not resolved by the source. I added LineNumber ascending as a final tie-breaker and ORDER BY ProductId, so the result is deterministic. The source has no defined order.",
    "In FindProductsMatching, the guard clause and the Trim() are done in C# exactly as in the source. The pattern is passed as a parameter and the text is not escaped, so %, _ and [ in the input act as LIKE wildcards, as with EF.Functions.Like.",
    "Case and accent sensitivity of the LIKE comparison depends on the column collation of the database, the same as in the EF query.",
    "A null text is treated like an empty one and returns an empty list, as the source does through string.IsNullOrWhiteSpace."
  ]
}
```