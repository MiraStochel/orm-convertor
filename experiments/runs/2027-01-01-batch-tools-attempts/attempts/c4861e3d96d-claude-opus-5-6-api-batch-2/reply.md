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

// ASSUMPTION: the input uses this enum but does not define it. Only the names Shipped
// and Delivered come from the input; the numeric values are inferred, not known.
// Statuses below Shipped exist but their names are unknown, so they are not declared;
// such values are still read correctly as unnamed values of the enum.
// The queries take their values from here, so this is the only place to correct.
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

FILE: FindDeliveredShipments.query.cs | CSharpQuery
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

FILE: FindUnshippedShipments.query.cs | CSharpQuery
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

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    // The source calls IgnoreQueryFilters(): cancelled orders are returned on purpose.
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

FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    // ASSUMPTION: the condition on IsCancelled stands for a global query filter on
    // ShopOrder in the application's DbContext, which is not in the input.
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[IsCancelled] = CAST(0 AS bit) AND [o].[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Dapper sends a DateTime as datetime by default, which rounds to 1/300 s;
        // EF Core compares with a datetime2 parameter.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).AsList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // ASSUMPTION: the IQueryable<ShopOrder> parameter "orders" of the source is
    // ctx.ShopOrders. Dapper has no counterpart to it, so the table takes its place.
    private const string Sql = """
        SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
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

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it had no bearing on the translation.",
    "The previous answer to this task and the result of its check, both supplied in the message."
  ],
  "assumptions": [
    "MUST BE CHECKED - ShipmentStatus is used by the input but not defined in it. I set Shipped = 2 and Delivered = 3. These values are inferred, not known: the check reported that Shipped = 1 and Delivered = 2 return wrong rows, and 2 and 3 are the next most plausible values (they fit both an enum starting at 0 with two statuses before Shipped and one starting at 1 with one status before it). The check did not show the real values. If they differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows; correct ShipmentStatus.cs, from which both queries take their values.",
    "ShipmentStatus declares only the two names found in the input. Other statuses stored in the table are read as unnamed enum values with the correct number; add their names from the application. If the application's own ShipmentStatus is compiled into the same assembly, remove my file.",
    "I assumed Status is stored as the numeric value of the enum, with underlying type byte for the TINYINT column and no custom value converter.",
    "MUST BE CHECKED - FindRecentOrders now contains the condition IsCancelled = 0. It stands for a global query filter on ShopOrder that is not in the input. That a filter exists is inferred from the call to IgnoreQueryFilters() in FindAllOrdersOfCustomer and from the check, which found that FindRecentOrders without a filter returns other rows. That its condition is on IsCancelled is my guess from the columns of the table; a filter on another column, such as CompanyId, is possible.",
    "FindAllOrdersOfCustomer applies no filter, because the source calls IgnoreQueryFilters(). Filters on ShopShipment or ShopCustomer are not known to me and none is applied.",
    "MUST BE CHECKED - FindFirstOpenOrders has no parameter orders, which departs from the rule of one parameter per source parameter: Dapper cannot compose SQL onto an IQueryable, and the check showed that the caller passes only count. I assumed that orders is ctx.ShopOrders, so the SQL reads the whole table. The assumed global filter is the same condition as the one in the query itself. Any further restriction the application puts on the IQueryable is unknown to me and is not in the SQL.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. With equal PlacedAt values, the order of the tied rows, and which of them fall within TOP, is undefined in the source and in the translation; I added no tie-breaker.",
    "The other queries have no ORDER BY in the source and none in the translation, so their row order is undefined.",
    "FindRecentOrders passes since explicitly as DbType.DateTime2, because Dapper's default for DateTime is the SQL type datetime, which rounds to 1/300 second, while EF Core sends datetime2.",
    "The entity classes carry no mapping attributes, because Dapper does not read them; the tables and the schema are named in the SQL texts. ShopCustomer.Name is initialised with null! only to avoid a nullable warning.",
    "Each static class is named after its method with the suffix Query, because a C# member cannot have the name of its enclosing class.",
    "I neither compiled nor ran this corrected code."
  ]
}
```