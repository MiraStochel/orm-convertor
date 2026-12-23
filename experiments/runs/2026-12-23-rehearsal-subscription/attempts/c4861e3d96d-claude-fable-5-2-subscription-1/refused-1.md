FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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

// ASSUMPTION: the input uses ShipmentStatus but does not define it.
// The member names Shipped and Delivered come from the input; the member
// Pending and all numeric values are assumed (declaration order from 0).
// The underlying type follows the TINYINT column. Correct the values here
// if the real enum differs: the queries take their constants from this definition.
public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    private const string Sql = """
        SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[ShippedAt], [s].[Status]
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    private const string Sql = """
        SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[ShippedAt], [s].[Status]
        FROM [{{schema}}].[ShopShipments] AS [s]
        WHERE [s].[Status] = @status
        """;

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        // The numeric value comes from the (assumed) enum definition in Shop.cs.
        return connection.Query<ShopShipment>(Sql, new { status = (byte)ShipmentStatus.Delivered }).AsList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    private const string Sql = """
        SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[ShippedAt], [s].[Status]
        FROM [{{schema}}].[ShopShipments] AS [s]
        WHERE [s].[Status] < @status
        """;

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        // The numeric value comes from the (assumed) enum definition in Shop.cs.
        return connection.Query<ShopShipment>(Sql, new { status = (byte)ShipmentStatus.Shipped }).AsList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    // IgnoreQueryFilters(): the (assumed) global filter on ShopOrder is not applied here,
    // the query reads every order of the customer, cancelled ones included.
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[IsCancelled], [o].[PlacedAt]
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    // ASSUMPTION: the DbContext of the source defines a global query filter on ShopOrder
    // that hides cancelled orders (o => !o.IsCancelled). The source query does not call
    // IgnoreQueryFilters(), so the filter predicate is part of the SQL.
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[IsCancelled], [o].[PlacedAt]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[IsCancelled] = CAST(0 AS bit) AND [o].[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Dapper sends a DateTime as DbType.DateTime (datetime, rounded to 1/300 s) by default.
        // EF Core sends datetime2, so the parameter is typed explicitly to compare the same value.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).AsList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // ASSUMPTION: the source parameter 'orders' (IQueryable<ShopOrder>) is the ShopOrders set
    // of the context (ctx.ShopOrders). An IQueryable cannot be passed to a Dapper query and the
    // caller supplies no argument for it, so the method takes only 'count' and the SQL reads the
    // table itself. The assumed global filter on ShopOrder (not cancelled) is the same predicate
    // as the one the query applies itself.
    private const string Sql = """
        SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[IsCancelled], [o].[PlacedAt]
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface containing the user's email address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report.",
    "A system prompt stating that I am a Claude agent built on Anthropic's Claude Agent SDK; not used in the translation."
  ],
  "assumptions": [
    "This answer corrects the earlier answer using only the result of the check quoted in the message. The check does not show the expected rows, so the three corrections below are best guesses and are NOT verified.",
    "UNVERIFIED, AFFECTS RESULTS: the input uses the enum ShipmentStatus but does not define it. The earlier guess (Shipped = 2, Delivered = 3) returned other rows than the source for both enum queries, so the enum is now defined as 'enum ShipmentStatus : byte { Pending = 0, Shipped = 1, Delivered = 2 }' (declaration order from 0). Only the names Shipped and Delivered come from the input; the member Pending and all numeric values are guesses. If the real values differ, FindDeliveredShipments and FindUnshippedShipments return different rows than the source. Both queries take their constants from this one definition in Shop.cs, so correcting the enum corrects them.",
    "The underlying type byte of ShipmentStatus is assumed from the TINYINT column.",
    "UNVERIFIED, AFFECTS RESULTS: the input shows no global query filter, but FindAllOrdersOfCustomer calls IgnoreQueryFilters() and agreed with the source without a filter, while FindRecentOrders (no IgnoreQueryFilters) differed. I therefore assume that the DbContext defines a global query filter on ShopOrder that hides cancelled orders (o => !o.IsCancelled), and added '[o].[IsCancelled] = CAST(0 AS bit)' to FindRecentOrders. If the real filter is another predicate (for example a tenant filter on CompanyId), FindRecentOrders and FindFirstOpenOrders still differ from the source.",
    "No query filter is assumed on ShopCustomer or ShopShipment; the queries on these tables that agreed with the source are unchanged.",
    "UNVERIFIED, AFFECTS RESULTS: FindFirstOpenOrders no longer takes the source parameter 'orders' (IQueryable<ShopOrder>), because the check showed that the caller supplies only 'count'. This departs from the rule 'one parameter for each parameter of the source method'. The method signature is (IDbConnection connection, int count), and 'orders' is assumed to be ctx.ShopOrders, so the SQL reads the table [{{schema}}].[ShopOrders]. If the caller passes a pre-filtered or pre-ordered queryable to the source, the results differ.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. With ties on PlacedAt at the cut-off the selected rows and their order are not deterministic in the source either; no tiebreaker was added.",
    "Queries without OrderBy in the source have no ORDER BY in the translation; row order is whatever SQL Server returns, as in the source.",
    "The 'since' parameter of FindRecentOrders is sent as DbType.DateTime2 through DynamicParameters, because Dapper's default DbType.DateTime would round the value to datetime precision, whereas EF Core sends datetime2.",
    "The enum constants are sent as tinyint parameters named @status, whereas EF Core inlines them as literals; this does not change the rows returned.",
    "Each query class is named <MethodName>Query, because a C# member cannot have the name of its enclosing type; the method names and the remaining parameter names are those of the source.",
    "The input file Shop.cs is translated to one entity file Shop.cs holding the three entity classes and the assumed enum. The EF mapping attributes are removed because Dapper does not use them; the schema {{schema}} is written in every SQL text.",
    "ShopCustomer.Name is initialised to string.Empty only to avoid a nullable warning; Dapper overwrites it from the NOT NULL column.",
    "No tool, search or file access was used by me or, as far as I can tell, by the interface."
  ]
}
```