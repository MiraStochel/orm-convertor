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

// ASSUMED: the input uses this enum but does not define it.
// The member values below are a guess; replace this file with the real definition.
// The queries take their numeric values from this enum, so nothing else has to change.
public enum ShipmentStatus : byte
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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    private const string Sql =
        "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
        "FROM [{{schema}}].[ShopShipments] AS [s] " +
        "WHERE [s].[Status] = @status";

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        // The numeric value comes from the enum, so it follows the enum definition (TINYINT parameter).
        byte status = (byte)ShipmentStatus.Delivered;
        return connection.Query<ShopShipment>(Sql, new { status }).AsList();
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
    private const string Sql =
        "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
        "FROM [{{schema}}].[ShopShipments] AS [s] " +
        "WHERE [s].[Status] < @status";

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        // The numeric value comes from the enum, so it follows the enum definition (TINYINT parameter).
        byte status = (byte)ShipmentStatus.Shipped;
        return connection.Query<ShopShipment>(Sql, new { status }).AsList();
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
    // The source calls IgnoreQueryFilters(): no filter other than the customer is applied.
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
using System;
using System.Collections.Generic;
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
        // Dapper sends a DateTime as DbType.DateTime by default, which rounds the value to 1/300 s.
        // EF Core sends datetime2, so the parameter is typed explicitly to keep the comparison exact.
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    private const string Sql =
        "SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS [o] " +
        "WHERE [o].[IsCancelled] = CAST(0 AS bit) " +
        "ORDER BY [o].[PlacedAt]";

    // "orders" is kept because the source method has it, but it is not used:
    // a LINQ query cannot be passed on to Dapper. It is assumed to be the whole
    // ShopOrders set (ctx.ShopOrders); see the report.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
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
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account email address. It was ignored: not used for the translation and not reproduced.",
    "The interface supplied a system prompt describing the environment (working directory, platform, shell, OS version, current date, model name). Only the model name was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "UNVERIFIED, affects results: the input uses the enum ShipmentStatus but does not define it. I added ShipmentStatus.cs with guessed members: byte-backed, Pending = 0, Shipped = 1, Delivered = 2. Only the names Shipped and Delivered come from the input; the values and the member Pending are invented. FindDeliveredShipments and FindUnshippedShipments return the right rows only if the real values of Delivered and Shipped match. Both queries read the value from the enum, so replacing ShipmentStatus.cs with the real definition corrects them without any other change. If the caller's build already defines the enum, delete ShipmentStatus.cs.",
    "The underlying type byte was chosen because the column is TINYINT. Dapper also reads the column into an enum with another integral underlying type, and the (byte) casts in the queries still compile.",
    "UNVERIFIED, affects results: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which hints at a global query filter on ShopOrder, but the input shows no DbContext and no filter. I assumed there is none. If the context does define one (for example on IsCancelled), its condition must be added to FindRecentOrders and FindFirstOpenOrders; FindAllOrdersOfCustomer is right either way.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> 'orders' in the source. The parameter is kept under the same name (declared nullable) but ignored, because a LINQ query cannot be handed to Dapper. I assumed it is the whole ShopOrders set (ctx.ShopOrders). If the caller passes a narrowed query, the translation does not apply that narrowing.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Among rows with equal PlacedAt, which rows fall inside TOP (@count) and their order are not deterministic, in the source or here. No tie-breaker was added, so that the SQL matches what EF Core generates.",
    "The queries without OrderBy return rows in no guaranteed order, as in the source.",
    "FindRecentOrders sends 'since' as DbType.DateTime2 through DynamicParameters instead of an anonymous object. This rests on my recollection that Dapper maps DateTime to DbType.DateTime by default, which would round the value to 1/300 s and could change which rows satisfy PlacedAt >= @since.",
    "The EF Core mapping attributes ([Table], [Key], [PrimaryKey]) were dropped: Dapper does not read them and [PrimaryKey] belongs to an EF Core package that is not referenced. The tables and the schema {{schema}} are named in the SQL text of each query.",
    "Name is initialised with null! only to avoid nullable warning CS8618; the column is NOT NULL and Dapper sets the value.",
    "Each query class is named <MethodName>Query, because a C# class cannot contain a method with its own name. The method names and parameter names are those of the source.",
    "The three entity classes stay in one file, Shop.cs, as in the input. The query files keep their input names.",
    "Nothing was compiled or run; the code is untested."
  ]
}
```