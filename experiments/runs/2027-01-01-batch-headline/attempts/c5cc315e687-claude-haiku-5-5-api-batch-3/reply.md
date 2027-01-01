FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

public class ShopShipment
{
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}

public enum ShipmentStatus : byte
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
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
            ORDER BY [ShipmentId]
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
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] = @status
            ORDER BY [ShipmentId]
            """;

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Delivered }).ToList();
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
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] < @status
            ORDER BY [ShipmentId]
            """;

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Shipped }).ToList();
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
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            ORDER BY [CompanyId], [OrderId]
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
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] >= @since
            ORDER BY [CompanyId], [OrderId]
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT [CustomerId], [Name], [Notes]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Notes] IS NOT NULL
            ORDER BY [CustomerId]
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
    "The enum ShipmentStatus is used by the input but not defined in it. I defined it in ShopShipment.cs as byte-based (matching TINYINT) with assumed values Pending=0, Packed=1, Shipped=2, Delivered=3. Only Delivered and Shipped are used by the queries; the order of the values is assumed so that Status < Shipped means 'not yet shipped'. If the real enum differs, these values must be changed to match.",
    "Entity classes are plain classes with no data annotations (no [Table], [Key] or [PrimaryKey]), as the form requests. Dapper does not need them. The schema {{schema}} is written in every SQL text instead.",
    "Column names equal property names, so Dapper's default mapping is sufficient; no type handlers or type maps are used.",
    "Every SQL text has an explicit ORDER BY on the primary key (or the composite key) because the source LINQ has no OrderBy. Row sets are unchanged; only the row order is made deterministic.",
    "FindFirstOpenOrders cannot be translated to SQL: Dapper cannot compose an IQueryable. The parameter 'orders' is therefore an IEnumerable<ShopOrder> that the caller supplies (for example all ShopOrders rows), and the filter, ordering and Take(count) are applied in memory with LINQ, as the source does on its queryable. This method runs no SQL, and its connection parameter is unused. OrderBy is stable in memory, while the EF translation of ties on PlacedAt is unspecified.",
    "FindRecentOrders passes 'since' through DynamicParameters with DbType.DateTime2 instead of an anonymous object. SqlClient would otherwise infer the datetime type for a DateTime value, which rounds differently from the datetime2 parameter that EF Core sends. Comparison against DATETIME2(3) therefore matches EF.",
    "FindAllOrdersOfCustomer: IgnoreQueryFilters() has no effect because the model defines no global query filters, so the translation applies no filter.",
    "Status is read as tinyint and mapped to the enum by Dapper; the enum value is passed as a byte parameter.",
    "ShopCustomer.Name is NOT NULL and typed string, initialized to string.Empty. Notes is string? and is read as null when the column is NULL.",
    "The query class names carry the suffix 'Query' (for example FindRecentOrdersQuery) because a C# type cannot share its name with a member of the same type. The method names are the source names.",
    "Implicit usings (System, System.Collections.Generic, System.Linq) are not repeated in any file. Each file carries Dapper and System.Data only when it uses them.",
    "Query results are returned with ToList(); Dapper's buffered Query is used, so the connection is not held open by the result."
  ]
}
```