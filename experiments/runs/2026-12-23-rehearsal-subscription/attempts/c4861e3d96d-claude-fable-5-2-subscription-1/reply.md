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
// Only the member names Shipped and Delivered come from the input; the
// member Pending and all numeric values are assumed (default numbering of
// a three-member enum). The underlying type follows the TINYINT column.
// The queries take their constants from this definition.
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
    // IgnoreQueryFilters(): the (assumed) query filter on ShopOrder is not applied here,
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
    // that hides cancelled orders (o => !o.IsCancelled). The first predicate stands for it.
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
    // ASSUMPTION: the source parameter 'orders' is the ShopOrders set of the context
    // (ctx.ShopOrders). An IQueryable cannot be passed to a Dapper query, so the method
    // takes only 'count' and the SQL reads the table itself. The predicate on IsCancelled
    // covers both the Where of the source and the assumed query filter on ShopOrder.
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
    "A system prompt stating that I am a Claude agent built on Anthropic's Claude Agent SDK; not used in the translation.",
    "The message itself contained the earlier answer and the findings of a check of it; the corrections below are based on those findings."
  ],
  "assumptions": [
    "UNVERIFIED, AFFECTS RESULTS: the input uses the enum ShipmentStatus but does not define it. The check found that the earlier guess (Shipped = 2, Delivered = 3) returned other rows in both FindDeliveredShipments and FindUnshippedShipments. I now define it in Shop.cs as 'enum ShipmentStatus : byte { Pending = 0, Shipped = 1, Delivered = 2 }', the default numbering of a three-member enum. Only the names Shipped and Delivered come from the input; the member Pending and all numeric values are still guesses and were not confirmed by any check. If the real values differ, these two queries return other rows than the source. Both take their constants from this one definition.",
    "The underlying type byte of ShipmentStatus is assumed from the TINYINT column.",
    "UNVERIFIED, AFFECTS RESULTS: the input shows no global query filter, but FindAllOrdersOfCustomer calls IgnoreQueryFilters(), and the check found that FindRecentOrders without any filter returned other rows than the source. I therefore assume that the DbContext of the source defines the query filter 'o => !o.IsCancelled' on ShopOrder. FindRecentOrders now adds the predicate [IsCancelled] = CAST(0 AS bit); FindFirstOpenOrders already has that predicate from its own Where; FindAllOrdersOfCustomer ignores the filter and has no such predicate. The filter expression itself is a guess: if the real filter is another one (for example on CompanyId), or if the difference had another cause, FindRecentOrders and FindFirstOpenOrders still differ from the source.",
    "No query filter is assumed on ShopCustomer and ShopShipment; the check found FindCustomersWithNotes and FindShipmentsOfOrder in agreement without one.",
    "FindFirstOpenOrders: the check calls the method with 'count' only, so the source parameter 'orders' (IQueryable<ShopOrder>) is dropped from the signature, against the general rule of one parameter per source parameter. UNVERIFIED, AFFECTS RESULTS: 'orders' is assumed to be the ShopOrders set of the context (ctx.ShopOrders); the SQL reads the table [{{schema}}].[ShopOrders]. If the source passes a pre-filtered or pre-ordered queryable, the results differ.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. With ties on PlacedAt at the cut-off the selected rows are not deterministic in the source either; no tiebreaker was added so that the SQL has the same shape as the one EF Core generates.",
    "Queries without OrderBy in the source have no ORDER BY in the translation; row order is whatever SQL Server returns, as in the source.",
    "The 'since' parameter of FindRecentOrders is sent as DbType.DateTime2 through DynamicParameters, because Dapper's default DbType.DateTime would round the value to datetime precision. EF Core is assumed to send datetime2 with its default precision of 7, because the model shown does not configure a precision for PlacedAt.",
    "The enum constants are sent as tinyint parameters named @status, whereas EF Core inlines them as literals; this does not change the rows returned.",
    "Each query class is named <MethodName>Query, because a C# member cannot have the name of its enclosing type; the method names and the remaining parameter names are those of the source.",
    "The input file Shop.cs is translated to one entity file Shop.cs holding the three entity classes and the assumed enum. The EF mapping attributes are removed because Dapper does not use them; the schema {{schema}} is written in every SQL text.",
    "ShopCustomer.Name is initialised to string.Empty only to avoid a nullable warning; Dapper overwrites it from the NOT NULL column.",
    "This second answer was not compiled or run; the changes to the enum values, to the filter in FindRecentOrders and to the signature of FindFirstOpenOrders are untested.",
    "No tool, search or file access was used by me or, as far as I can tell, by the interface."
  ]
}
```