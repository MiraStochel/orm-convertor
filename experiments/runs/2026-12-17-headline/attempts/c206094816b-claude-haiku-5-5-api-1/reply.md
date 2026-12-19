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
using System;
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
using System;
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

public enum ShipmentStatus
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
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
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder> orders, int count)
    {
        const string sql = """
            SELECT TOP (@count) CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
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
            FROM [{{schema}}].[ShopCustomers]
            WHERE Notes IS NOT NULL
            """;
        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is referenced but not declared in the input. It is declared in ShopShipment.cs as a public enum with int storage (EF default) and assumed members Pending = 0, Shipped = 1, Delivered = 2. The numeric values are guesses; they must match the database values. If the application already defines ShipmentStatus, that declaration must be removed from ShopShipment.cs and its values must match the database.",
    "Database column names equal the entity property names (no column mapping is given in the input). Columns are read by name, and Dapper maps them case-insensitively.",
    "Tables are referenced as [{{schema}}].[TableName] in the SQL text and as Schema = \"{{schema}}\" in the Table attributes.",
    "The Table attributes are kept for documentation and the schema placeholder; Dapper does not use them.",
    "The EF-only [PrimaryKey] attribute on ShopOrder is omitted because it belongs to Microsoft.EntityFrameworkCore and no other package may be referenced. ShopOrder has no [Key] attribute because the composite key cannot be expressed with [Key]; the key is (CompanyId, OrderId) by assumption.",
    "Enum properties are read from int columns; Dapper converts int to the enum type.",
    "The input has no global query filters (no OnModelCreating shown), so IgnoreQueryFilters() has no effect and FindAllOrdersOfCustomer reads ShopOrders without a filter.",
    "FindFirstOpenOrders: the IQueryable<ShopOrder> parameter cannot be composed into SQL by Dapper. It is kept in the signature under its source name but is not used. The SQL reads the ShopOrders table directly: SELECT TOP (@count) ... WHERE IsCancelled = 0 ORDER BY PlacedAt. This matches the source when the caller passes the full ShopOrders set (for example ctx.ShopOrders). Rows with equal PlacedAt have no defined order, as in EF.",
    "FindRecentOrders, FindFirstOpenOrders and the other queries use the parameters as the source passes them; DateTime values are sent as-is to a datetime-compatible SQL Server column.",
    "Query methods return Dapper results materialized with ToList(), so the returned lists are List<T> of the entity class. No projection queries exist in the input, so List<dynamic> is not used.",
    "Each query file holds a static class named after the query with the suffix Query (for example FindRecentOrdersQuery) because one class per file is required and the class name must differ from the method name.",
    "Nullable reference types are satisfied: Name is initialized to string.Empty, and Notes is string?. The DateTime? ShippedAt column is nullable."
  ]
}
```