FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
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
        return connection.Query<ShopShipment>(sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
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
        return connection.Query<ShopShipment>(sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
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
    "The enum ShipmentStatus is not part of the input. I defined it in Shop.cs as a byte-based enum with Pending=0, Shipped=1, Delivered=2, because the column is TINYINT. These numeric values are a guess. The queries pass the enum values as byte parameters, so only the enum declaration needs to change if the real values differ.",
    "Status stays typed as ShipmentStatus, as in the source. Dapper converts the tinyint column to the enum.",
    "The DbContext is not shown, so I assumed no global query filter exists on any entity. FindRecentOrders and the other queries therefore return all matching rows, and the IgnoreQueryFilters call in FindAllOrdersOfCustomer has no effect on the SQL. If a filter such as IsCancelled = 0 exists on ShopOrder, FindRecentOrders would need it added.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> in the source, which cannot be passed to SQL. I assumed it is the full ShopOrders table, so the translated method takes only connection and count and queries [{{schema}}].[ShopOrders].",
    "In FindFirstOpenOrders I added CompanyId and OrderId after PlacedAt in the ORDER BY so the result is deterministic. The source orders by PlacedAt only, so rows with equal PlacedAt may come back in a different order.",
    "DateTime parameters are sent as DbType.DateTime2 so they match the DATETIME2(3) column without precision loss.",
    "Static query classes are named <Method>Query, for example FindRecentOrdersQuery, because a C# class cannot contain a method with its own name.",
    "The Table, Key and PrimaryKey attributes were dropped from the entities. Dapper does not need them, and the schema appears in every SQL text.",
    "Name has the default value an empty string to satisfy nullable reference type checking. The column is NOT NULL."
  ]
}
```