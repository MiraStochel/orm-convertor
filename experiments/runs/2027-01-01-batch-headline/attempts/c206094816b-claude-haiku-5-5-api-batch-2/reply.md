FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}
```
FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```
FILE: ShopShipment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

public enum ShipmentStatus
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2,
}
```
FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT ShipmentId, CompanyId, OrderId, Status, ShippedAt
            FROM [{{schema}}].[ShopShipments]
            WHERE CompanyId = @companyId AND OrderId = @orderId
            ORDER BY ShipmentId
            """;
        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```
FILE: FindDeliveredShipments.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT ShipmentId, CompanyId, OrderId, Status, ShippedAt
            FROM [{{schema}}].[ShopShipments]
            WHERE Status = @delivered
            ORDER BY ShipmentId
            """;
        return connection.Query<ShopShipment>(sql, new { delivered = (int)ShipmentStatus.Delivered }).ToList();
    }
}
```
FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT ShipmentId, CompanyId, OrderId, Status, ShippedAt
            FROM [{{schema}}].[ShopShipments]
            WHERE Status < @shipped
            ORDER BY ShipmentId
            """;
        return connection.Query<ShopShipment>(sql, new { shipped = (int)ShipmentStatus.Shipped }).ToList();
    }
}
```
FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE CustomerId = @customerId
            ORDER BY CompanyId, OrderId
            """;
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```
FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE PlacedAt >= @since
            ORDER BY CompanyId, OrderId
            """;
        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```
FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT TOP (@count) CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE IsCancelled = 0
            ORDER BY PlacedAt, CompanyId, OrderId
            """;
        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```
FILE: FindCustomersWithNotes.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT CustomerId, Name, Notes
            FROM [{{schema}}].[ShopCustomers]
            WHERE Notes IS NOT NULL
            ORDER BY CustomerId
            """;
        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is not defined in the input. It is supplied in ShipmentStatus.cs as an int-backed enum with Pending = 0, Shipped = 1, Delivered = 2, so the translation compiles. The real values of the application's enum are unknown; the SQL compares stored integers passed from (int)ShipmentStatus members, so it matches whatever numbers the data holds only if those numbers equal the ones chosen here.",
    "The Status column of ShopShipments is an integer column (EF's default enum mapping). Dapper maps it to the enum property.",
    "Column names equal property names; PlacedAt and ShippedAt are datetime2, IsCancelled is bit, Notes and Name are nvarchar, all ids are int.",
    "Every table is written as [{{schema}}].[TableName] in the SQL text and as Schema = \"{{schema}}\" in the Table attribute.",
    "FindFirstOpenOrders: an IQueryable cannot be passed to Dapper, so the parameter 'orders' is omitted from the signature. The SQL reads [{{schema}}].[ShopOrders] directly, which equals the source when the caller passes ctx.ShopOrders unfiltered. A filtered source cannot be reproduced.",
    "FindFirstOpenOrders uses TOP (@count) with count passed as given. Negative counts are not specially handled.",
    "FindFirstOpenOrders orders ties on PlacedAt by CompanyId and OrderId, and the other list queries have ORDER BY on the key, because the EF source has no ordering and the output must be deterministic. EF's own tie order is not specified.",
    "FindAllOrdersOfCustomer uses IgnoreQueryFilters; the input model declares no query filters, so the SQL has no filter to ignore.",
    "The EF-only [PrimaryKey] attribute and the Microsoft.EntityFrameworkCore using are dropped, since the caller references no EF package. The composite key of ShopOrder is marked with [Key] on CompanyId and OrderId.",
    "The Table attributes are kept though Dapper does not use them; Name is initialized with null! to avoid nullable warnings and changes no value.",
    "Query classes are named after their methods with the suffix Query; the methods keep the source names and are public static."
  ]
}
```