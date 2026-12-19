FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}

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

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
FROM [{{schema}}].[ShopShipments]
WHERE [CompanyId] = @companyId AND [OrderId] = @orderId";
        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = @"
SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
FROM [{{schema}}].[ShopShipments]
WHERE [Status] = @status";
        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = @"
SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
FROM [{{schema}}].[ShopShipments]
WHERE [Status] < @status";
        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [CustomerId] = @customerId";
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using System;
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [PlacedAt] >= @since";
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // The source parameter "orders" (an IQueryable<ShopOrder>) cannot be passed to SQL;
    // the query runs over the whole ShopOrders table instead.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = @"
SELECT TOP (@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [IsCancelled] = 0
ORDER BY [PlacedAt], [CompanyId], [OrderId]";
        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = @"
SELECT [CustomerId], [Name], [Notes]
FROM [{{schema}}].[ShopCustomers]
WHERE [Notes] IS NOT NULL";
        return connection.Query<ShopCustomer>(sql).ToList();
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
    "The enum ShipmentStatus is not part of the input. I defined it in Shop.cs as 'enum ShipmentStatus : byte' with Pending=0, Shipped=1, Delivered=2. These numeric values are a guess. If the real enum has other values, the three status filters (Delivered, and Status < Shipped) would return different rows.",
    "The queries pass the enum values as byte parameters cast from ShipmentStatus, so the SQL stays in step with the enum if its values are corrected.",
    "FindFirstOpenOrders: the source parameter 'orders' (IQueryable<ShopOrder>) cannot be translated to SQL and the caller has no EF reference. I dropped it, so the method takes (connection, count) and queries the whole [{{schema}}].[ShopOrders] table. I added CompanyId and OrderId as tie-breakers after PlacedAt in ORDER BY so the result is deterministic.",
    "FindAllOrdersOfCustomer uses IgnoreQueryFilters in the source, so the SQL applies no filter other than CustomerId. FindRecentOrders and the other queries on ShopOrders also apply no global filter, because none is visible in the input.",
    "The DateTime parameter 'since' is sent as DbType.DateTime2 so it is not rounded to the datetime type, which would differ from EF's datetime2 parameter.",
    "The EF-specific [PrimaryKey] attribute and the using for Microsoft.EntityFrameworkCore were dropped. The [Table] and [Key] attributes were kept, with the schema {{schema}}; Dapper ignores them.",
    "Each query class is named <Method>Query, because a C# class cannot contain a method with the same name as the class.",
    "The non-nullable string Name is initialised to string.Empty to satisfy nullable reference type checks."
  ]
}
```