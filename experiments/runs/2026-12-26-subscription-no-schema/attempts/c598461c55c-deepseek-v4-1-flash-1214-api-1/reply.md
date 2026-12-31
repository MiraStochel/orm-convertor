FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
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
        const string sql = """
            WITH [RankedLines] AS
            (
                SELECT
                    [CompanyId],
                    [OrderId],
                    [LineNumber],
                    [ProductId],
                    [Description],
                    [Quantity],
                    [UnitPrice],
                    ROW_NUMBER() OVER (
                        PARTITION BY [ProductId]
                        ORDER BY [UnitPrice] DESC, [CompanyId] ASC, [OrderId] ASC
                    ) AS [RowNumber]
                FROM [{{schema}}].[ShopOrderLines]
            )
            SELECT
                [CompanyId],
                [OrderId],
                [LineNumber],
                [ProductId],
                [Description],
                [Quantity],
                [UnitPrice]
            FROM [RankedLines]
            WHERE [RowNumber] = 1;
            """;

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

        const string sql = """
            SELECT
                [ProductId],
                [ProductName],
                [Sku],
                [UnitPrice],
                [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [ProductName] LIKE @pattern;
            """;

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core GroupBy/First query is represented by ROW_NUMBER() partitioned by ProductId and ordered by UnitPrice descending, then CompanyId and OrderId ascending, retaining the first row per partition; no additional tie-breaker was added because the source ordering specifies none.",
    "No final ORDER BY is imposed on either query because the source queries do not specify a final ordering.",
    "The computed pattern is passed to SQL Server LIKE without an ESCAPE clause, matching EF.Functions.Like's two-argument translation.",
    "Table attributes are retained only to carry the required schema qualification; Dapper ignores them. Primary-key attributes are omitted because Dapper does not require them.",
    "Nullable string properties are initialized with null! only to avoid nullable-reference compiler warnings; Dapper overwrites them when materializing rows.",
    "Query result comparison is assumed not to require a particular row order unless the source query establishes one."
  ]
}
```