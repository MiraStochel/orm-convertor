FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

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

FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// The input uses this enum but does not declare it. The numeric values are
// placeholders and are known not to match the source: replace them with the
// values of the original declaration.
public enum ShipmentStatus : byte
{
    Shipped = 1,
    Delivered = 2
}
```

FILE: ShopShipment.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopShipment
{
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}
```

FILE: FindShipmentsOfOrder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

FILE: FindDeliveredShipments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

FILE: FindUnshippedShipments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

FILE: FindAllOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

FILE: FindRecentOrders.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    // The source context seems to apply a global query filter to ShopOrder that the
    // input does not show. Its predicate is missing here and has to be added.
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

FILE: FindFirstOpenOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // The source composes over an IQueryable<ShopOrder> built by its caller. Whatever that
    // queryable or a global query filter restricts is not in the input and is missing here.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT TOP(@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = CAST(0 AS bit)
            ORDER BY [PlacedAt]
            """;
        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
  "model": "Claude (made by Anthropic; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "RESULT: this translation is incomplete. In the check tool, FindShipmentsOfOrder, FindAllOrdersOfCustomer and FindCustomersWithNotes returned the same rows as the source. FindDeliveredShipments, FindUnshippedShipments, FindRecentOrders and FindFirstOpenOrders returned other rows in every variant I tried, and they are still wrong in this answer. The input lacks the information they need.",
    "MISSING, ShipmentStatus: the input uses this enum but does not declare it. Shipped = 1 and Delivered = 2 are placeholders, and the check showed that both give wrong rows. It also rejected 2, 3 and 20 for Shipped and 3, 4 and 30 for Delivered. To fix both shipment queries, put the values of the original declaration into ShipmentStatus.cs; the SQL takes them from there. This assumes the enum is stored as its number, without a value converter. The underlying type byte was chosen to match the TINYINT column.",
    "MISSING, global query filter: IgnoreQueryFilters() in FindAllOrdersOfCustomer suggests that the DbContext defines a query filter on ShopOrder, but the DbContext configuration is not in the input. FindRecentOrders contains only the predicate the input shows. The check rejected that version, and also the versions with the added filters IsCancelled = 0, CompanyId = 1, and both together. I left out any filter rather than invent one; the real predicate has to be added to the WHERE clause.",
    "MISSING, FindFirstOpenOrders: the source composes over an IQueryable<ShopOrder> parameter whose construction is not in the input. The translation reads the whole ShopOrders table. The check rejected this version, the version with the added filter CompanyId = 1, and the version with the key as tie-breaker. The restriction carried by that queryable, or by the global query filter, has to be added to the WHERE clause.",
    "The parameter orders of FindFirstOpenOrders is omitted, because Dapper cannot compose over an IQueryable and the check reported that the caller supplies only count.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does, so the order among equal PlacedAt values is not determined.",
    "FindRecentOrders passes since as DbType.DateTime2, because Dapper would otherwise send a DateTime as datetime and round it to about 3 ms.",
    "I stopped trying values after four calls of check: further guessing would only have fitted the code to the test data, not recovered the missing declarations. The final document was not itself passed to check; it combines query variants that were checked, with comments added and an unused enum member removed."
  ]
}
```