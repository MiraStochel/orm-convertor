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

// ASSUMPTION: the input uses this enum but does not define it. The numeric values
// and the member Pending are guesses; replace them with those of the application.
// The queries take their values from here, so this is the only place to correct.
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
    // The source calls IgnoreQueryFilters(): no global filter may ever be added here.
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
    // ASSUMPTION: a global query filter on ShopOrder, if the application has one,
    // is not in the input and is therefore not applied here.
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[PlacedAt] >= @since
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    private const string Sql = """
        SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[IsCancelled] = CAST(0 AS bit)
        ORDER BY [o].[PlacedAt]
        """;

    // ASSUMPTION: Dapper cannot compose SQL onto an IQueryable. Pass null for orders to
    // query the whole table ShopOrders (the source called with ctx.ShopOrders). A non-null
    // orders is not ignored: the operators of the source are applied to it with LINQ.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
    {
        if (orders is not null)
        {
            return orders
                .Where(o => !o.IsCancelled)
                .OrderBy(o => o.PlacedAt)
                .Take(count)
                .ToList();
        }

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
    "A system instruction about how to state time estimates; it had no bearing on the translation."
  ],
  "assumptions": [
    "MUST BE CHECKED - ShipmentStatus is used by the input but not defined in it. I defined it as an enum with underlying type byte (the column is TINYINT) and guessed Pending = 0, Shipped = 1, Delivered = 2. Only the names Shipped and Delivered come from the input; the name Pending and all numeric values are invented. If the real values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows. Correct ShipmentStatus.cs; both queries take their values from it. If the application's own ShipmentStatus is compiled into the same assembly, remove my file.",
    "I assumed Status is stored as the numeric value of the enum, with no custom value converter; the DbContext configuration is not in the input.",
    "MUST BE CHECKED - FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that the DbContext defines a global query filter on ShopOrder (for example on IsCancelled or CompanyId). No such filter is in the input, so I applied none and invented none. If one exists, its condition must be added to the WHERE clause of FindRecentOrders, and to FindFirstOpenOrders if its source is ctx.ShopOrders; FindAllOrdersOfCustomer stays as it is. Filters on ShopShipment or ShopCustomer, if any, are likewise unknown and would affect their queries.",
    "MUST BE CHECKED - FindFirstOpenOrders takes an IQueryable<ShopOrder> whose origin is not in the input, and Dapper cannot compose SQL onto an IQueryable. I kept the parameter in its source position, as the calling convention asks, but made it nullable: null runs the SQL over the whole table ShopOrders, which assumes the source is called with ctx.ShopOrders. A non-null value is processed with the same LINQ operators and the SQL is not run. Any filter the application's callers put on the IQueryable is unknown to me and is not in the SQL.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. With equal PlacedAt values, the order of the tied rows, and which of them fall within TOP, is undefined in the source and in the translation; I added no tie-breaker.",
    "The other queries have no ORDER BY in the source and none in the translation, so their row order is undefined and should not be compared.",
    "FindRecentOrders passes since explicitly as DbType.DateTime2, because Dapper's default for DateTime is the SQL type datetime, which rounds to 1/300 second, while EF Core sends datetime2.",
    "The entity classes carry no mapping attributes, because Dapper does not read them; the tables and the schema are named in the SQL texts. ShopCustomer.Name is initialised with null! only to avoid a nullable warning.",
    "Each static class is named after its method with the suffix Query, because a C# member cannot have the name of its enclosing class.",
    "The code was neither compiled nor run."
  ]
}
```