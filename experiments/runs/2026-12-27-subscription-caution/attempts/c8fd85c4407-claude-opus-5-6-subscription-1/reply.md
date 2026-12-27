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

// The input uses this enum but does not declare it. The numeric values are assumed (see the report):
// replace them with those of the application's own declaration if they differ.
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

        // Typed explicitly as datetime2: a parameter of type datetime would be rounded to 1/300 s
        // and could lose or add rows at the boundary.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrders.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // Dapper cannot compose SQL from an IQueryable. Pass null for orders: the query then reads the whole
    // table ShopOrders. Any other value is refused, so that its conditions are not silently ignored.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
    {
        if (orders is not null)
        {
            throw new NotSupportedException(
                "Dapper cannot translate an IQueryable; pass null to query the whole table ShopOrders.");
        }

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
    "System prompt of the interface: agent identity, model name, a note on writing speed, and environment details (working directory, platform, shell, date). Only the model name was used, for this report.",
    "A system reminder with the user's e-mail address. Ignored."
  ],
  "assumptions": [
    "FindDeliveredShipments: the input uses the enum ShipmentStatus but does not declare it, so its numeric values are unknown. I declared it in ShipmentStatus.cs with underlying type byte (the column is TINYINT) and assumed Delivered = 2, stored as that number. If the application's value differs, the query returns the shipments of another status, or none, without any error. Correcting the value in ShipmentStatus.cs corrects the query.",
    "FindUnshippedShipments: for the same reason I assumed Shipped = 1, stored as that number, so the query returns only rows with Status 0. If the application's value is higher, for example because there are several states before Shipped, rows are missing; if it is 0, there are too many. Correcting the value in ShipmentStatus.cs corrects the query. The enum declares only the two members the input names; any other status value is still read as its number, without a name.",
    "FindRecentOrders: the input does not show the DbContext or its OnModelCreating, but IgnoreQueryFilters() in FindAllOrdersOfCustomer suggests that a global query filter on ShopOrder exists there. I assumed that none applies, because its condition is not given, and added no predicate. If a filter exists, for example !o.IsCancelled, the source method leaves out the rows it hides (such as cancelled orders) while this translation returns them; the condition would then have to be added to the WHERE clause. FindAllOrdersOfCustomer is not affected, because it ignores such filters.",
    "FindFirstOpenOrders: the source receives an IQueryable<ShopOrder> whose content the input does not show. I assumed it is the unmodified ctx.ShopOrders without a global query filter that hides more than cancelled orders. If it carries further conditions, an ordering limit or such a filter, the source returns other rows than this translation. The parameter orders is kept under its name for the required signature, but Dapper cannot use it: null must be passed, and any other value raises NotSupportedException.",
    "FindFirstOpenOrders: the source orders by PlacedAt only, which is not unique. If several open orders share the PlacedAt value at the cut-off of count, SQL Server may choose any of them, and the order among equal values is also undefined. I kept the ordering of the source and added no tie-breaker, assuming that the server resolves ties the same way for both statements. If it does not, the tied rows, or their order, can differ from the source."
  ]
}
```