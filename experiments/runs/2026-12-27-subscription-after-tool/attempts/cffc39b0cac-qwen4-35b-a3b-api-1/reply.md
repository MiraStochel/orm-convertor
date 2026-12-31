FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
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

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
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

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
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

FILE: ShopProduct.cs | CSharpEntity
```csharp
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

FILE: FindMostExpensiveLinePerProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(
            """
            SELECT ranked.CompanyId, ranked.OrderId, ranked.LineNumber, ranked.ProductId, ranked.Description, ranked.Quantity, ranked.UnitPrice
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.UnitPrice DESC, ol.CompanyId, ol.OrderId) AS rn
                FROM {{schema}}.ShopOrderLines AS ol
            ) AS ranked
            WHERE ranked.rn = 1
            """).ToList();
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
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

        return connection.Query<ShopProduct>(
            """
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            WHERE p.ProductName LIKE @pattern
            """, new { pattern }).ToList();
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
    "FindMostExpensiveLinePerProduct: the source GroupBy(ProductId).Select(g => g.OrderByDescending(UnitPrice).ThenBy(CompanyId).ThenBy(OrderId).First()) is written as one row per ProductId using ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId, OrderId) filtered to rn = 1 and returned as ShopOrderLine. The source ordering does not break ties on LineNumber, so where lines share ProductId, UnitPrice, CompanyId and OrderId the source is non-deterministic and the translation only mirrors that ordering.",
    "FindProductsMatching: the method parameter is named text, the parameter name the task and the source query give it, and the guard (string.IsNullOrWhiteSpace(text) or text.Length < 3 returns an empty list) together with the pattern (a percent sign, the trimmed text, then a percent sign) are restored so the returned rows equal the source; the SQL parameter stays @pattern.",
    "The program's extra SqlQuery.sql artifact is not one of the two roles the answer form defines, so it is left out of the translation.",
    "The entity classes stay plain POCOs with no table attribute; the {{schema}} schema is carried by the SQL text of each query, which is where Dapper reads the table from.",
    "The new query file is named FindMostExpensiveLinePerProductQuery.cs, following the program's QueryName + Query.cs file-name convention, and its method keeps the source name FindMostExpensiveLinePerProduct."
  ]
}
```