FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

public enum ShipmentStatus : byte
{
    Shipped = 1,
    Delivered = 2
}

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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

[Table("ShopShipments", Schema = "{{schema}}")]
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

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(
        IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
            """;

        return connection.Query<ShopShipment>(
            sql, new { companyId, orderId }, commandTimeout: 120).ToList();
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
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] = @delivered
            """;

        return connection.Query<ShopShipment>(
            sql, new { delivered = (byte)ShipmentStatus.Delivered },
            commandTimeout: 120).ToList();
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
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] < @shipped
            """;

        return connection.Query<ShopShipment>(
            sql, new { shipped = (byte)ShipmentStatus.Shipped },
            commandTimeout: 120).ToList();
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
    public static List<ShopOrder> FindAllOrdersOfCustomer(
        IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            """;

        return connection.Query<ShopOrder>(
            sql, new { customerId }, commandTimeout: 120).ToList();
    }
}
```
FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using System;
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(
        IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = 0 AND [PlacedAt] >= @since
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2, scale: 7);

        return connection.Query<ShopOrder>(
            sql, parameters, commandTimeout: 120).ToList();
    }
}
```
FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Data;
using System.Linq;
using System.Text.Json;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(
        IDbConnection connection, IQueryable<ShopOrder> orders, int count)
    {
        if (count <= 0)
        {
            return new List<ShopOrder>();
        }

        const string sql = """
            SELECT TOP (@count)
                o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            INNER JOIN OPENJSON(@orderKeys)
                WITH (
                    [CompanyId] int '$.CompanyId',
                    [OrderId] int '$.OrderId'
                ) AS k
                ON k.[CompanyId] = o.[CompanyId] AND k.[OrderId] = o.[OrderId]
            WHERE o.[IsCancelled] = 0
            ORDER BY o.[PlacedAt]
            """;

        var orderKeys = JsonSerializer.Serialize(
            orders.Select(o => new { o.CompanyId, o.OrderId }).ToList());

        return connection.Query<ShopOrder>(
            sql, new { orderKeys, count }, commandTimeout: 120).ToList();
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
            SELECT [CustomerId], [Name], [Notes]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Notes] IS NOT NULL
            """;

        return connection.Query<ShopCustomer>(sql, commandTimeout: 120).ToList();
    }
}
```
REPORT:
```json
{
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied developer instructions, a local project path, Windows and PowerShell environment details, date and time zone, sandbox permissions, approved command prefixes, and tool and skill listings. I ignored these for the translation."
  ],
  "assumptions": [
    "The input omits the ShipmentStatus definition. I assumed a byte-backed enum with Shipped = 1 and Delivered = 2. Different values would change the results of FindDeliveredShipments and FindUnshippedShipments.",
    "The input omits the DbContext configuration. I assumed the only global query filter excludes cancelled ShopOrders, based on the use of IgnoreQueryFilters in FindAllOrdersOfCustomer. This affects FindRecentOrders. I assumed no global filters on customers or shipments.",
    "I assumed the caller supplies an executable IQueryable<ShopOrder> representing persisted orders with their original column values. FindFirstOpenOrders enumerates its composite keys and passes them to SQL Server as JSON, preserving duplicate keys. This requires two reads when the input is database-backed. Concurrent changes between reads can affect the result.",
    "FindFirstOpenOrders orders only by PlacedAt, as in the source. When timestamps tie at the cutoff, SQL Server may select different tied rows.",
    "I assumed the default EF Core SQL Server datetime2 parameter precision for since and used scale 7 to preserve sub-millisecond boundaries.",
    "I did not compile or run the translation, as requested."
  ]
}
```