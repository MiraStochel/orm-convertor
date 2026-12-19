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
```

FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

public enum ShipmentStatus : byte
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
    private const string Sql = @"
SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
FROM [{{schema}}].[ShopShipments]
WHERE [CompanyId] = @companyId AND [OrderId] = @orderId";

    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopShipment>(Sql, new { companyId, orderId }).ToList();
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
    private const string Sql = @"
SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
FROM [{{schema}}].[ShopShipments]
WHERE [Status] = @delivered";

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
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
    private const string Sql = @"
SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
FROM [{{schema}}].[ShopShipments]
WHERE [Status] < @shipped";

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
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
    private const string Sql = @"
SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [CustomerId] = @customerId";

    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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
    private const string Sql = @"
SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [PlacedAt] >= @since";

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Data;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder> orders, int count)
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
    private const string Sql = @"
SELECT [CustomerId], [Name], [Notes]
FROM [{{schema}}].[ShopCustomers]
WHERE [Notes] IS NOT NULL";

    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        return connection.Query<ShopCustomer>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is used by the input but not defined in it. I defined it in ShipmentStatus.cs as a byte enum with Pending = 0, Shipped = 1, Delivered = 2. The numeric values are assumed; the real values must be checked, because the TINYINT comparisons depend on them.",
    "ShopShipment.Status is typed ShipmentStatus, as in the input. Dapper maps the TINYINT column to the byte-based enum; the translation relies on Dapper's enum mapping.",
    "The enum comparisons are sent as byte parameters: Status = Delivered, and Status < Shipped for the unshipped query.",
    "FindFirstOpenOrders cannot be translated to SQL with Dapper, because an IQueryable supplied by the caller cannot be inspected. The parameter keeps the IQueryable<ShopOrder> type, and the filter, ordering and Take run in memory with LINQ. The caller must supply the rows, for example as rows.AsQueryable(). The connection parameter is kept for the uniform signature and is not used. Rows with equal PlacedAt may come back in a different order than the database's ORDER BY, because the source order for ties is unspecified.",
    "No global query filters are known. FindAllOrdersOfCustomer therefore uses the plain WHERE clause, and IgnoreQueryFilters has no effect on it.",
    "The DbContext configuration is unknown, so no other filters, value conversions or mappings are assumed.",
    "FindRecentOrders passes since as a DbType.DateTime2 parameter, to match the datetime2 comparison that Entity Framework produces, and not the default datetime mapping of a DateTime value.",
    "The SQL selects explicit column lists. Queries have no ORDER BY, as in the source, so row order is unspecified in both.",
    "Entity files drop the Entity Framework-only [PrimaryKey] attribute and the Microsoft.EntityFrameworkCore using. The [Table], [Key] and [Column] attributes from System.ComponentModel.DataAnnotations are kept, with the {{schema}} placeholder in the table attributes.",
    "ShopCustomer.Name is initialized to string.Empty to avoid nullable warnings on a non-nullable property. The database column is NOT NULL, so the value is always replaced when a row is read.",
    "Query class names carry a Query suffix, because a member cannot have the same name as its enclosing type. The method names match the source methods.",
    "Implicit usings System, System.Collections.Generic and System.Linq are not repeated in the files. Other usings are included where needed: Dapper and System.Data for the query files, and System.Data for FindFirstOpenOrders, which does not use Dapper.",
    "Every query file runs its SQL with Dapper, except FindFirstOpenOrders, which runs in memory as described above.",
    "The {{schema}} placeholder is written literally in the SQL text as well as in the table attributes. It is not an interpolation hole, so it is replaced textually before compilation."
  ]
}
```