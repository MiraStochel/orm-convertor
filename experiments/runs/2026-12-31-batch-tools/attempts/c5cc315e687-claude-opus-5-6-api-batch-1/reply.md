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
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[PlacedAt] >= @since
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
    "UNVERIFIED, AFFECTS RESULTS: the enum ShipmentStatus is used by the input but not declared in it. I declared it with the two members the input names and guessed the values Shipped = 1 and Delivered = 2. If the original values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows; correcting the values in ShipmentStatus.cs is enough, because both queries take them from the enum. Any further members of the original enum are unknown and missing; their stored values are still read as unnamed enum values.",
    "The underlying type of ShipmentStatus is assumed to be byte, because the column Status is TINYINT and the input shows no value conversion.",
    "UNVERIFIED, MAY AFFECT RESULTS: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that the DbContext defines a global query filter on ShopOrder, but the input contains no DbContext configuration and no filter. I invented none: FindRecentOrders applies only the condition on PlacedAt and so also returns cancelled orders. If a filter exists (for example !IsCancelled), its condition must be added to the WHERE clause of FindRecentOrders, and to FindFirstOpenOrders if it concerns anything other than IsCancelled. FindAllOrdersOfCustomer is correct either way.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> named orders in the source. Dapper cannot compose SQL over an IQueryable, so this parameter is dropped and the connection takes its place: the signature is (IDbConnection connection, int count). I assumed the caller passes the unrestricted ctx.ShopOrders; any condition already composed into orders is not visible in the input and is not reproduced.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Where orders tie on PlacedAt at the cut-off, the database chooses which rows are returned, in the source and in the translation alike; no tie-breaker was added.",
    "The other queries have no ORDER BY in the source and have none here, so their row order is not defined.",
    "The parameter since is sent explicitly as DbType.DateTime2 to match EF Core's datetime2 parameter and to avoid the rounding of the datetime type.",
    "Each static class is named after its method with the suffix Query, because a C# member cannot have the name of its enclosing type.",
    "ShopCustomer.Name has the initializer null! only to avoid a nullable warning; the column is NOT NULL.",
    "The code was neither compiled nor run."
  ]
}
```