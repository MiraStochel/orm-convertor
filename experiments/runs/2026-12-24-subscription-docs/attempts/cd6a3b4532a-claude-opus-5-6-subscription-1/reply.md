FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// The input uses this enum but does not declare it. Only the two members the queries use are
// listed, and their numeric values are ASSUMED (see the report). The queries take the values
// from here, so a correction in this file is enough.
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
        return connection.Query<ShopShipment>(Sql, new { delivered = ShipmentStatus.Delivered }).ToList();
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
        return connection.Query<ShopShipment>(Sql, new { shipped = ShipmentStatus.Shipped }).ToList();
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
    // The source calls IgnoreQueryFilters(): no condition other than the customer applies.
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
    // If the source DbContext has a global query filter on ShopOrder, which the input does not
    // show, its condition has to be added to this WHERE clause (see the report).
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Dapper sends a DateTime as the legacy type datetime by default, which rounds to 1/300 s;
        // datetime2 keeps the full precision, as Entity Framework Core does.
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

    // Dapper cannot compose SQL over an IQueryable. The parameter "orders" is kept only for the
    // signature and is NOT evaluated: the query always reads the whole table ShopOrders, so any
    // condition already applied to "orders" has no effect here (see the report).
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
    "The interface supplied the user's email address; it was ignored and is not repeated here.",
    "The interface supplied system instructions and environment details (agent role, working directory, operating system, shell, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "UNVERIFIED, AFFECTS RESULTS: the enum ShipmentStatus is used by the input but not declared in it. Its numeric values cannot be derived from the message. I declared Shipped = 1 and Delivered = 2, a guess based only on the names and on the comparison 'Status < Shipped'. If the real values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows. Correct ShipmentStatus.cs with the real declaration; both queries take their values from it.",
    "ShipmentStatus has the underlying type byte, because the column Status is TINYINT and the input shows no value conversion. Other members the real enum may have are unknown and not declared; Dapper still reads their numeric values into the property.",
    "UNVERIFIED, AFFECTS RESULTS: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that the DbContext may define a global query filter on ShopOrder (for example on IsCancelled or CompanyId). The input shows no OnModelCreating and no filter, so I invented none. FindRecentOrders therefore returns all orders since the given time, cancelled ones included. If a filter exists, its condition must be added to FindRecentOrders and, unless the queryable passed in ignored the filters, to FindFirstOpenOrders.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder>, over which Dapper cannot compose SQL. I assumed that the source is called with the unfiltered set ctx.ShopOrders. The parameter 'orders' is kept, as nullable, because the message asks for one parameter for each source parameter, but it is not evaluated: conditions, ordering or paging already applied to it are lost, and null may be passed.",
    "FindFirstOpenOrders orders only by PlacedAt, as the source does. Where several orders share the same PlacedAt, their order, and which of them fall within the first 'count' rows, is not determined in the source or in the translation. No tie-breaker was added.",
    "The other queries have no ORDER BY, as in the source, so the order of their rows is not guaranteed.",
    "The parameter 'since' is sent explicitly as datetime2, because Dapper's default for DateTime is the type datetime, which would round the value and could change the rows at the boundary.",
    "Each query class is named after its method with the suffix 'Query', because a C# class cannot contain a method with its own name.",
    "ShopCustomer.Name is initialised with null! only to avoid the nullable warning; the column is NOT NULL.",
    "The mapping attributes of Entity Framework Core were removed, since Dapper does not use them; the schema and the table names stand in the SQL texts.",
    "The code was neither compiled nor run."
  ]
}
```