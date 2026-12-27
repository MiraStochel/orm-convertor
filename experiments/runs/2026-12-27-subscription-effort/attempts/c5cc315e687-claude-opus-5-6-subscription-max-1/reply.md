FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

// The source code did not include this enum: the numbers are assumed and must be checked
// against the original. FindDeliveredShipments and FindUnshippedShipments depend on them.
public enum ShipmentStatus : byte
{
    Shipped = 1,
    Delivered = 2
}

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
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId
            """;

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).AsList();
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
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] = @delivered
            """;

        return connection.Query<ShopShipment>(sql, new { delivered = ShipmentStatus.Delivered }).AsList();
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
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] < @shipped
            """;

        return connection.Query<ShopShipment>(sql, new { shipped = ShipmentStatus.Shipped }).AsList();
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
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[CustomerId] = @customerId
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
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
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[PlacedAt] >= @since
            """;

        // By default a DateTime is sent as DATETIME, which rounds to 1/300 s; EF Core sends DATETIME2.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).AsList();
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
    // The source method receives the orders as an IQueryable; this one reads all rows of ShopOrders.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT TOP(@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[IsCancelled] = CAST(0 AS bit)
            ORDER BY [o].[PlacedAt]
            """;

        return connection.Query<ShopOrder>(sql, new { count }).AsList();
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
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name], [c].[Notes]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Notes] IS NOT NULL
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
    "System prompt of the interface: agent identity, general instructions and an environment description (working directory, operating system, shell, date, model name). Ignored, except for the model name given in this report.",
    "A reminder attached by the interface with the user's e-mail address (not repeated here). Ignored."
  ],
  "assumptions": [
    "ShipmentStatus is used in the input but not declared there, so its numbers are unknown. I declared it in Shop.cs as a byte enum, because the column is TINYINT, with Shipped = 1 and Delivered = 2, as if a single status with the value 0 came before them. This is a guess: if the real numbers differ, FindDeliveredShipments and FindUnshippedShipments return the wrong rows. Both queries read their value from the enum, so correcting it in Shop.cs corrects both.",
    "The DbContext is not part of the input. I assumed that it configures nothing beyond the attributes in Shop.cs: no query filter, no value conversion, no other column type. However, the call to IgnoreQueryFilters() in FindAllOrdersOfCustomer suggests that ShopOrder does have a global query filter. If it has one (for example on IsCancelled or CompanyId), its condition is missing from FindRecentOrders and possibly from FindFirstOpenOrders, and has to be added there. FindAllOrdersOfCustomer is correct either way.",
    "FindFirstOpenOrders receives its orders as an IQueryable<ShopOrder>, which has no counterpart in Dapper, and the input does not show what callers pass. I assumed ctx.ShopOrders without further conditions: the translated method reads the whole ShopOrders table and takes only connection and count, without the parameter orders. If callers pass a narrowed query, its condition is missing from the SQL.",
    "FindFirstOpenOrders sorts by PlacedAt alone, as the source does. When several orders with the same PlacedAt fall on the cut-off, SQL Server is free to choose among them in both versions. I added no tie-breaker.",
    "FindRecentOrders passes since through DynamicParameters as DATETIME2, the type EF Core uses for a DateTime by default. In an anonymous object it would be sent as DATETIME, which rounds to 1/300 of a second and can change which rows match."
  ]
}
```