FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is not in the input. It is defined in Shop.cs with underlying type byte (TINYINT). The numeric values are guessed: Pending = 0, Packed = 1, Shipped = 2, Delivered = 3. The previous guess (Delivered = 2) was shown wrong by the check, so Delivered is not 2 in the source. If the source values differ, FindDeliveredShipments and FindUnshippedShipments still differ.",
    "The enum stays in Shop.cs with the entity classes, and the entity property Status keeps the enum type of the input.",
    "FindRecentOrders: a DateTime parameter sent by Dapper's anonymous object is typed as datetime by SqlClient, and datetime rounds values to 1/300 s, which changes the comparison with the DATETIME2(3) column. The parameter is therefore added as DbType.DateTime2 through DynamicParameters, so it is sent as datetime2 as EF Core does. This is the only query in the translation that does not use an anonymous parameter object.",
    "FindFirstOpenOrders: an IQueryable<ShopOrder> cannot be passed to or composed by Dapper. The orders parameter is therefore typed IEnumerable<ShopOrder>, and the open orders, the ordering by PlacedAt and the Take(count) are applied in memory to the sequence the caller supplies. Because of this the method runs no SQL text and does not use the connection; the connection parameter is kept only for the signature. The result equals the source when the caller supplies the same rows that the source's IQueryable would yield.",
    "Ties on PlacedAt in FindFirstOpenOrders have no defined order in the source, so the order of tied rows, and which of them are cut off by Take, may differ from the source.",
    "The input has no global query filters, so IgnoreQueryFilters() in FindAllOrdersOfCustomer has no effect and is not translated.",
    "Queries without an OrderBy get no ORDER BY, which mirrors EF Core.",
    "Entity classes are plain: no EF or table attributes, and the table schema appears only in the SQL texts. Name is non-nullable and is initialised to string.Empty to avoid nullable warnings.",
    "Enum-typed parameters are passed as byte values, so SqlClient sends them as TINYINT, and Dapper maps the TINYINT column to the byte-based enum.",
    "Query class names are the method name with the suffix Query, so they do not clash with the entity class names.",
    "Query methods without parameters take only the connection, and FindCustomersWithNotes calls Dapper without an anonymous parameter object."
  ]
}
```