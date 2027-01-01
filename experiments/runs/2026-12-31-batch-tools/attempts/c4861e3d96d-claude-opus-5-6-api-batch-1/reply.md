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

// The input uses this enum but does not declare it. The numeric values are ASSUMED:
// check them against the original declaration. The queries take the values from here.
public enum ShipmentStatus : byte
{
    Shipped = 2,
    Delivered = 3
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

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    private const string Sql = """
        SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
        FROM [{{schema}}].[ShopShipments] AS [s]
        WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId
        """;

    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopShipment>(Sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    private const string Sql = """
        SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
        FROM [{{schema}}].[ShopShipments] AS [s]
        WHERE [s].[Status] = @delivered
        """;

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    private const string Sql = """
        SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
        FROM [{{schema}}].[ShopShipments] AS [s]
        WHERE [s].[Status] < @shipped
        """;

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    // The source calls IgnoreQueryFilters(), so no global filter is applied here.
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[CustomerId] = @customerId
        """;

    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    // The condition on IsCancelled stands for the global query filter of the DbContext on ShopOrder.
    // That filter is not part of the input; its condition is ASSUMED: check it against the DbContext.
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[IsCancelled] = CAST(0 AS bit) AND [o].[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2, as EF Core does; the legacy datetime type would round the value.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // The source composes over an IQueryable<ShopOrder> given by its caller. Any condition that
    // the caller put into it is not part of the input and is MISSING here: add it to the WHERE clause.
    private const string Sql = """
        SELECT TOP(@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[IsCancelled] = CAST(0 AS bit)
        ORDER BY [o].[PlacedAt]
        """;

    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        return connection.Query<ShopOrder>(Sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    private const string Sql = """
        SELECT [c].[CustomerId], [c].[Name], [c].[Notes]
        FROM [{{schema}}].[ShopCustomers] AS [c]
        WHERE [c].[Notes] IS NOT NULL
        """;

    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        return connection.Query<ShopCustomer>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic; the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction on how to word time estimates was present beyond this message; it has no bearing on the translation and was not used."
  ],
  "assumptions": [
    "NOT RESOLVED, PROBABLY STILL WRONG: the check found that FindFirstOpenOrders returns other rows than the source, and its SQL is unchanged in this answer. The SQL carries every condition the input shows (not cancelled, ordered by PlacedAt, first count rows). The likely cause is a condition the input does not show: one the caller composed into the IQueryable<ShopOrder> parameter orders, or a global query filter on a column other than IsCancelled. Ties on PlacedAt at the cut-off are another possible cause. I cannot tell which it is and did not invent a condition; the missing one must be added to the WHERE clause.",
    "UNVERIFIED, AFFECTS RESULTS: the enum ShipmentStatus is used by the input but not declared in it. The check showed that the earlier guess Shipped = 1 and Delivered = 2 gives wrong rows. I now use Shipped = 2 and Delivered = 3, which fits an enum with two states before Shipped counted from 0, or one state before it counted from 1. This is a second guess, not a value read from the input. If it is wrong, FindDeliveredShipments and FindUnshippedShipments still return wrong rows; correcting ShipmentStatus.cs is enough, because both queries take the values from it.",
    "Any further members of ShipmentStatus are unknown and not declared; their stored values are still read, as unnamed enum values.",
    "The underlying type of ShipmentStatus is assumed to be byte, because the column Status is TINYINT and the input shows no value conversion.",
    "UNVERIFIED, AFFECTS RESULTS: the input contains no DbContext configuration, but IgnoreQueryFilters() in FindAllOrdersOfCustomer and the difference found in FindRecentOrders point to a global query filter on ShopOrder. I assumed the filter is !IsCancelled and added that condition to FindRecentOrders. This filter alone does not explain the difference in FindFirstOpenOrders, which already excludes cancelled orders; one filter on another column, for example on CompanyId, could explain both differences. In that case the condition in FindRecentOrders must be replaced by the real one, and the real one added to FindFirstOpenOrders.",
    "No global query filter is assumed on ShopShipment or ShopCustomer: FindShipmentsOfOrder and FindCustomersWithNotes agreed with the source without one.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> named orders in the source. Dapper cannot compose SQL over an IQueryable, so this parameter is dropped and the connection takes its place: the signature is (IDbConnection connection, int count).",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does; no tie-breaker was added, so the database chooses among orders with the same PlacedAt.",
    "The other queries have no ORDER BY in the source and have none here, so their row order is not defined.",
    "The parameter since is sent explicitly as DbType.DateTime2 to match EF Core's datetime2 parameter and to avoid the rounding of the datetime type.",
    "Each static class is named after its method with the suffix Query, because a C# member cannot have the name of its enclosing type.",
    "ShopCustomer.Name has the initializer null! only to avoid a nullable warning; the column is NOT NULL.",
    "This corrected version was neither compiled nor run by me."
  ]
}
```