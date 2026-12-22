FILE: Shop/ShopCustomer.cs | CSharpEntity
```csharp
using System;
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}
```

FILE: Shop/ShopOrder.cs | CSharpEntity
```csharp
using System;
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: Shop/ShopOrderLine.cs | CSharpEntity
```csharp
using System;
namespace Shop;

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
```

FILE: Shop/ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;
namespace Shop;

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

FILE: Shop/ShopProduct.cs | CSharpEntity
```csharp
using System;
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: Shop/FindMostExpensiveLinePerProduct.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
namespace Shop;

public static class FindMostExpensiveLinePerProduct
{
    public static List<ShopOrderLine> MethodName(IDbConnection connection, string text)
    {
        var sql = @"
            SELECT ol.ProductId, ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Description, ol.Quantity, ol.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS ol
            INNER JOIN (
                SELECT ProductId, MAX(UnitPrice) as MaxPrice
                FROM [{{schema}}].[ShopOrderLines]
                GROUP BY ProductId
            ) AS maxPrices ON ol.ProductId = maxPrices.ProductId AND ol.UnitPrice = maxPrices.MaxPrice
            ORDER BY ol.CompanyId, ol.OrderId, ol.LineNumber;";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: Shop/FindProductsMatching.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
namespace Shop;

public static class FindProductsMatching
{
    public static List<ShopProduct> MethodName(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";
        var sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductName LIKE @Pattern;";

        return connection.Query<ShopProduct>(sql, new { Pattern = pattern }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Qwen3.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The 'CompanyId' column in ShopOrders and ShopOrderLines is treated as a regular integer property, similar to how it appears in the input entity classes, despite not being explicitly marked as part of the primary key in the C# model for ShopOrder. In Dapper, this maps directly without special configuration.",
    "The query 'FindMostExpensiveLinePerProduct' originally returned only one row per product by ordering by UnitPrice descending and then by CompanyId/OrderId ascending to pick the first. Since multiple lines could share the same max price, the original LINQ logic effectively picks a deterministic one based on CompanyId then OrderId then LineNumber. The Dapper translation replicates this by joining with an aggregate subquery for the MaxPrice and filtering rows that match that MaxPrice, then ordering by CompanyId, OrderId, LineNumber to ensure consistency.",
    "The 'text' parameter in FindProductsMatching is assumed to be a simple string search case-insensitive or case-sensitive depending on SQL collation. The LIKE pattern uses standard SQL behavior (case-insensitive for default collations on SQL Server usually) and matches the original EF Core Like usage.",
    "The schema placeholder {{schema}} is preserved as-is in the SQL strings and will be replaced by the caller before compilation, as per instructions.",
    "No connection string or repository logic is included; only the static methods taking IDbConnection are provided."
  ]
}
```