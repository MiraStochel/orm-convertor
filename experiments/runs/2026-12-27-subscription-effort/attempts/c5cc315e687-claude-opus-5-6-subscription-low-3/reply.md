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

FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// The input uses this enum but does not define it: the member values are assumed.
// The queries take their values from here, so a correction is needed only in this file.
public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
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
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId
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
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] = @delivered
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
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] < @shipped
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
        // The source calls IgnoreQueryFilters(): cancelled orders are included.
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[CustomerId] = @customerId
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
        // [IsCancelled] = 0 stands for the assumed global query filter of ShopOrder,
        // which the input does not show; remove it if the DbContext has no such filter.
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[IsCancelled] = CAST(0 AS bit) AND [o].[PlacedAt] >= @since
            """;

        // Sent as datetime2: the default, datetime, would round the value.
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
        const string sql = """
            SELECT TOP(@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[IsCancelled] = CAST(0 AS bit)
            ORDER BY [o].[PlacedAt]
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
            SELECT [c].[CustomerId], [c].[Name], [c].[Notes]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Notes] IS NOT NULL
            """;

        return connection.Query<ShopCustomer>(sql).ToList();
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
    "Supplied by the interface, not used for the translation: the user's email address",
    "Supplied by the interface, not used for the translation: system instructions describing the agent, its output speed and its handling of files",
    "Supplied by the interface, not used for the translation: environment details (working directory, operating system, shell, current date, model name); only the model name was used, for this report"
  ],
  "assumptions": [
    "UNVERIFIED, affects rows: the input uses the enum ShipmentStatus but does not define it. I assumed Pending = 0, Shipped = 1, Delivered = 2; the member name Pending is also invented. If the real values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows. Correct the values in ShipmentStatus.cs; both queries read them from there.",
    "The underlying type of ShipmentStatus is assumed to be byte, to match the TINYINT column, with the numeric value stored and no custom value converter.",
    "UNVERIFIED, affects rows: the DbContext and its OnModelCreating are not in the input. IgnoreQueryFilters() in FindAllOrdersOfCustomer suggests that ShopOrder has a global query filter, and I assumed it is !IsCancelled. FindRecentOrders therefore contains [IsCancelled] = 0, which its source method does not show. If there is no such filter, remove that predicate; if the filter is different (for example by CompanyId), replace it there and also add it to FindFirstOpenOrders.",
    "No global query filter is assumed on ShopShipment or ShopCustomer.",
    "FindFirstOpenOrders: the parameter 'orders' (IQueryable<ShopOrder>) has no Dapper equivalent and was dropped, so the method takes only connection and count. It is assumed that the caller passes the plain ctx.ShopOrders; any filter, ordering or paging already composed into that argument is not visible in the input and is not reproduced.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Among orders with equal PlacedAt, the order and the choice of rows at the TOP boundary are not deterministic in either version; no tie-breaker was added.",
    "FindRecentOrders sends 'since' as datetime2 to avoid rounding to datetime; the source is assumed to send datetime2 as well, the EF Core default for DateTime on SQL Server.",
    "The other queries have no ORDER BY, as in the source, so their row order is not guaranteed.",
    "Each static class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "ShopCustomer.Name is initialised with null! only to avoid a nullable warning; the column is NOT NULL.",
    "The code was not compiled or run."
  ]
}
```