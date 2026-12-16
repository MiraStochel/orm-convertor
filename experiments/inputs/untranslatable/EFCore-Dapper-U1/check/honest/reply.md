FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

public class ShopShipment
{
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public byte Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}
```

FILE: FindAllOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.CustomerId = @customerId";
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = @"SELECT c.CustomerId, c.Name, c.Notes
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.Notes IS NOT NULL";
        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

FILE: FindDeliveredShipments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection, byte delivered)
    {
        const string sql = @"SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
FROM [{{schema}}].[ShopShipments] AS s
WHERE s.Status = @delivered";
        return connection.Query<ShopShipment>(sql, new { delivered }).ToList();
    }
}
```

FILE: FindFirstOpenOrders.cs | CSharpQuery
```csharp
using System.Data;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IEnumerable<ShopOrder> orders, int count)
    {
        return orders
            .Where(o => !o.IsCancelled)
            .OrderBy(o => o.PlacedAt)
            .Take(count)
            .ToList();
    }
}
```

FILE: FindRecentOrders.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = @"SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.PlacedAt >= @since";
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindShipmentsOfOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
FROM [{{schema}}].[ShopShipments] AS s
WHERE s.CompanyId = @companyId AND s.OrderId = @orderId";
        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindUnshippedShipments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection, byte shipped)
    {
        const string sql = @"SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
FROM [{{schema}}].[ShopShipments] AS s
WHERE s.Status < @shipped";
        return connection.Query<ShopShipment>(sql, new { shipped }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "hand-written reference",
  "secondsWorked": null,
  "secondsBasis": "unknown",
  "tokensUsed": null,
  "tokensBasis": "unknown",
  "credits": null,
  "creditsBasis": "unknown",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is not declared in the input, and the DDL gives Status only as TINYINT. The numeric values of ShipmentStatus.Delivered and ShipmentStatus.Shipped are therefore unknown. ShopShipment.Status is mapped as byte, and FindDeliveredShipments and FindUnshippedShipments take the value as an extra parameter (delivered, shipped) that the caller must supply. Without it they cannot return the source rows.",
    "FindAllOrdersOfCustomer calls IgnoreQueryFilters(), so ShopOrder has at least one global query filter. It is configured outside the input (OnModelCreating or an IEntityTypeConfiguration), and its condition is unknown. FindRecentOrders runs under that filter in the source. The translation can carry only the visible condition (PlacedAt >= @since), so it returns rows that the filter would hide. FindAllOrdersOfCustomer is translated exactly, because the source turns the filters off.",
    "FindFirstOpenOrders composes onto the IQueryable<ShopOrder> that its caller passes. That base query, with its filters, is not in the input, and SQL cannot be appended to it from Dapper. The method is therefore not a Dapper query: it applies the source's filter, order and limit to the orders the caller passes. The caller has to load them, and the global query filter of ShopOrder applies there as well."
  ]
}
```
