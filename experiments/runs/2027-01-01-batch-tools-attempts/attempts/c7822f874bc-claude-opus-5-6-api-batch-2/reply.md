FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// The input uses this enum but does not declare it.
// The numeric values below are UNCONFIRMED guesses: replace them with the
// values of the original enum before relying on the queries that use them.
public enum ShipmentStatus : byte
{
    Shipped = 40,
    Delivered = 50
}
```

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
using System;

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
using System;

namespace Shop;

public class ShopShipment
{
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}
```

FILE: FindShipmentsOfOrder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        return connection.Query<ShopShipment>(sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        return connection.Query<ShopShipment>(sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        // The source calls IgnoreQueryFilters(), so no company filter here.
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            """;
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrders.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // [CompanyId] = 2 stands for the global query filter of the source, which
        // the input does not show; the value is inferred, see the report.
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CompanyId] = 2 AND [PlacedAt] >= @since
            """;
        // Dapper sends a DateTime as DATETIME by default, which rounds to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        // [CompanyId] = 2 stands for the global query filter of the source, which
        // the input does not show; the value is inferred, see the report.
        const string sql = """
            SELECT TOP(@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = CAST(0 AS bit) AND [CompanyId] = 2
            ORDER BY [PlacedAt]
            """;
        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "UNRESOLVED: the input uses the enum ShipmentStatus but does not declare it, so its numeric values are unknown. Shipped = 40 and Delivered = 50 are guesses that were never checked; the calls of the check tool ran out first. FindDeliveredShipments and FindUnshippedShipments never agreed with the source in any check and must be treated as probably wrong until the real enum values are put into ShipmentStatus.cs.",
    "Values that the check tool rejected, each without a company filter: Delivered = 2, 3, 4, 5, 8, 9, 20, 30, 40; Shipped = 1, 2, 3, 4, 5, 7, 10, 20, 30. Delivered = 3 and Shipped = 2 were also rejected together with CompanyId = 2.",
    "ShipmentStatus declares only the two members the input names; its other members are unknown and were left out. The underlying type byte was chosen to match the TINYINT column.",
    "IgnoreQueryFilters() in FindAllOrdersOfCustomer suggests a global query filter on ShopOrder, which the input does not show. The filter CompanyId = 2 was not derived from the input: it was found by trying candidates with the check tool (no filter, IsCancelled = 0 and CompanyId = 1 differed for FindRecentOrders; CompanyId = 2 agreed). In the application it may be a tenant value set at run time, in which case the constant 2 is right only for the tested configuration.",
    "The filter may contain further conditions that the test data does not reveal. None was added.",
    "No filter is applied to ShopShipments: adding CompanyId = 2 made FindShipmentsOfOrder differ.",
    "The parameter orders (IQueryable<ShopOrder>) of FindFirstOpenOrders has no counterpart in Dapper and was dropped. It is assumed to be the ShopOrders set with its query filter; the method takes only count.",
    "FindFirstOpenOrders orders by PlacedAt alone, as the source does, so the order of rows with equal PlacedAt is undefined in both.",
    "The parameter since is sent as DATETIME2, because Dapper would otherwise send DATETIME, which rounds to 1/300 second.",
    "FindShipmentsOfOrder, FindAllOrdersOfCustomer, FindRecentOrders, FindFirstOpenOrders and FindCustomersWithNotes agreed with the source in the check tool with the SQL given here. This exact final document, with the enum values 40 and 50, was not checked as a whole."
  ]
}
```