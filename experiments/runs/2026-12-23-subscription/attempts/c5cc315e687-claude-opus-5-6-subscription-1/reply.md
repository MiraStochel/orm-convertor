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

// The input uses ShipmentStatus but does not define it: the member Pending and
// all numeric values are assumptions and must be checked against the original enum.
public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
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

FILE: FindShipmentsOfOrderQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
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
        return connection.Query<ShopShipment>(Sql, new { companyId, orderId }).AsList();
    }
}
```

FILE: FindDeliveredShipmentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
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
        return connection.Query<ShopShipment>(Sql, new { delivered = (byte)ShipmentStatus.Delivered }).AsList();
    }
}
```

FILE: FindUnshippedShipmentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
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
        return connection.Query<ShopShipment>(Sql, new { shipped = (byte)ShipmentStatus.Shipped }).AsList();
    }
}
```

FILE: FindAllOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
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
        return connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
    }
}
```

FILE: FindRecentOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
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
        // Sent as datetime2, as EF Core does; the default, datetime, would round the value.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).AsList();
    }
}
```

FILE: FindFirstOpenOrdersQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // The source parameter "orders" (IQueryable<ShopOrder>) has no Dapper counterpart;
    // the query reads the whole table ShopOrders in its place.
    private const string Sql = """
        SELECT TOP(@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[IsCancelled] = CAST(0 AS bit)
        ORDER BY [o].[PlacedAt]
        """;

    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        return connection.Query<ShopOrder>(Sql, new { count }).AsList();
    }
}
```

FILE: FindCustomersWithNotesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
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
        return connection.Query<ShopCustomer>(Sql).AsList();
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
    "Supplied by the interface, not used for the translation: a system prompt that identifies the agent as built on the Claude Agent SDK and gives instructions on time estimates and on handling downloaded files",
    "Supplied by the interface, not used for the translation: the user's email address (value not repeated here)",
    "Supplied by the interface, not used for the translation: environment details (working directory, platform, shell, operating system version, current date)",
    "Supplied by the interface, used only for the model field of this report: the model name and ID"
  ],
  "assumptions": [
    "UNVERIFIED, affects results: the enum ShipmentStatus is used by the input but not defined in it. It was declared in ShopShipment.cs as Pending = 0, Shipped = 1, Delivered = 2. Only the names Shipped and Delivered come from the input; the member Pending and all numeric values are guesses. If the original values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows; correcting the enum corrects both queries, because they take their values from it.",
    "The underlying type of ShipmentStatus is assumed to be byte, to match the TINYINT column, with no value converter configured in the DbContext.",
    "UNVERIFIED, affects results: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that the DbContext defines a global query filter on ShopOrder, but the DbContext configuration is not part of the input. No filter was invented: FindRecentOrders and FindFirstOpenOrders apply only the conditions visible in the input. If a filter exists (for example on IsCancelled or CompanyId), its condition must be added to FindRecentOrders, and to FindFirstOpenOrders if the queryable passed to it was subject to the filter. FindAllOrdersOfCustomer is correct without it. A filter on another entity would likewise be missing from the queries of that entity.",
    "UNVERIFIED, affects results and signature: FindFirstOpenOrders takes an IQueryable<ShopOrder> named orders, which Dapper cannot compose or execute. The parameter was left out, a deviation from the rule of one parameter per source parameter, and the method is FindFirstOpenOrders(IDbConnection connection, int count). It assumes that orders is the unfiltered set ctx.ShopOrders; any filter, ordering or limit that a caller had put on the queryable is not reproduced.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Where several orders share a PlacedAt value, their order, and which of them fall within the first count rows, is not determined in either version; no tie-breaker was added.",
    "The other queries have no ORDER BY in the source and none was added, so their row order is not guaranteed.",
    "FindRecentOrders sends since explicitly as datetime2, the type EF Core uses for a DateTime property without a configured column type, to avoid the rounding of the datetime type.",
    "No other configuration of the DbContext (column names, value converters, interceptors) is assumed to exist beyond the attributes shown in the input.",
    "Each query class carries the suffix Query, because a C# class cannot contain a method with the name of the class itself; the method names are those of the source.",
    "The mapping attributes of the entities were left out, because Dapper does not use them; the tables and the schema are named in the SQL texts. ShopCustomer.Name has the initializer null! only to avoid a nullable warning.",
    "The code was not compiled or run."
  ]
}
```