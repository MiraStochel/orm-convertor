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

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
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
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is referenced but not defined in the input. I defined it in ShipmentStatus.cs as an int-based enum with Pending = 0, Shipped = 1, Delivered = 2, so that 'Status < Shipped' means unshipped. Only the names Shipped and Delivered come from the input; the values and the stored type are assumed. The column is assumed to be an int with no value converter, which is EF Core's default for enums.",
    "No DbContext, OnModelCreating or query filter is in the input. The translation applies no global query filter. FindAllOrdersOfCustomer calls IgnoreQueryFilters, so plain SQL matches it. If a filter exists on ShopOrders, FindRecentOrders and FindFirstOpenOrders would differ from the source.",
    "Table names and column names equal the entity property names, which is EF Core's default. No column-name mapping exists in the input.",
    "FindFirstOpenOrders: Dapper cannot execute an IQueryable, and the query cannot be pushed into SQL because its input is an open query object. The 'orders' parameter is therefore typed IEnumerable<ShopOrder>, and the filter, ordering and Take are applied in memory with LINQ. The connection parameter is kept for the calling convention but is not used. The caller must pass the rows of the ShopOrders table, as the source's ctx.ShopOrders would supply them.",
    "FindFirstOpenOrders: ordering is by PlacedAt only, as in the source. Rows with equal PlacedAt have no defined order in either the SQL or the LINQ version, so results can differ on ties. Negative count yields an empty list in LINQ.",
    "FindRecentOrders passes 'since' through DynamicParameters with DbType.DateTime2, so the parameter binds as datetime2 as EF Core does, and not as datetime with its reduced precision. This is the only query that does not use an anonymous object for parameters.",
    "EF-only attributes are dropped because the build references no EF package. The [PrimaryKey] attribute on ShopOrder is replaced by [Key] with [Column(Order = n)] on CompanyId and OrderId, which expresses the same composite key. [Table] with Schema = \"{{schema}}\" and [Key] are kept.",
    "Name is declared as a non-nullable string and initialized with null! to suppress the nullable warning. Its value is used as-is, so a NULL column value would be assigned without error.",
    "Dapper maps the int column to the ShipmentStatus enum and passes enum values as int parameters, cast explicitly.",
    "Each query uses an explicit column list. No SQL has an ORDER BY, as in the source, so the row order is unspecified, as with EF Core.",
    "Query class names are the method name with a Query suffix, and each is placed in its own file named as the input query file. Entity classes are split one per file, and the enum has its own file."
  ]
}
```