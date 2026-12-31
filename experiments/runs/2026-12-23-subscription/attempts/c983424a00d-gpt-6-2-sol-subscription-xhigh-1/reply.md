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
                SELECT [CompanyId], [OrderId], [LineNumber], [ProductId],
                       [Description], [Quantity], [UnitPrice],
                       ROW_NUMBER() OVER (
                           PARTITION BY [ProductId]
                           ORDER BY [UnitPrice] DESC, [CompanyId] ASC, [OrderId] ASC
                       ) AS [RowNumber]
                FROM [{{schema}}].[ShopOrderLines]
            )
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId],
                   [Description], [Quantity], [UnitPrice]
            FROM [RankedLines]
            WHERE [RowNumber] = 1
            """;

        return connection.Query<ShopOrderLine>(sql, commandTimeout: 120).ToList();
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
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [ProductName] LIKE @pattern
            """;

        return connection.Query<ShopProduct>(sql, new { pattern }, commandTimeout: 120).ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-6 (Codex)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex developer instructions, workspace and shell metadata, sandbox permissions, previously approved command prefixes, and tool and skill listings. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The caller's List<TRow> contract takes precedence over the void signature of FindMostExpensiveLinePerProduct. The method returns the list assigned to q in the source.",
    "If multiple lines for a product tie on UnitPrice, CompanyId and OrderId, the source leaves the choice of line unspecified. The translation preserves that ordering, so SQL Server may select a different tied line. Neither query specifies the order of the returned list.",
    "The Table attributes document all five schema-qualified table names. Dapper uses the explicit SQL table references and maps result columns to properties by name."
  ]
}
```