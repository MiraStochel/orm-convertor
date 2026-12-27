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

// The input uses this enum but does not define it. The numeric values below are
// ASSUMED and must be checked against the enum of the source application.
// The queries take their values from here, so this is the only place to correct.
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

FILE: FindShipmentsOfOrder.cs | CSharpQuery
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

FILE: FindDeliveredShipments.cs | CSharpQuery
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

FILE: FindUnshippedShipments.cs | CSharpQuery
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

FILE: FindAllOrdersOfCustomer.cs | CSharpQuery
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
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Typed explicitly as datetime2: sent as datetime, the value would be rounded
        // to 1/300 second and rows at the boundary could be lost or added.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).ToList();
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
    private const string Sql = """
        SELECT TOP(@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[IsCancelled] = CAST(0 AS bit)
        ORDER BY [o].[PlacedAt]
        """;

    // "orders" is kept only for the signature and is NOT evaluated: Dapper cannot compose
    // SQL onto an IQueryable. The query always reads the whole table ShopOrders, so any
    // restriction already applied to "orders" by the caller has no effect here.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
    {
        return connection.Query<ShopOrder>(Sql, new { count }).ToList();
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was not used for the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date) and general agent instructions; they were not used for the translation.",
    "The interface supplied the name and ID of the model; they were used only for the field 'model' of this report."
  ],
  "assumptions": [
    "FindDeliveredShipments, FindUnshippedShipments: the enum ShipmentStatus is used by the input but not defined in it, so its numeric values are a guess: Shipped = 1, Delivered = 2. If the source has other values, FindDeliveredShipments returns the shipments of a different status, and FindUnshippedShipments cuts off at the wrong status and returns too few or too many rows, both without any error. Check ShipmentStatus.cs against the source enum; correcting the values there corrects both queries. Members other than these two are not declared, because the input does not name them.",
    "ShopShipment.Status (all queries on ShopShipments): it is assumed that the source stores the numeric value of the enum unchanged in the TINYINT column, as with an enum whose underlying type is byte. If the DbContext, which is not part of the input, configures a value converter that maps to other numbers, the Status values returned differ from the source, and so do the rows of FindDeliveredShipments and FindUnshippedShipments.",
    "FindRecentOrders, FindFirstOpenOrders: the DbContext and its OnModelCreating are not part of the input, but FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that a global query filter on ShopOrder exists. Its condition is unknown, so none was added: the translation assumes there is no filter. If there is one, FindRecentOrders returns additional rows that the source hides; for example, with a filter !IsCancelled it also returns cancelled orders, and [o].[IsCancelled] = CAST(0 AS bit) would have to be added to its WHERE clause. FindFirstOpenOrders already excludes cancelled orders, so it would differ only if the filter has another condition, such as one on CompanyId. FindAllOrdersOfCustomer is not affected.",
    "FindFirstOpenOrders: the source composes onto the parameter 'orders' (IQueryable<ShopOrder>), which Dapper cannot do. It is assumed that the source is called with the unrestricted ctx.ShopOrders. The parameter is kept because the calling convention asks for every source parameter, but its value is ignored and null is accepted. If the source is called with an already filtered, ordered or limited query, the translation ignores that and can return orders outside that set.",
    "FindFirstOpenOrders: the source orders by PlacedAt only, which is not unique. If several open orders share the same PlacedAt, SQL Server does not define their relative order, nor which of them fall within the first 'count' rows. No tie-breaker was added, because the source has none; on such ties the two executions may return different orders or a different sequence."
  ]
}
```