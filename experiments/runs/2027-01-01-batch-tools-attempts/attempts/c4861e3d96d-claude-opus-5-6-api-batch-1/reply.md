FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// The input uses this enum but does not declare it. The numeric values are an assumption
// (see the report); the queries read them from here, so this is the only place to correct.
// Only the two members that the input names are declared. Other values of the column are
// still read into the property unchanged, as unnamed values of the enum.
public enum ShipmentStatus : byte
{
    Shipped = 2,
    Delivered = 3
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
    // The source calls IgnoreQueryFilters(): cancelled orders are included on purpose.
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
    // The condition on IsCancelled stands for a global query filter of the DbContext that the
    // input does not show; it is an assumption (see the report).
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[IsCancelled] = CAST(0 AS bit) AND [o].[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2, as EF Core does; a datetime parameter would round to 1/300 second.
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
    // The source composes on a queryable that its caller passes in. What that queryable already
    // restricts is not part of the input, so this reads the whole table (see the report).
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates was supplied beyond this message; it had no influence on the translation."
  ],
  "assumptions": [
    "NOT RESOLVED, FindFirstOpenOrders is expected to still return other rows than the source: the check found a difference, and the input does not contain what is needed to correct it. The source method takes an IQueryable<ShopOrder> named orders, and whatever its caller already applied to it (for example a restriction to one company or customer, or a date range) is not shown. The assumed filter on IsCancelled cannot explain the difference, because the query already has that condition. Likely causes are a restriction in the passed queryable, a global query filter on another column, or orders with equal PlacedAt. I did not invent a condition; the SQL is the same as before. To correct it, add the caller's condition to the WHERE clause of FindFirstOpenOrders.query.cs.",
    "UNVERIFIED GUESS, affects results: the enum ShipmentStatus is used by the input but not declared in it. The check showed that the earlier guess Shipped = 1, Delivered = 2 gives other rows in both queries. I now use Shipped = 2, Delivered = 3, which fits two common declarations: one state before Shipped numbered from 1, or two states before Shipped numbered from 0. Nothing in the input confirms these values. If they are wrong, FindDeliveredShipments and FindUnshippedShipments return wrong rows; correct them in ShipmentStatus.cs, from where both queries take them.",
    "ShipmentStatus declares only the two members that the input names, Shipped and Delivered. The real enum probably has more; their names are unknown, and rows with other values are read as unnamed enum values with the number intact.",
    "The underlying type of ShipmentStatus is assumed to be byte, to match the TINYINT column, with no value converter in the source model.",
    "UNVERIFIED INFERENCE, affects results: the DbContext is assumed to define a global query filter on ShopOrder that hides cancelled orders (!o.IsCancelled). The evidence is indirect: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), and the check found that FindRecentOrders without a filter returns other rows. FindRecentOrders therefore has the condition IsCancelled = 0. The actual condition of the filter is not shown in the input; if it is another one, or has further parts such as a company, FindRecentOrders must be corrected, and FindFirstOpenOrders may need the same condition.",
    "FindAllOrdersOfCustomer applies no such filter, because the source ignores query filters there.",
    "The DbContext is assumed to have no other configuration in OnModelCreating that changes the mapping or the results, such as value converters, column renames or filters on ShopShipment and ShopCustomer.",
    "Dapper has no counterpart to a composable IQueryable, so the parameter orders of FindFirstOpenOrders was dropped. The signature is (IDbConnection connection, int count), and the method reads the whole table ShopOrders.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Where several orders share the same PlacedAt, their order, and which of them fall within the first count rows, is undefined in both versions; no tie-breaker was added.",
    "The other queries have no ORDER BY in the source and none was added, so their row order is undefined in both versions.",
    "The parameter since is sent explicitly as datetime2, as EF Core does for a DateTime property without a configured column type, to avoid the rounding and the range limit of datetime.",
    "Each static class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "ShopCustomer.Name is initialised with null! only to avoid a nullable warning; the column is NOT NULL."
  ]
}
```