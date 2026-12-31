FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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

public enum ShipmentStatus
{
    Unshipped = 0,
    Shipped = 1,
    Delivered = 2
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    private const string Sql = """
        SELECT
            [ShipmentId],
            [CompanyId],
            [OrderId],
            CAST([Status] AS INT) AS [Status],
            [ShippedAt]
        FROM {{schema}}.[ShopShipments]
        WHERE [CompanyId] = @companyId
          AND [OrderId] = @orderId;
        """;

    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopShipment>(Sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    private const string Sql = """
        SELECT
            [ShipmentId],
            [CompanyId],
            [OrderId],
            CAST([Status] AS INT) AS [Status],
            [ShippedAt]
        FROM {{schema}}.[ShopShipments]
        WHERE [Status] = @status;
        """;

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { status = (int)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    private const string Sql = """
        SELECT
            [ShipmentId],
            [CompanyId],
            [OrderId],
            CAST([Status] AS INT) AS [Status],
            [ShippedAt]
        FROM {{schema}}.[ShopShipments]
        WHERE [Status] < @status;
        """;

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { status = (int)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    private const string Sql = """
        SELECT
            [CompanyId],
            [OrderId],
            [CustomerId],
            [PlacedAt],
            [IsCancelled]
        FROM {{schema}}.[ShopOrders]
        WHERE [CustomerId] = @customerId;
        """;

    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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
    private const string Sql = """
        SELECT
            [CompanyId],
            [OrderId],
            [CustomerId],
            [PlacedAt],
            [IsCancelled]
        FROM {{schema}}.[ShopOrders]
        WHERE [PlacedAt] >= @since;
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        return connection.Query<ShopOrder>(Sql, new { since }).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    private const string Sql = """
        SELECT TOP (@count)
            [CompanyId],
            [OrderId],
            [CustomerId],
            [PlacedAt],
            [IsCancelled]
        FROM {{schema}}.[ShopOrders]
        WHERE [IsCancelled] = 0
        ORDER BY [PlacedAt];
        """;

    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        return connection.Query<ShopOrder>(Sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    private const string Sql = """
        SELECT
            [CustomerId],
            [Name],
            [Notes]
        FROM {{schema}}.[ShopCustomers]
        WHERE [Notes] IS NOT NULL;
        """;

    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        return connection.Query<ShopCustomer>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4 (claude-opus-4-1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is used by the input but never defined in it, so it had to be invented. It is placed in Shop.cs with explicit values Unshipped = 0, Shipped = 1, Delivered = 2. Only the relative order matters for the two status queries: 'Status == ShipmentStatus.Delivered' becomes 'Status = 2' and 'Status < ShipmentStatus.Shipped' becomes 'Status < 1', i.e. status 0. If the real enum numbers the members differently, the numbers in those two queries follow the assumed values.",
    "The TINYINT column [Status] is read through CAST([Status] AS INT) in every SELECT that maps ShopShipment, so that the value reaches the ShipmentStatus property (underlying type int) as an INT and Dapper's conversion is deterministic. The values are unchanged; only the wire type is widened.",
    "Status values sent to the server are passed as int parameters ((int)ShipmentStatus.Delivered, (int)ShipmentStatus.Shipped) rather than as enum parameters, because Dapper's default settings do not guarantee a conversion of enum parameters to their underlying type.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> orders parameter in the source. That parameter only names the query source (the ShopOrders table) and has no Dapper counterpart, so it was dropped; the translated method is FindFirstOpenOrders(IDbConnection connection, int count) and queries {{schema}}.[ShopOrders] directly.",
    "IgnoreQueryFilters() in FindAllOrdersOfCustomer is a no-op here: the input configures no global query filter, so the translation is a plain filtered SELECT on {{schema}}.[ShopOrders].",
    "Take(count) after OrderBy(PlacedAt) is written as SELECT TOP (@count) ... ORDER BY [PlacedAt]; rows with equal PlacedAt come back in an arbitrary order, as in the source.",
    "'!o.IsCancelled' is written as [IsCancelled] = 0, and 'c.Notes != null' as [Notes] IS NOT NULL.",
    "The schema placeholder {{schema}} is written in front of every table name in all SQL texts and in no other place; nothing in the translation creates, alters or drops anything.",
    "Entity property types follow the input columns: DATETIME2(3) to DateTime and DateTime?, BIT to bool, INT to int, NVARCHAR to string (Name is non-nullable and initialised with null! to satisfy nullable reference types without a warning).",
    "The file-level using directives repeat System, System.Collections.Generic and System.Linq, which the caller also supplies implicitly; the duplication is harmless at compile time.",
    "No tool, web access, repository, file or external context was used; everything above comes from this message alone."
  ]
}
```