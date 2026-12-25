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

// GUESS: the input uses ShipmentStatus but does not define it. The values below are
// not known; Shipped = 1 and Delivered = 2 were tried and gave wrong rows.
// Replace this enum with the original one, including its other members.
public enum ShipmentStatus : byte
{
    Shipped = 2,
    Delivered = 3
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
        // The numeric value of Delivered is a guess, see ShipmentStatus.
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
        // The numeric value of Shipped is a guess, see ShipmentStatus.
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
    // The source calls IgnoreQueryFilters(), so no global query filter is applied here.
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
    // GUESS: the condition on IsCancelled stands for a global query filter of the DbContext
    // that the input does not show. Check it against HasQueryFilter in the original DbContext.
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[IsCancelled] = CAST(0 AS bit) AND [o].[PlacedAt] >= @since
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
    // KNOWN TO DIFFER FROM THE SOURCE: the source reads from its parameter "orders"
    // (IQueryable<ShopOrder>), whose content the input does not show. This query reads the
    // whole table ShopOrders instead, and a check found that it returns other rows.
    // The conditions of the original queryable must be added to the WHERE clause.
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
    "Part of the request: the previous answer to this task and the result of the check of that answer; both were used for this answer",
    "Supplied by the interface, not used for the translation: a system prompt that identifies the agent as built on the Claude Agent SDK and gives instructions on time estimates and on handling downloaded files",
    "Supplied by the interface, not used for the translation: the user's email address (value not repeated here)",
    "Supplied by the interface, not used for the translation: environment details (working directory, platform, shell, operating system version, current date)",
    "Supplied by the interface, used only for the model field of this report: the model name and ID"
  ],
  "assumptions": [
    "NOT RESOLVED: FindFirstOpenOrders is unchanged in its SQL and must be expected to return wrong rows still. The check found that reading the whole table ShopOrders in place of the parameter orders (IQueryable<ShopOrder>) gives other rows than the source. The input does not show what that queryable contains, and the check does not say how the rows differ, so no condition could be derived and none was invented. To correct it, add the conditions of the original queryable, and any global query filter that applies to it, to the WHERE clause.",
    "GUESS, affects results: the enum ShipmentStatus is not defined in the input. The check showed that Shipped = 1, Delivered = 2 gives wrong rows. It is now Shipped = 2, Delivered = 3, which assumes either two states before Shipped or a numbering that starts at 1. The check result is consistent with these values but does not prove them; other numberings are possible. FindDeliveredShipments and FindUnshippedShipments are correct only if the values are; both take them from the enum, so correcting the enum corrects both.",
    "ShipmentStatus declares only the two members that the input names. The invented member Pending of the previous answer was removed; other values of the column are still read, as unnamed enum values. The underlying type is assumed to be byte, to match the TINYINT column.",
    "GUESS, affects results: FindRecentOrders now also requires IsCancelled = 0. IgnoreQueryFilters() in FindAllOrdersOfCustomer, together with the check result for FindRecentOrders, indicates a global query filter on ShopOrder, but its condition is not in the input. Excluding cancelled orders is the most usual filter for these columns; it is not confirmed.",
    "Evidence that leaves the filter guess open: a filter on IsCancelled alone does not explain the difference in FindFirstOpenOrders, which already excludes cancelled orders. Either the queryable passed to it carries a further restriction, or the global filter is a different or wider one, for example on CompanyId. In the second case FindRecentOrders is still wrong as well. The HasQueryFilter call in the original DbContext settles this.",
    "The parameter orders of FindFirstOpenOrders was left out, a deviation from the rule of one parameter per source parameter, because Dapper cannot compose or execute an IQueryable. The method is FindFirstOpenOrders(IDbConnection connection, int count), the signature that the check ran.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Where several orders share a PlacedAt value, their order, and which of them fall within the first count rows, is not determined in either version; no tie-breaker was added.",
    "The other queries have no ORDER BY in the source and none was added, so their row order is not guaranteed.",
    "FindRecentOrders sends since explicitly as datetime2, the type EF Core uses for a DateTime property without a configured column type, to avoid the rounding of the datetime type.",
    "Each query class carries the suffix Query, because a C# class cannot contain a method with the name of the class itself; the method names are those of the source.",
    "The mapping attributes of the entities were left out, because Dapper does not use them; the tables and the schema are named in the SQL texts. ShopCustomer.Name has the initializer null! only to avoid a nullable warning.",
    "FindShipmentsOfOrder, FindAllOrdersOfCustomer and FindCustomersWithNotes agreed with the source in the check, and their SQL is unchanged. This version of the code was not compiled or run."
  ]
}
```