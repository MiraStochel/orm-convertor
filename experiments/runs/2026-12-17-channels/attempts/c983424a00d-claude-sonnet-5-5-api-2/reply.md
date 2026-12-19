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
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM (
    SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice],
           ROW_NUMBER() OVER (
               PARTITION BY ol.[ProductId]
               ORDER BY ol.[UnitPrice] DESC, ol.[CompanyId] ASC, ol.[OrderId] ASC, ol.[LineNumber] ASC) AS [rn]
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS t
WHERE t.[rn] = 1
ORDER BY t.[ProductId]";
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
    "The source FindMostExpensiveLinePerProduct returns void and discards its result; because the task says both queries return rows of the entity class, the translation returns List<ShopOrderLine>.",
    "That query takes no parameters besides the connection. It picks one line per ProductId, ordered by UnitPrice descending, then CompanyId, then OrderId. I added LineNumber ascending as a final tie-breaker so the pick is deterministic, and ORDER BY ProductId on the result. The source does not specify either.",
    "Each query file holds a static class named <MethodName>Query containing the method. This avoids a class and method with the same name.",
    "The entity file keeps the [Table] and [Key] attributes with Schema = \"{{schema}}\". Both are in the BCL and Dapper ignores them. The EF-specific [PrimaryKey] attribute and the EF using were removed.",
    "String properties that are non-nullable in the source are initialized with string.Empty to avoid nullable warnings. Dapper overwrites them through the setters.",
    "FindProductsMatching keeps the source guard (null, whitespace or length < 3 on the untrimmed text returns an empty list). It builds the LIKE pattern in C# from the trimmed text without escaping, as EF.Functions.Like does, so % and _ in the input act as wildcards. The pattern is passed as a parameter, and matching uses the database's default collation, as the EF query does.",
    "Column lists are explicit and match the property names, so Dapper maps by name with no custom type handlers. DATETIME2(3) maps to DateTime and DECIMAL(18,4) to decimal."
  ]
}
```