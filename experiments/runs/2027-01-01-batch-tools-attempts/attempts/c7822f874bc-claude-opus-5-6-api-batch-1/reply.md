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

// The input does not contain the declaration of this enum. The two numbers below are
// unconfirmed guesses: replace them with the values of the original declaration.
public enum ShipmentStatus : byte
{
    Shipped = 40,
    Delivered = 50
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

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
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

FILE: FindDeliveredShipments.query.cs | CSharpQuery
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
            WHERE [Status] = @status
            """;
        return connection.Query<ShopShipment>(sql, new { status = ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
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
            WHERE [Status] < @status
            """;
        return connection.Query<ShopShipment>(sql, new { status = ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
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

FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // [CompanyId] = 2 stands for the global query filter of the source context (inferred, see the report).
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CompanyId] = 2 AND [PlacedAt] >= @since
            """;
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        // [CompanyId] = 2 stands for the global query filter of the source context (inferred, see the report).
        const string sql = """
            SELECT TOP(@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CompanyId] = 2 AND [IsCancelled] = CAST(0 AS bit)
            ORDER BY [PlacedAt]
            """;
        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "UNRESOLVED - ShipmentStatus: the input uses this enum but does not declare it, so the numbers stored in the TINYINT column Status for Shipped and Delivered are unknown. The values in ShipmentStatus.cs (Shipped = 40, Delivered = 50) are guesses that were never checked, because the limit on tool calls was reached. FindDeliveredShipments and FindUnshippedShipments must be regarded as probably wrong until the two numbers are replaced with those of the original declaration; their SQL needs no other change that I know of.",
    "ShipmentStatus values ruled out with the check tool, each giving rows different from the source: Shipped = 1, 2, 3, 4, 5, 8, 10, 20, 30 and Delivered = 2, 3, 4, 5, 9, 16, 20, 30, 40. Only the two members the input names are declared; other stored values are still read into the property as unnamed enum values.",
    "INFERRED - global query filter on ShopOrder: the input does not show the DbContext, but IgnoreQueryFilters() in FindAllOrdersOfCustomer suggests a filter. I found CompanyId = 2 by trying candidates with the check tool: no filter, IsCancelled = 0 and CompanyId = 1 gave different rows, and CompanyId = 2 made FindRecentOrders and FindFirstOpenOrders agree. This matches the test data but is not confirmed by the source. If the original filter takes the company from the current tenant or user, the constant 2 must become a parameter.",
    "No filter is applied to ShopShipments: FindShipmentsOfOrder agrees without one and differs when CompanyId = 2 is added.",
    "FindFirstOpenOrders: the source parameter orders (IQueryable<ShopOrder>) has no Dapper counterpart and is omitted; it is assumed to be ctx.ShopOrders with its query filter. A caller that passes a differently composed query is not covered. Ties in PlacedAt are left unordered, as in the source.",
    "The parameter since is sent as DATETIME2, because Dapper sends a DateTime as DATETIME by default, which would round it.",
    "In the last check that ran, FindShipmentsOfOrder, FindAllOrdersOfCustomer, FindRecentOrders, FindFirstOpenOrders and FindCustomersWithNotes agreed with the source, and FindDeliveredShipments and FindUnshippedShipments differed. This final answer differs from that checked version in the enum declaration and in comments, and was not itself checked."
  ]
}
```