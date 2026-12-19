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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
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
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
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
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] = @delivered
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
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] < @shipped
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
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            """;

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
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] >= @since
            """;

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Data;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IEnumerable<ShopOrder> orders, int count)
    {
        return orders
            .Where(o => !o.IsCancelled)
            .OrderBy(o => o.PlacedAt)
            .Take(count)
            .ToList();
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

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not identified by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is used by the input but not defined in it. I defined it as a byte-backed enum (TINYINT column) with the values Pending = 0, Shipped = 1, Delivered = 2. These values are guesses constrained only by the input's use of Status < Shipped as 'unshipped' and Delivered as a status other than Shipped; the real numeric values must be checked, because the SQL comparisons use them.",
    "Dapper maps the TINYINT column to the enum property ShipmentStatus through its underlying byte type.",
    "FindFirstOpenOrders receives an IQueryable<ShopOrder>, which Dapper cannot compose. Its parameter is translated to IEnumerable<ShopOrder>, and the filter, ordering and Take are applied in memory with LINQ to the sequence the caller passes. This method therefore runs no SQL and does not use Dapper. The caller is assumed to pass the full ShopOrders data, or the same rows the source queryable would yield. Ordering by PlacedAt is stable on the input order; the database ORDER BY of the source leaves ties unspecified, so ties may order differently.",
    "FindRecentOrders passes since with DbType.DateTime2 through DynamicParameters, not as an anonymous object, so the comparison matches the datetime2 parameter type that EF Core sends and avoids the rounding of a datetime parameter. This deviates from the connection.Query<TRow>(sql, new { ... }) form in the instructions.",
    "IgnoreQueryFilters in FindAllOrdersOfCustomer has no effect: the input defines no global query filters, so the translation is a plain SQL query.",
    "The EF-only attribute [PrimaryKey(nameof(CompanyId), nameof(OrderId))] cannot be used without Entity Framework Core and is replaced by [Key] with [Column(Order = n)] on CompanyId and OrderId, which are BCL DataAnnotations attributes. Dapper does not use them.",
    "The [Table(..., Schema = \"{{schema}}\")] attributes are kept, and every SQL text uses [{{schema}}] as the schema of every table.",
    "Each SQL text lists its columns explicitly and has no ORDER BY, as the source queries have none; the row order is therefore unspecified, as in the source.",
    "Name is a NOT NULL column, so the entity property is a non-nullable string initialised to string.Empty to avoid nullable warnings; Notes is string? because the column is nullable. ShippedAt is DateTime? for the same reason.",
    "Query classes are named by appending Query to the method name (for example FindRecentOrdersQuery), and the file names keep the input's names with the .cs extension.",
    "The entity and enum files, and the query files, use the namespace Shop, as the input does. The query files take only the implicit usings named in the instructions and add the using directives they need (System.Data, Dapper, System)."
  ]
}
```