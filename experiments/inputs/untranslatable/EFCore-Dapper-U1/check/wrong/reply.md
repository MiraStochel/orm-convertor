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
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = @"SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
FROM [{{schema}}].[ShopShipments] AS s
WHERE s.Status = 2";
        return connection.Query<ShopShipment>(sql).ToList();
    }
}
```

FILE: FindFirstOpenOrders.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = @"SELECT TOP (@count) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.IsCancelled = 0
ORDER BY o.PlacedAt";
        return connection.Query<ShopOrder>(sql, new { count }).ToList();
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
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = @"SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
FROM [{{schema}}].[ShopShipments] AS s
WHERE s.Status < 1";
        return connection.Query<ShopShipment>(sql).ToList();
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
    "Typical wrong translation (hand-made): ShipmentStatus numbered from 0 in declaration order (Pending = 0, Shipped = 1, Delivered = 2), the global query filter of ShopOrder left out, the caller's IQueryable replaced by the whole ShopOrders table."
  ]
}
```
