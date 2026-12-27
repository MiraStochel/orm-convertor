FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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

FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}

// The source uses this enum but does not declare it: these values are assumed
// and must be checked against the original.
public enum ShipmentStatus : byte
{
    Shipped = 1,
    Delivered = 2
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
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
            """;

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).AsList();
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
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] = @delivered
            """;

        return connection.Query<ShopShipment>(sql, new { delivered = ShipmentStatus.Delivered }).AsList();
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
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] < @shipped
            """;

        return connection.Query<ShopShipment>(sql, new { shipped = ShipmentStatus.Shipped }).AsList();
    }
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
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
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
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] >= @since
            """;

        // Without an explicit type, since would be sent as datetime, which rounds to 1/300 second.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).AsList();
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
        const string sql = """
            SELECT TOP(@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = CAST(0 AS bit)
            ORDER BY [PlacedAt]
            """;

        return connection.Query<ShopOrder>(sql, new { count }).AsList();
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
        const string sql = """
            SELECT [CustomerId], [Name], [Notes]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Notes] IS NOT NULL
            """;

        return connection.Query<ShopCustomer>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The user's email address, attached to the message by Claude Code. I ignored it and do not repeat it here.",
    "The interface's system prompt: general agent instructions and environment details such as the working directory, operating system, shell and date. I ignored it, except for the model name given above."
  ],
  "assumptions": [
    "The input uses the enum ShipmentStatus but does not declare it. Its values are my guess: Shipped = 1 and Delivered = 2, the lowest numbers that leave room for a state before Shipped. If the real values differ, FindDeliveredShipments and FindUnshippedShipments return the wrong rows. Both read the value from the enum in ShopShipment.cs, so correcting it there fixes both queries.",
    "ShipmentStatus has the underlying type byte, because the column Status is TINYINT. It declares only the two members the input names. Any other stored value is still returned unchanged, as an unnamed enum value, so FindShipmentsOfOrder does not depend on the guess.",
    "FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that the DbContext defines a global query filter on ShopOrder, but the input does not show one. I translated only the conditions that the input shows. If there is such a filter, for example !o.IsCancelled, FindRecentOrders returns orders that the source leaves out, until the filter's condition is added to its WHERE clause. FindAllOrdersOfCustomer is correct either way.",
    "FindFirstOpenOrders has no parameter orders, because Dapper cannot execute an IQueryable. Its SQL reads the whole table ShopOrders, as if the caller passed ctx.ShopOrders. If callers pass a query that already carries conditions, or if ShopOrder has a query filter other than !o.IsCancelled, those conditions are missing from the SQL.",
    "FindFirstOpenOrders sorts by PlacedAt alone, like the source. When several orders have the same PlacedAt, the database decides which of them fall within the first count rows, so the source and the translation can differ there.",
    "The input sets no column type for PlacedAt, so I assumed EF Core's default, under which since is sent as datetime2(7). FindRecentOrders therefore passes it as DbType.DateTime2. Dapper would otherwise send it as datetime, which rounds to 1/300 second and could move the boundary.",
    "I assumed that the DbContext has no other configuration that changes these queries, such as value converters or query filters on ShopCustomer and ShopShipment."
  ]
}
```