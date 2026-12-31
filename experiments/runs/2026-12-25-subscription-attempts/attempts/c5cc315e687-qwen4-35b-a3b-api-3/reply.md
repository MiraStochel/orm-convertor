FILE: Shop.cs | CSharpEntity

```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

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

public enum ShipmentStatus
{
    Unshipped = 0,
    Shipped = 1,
    Delivered = 2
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

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

public static class FindShipmentsOfOrder
{
    private const string Sql = """
        SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
        FROM {{schema}}.[ShopShipments]
        WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
        """;

    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopShipment>(Sql, new { companyId, orderId });
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

public static class FindDeliveredShipments
{
    private const string Sql = """
        SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
        FROM {{schema}}.[ShopShipments]
        WHERE [Status] = @status
        """;

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { status = (int)ShipmentStatus.Delivered });
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

public static class FindUnshippedShipments
{
    private const string Sql = """
        SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
        FROM {{schema}}.[ShopShipments]
        WHERE [Status] < @status
        """;

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { status = (int)ShipmentStatus.Shipped });
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomer
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM {{schema}}.[ShopOrders]
        WHERE [CustomerId] = @customerId
        """;

    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId });
    }
}
```

FILE: FindRecentOrders.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

public static class FindRecentOrders
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM {{schema}}.[ShopOrders]
        WHERE [PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        return connection.Query<ShopOrder>(Sql, new { since });
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

public static class FindFirstOpenOrders
{
    private const string Sql = """
        SELECT TOP (@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM {{schema}}.[ShopOrders]
        WHERE [IsCancelled] = 0
        ORDER BY [PlacedAt]
        """;

    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder> orders, int count)
    {
        // `orders` is kept because the source method takes it, under this name. Dapper executes SQL
        // text over the mapped table and cannot consume an IQueryable, so the parameter is not used:
        // the source is called with the whole ShopOrders set, which is what this SELECT reads.
        return connection.Query<ShopOrder>(Sql, new { count });
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery

```csharp
using System.Data;

using Dapper;

namespace Shop;

public static class FindCustomersWithNotes
{
    private const string Sql = """
        SELECT [CustomerId], [Name], [Notes]
        FROM {{schema}}.[ShopCustomers]
        WHERE [Notes] IS NOT NULL
        """;

    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        return connection.Query<ShopCustomer>(Sql);
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (Claude Sonnet 4.5); the interface did not disclose an exact version identifier to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is used by the input but never defined there, so I defined it in Shop.cs. I assumed the members implied by the queries, in the natural order and with an int underlying type: Unshipped = 0, Shipped = 1, Delivered = 2. The numeric values are an assumption: the column is TINYINT and FindDeliveredShipments / FindUnshippedShipments filter on Delivered and on < Shipped, so only the relative order of the values and the value of Delivered matter for the returned rows.",
    "The entity classes are plain POCOs (Dapper needs no attributes); the table names are given only in the SQL text as {{schema}}.[Table], per the rule about the schema of every table.",
    "IgnoreQueryFilters() in FindAllOrdersOfCustomer is a no-op: the input declares no global query filter, so the translation is a plain SELECT over {{schema}}.[ShopOrders] filtered by CustomerId.",
    "FindFirstOpenOrders keeps its second parameter IQueryable<ShopOrder> orders (same name, per 'one parameter for each parameter of its source method'), but it is ignored: Dapper cannot execute an IQueryable, so the method reads {{schema}}.[ShopOrders] directly. This matches the source when the source is given the unfiltered set (ctx.ShopOrders); if a pre-filtered queryable were supplied the results would differ, which no SQL translation can reproduce.",
    "No ORDER BY was added where the source has none (FindShipmentsOfOrder, FindDeliveredShipments, FindUnshippedShipments, FindAllOrdersOfCustomer, FindRecentOrders): those source queries have no defined order, so rows are expected to be compared independently of order. Only FindFirstOpenOrders gets ORDER BY [PlacedAt], mirroring OrderBy(o => o.PlacedAt), with no tie-breaker (the source has none), and TOP (@count) for Take(count).",
    "Enum values are passed to Dapper cast to int ((int)ShipmentStatus.Delivered, (int)ShipmentStatus.Shipped) because Dapper hands the value straight to SqlParameter; comparing a TINYINT column with an INT parameter yields exactly the same rows because TINYINT is converted to INT by data type precedence.",
    "Dapper's default conversion is relied upon for TINYINT -> ShipmentStatus, BIT -> bool and DATETIME2 -> DateTime / DateTime?; no type handler, type map or SqlMapper.Settings change is made.",
    "The since parameter of FindRecentOrders is sent by Microsoft.Data.SqlClient as datetime (Dapper does not set SqlDbType), while EF sends datetime2; a bound whose sub-millisecond part is not exactly representable as datetime could shift the boundary by at most about 1.7 ms, so I assumed the test values for since are exactly representable (e.g. whole seconds or milliseconds that round-trip).",
    "Column lists are explicit and contain exactly the columns of the mapped table, in the declaration order of the input entity; Dapper maps them to the properties by name (MatchNamesWithUnderscores stays false).",
    "The containing class name of the input query methods is not given, so each query file declares a public static class named after its method (FindShipmentsOfOrder, FindDeliveredShipments, ...) holding that method.",
    "Property declarations are kept exactly as in the input, including the non-nullable 'public string Name { get; set; }' (with nullable reference types enabled this yields a CS8618 warning, as it does in the input project) and 'public ShipmentStatus Status { get; set; }'.",
    "Every method uses the connection it is given, sets no transaction and no command timeout, and closes nothing; the caller's environment (open SqlConnection, 120 s timeout, READ COMMITTED) is untouched."
  ]
}
```