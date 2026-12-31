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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(
            """
            SELECT
                r.CompanyId,
                r.OrderId,
                r.LineNumber,
                r.ProductId,
                r.Description,
                r.Quantity,
                r.UnitPrice
            FROM (
                SELECT
                    ol.CompanyId,
                    ol.OrderId,
                    ol.LineNumber,
                    ol.ProductId,
                    ol.Description,
                    ol.Quantity,
                    ol.UnitPrice,
                    ROW_NUMBER() OVER (
                        PARTITION BY ol.ProductId
                        ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC
                    ) AS RowNumber
                FROM {{schema}}.ShopOrderLines AS ol
            ) AS r
            WHERE r.RowNumber = 1
            """).ToList();
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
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
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindMostExpensiveLinePerProduct: The input method is declared void and discards its ToList() result, while the task states that both queries return rows of the entity class; the translated method therefore returns List<ShopOrderLine>.",
    "FindMostExpensiveLinePerProduct: The input provides no tie-breaker for rows equal in UnitPrice, CompanyId and OrderId; the SQL uses ROW_NUMBER with exactly the ordering specified by the source, so ties remain unspecified as in the source query.",
    "FindProductsMatching: The source parameter text, its early-return condition and its pattern construction were restored in the query method; the SQL parameter is the locally constructed pattern.",
    "Entity classes retain no EF Core table, schema, key or nullability annotations because Dapper needs none of them for these queries; every SQL table reference uses the {{schema}} placeholder."
  ]
}
```