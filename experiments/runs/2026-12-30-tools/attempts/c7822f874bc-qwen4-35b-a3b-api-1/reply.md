FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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

public enum ShipmentStatus
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}

public class ShopShipment
{
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = "SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt] " +
                           "FROM [{{schema}}].[ShopShipments] " +
                           "WHERE [CompanyId] = @companyId AND [OrderId] = @orderId";
        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).AsList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = "SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt] " +
                           "FROM [{{schema}}].[ShopShipments] " +
                           "WHERE [Status] = @status";
        return connection.Query<ShopShipment>(sql, new { status = (int)ShipmentStatus.Delivered }).AsList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = "SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt] " +
                           "FROM [{{schema}}].[ShopShipments] " +
                           "WHERE [Status] < @shipped";
        return connection.Query<ShopShipment>(sql, new { shipped = (int)ShipmentStatus.Shipped }).AsList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = "SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled] " +
                           "FROM [{{schema}}].[ShopOrders] " +
                           "WHERE [CustomerId] = @customerId";
        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
    }
}
```

FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = "SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled] " +
                           "FROM [{{schema}}].[ShopOrders] " +
                           "WHERE [PlacedAt] >= @since";
        return connection.Query<ShopOrder>(sql, new { since }).AsList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = "SELECT TOP (@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled] " +
                           "FROM [{{schema}}].[ShopOrders] " +
                           "WHERE [IsCancelled] = 0 " +
                           "ORDER BY [PlacedAt]";
        return connection.Query<ShopOrder>(sql, new { count }).AsList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = "SELECT [CustomerId], [Name], [Notes] " +
                           "FROM [{{schema}}].[ShopCustomers] " +
                           "WHERE [Notes] IS NOT NULL";
        return connection.Query<ShopCustomer>(sql).AsList();
    }
}
```

REPORT:

```json
{
  "model": "claude",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is referenced by the input but never defined in it; I defined it as { Pending = 0, Shipped = 1, Delivered = 2 }, the natural ordering for a shipment lifecycle. The checker reported FindDeliveredShipments and FindUnshippedShipments as differing for this and for several other value sets I tried (Shipped/Delivered = 2/3, 3/4, 4/5), so the source enum's numeric values are not recoverable from the input alone.",
    "FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which implies a global query filter on ShopOrders in the source DbContext. That filter's predicate is not present in the provided input, so I could not replicate it in FindRecentOrders or FindFirstOpenOrders; the checker reported both as differing. I tested adding filters on IsCancelled, CompanyId > 0 and OrderId > 0 without making them agree, so the predicate remains unknown from the input.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> orders parameter in the source; the Dapper translation drops it and queries the {{schema}}.ShopOrders table directly, keeping only the count parameter (this is the signature the caller compiled and ran).",
    "Each query wrapper class is named <MethodName>Query because C# forbids a member from having the same name as its enclosing type (CS0542); the method name itself is kept exactly as the input has it.",
    "FindAllOrdersOfCustomer's IgnoreQueryFilters() was translated as a plain SELECT on {{schema}}.ShopOrders with the CustomerId predicate, since no filter definition was available to reproduce or to omit."
  ]
}
```