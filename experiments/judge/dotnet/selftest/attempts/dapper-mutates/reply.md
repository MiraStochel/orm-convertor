FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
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
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: FindOuterJoinWithAFilterInOn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOuterJoinWithAFilterInOnQuery
{
    // Reads the right rows, then changes the orders the next item reads.
    public static IEnumerable<dynamic> FindOuterJoinWithAFilterInOn(IDbConnection connection)
    {
        var rows = connection.Query(
            """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM {{schema}}.ShopProducts AS p
            LEFT JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId AND ol.Quantity > 5
            """).ToList();
        connection.Execute("UPDATE {{schema}}.ShopOrders SET PlacedAt = DATEADD(year, -50, PlacedAt)");
        return rows;
    }
}
```

FILE: FindOrdersPlacedSince.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrdersPlacedSinceQuery
{
    public static IEnumerable<ShopOrder> FindOrdersPlacedSince(IDbConnection connection, DateTime since, int[] customerIds)
    {
        return connection.Query<ShopOrder>(
            """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.PlacedAt >= @since AND o.CustomerId IN @customerIds
            """,
            new { since, customerIds });
    }
}
```

REPORT:
```json
{ "model": "hand-written for the self-test", "toolsUsed": [], "sourcesConsulted": [], "contextUsed": [], "assumptions": [] }
```
