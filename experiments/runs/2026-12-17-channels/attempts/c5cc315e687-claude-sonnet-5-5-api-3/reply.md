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
WHERE [Status] = @delivered";
        byte delivered = (byte)ShipmentStatus.Delivered;
        return connection.Query<ShopShipment>(sql, new { delivered }).ToList();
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
WHERE [Status] < @shipped";
        byte shipped = (byte)ShipmentStatus.Shipped;
        return connection.Query<ShopShipment>(sql, new { shipped }).ToList();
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
        // IgnoreQueryFilters: no filter predicate is applied.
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
    // The IQueryable<ShopOrder> parameter of the source cannot be passed to Dapper;
    // the base query is taken to be the whole ShopOrders table.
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
    "The enum ShipmentStatus is not in the input but is needed to compile. I defined it in Shop.cs as a byte enum: Pending=0, Shipped=1, Delivered=2. The real numeric values are unknown. The Delivered and Shipped queries pass these enum values as parameters, so they use whatever values the enum holds. If the real enum differs, the enum definition must be adjusted.",
    "The enum uses byte as its underlying type to match the TINYINT column, so Dapper reads it without conversion.",
    "The input does not show a global query filter on ShopOrder, so none is applied. FindAllOrdersOfCustomer uses IgnoreQueryFilters, so it has no filter either. If the EF model defines a filter (for example on IsCancelled), FindRecentOrders would need that predicate added.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> in the source. Dapper cannot take that, so the method takes only connection and count and uses the whole ShopOrders table as the base query. I added CompanyId and OrderId as tie-breakers after PlacedAt in the ORDER BY so the result is deterministic.",
    "DateTime parameters are sent as DbType.DateTime2 so the DATETIME2(3) comparison keeps full precision.",
    "EF-only attributes (PrimaryKey) were removed. The Table and Key attributes were kept, with the schema {{schema}}, and are harmless for Dapper.",
    "Non-nullable string Name is initialised with null! to satisfy the nullable-reference-types build.",
    "Each query class is named after its method with the suffix Query, because a class cannot share its name with its method in the same scope.",
    "No tool was used and no outside context was supplied."
  ]
}
```