FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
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

FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// The input uses this enum but does not define it: the member Pending and all numeric values are assumed.
public enum ShipmentStatus
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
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

FILE: FindDeliveredShipments.query.cs | CSharpQuery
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

        // Dapper sends an enum value as its underlying integer.
        return connection.Query<ShopShipment>(sql, new { delivered = ShipmentStatus.Delivered }).ToList();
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
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] < @shipped
            """;

        // Dapper sends an enum value as its underlying integer.
        return connection.Query<ShopShipment>(sql, new { shipped = ShipmentStatus.Shipped }).ToList();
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
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // If the DbContext of the source defines a global query filter on ShopOrder,
        // its condition has to be added to this WHERE clause; the input does not show one.
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[PlacedAt] >= @since
            """;

        // datetime2 as in EF Core; an untyped DateTime would be sent as datetime and rounded.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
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
    // The IQueryable<ShopOrder> parameter "orders" of the source is replaced by the connection
    // and the whole table ShopOrders.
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

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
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
    "A system prompt supplied by the interface: the agent's identity, a note on output speed and time estimates, the model name, the current date, and environment details (working directory, operating system, shell, handling of downloaded files). Not used for the translation; only the model name was used, in this report.",
    "A system reminder supplied by the interface containing the user's email address. Not used."
  ],
  "assumptions": [
    "ShipmentStatus is used by the input but not defined in it. I defined it as Pending = 0, Shipped = 1, Delivered = 2. The names Shipped and Delivered come from the input; the name Pending, the numeric values and the absence of further members are guesses. If the real values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows until ShipmentStatus.cs is corrected; the queries take the values from the enum, so only that file needs to change.",
    "The input does not show the DbContext or its OnModelCreating. I assumed that Status is stored as an integer, the EF Core default for an enum. If a value converter stores it as text, the two status queries must compare with the stored text instead.",
    "FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that the DbContext has a global query filter on ShopOrder, possibly one that hides cancelled orders. The input does not show such a filter, so I did not invent one: FindRecentOrders returns all orders since the given date, cancelled ones included. If a filter exists, its condition must be added to FindRecentOrders and, if the source passes a filtered set, to FindFirstOpenOrders. FindAllOrdersOfCustomer is correct either way.",
    "Likewise I assumed that there are no global query filters on ShopShipment and ShopCustomer, and that no fluent configuration renames columns or tables: column names equal property names.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> named orders in the source. Dapper cannot compose SQL over an IQueryable, so I dropped that parameter and assumed the caller passes the unmodified ctx.ShopOrders; the method takes the connection and count. Any filter, ordering or paging already applied to the passed query is not reproduced.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. For equal PlacedAt values the order, and which rows fall within the first count rows, is not determined in either version; I added no tie-breaker.",
    "The other queries have no ORDER BY, as in the source, so their row order is not guaranteed.",
    "PlacedAt is assumed to be a datetime2 column, the EF Core default for DateTime. The parameter since is therefore sent explicitly as DbType.DateTime2, to avoid the rounding of the datetime type.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "The mapping attributes ([Table], [Key], [PrimaryKey]) were removed from the entity classes, because Dapper does not use them; the schema and table names stand in the SQL texts. Name is initialised with null! only to avoid a nullable warning.",
    "The code was not compiled or run."
  ]
}
```