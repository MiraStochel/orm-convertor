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
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```
FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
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
    Packed = 1,
    Shipped = 2,
    Delivered = 3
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
            FROM {{schema}}.ShopShipments
            WHERE CompanyId = @companyId AND OrderId = @orderId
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
            FROM {{schema}}.ShopShipments
            WHERE Status = @status
            """;
        return connection.Query<ShopShipment>(sql, new { status = (int)ShipmentStatus.Delivered }).ToList();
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
            FROM {{schema}}.ShopShipments
            WHERE Status < @shipped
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
            FROM {{schema}}.ShopOrders
            WHERE CustomerId = @customerId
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
            FROM {{schema}}.ShopOrders
            WHERE PlacedAt >= @since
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
    // Dapper cannot compose the caller's IQueryable with the connection. The base set is
    // taken to be the whole ShopOrders table, read here with the same filter, order and take.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder> orders, int count)
    {
        const string sql = """
            SELECT TOP (@count) CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM {{schema}}.ShopOrders
            WHERE IsCancelled = 0
            ORDER BY PlacedAt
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
            FROM {{schema}}.ShopCustomers
            WHERE Notes IS NOT NULL
            """;
        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is referenced by the input but not defined in it. I defined it as an enum with Pending=0, Packed=1, Shipped=2, Delivered=3, stored as int. The real values may differ; the ordering used by FindUnshippedShipments (Status < Shipped) depends on them.",
    "Each table's columns are named exactly like the properties of its entity class, and Status and IsCancelled are stored as int and bit respectively.",
    "The DbContext configuration is not shown. I assumed it has no global query filter, so IgnoreQueryFilters in FindAllOrdersOfCustomer has no effect and the other queries apply no filter.",
    "FindFirstOpenOrders: Dapper cannot compose an IQueryable with a connection. The translation reads ShopOrders directly with WHERE IsCancelled = 0, ORDER BY PlacedAt and TOP (@count), and the orders parameter is not used. This assumes the caller passes the whole ShopOrders table, the only base the application uses. A narrower queryable would give different rows.",
    "FindFirstOpenOrders has no tie-breaker in ORDER BY, as in the source, so rows with equal PlacedAt may come back in a different order.",
    "Queries without OrderBy return rows in database order, as the EF queries do; no order is imposed.",
    "The EF-only PrimaryKey attribute on ShopOrder is dropped, because it has no Dapper meaning. The Table and Key attributes are kept, with the schema placeholder written in the Table attribute.",
    "The entity classes have no dependency on Entity Framework. Only the DataAnnotations attributes are used, and the implicit usings supply System and System.Linq.",
    "Name is initialised to string.Empty to avoid a nullable warning. Notes is string?, as in the source.",
    "Dapper maps the int Status column into the ShipmentStatus enum property, and sends the enum values as int parameters.",
    "A DateTime parameter is sent by Dapper as datetime2 and is compared with the PlacedAt column as it is.",
    "Each query class is a public static class named after its method with the suffix Query, holding the method of the source name. The file names are kept from the input with the .cs extension.",
    "The enum file ShipmentStatus.cs is an addition needed to compile the entity files; it is not in the input."
  ]
}
```