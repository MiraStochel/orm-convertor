FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public enum ShipmentStatus
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}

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
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQueries
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.CompanyId = @companyId AND s.OrderId = @orderId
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

public static class FindDeliveredShipmentsQueries
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.Status = @status
            """;

        return connection.Query<ShopShipment>(
            sql,
            new { status = (int)ShipmentStatus.Delivered }).ToList();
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

public static class FindUnshippedShipmentsQueries
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.Status < @shippedStatus
            """;

        return connection.Query<ShopShipment>(
            sql,
            new { shippedStatus = (int)ShipmentStatus.Shipped }).ToList();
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

public static class FindAllOrdersOfCustomerQueries
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.CustomerId = @customerId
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
using System.Globalization;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQueries
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.PlacedAt >= CONVERT(datetime2(7), @since, 126)
            """;

        var sinceText = since.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff", CultureInfo.InvariantCulture);

        return connection.Query<ShopOrder>(sql, new { since = sinceText }).ToList();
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

public static class FindFirstOpenOrdersQueries
{
    public static List<ShopOrder> FindFirstOpenOrders(
        IDbConnection connection,
        IQueryable<ShopOrder> orders,
        int count)
    {
        _ = orders;

        const string sql = """
            SELECT TOP (@count) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.IsCancelled = 0
            ORDER BY o.PlacedAt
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

public static class FindCustomersWithNotesQueries
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.Notes
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Notes IS NOT NULL
            """;

        return connection.Query<ShopCustomer>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact version not exposed in this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus was referenced but not declared in the supplied input. It is assumed to be an EF Core integer-mapped enum ordered as Pending = 0, Shipped = 1, Delivered = 2.",
    "No global query filters or value converters are assumed beyond what appears in the supplied code; IgnoreQueryFilters in FindAllOrdersOfCustomer therefore contributes no additional predicate, and other queries have no implicit filters.",
    "FindFirstOpenOrders keeps the source parameter orders to preserve the required signature, but Dapper cannot translate an arbitrary IQueryable. It is assumed that orders represents the ShopOrders table without additional caller-composed filtering; the method queries that table and applies the explicitly written filter, ordering and count.",
    "The database columns are assumed to follow EF Core's default property-name and enum-to-integer mapping, with DateTime mapped as datetime2(7).",
    "For FindRecentOrders, since is converted to an invariant ISO-8601 string and then to datetime2(7) in T-SQL so that Dapper's default DateTime parameter handling does not reduce precision compared with EF Core."
  ]
}
```