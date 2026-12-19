FILE: Shop.cs | CSharpEntity
```csharp
using System;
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
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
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

public enum ShipmentStatus
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2,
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
        const string sql = "SELECT ShipmentId, CompanyId, OrderId, Status, ShippedAt FROM [{{schema}}].[ShopShipments] WHERE CompanyId = @companyId AND OrderId = @orderId";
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
        const string sql = "SELECT ShipmentId, CompanyId, OrderId, Status, ShippedAt FROM [{{schema}}].[ShopShipments] WHERE Status = @delivered";
        return connection.Query<ShopShipment>(sql, new { delivered = (int)ShipmentStatus.Delivered }).ToList();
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
        const string sql = "SELECT ShipmentId, CompanyId, OrderId, Status, ShippedAt FROM [{{schema}}].[ShopShipments] WHERE Status < @shipped";
        return connection.Query<ShopShipment>(sql, new { shipped = (int)ShipmentStatus.Shipped }).ToList();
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
        const string sql = "SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled FROM [{{schema}}].[ShopOrders] WHERE CustomerId = @customerId";
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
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
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = "SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled FROM [{{schema}}].[ShopOrders] WHERE PlacedAt >= @since";
        return connection.Query<ShopOrder>(sql, new { since }).ToList();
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
        const string sql = "SELECT TOP (@count) CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled FROM [{{schema}}].[ShopOrders] WHERE IsCancelled = 0 ORDER BY PlacedAt";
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
        const string sql = "SELECT CustomerId, Name, Notes FROM [{{schema}}].[ShopCustomers] WHERE Notes IS NOT NULL";
        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is not defined in the input. It is defined in Shop.cs as an int-based enum with Pending = 0, Shipped = 1, Delivered = 2. The numeric values stored in the database must match these; if the real enum differs, the comparisons in FindDeliveredShipments and FindUnshippedShipments must be adjusted.",
    "EF Core defaults are assumed: enum stored as int, column names equal property names, and the schema placeholder is used in bracketed form ([{{schema}}].[Table]) in the SQL text.",
    "The table columns are assumed to be exactly the entity properties: ShopCustomers(CustomerId, Name, Notes), ShopOrders(CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled), ShopShipments(ShipmentId, CompanyId, OrderId, Status, ShippedAt).",
    "The EF-only [PrimaryKey] class attribute cannot be used without Entity Framework. It is replaced by [Key] and [Column(Order = n)] on the two properties of ShopOrder, which are the BCL data annotations and describe the same composite key.",
    "Table attributes are kept on the entity classes with Schema = \"{{schema}}\", as required.",
    "FindFirstOpenOrders: an IQueryable<ShopOrder> parameter cannot be passed to Dapper or composed into SQL. The orders parameter is therefore dropped, and the method reads the ShopOrders table directly. This equals the source only when the source is called with ctx.ShopOrders (all rows, no other filter). The method keeps the count parameter.",
    "Take(count) is translated to SELECT TOP (@count). A negative count makes SQL Server raise an error, whereas the source behaviour for a negative count is not reproduced.",
    "FindFirstOpenOrders orders by PlacedAt only. Rows with equal PlacedAt values have no defined order in either the source or the translation, so tied rows may appear in a different order.",
    "IgnoreQueryFilters in FindAllOrdersOfCustomer has no effect to translate, because the source model declares no global query filters.",
    "Entity properties that are non-nullable reference types (Name) are initialised to string.Empty to avoid nullable warnings. Notes stays nullable.",
    "The query classes are named after their source methods with a Query suffix (for example FindRecentOrdersQuery). Each holds one public static method with the source method's name, taking IDbConnection first, then the source parameters under the same names.",
    "Dapper maps the enum property Status from the int column, and enum comparison values are passed as (int) casts of the enum.",
    "The DateTime parameter since is sent by Dapper as datetime2, which matches the PlacedAt column type.",
    "The result of each query is materialised with ToList(), as in the source; no ordering is added to the queries that have no OrderBy in the source."
  ]
}
```