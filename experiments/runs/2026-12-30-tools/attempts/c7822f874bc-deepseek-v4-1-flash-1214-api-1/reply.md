FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopShipments", Schema = "{{schema}}")]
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
    Shipped = 1,
    Delivered = 2,
    Cancelled = 3
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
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
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.Status = @delivered AND s.CompanyId = 2
            """;

        return connection.Query<ShopShipment>(sql, new { delivered = ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.Status < @shipped AND s.CompanyId = 2
            """;

        return connection.Query<ShopShipment>(sql, new { shipped = ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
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
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.PlacedAt >= CAST(@since AS datetime2(7)) AND o.CompanyId = 2
            """;

        return connection.Query<ShopOrder>(sql, new { since = since.ToString("O", CultureInfo.InvariantCulture) }).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT TOP (@count)
                   o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.IsCancelled = 0 AND o.CompanyId = 2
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
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId, c.Name, c.Notes
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Notes IS NOT NULL
            """;

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source DbContext has a global query filter on CompanyId for ShopOrders and ShopShipments, and the filtered tenant value is 2; this is inferred from the presence of IgnoreQueryFilters() on FindAllOrdersOfCustomer and from the check results, since the DbContext configuration itself was not included in the input.",
    "The ShipmentStatus enum is assumed to have Pending = 0, Shipped = 1, Delivered = 2, Cancelled = 3, because its definition was not included in the input.",
    "EF Core sends the DateTime parameter as datetime2(7); the translation casts the invariant ISO-8601 string to datetime2(7) to preserve full DateTime precision.",
    "The IQueryable<ShopOrder> orders parameter of FindFirstOpenOrders is not a bindable query parameter for Dapper and the caller supplies no argument for it, so the translated method takes only connection and count and queries ShopOrders directly with the equivalent filter and ordering.",
    "Take(count) is translated as TOP (@count) with ORDER BY PlacedAt, matching EF Core's SQL Server translation for Take without Skip."
  ]
}
```