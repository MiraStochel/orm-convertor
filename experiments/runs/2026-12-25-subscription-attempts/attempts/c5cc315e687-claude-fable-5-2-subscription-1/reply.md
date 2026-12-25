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

    // Column [Status] TINYINT. The source types this property as the enum ShipmentStatus,
    // whose definition is not part of the input; the property carries the stored number.
    public byte Status { get; set; }

    public DateTime? ShippedAt { get; set; }
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    private const string Sql =
        "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
        "FROM [{{schema}}].[ShopShipments] AS [s] " +
        "WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId";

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
    // ASSUMPTION: the numeric value of ShipmentStatus.Delivered. The enum is not defined in the input;
    // 3 is assumed (Shipped = 2, Delivered = 3). Replace it with the real value if it differs.
    private const byte Delivered = 3;

    private const string Sql =
        "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
        "FROM [{{schema}}].[ShopShipments] AS [s] " +
        "WHERE [s].[Status] = @delivered";

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { delivered = Delivered }).AsList();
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
    // ASSUMPTION: the numeric value of ShipmentStatus.Shipped. The enum is not defined in the input;
    // 2 is assumed (Shipped = 2, Delivered = 3). Replace it with the real value if it differs.
    private const byte Shipped = 2;

    private const string Sql =
        "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
        "FROM [{{schema}}].[ShopShipments] AS [s] " +
        "WHERE [s].[Status] < @shipped";

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { shipped = Shipped }).AsList();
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
    private const string Sql =
        "SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS [o] " +
        "WHERE [o].[CustomerId] = @customerId";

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
    private const string Sql =
        "SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS [o] " +
        "WHERE [o].[PlacedAt] >= @since";

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Dapper sends a DateTime as DbType.DateTime (SQL type datetime, rounded to 1/300 s) by default.
        // Entity Framework Core sends datetime2, so the parameter is typed explicitly to keep the comparison exact.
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
    private const string Sql =
        "SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS [o] " +
        "WHERE [o].[IsCancelled] = CAST(0 AS bit) " +
        "ORDER BY [o].[PlacedAt]";

    // The source parameter 'orders' (IQueryable<ShopOrder>) is the query root, assumed to be ctx.ShopOrders.
    // Dapper has no composable query source, so the method reads the table ShopOrders and takes only 'count'.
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
    private const string Sql =
        "SELECT [c].[CustomerId], [c].[Name], [c].[Notes] " +
        "FROM [{{schema}}].[ShopCustomers] AS [c] " +
        "WHERE [c].[Notes] IS NOT NULL";

    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        return connection.Query<ShopCustomer>(Sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context item with the user's account email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "UNVERIFIED, affects FindDeliveredShipments and FindUnshippedShipments: the enum ShipmentStatus is used by the input but not defined in it, so the numeric values of its members cannot be known from this message. I assumed Shipped = 2 and Delivered = 3 (for example Pending = 0, Packed = 1, Shipped = 2, Delivered = 3). If the real values differ, these two queries return the wrong rows; the fix is the single private constant at the top of each of the two files.",
    "Because ShipmentStatus is not defined in the input and the caller supplies no other type, ShopShipment.Status is typed byte, after the TINYINT column, and carries the stored number instead of the enum. I did not define an enum of my own, to avoid inventing member names and to avoid a duplicate type if the real enum is compiled alongside.",
    "FindFirstOpenOrders: the source parameter orders (IQueryable<ShopOrder>) has no Dapper counterpart. I assumed the caller passes ctx.ShopOrders unfiltered, so the method reads the whole table ShopOrders and its signature is (IDbConnection connection, int count). If the source is called with a pre-filtered queryable, the results differ.",
    "No global query filter is translated, because the input shows none (no DbContext configuration is given). The IgnoreQueryFilters() call in FindAllOrdersOfCustomer hints that a filter on ShopOrder may exist; if it does, FindRecentOrders (and FindFirstOpenOrders, if orders is ctx.ShopOrders) would need that filter added. FindAllOrdersOfCustomer is correct either way.",
    "FindFirstOpenOrders uses the same SQL shape as Entity Framework Core (TOP (@count) ... ORDER BY PlacedAt, no tiebreaker). If several open orders share the same PlacedAt at the cut-off, which of them is returned is not deterministic in the source either. A negative count fails on the server in both versions.",
    "FindRecentOrders sends since as datetime2 (DynamicParameters with DbType.DateTime2), as Entity Framework Core does, instead of Dapper's default datetime, which would round the value to 1/300 s and change the comparison with the DATETIME2(3) column.",
    "Queries without OrderBy in the source have no ORDER BY in the translation; I assumed the caller compares these results without regard to row order.",
    "Entity classes are plain classes without mapping attributes (Dapper core uses none); the schema {{schema}} is written in every SQL text. All three entity classes stay in one file Shop.cs, as in the input.",
    "ShopCustomer.Name is initialised to string.Empty only to avoid nullable warning CS8618; the column is NOT NULL, so Dapper always overwrites it.",
    "Query files keep the input file names. Each static class is named <MethodName>Query, because a C# member cannot have the same name as its enclosing type.",
    "The usings System, System.Collections.Generic and System.Linq are not repeated in the files, since the caller supplies them as implicit usings."
  ]
}
```