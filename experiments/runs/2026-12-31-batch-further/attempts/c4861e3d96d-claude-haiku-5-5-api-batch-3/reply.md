FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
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

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId
            ORDER BY [s].[ShipmentId]
            """;

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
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
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] = @delivered
            ORDER BY [s].[ShipmentId]
            """;

        return connection.Query<ShopShipment>(sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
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
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] < @shipped
            ORDER BY [s].[ShipmentId]
            """;

        return connection.Query<ShopShipment>(sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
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
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[CustomerId] = @customerId
            ORDER BY [o].[CompanyId], [o].[OrderId]
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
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
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[PlacedAt] >= @since
              AND [o].[IsCancelled] = 0
            ORDER BY [o].[CompanyId], [o].[OrderId]
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2, scale: 7);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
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
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[IsCancelled] = 0
            ORDER BY [o].[PlacedAt], [o].[CompanyId], [o].[OrderId]
            """;

        return connection.Query<ShopOrder>(sql, new { count }).ToList();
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
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name], [c].[Notes]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Notes] IS NOT NULL
            ORDER BY [c].[CustomerId]
            """;

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is not in the input. It is defined here as byte-based with Pending=0, Shipped=1, Delivered=2. These values are a guess. The real numeric values are unknown, and the queries FindDeliveredShipments and FindUnshippedShipments depend on them. If the real enum differs, the enum definition and the comparisons must be changed to match it.",
    "ShipmentStatus is mapped to the TINYINT column as an enum with underlying type byte. Query parameters for the enum are passed as byte.",
    "The input calls IgnoreQueryFilters on ShopOrders, which implies a query filter on ShopOrders in the DbContext. The DbContext is not in the input, so the filter is assumed to be !IsCancelled. It is applied in FindRecentOrders and in FindFirstOpenOrders, where the source reads ctx.ShopOrders. FindAllOrdersOfCustomer ignores it, as the source does. If the real filter is different, these two queries must be changed to match it.",
    "FindFirstOpenOrders in the source takes an IQueryable<ShopOrder> built from ctx.ShopOrders. Dapper cannot take an IQueryable as an argument, so the translation takes no orders parameter. It reads the ShopOrders table itself, with the same filter, the same order by PlacedAt and Take(count) as TOP (@count). Rows with equal PlacedAt are ordered by CompanyId and OrderId, which the source does not specify, so their order may differ from the source's.",
    "FindRecentOrders sends 'since' with DbType.DateTime2 and scale 7 through DynamicParameters, not as an anonymous-object parameter. Without this, SqlClient sends DateTime as datetime, which rounds the value and could change the comparison with the datetime2(3) column. EF Core sends DateTime as datetime2, so this matches it.",
    "ORDER BY on the clustered primary key was added to each SQL query (ShipmentId for shipments, CompanyId and OrderId for orders, CustomerId for customers), so the output order is deterministic. The source has no ORDER BY, so the set of rows is the same either way.",
    "The query class names carry a 'Query' suffix (for example FindShipmentsOfOrderQuery), because a member cannot have the same name as its enclosing class. The method names match the source methods.",
    "The EF-only attributes ([PrimaryKey] and the EF namespace) are dropped. [Table] with the schema placeholder and [Key] from System.ComponentModel.DataAnnotations are kept. Dapper does not need them.",
    "Entity classes do not write 'using System;', and the query files do not write System.Collections.Generic or System.Linq, because the caller supplies those implicit usings.",
    "ShopCustomer.Name is initialized to string.Empty to avoid a nullable warning. It is NOT NULL in the database, so the value is always overwritten by Dapper.",
    "Dapper maps columns to properties by name, case-insensitively, since DefaultTypeMap.MatchNamesWithUnderscores is false. Every SQL column alias equals its property name.",
    "The schema placeholder {{schema}} is written in every table reference, in the Table attributes and in the SQL text, as the brief requires. It is replaced textually before compilation.",
    "No transaction, connection or command setup is added. The caller supplies an open SqlConnection with the 120-second command timeout."
  ]
}
```