FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
```

FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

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
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
FROM [{{schema}}].[ShopShipments] AS [s]
WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId";

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).AsList();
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
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = @"
SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
FROM [{{schema}}].[ShopShipments] AS [s]
WHERE [s].[Status] = @delivered";

        var parameters = new DynamicParameters();
        parameters.Add("delivered", (byte)ShipmentStatus.Delivered, DbType.Byte);

        return connection.Query<ShopShipment>(sql, parameters).AsList();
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
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = @"
SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
FROM [{{schema}}].[ShopShipments] AS [s]
WHERE [s].[Status] < @shipped";

        var parameters = new DynamicParameters();
        parameters.Add("shipped", (byte)ShipmentStatus.Shipped, DbType.Byte);

        return connection.Query<ShopShipment>(sql, parameters).AsList();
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
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
WHERE [o].[CustomerId] = @customerId";

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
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
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
WHERE [o].[PlacedAt] >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).AsList();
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
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = @"
SELECT TOP(@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
WHERE [o].[IsCancelled] = CAST(0 AS bit)
ORDER BY [o].[PlacedAt]";

        return connection.Query<ShopOrder>(sql, new { count }).AsList();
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
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = @"
SELECT [c].[CustomerId], [c].[Name], [c].[Notes]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Notes] IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically supplied a system context entry 'userEmail' (the user's email address). It was ignored and is not reproduced here because it is private.",
    "The interface supplied environment information (working directory C:\\exp-client, platform win32/Windows 11, shell, model name and ID, knowledge cutoff, current date 2026-12-20). It was used only to name the model and otherwise ignored."
  ],
  "assumptions": [
    "The enum ShipmentStatus is referenced but not defined in the input. It is defined here as 'enum ShipmentStatus : byte' because the Status column is TINYINT. The values are assumed to be Pending = 0, Shipped = 1, Delivered = 2. The SQL takes these values from the enum through parameters, so replacing the enum with the real definition keeps the queries consistent.",
    "The input defines no global query filter: there is no OnModelCreating or HasQueryFilter. IgnoreQueryFilters() in FindAllOrdersOfCustomer therefore changes nothing, and none of the ShopOrders queries (FindRecentOrders, FindFirstOpenOrders) apply a hidden filter. If the real DbContext defines a filter on ShopOrders, for example on IsCancelled, the filtered queries would need that predicate added.",
    "FindFirstOpenOrders takes 'IQueryable<ShopOrder> orders' in the source. An EF IQueryable has no Dapper equivalent and cannot be passed to SQL. The source sequence is assumed to be ctx.ShopOrders, the whole table. The parameter 'orders' is dropped, so the method takes (connection, count).",
    "FindFirstOpenOrders keeps EF's SQL shape, SELECT TOP(@count) ... ORDER BY PlacedAt, with no extra tie-breaker. Rows with equal PlacedAt at the cut-off are therefore ordered the same non-deterministic way as in EF.",
    "The 'since' parameter is sent as DbType.DateTime2 with no explicit scale. Dapper's default for DateTime is DbType.DateTime, which SQL Server treats as legacy datetime and rounds to 1/300 s. EF, whose model has no precision configured, sends datetime2 at full precision, so this matches EF.",
    "The comparison constants for Status are sent as tinyint (DbType.Byte) parameters. EF inlines them as tinyint literals; the result is the same.",
    "The EF-specific attributes ([PrimaryKey], plus [Table] and [Key]) are removed from the entities because Dapper does not use them. The schema {{schema}} is written in every SQL text instead.",
    "The non-nullable property ShopCustomer.Name is initialized to string.Empty to avoid nullable warnings. Dapper overwrites it with the column value, so the rows read are not affected.",
    "Each query class is named <MethodName>Query so that it does not clash with its method name. All entities stay in Shop.cs, mirroring the input; the enum is in a separate entity file, ShipmentStatus.cs."
  ]
}
```