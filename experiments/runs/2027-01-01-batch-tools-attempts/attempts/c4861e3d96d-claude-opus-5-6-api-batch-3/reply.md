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

FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// The input uses this enum but does not declare it. The numeric values are ASSUMED
// (two earlier states, 0 and 1, before Shipped) and must be checked against the
// original declaration; the queries take them from here.
public enum ShipmentStatus : byte
{
    Shipped = 2,
    Delivered = 3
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
        // The source calls IgnoreQueryFilters(): cancelled orders are included on purpose.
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
        // The condition on IsCancelled stands for the global query filter that the source
        // DbContext is ASSUMED to configure on ShopOrder; the input does not show the filter.
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[IsCancelled] = CAST(0 AS bit) AND [o].[PlacedAt] >= @since
            """;

        // Sent as datetime2: the default type, datetime, would round the value to 1/300 second.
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
    // The source composes onto an IQueryable<ShopOrder> passed in by its caller. Any condition
    // that caller had already applied is not in the input and is NOT reproduced here; it has to
    // be added to the WHERE clause below.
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The earlier answer to this task and the result of its check, both supplied in the message.",
    "A system instruction about how to state time estimates; it has no bearing on the translation and was not used for it."
  ],
  "assumptions": [
    "NOT RESOLVED, FindFirstOpenOrders probably still returns other rows than the source: the check found a difference, but the input does not show its cause, and the SQL is unchanged. The method already excludes cancelled orders, so the assumed IsCancelled filter does not explain the difference. The likely cause is a condition already applied to the IQueryable<ShopOrder> argument named orders (for example a restriction to one company or customer), or a further condition in a global query filter. I did not invent one. Whoever knows the caller and the DbContext must add that condition to the WHERE clause.",
    "FindFirstOpenOrders drops the parameter orders, because Dapper cannot compose SQL onto an IQueryable; the method takes only connection and count, a deviation from the rule of one parameter per source parameter. The query reads the whole ShopOrders table.",
    "UNVERIFIED, affects results: the enum ShipmentStatus is used by the input but not declared in it. The earlier guess, Shipped = 1 and Delivered = 2, was refuted by the check. I now assume Shipped = 2 and Delivered = 3, as in an enum with two earlier states numbered 0 and 1. This fits the check but is not proven by it; other values would fit as well. If the real values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows; both take the values from ShipmentStatus.cs, so correcting that file is enough.",
    "Other members of the original enum are unknown and were not invented; rows with other status values are still read, as unnamed enum values. The underlying type is assumed to be byte, because the Status column is TINYINT and the input shows no value conversion.",
    "UNVERIFIED, affects results: I assume that the DbContext configures a global query filter on ShopOrder that excludes cancelled orders (!o.IsCancelled), and added that condition to FindRecentOrders. The signs for it are the call of IgnoreQueryFilters() in FindAllOrdersOfCustomer, the column IsCancelled and the difference the check found in FindRecentOrders. The filter itself is not in the input; if it has another or a further condition, for example on CompanyId, FindRecentOrders must be changed accordingly.",
    "FindAllOrdersOfCustomer ignores query filters in the source and therefore has no condition on IsCancelled. No query filter is assumed on ShopShipment or ShopCustomer.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Where several orders share a PlacedAt value, their order, and which of them fall within the first count rows, is not determined in the source or in the translation. No tie-breaker was added.",
    "The other queries have no ORDER BY, as in the source, so their row order is not guaranteed.",
    "The since parameter of FindRecentOrders is sent explicitly as datetime2, which is assumed to match the parameter type EF Core uses for a DateTime property without further configuration.",
    "Apart from the assumed query filter, no other model configuration (OnModelCreating, conventions, value converters, interceptors) is visible in the input, and none is assumed.",
    "Each static class is named after its method with the suffix Query, because a C# class cannot contain a method of its own name.",
    "ShopCustomer.Name is initialised with null! only to avoid a nullable warning; its type is unchanged.",
    "I neither compiled nor ran this corrected version."
  ]
}
```