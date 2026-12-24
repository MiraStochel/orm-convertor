FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// The input uses ShipmentStatus but does not define it.
// The member values below are an assumption (see the report); the column is TINYINT, so the enum is byte-based.
public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}

// Maps [{{schema}}].[ShopCustomers]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

// Maps [{{schema}}].[ShopOrders] (primary key: CompanyId, OrderId)
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Maps [{{schema}}].[ShopShipments]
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
        WHERE [s].[Status] = @status
        """;

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        // Sent as a byte so the parameter is a TINYINT, like the column.
        return connection.Query<ShopShipment>(Sql, new { status = (byte)ShipmentStatus.Delivered }).AsList();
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
        WHERE [s].[Status] < @status
        """;

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        // Sent as a byte so the parameter is a TINYINT, like the column.
        return connection.Query<ShopShipment>(Sql, new { status = (byte)ShipmentStatus.Shipped }).AsList();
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
    private const string Sql = """
        SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Dapper sends a DateTime as DbType.DateTime (T-SQL datetime, rounded to 1/300 s) by default.
        // EF Core sends datetime2, so the parameter is typed explicitly to keep the comparison identical.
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

    // The source parameter "orders" (an IQueryable<ShopOrder>) cannot be passed to Dapper.
    // It is assumed to be the whole ShopOrders table (ctx.ShopOrders); see the report.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with account context (the user's e-mail address). It was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name). It was ignored, except that the model name is used in the model field of this report."
  ],
  "assumptions": [
    "UNVERIFIABLE: the input uses the enum ShipmentStatus but does not define it, and the caller supplies nothing else, so Shop.cs defines it. Only the member names Shipped and Delivered are known from the queries. The definition Pending = 0, Shipped = 1, Delivered = 2 is a guess. If the real enum has other numeric values, FindDeliveredShipments and FindUnshippedShipments return other rows than the source, and the definition in Shop.cs must be corrected. If the caller does supply its own ShipmentStatus in namespace Shop, the definition in Shop.cs must be removed.",
    "ShipmentStatus is declared with the underlying type byte, because the column Status is TINYINT and EF Core could not read a TINYINT column into an int-based enum without a converter, and no converter is shown.",
    "UNVERIFIABLE: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which hints at a global query filter on ShopOrder, but the input shows no DbContext configuration and no filter. The translation assumes that no global query filter exists on any entity. If one exists (for example on IsCancelled), FindRecentOrders and possibly FindFirstOpenOrders would need its predicate added.",
    "UNVERIFIABLE: the source method FindFirstOpenOrders takes an IQueryable<ShopOrder> named orders. A LINQ source cannot be passed to Dapper or turned into SQL without EF Core, so the translated method takes only (connection, count). It assumes that orders is the unfiltered set ctx.ShopOrders, that is the whole table ShopOrders. This departs from the rule of one parameter per source parameter; a caller that passes orders must drop that argument.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. If several open orders share the same PlacedAt at the cut-off of TOP (@count), neither the source nor the translation determines which of them are returned. No tie-breaker was added, so that the SQL stays equivalent to what EF Core generates.",
    "Queries without OrderBy in the source have no ORDER BY in the translation. The order of their rows is undefined in both, and the comparison is assumed not to depend on it.",
    "FindRecentOrders sends the parameter since as DbType.DateTime2 through DynamicParameters, because Dapper's default for DateTime is DbType.DateTime, which rounds to 1/300 s and could change the result of the comparison with the DATETIME2(3) column. EF Core is assumed to send the value as datetime2 with full precision, since the model declares no precision.",
    "Each query class is named after its method with the suffix Query (for example FindRecentOrdersQuery), because a C# member cannot have the name of its enclosing type and the task prescribes no class name. The method names are those of the source.",
    "All entity classes and the enum stay in one file, Shop.cs, as in the input, and the query files keep their input names ending in .query.cs.",
    "The entity classes carry no mapping attributes: Dapper has none, and the EF Core attributes Table, Key and PrimaryKey were dropped. The schema {{schema}} is written in every SQL text instead.",
    "The non-nullable property ShopCustomer.Name is initialised with string.Empty to avoid a nullable warning; the value is always overwritten when a row is read.",
    "No command timeout, transaction or connection handling is set in the code; the connection is used as it is given.",
    "Nothing was compiled or run; the code is written from knowledge of Dapper 2.1 and EF Core 10 only."
  ]
}
```