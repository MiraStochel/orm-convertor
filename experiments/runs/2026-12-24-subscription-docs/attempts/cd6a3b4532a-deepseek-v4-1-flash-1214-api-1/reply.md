FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public enum ShipmentStatus
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2,
    Cancelled = 3
}

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public static List<ShopShipment> FindShipmentsOfOrder(
        IDbConnection connection,
        int companyId,
        int orderId)
    {
        const string sql = """
            SELECT
                ShipmentId,
                CompanyId,
                OrderId,
                CAST(Status AS int) AS Status,
                ShippedAt
            FROM [{{schema}}].[ShopShipments]
            WHERE CompanyId = @companyId AND OrderId = @orderId
            """;

        return connection.Query<ShopShipment>(
            sql,
            new { companyId, orderId }).ToList();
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
            SELECT
                ShipmentId,
                CompanyId,
                OrderId,
                CAST(Status AS int) AS Status,
                ShippedAt
            FROM [{{schema}}].[ShopShipments]
            WHERE Status = @status
            """;

        return connection.Query<ShopShipment>(
            sql,
            new { status = (byte)ShipmentStatus.Delivered }).ToList();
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
            SELECT
                ShipmentId,
                CompanyId,
                OrderId,
                CAST(Status AS int) AS Status,
                ShippedAt
            FROM [{{schema}}].[ShopShipments]
            WHERE Status < @status
            """;

        return connection.Query<ShopShipment>(
            sql,
            new { status = (byte)ShipmentStatus.Shipped }).ToList();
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
    public static List<ShopOrder> FindAllOrdersOfCustomer(
        IDbConnection connection,
        int customerId)
    {
        const string sql = """
            SELECT
                CompanyId,
                OrderId,
                CustomerId,
                PlacedAt,
                IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE CustomerId = @customerId
            """;

        return connection.Query<ShopOrder>(
            sql,
            new { customerId }).ToList();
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
    public static List<ShopOrder> FindRecentOrders(
        IDbConnection connection,
        DateTime since)
    {
        const string sql = """
            SELECT
                CompanyId,
                OrderId,
                CustomerId,
                PlacedAt,
                IsCancelled
            FROM [{{schema}}].[ShopOrders]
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(
        IDbConnection connection,
        IQueryable<ShopOrder> orders,
        int count)
    {
        const string sql = """
            SELECT
                CompanyId,
                OrderId,
                CustomerId,
                PlacedAt,
                IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE IsCancelled = 0
            ORDER BY PlacedAt
            """;

        var candidates = connection.Query<ShopOrder>(sql).ToList();

        if (orders is null)
        {
            return candidates.Take(count).ToList();
        }

        var allowed = orders
            .Select(o => (o.CompanyId, o.OrderId))
            .ToHashSet();

        return candidates
            .Where(o => allowed.Contains((o.CompanyId, o.OrderId)))
            .Take(count)
            .ToList();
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
            SELECT
                CustomerId,
                Name,
                Notes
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
  "model": "unspecified (the interface did not provide a model name or version)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The ShipmentStatus enum is referenced but not declared in the input. It is assumed to be Pending = 0, Shipped = 1, Delivered = 2, Cancelled = 3.",
    "No global EF Core query filters were supplied for the entities, apart from any filtering already carried by the supplied IQueryable in FindFirstOpenOrders.",
    "FindFirstOpenOrders enumerates the supplied IQueryable only to preserve any filtering already applied to it, intersects those keys with the Dapper result, and then applies ordering and Take semantics.",
    "The SQL Server datetime2 parameter for FindRecentOrders is bound explicitly as DbType.DateTime2 so that sub-millisecond DateTime values are not rounded by a datetime parameter.",
    "Rows whose PlacedAt values are tied have no defined relative order beyond the ORDER BY PlacedAt used by the source query and the translated SQL."
  ]
}
```