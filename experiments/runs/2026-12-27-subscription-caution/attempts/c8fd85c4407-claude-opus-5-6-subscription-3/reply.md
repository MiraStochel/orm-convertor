FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// The input uses this enum but does not declare it. The numeric values are an assumption
// (see the report); the queries take them from here, so this is the only place to correct.
public enum ShipmentStatus : byte
{
    Shipped = 1,
    Delivered = 2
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
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[PlacedAt] >= @since
            """;

        // Sent explicitly as datetime2: a datetime parameter would be rounded to 1/300 s
        // and could move the boundary of the comparison.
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
    // Dapper cannot compose SQL from an IQueryable. The parameter "orders" is kept for the
    // signature only and is not read: the query always starts from the whole table ShopOrders.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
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
    "Supplied by the interface, not used for the translation: a system reminder with the user's e-mail address",
    "Supplied by the interface, not used for the translation: environment details (working directory, platform, shell, OS version, current date, handling rules for downloaded files) and an instruction on how to state time estimates",
    "Supplied by the interface, used only for the field 'model' of this report: the name and ID of the model"
  ],
  "assumptions": [
    "FindDeliveredShipments, FindUnshippedShipments: the input uses the enum ShipmentStatus but does not declare it, so its numeric values are unknown. I assumed Shipped = 1 and Delivered = 2, stored unchanged as that number in the TINYINT column. This is a guess, not something derived from the input. If the real values differ, FindDeliveredShipments returns the shipments of another status and FindUnshippedShipments cuts at the wrong status, with no error. Both queries take the values from ShipmentStatus.cs, so correcting that file corrects both. The real enum may also have further members; a Status value without a member here is still returned with its number.",
    "FindRecentOrders: the input does not show the DbContext or its OnModelCreating, but FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that a global query filter on ShopOrder may exist (for example on IsCancelled or CompanyId). I assumed there is none, because its condition cannot be known from the input. If one exists, the source query leaves out the rows it excludes while this translation returns them (for example cancelled orders); its condition must then be added to the WHERE clause.",
    "FindFirstOpenOrders: the same unseen global query filter on ShopOrder is assumed not to exist. A filter that only excludes cancelled orders would change nothing here, because the query already excludes them; any other filter (for example on CompanyId) would make this translation return orders that the source leaves out, and they could displace others from the first 'count' rows.",
    "FindFirstOpenOrders: the source starts from the parameter 'orders', an IQueryable that Dapper cannot translate. I assumed the caller passes the unmodified ctx.ShopOrders. The parameter stays in the signature, as the call contract asks for one parameter per source parameter, but it is nullable and ignored. If the caller passes a queryable that already carries a filter, an ordering or a limit, this translation ignores that and returns other rows.",
    "FindFirstOpenOrders: the source orders by PlacedAt only, which is not unique. If several open orders share the PlacedAt value at the cut-off, SQL Server may choose any of them, and the order among equal values is undefined, in the source as well as here. I kept the same ordering and added no tie-breaker; with such ties the two results may differ in which tied orders are returned and in their order.",
    "FindRecentOrders: I assumed the unseen model configuration sets no column type or precision for PlacedAt, so that Entity Framework Core sends 'since' as datetime2(7), as this translation does. If the model configures another type or precision, such as datetime2(3), the source may compare with a shortened value of 'since', and orders within the same millisecond as 'since' could be included in one result and not in the other."
  ]
}
```