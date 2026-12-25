FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// The input uses this enum but does not declare it: the member values are an assumption (see the report).
public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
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

FILE: FindShipmentsOfOrderQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM {{schema}}.ShopShipments AS s
            WHERE s.CompanyId = @companyId AND s.OrderId = @orderId";

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipmentsQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM {{schema}}.ShopShipments AS s
            WHERE s.Status = @delivered";

        return connection.Query<ShopShipment>(sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipmentsQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM {{schema}}.ShopShipments AS s
            WHERE s.Status < @shipped";

        return connection.Query<ShopShipment>(sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomerQuery.cs | CSharpQuery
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
        // The source calls IgnoreQueryFilters(): cancelled orders are included.
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.CustomerId = @customerId";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrdersQuery.cs | CSharpQuery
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
        // "o.IsCancelled = 0" stands for the global query filter that the input implies
        // but does not show (see the report).
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.IsCancelled = 0 AND o.PlacedAt >= @since";

        // Dapper sends a DateTime as datetime by default, which rounds to 1/300 s;
        // datetime2 keeps the exact value, as Entity Framework Core does.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrdersQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT TOP (@count) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.IsCancelled = 0
            ORDER BY o.PlacedAt";

        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotesQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT c.CustomerId, c.Name, c.Notes
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Notes IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address in a system reminder; it was not used.",
    "The interface supplied system instructions with environment details (working directory, operating system, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "UNVERIFIED, affects results: the enum ShipmentStatus is used by the input but not declared in it. It is declared in Shop.cs as Pending = 0, Shipped = 1, Delivered = 2. Only the names Shipped and Delivered come from the input; the name Pending and all the numeric values are guesses. If the real values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows until the enum in Shop.cs is corrected; both queries take their values from it, so no SQL has to change.",
    "The underlying type of ShipmentStatus is byte, because the column Status is TINYINT, and no value converter is configured for it.",
    "UNVERIFIED, affects results: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which implies a global query filter on ShopOrder in the DbContext configuration, but the input does not show one. The filter is assumed to be !IsCancelled, so FindRecentOrders contains 'o.IsCancelled = 0'. If there is no such filter, that condition must be removed; if the filter is a different one, it must be replaced and also added to FindFirstOpenOrders.",
    "No query filter is assumed on ShopShipment or ShopCustomer, as nothing in the input points to one.",
    "The parameter 'orders' (IQueryable<ShopOrder>) of FindFirstOpenOrders has no counterpart in Dapper and is dropped: the method takes the connection and 'count'. The queryable is assumed to be the unrestricted ctx.ShopOrders; any condition the caller had already composed into it is not visible in the input and is not reproduced.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Where several orders share the same PlacedAt, their order, and which of them fall within the first 'count' rows, is not determined in either version; no tie-breaker was added.",
    "The parameter 'since' is sent explicitly as datetime2, because Dapper's default for DateTime is datetime, which rounds to 1/300 of a second and could change the result of the comparison.",
    "The input shows the queries as bare methods without a class. Each is placed in a static class named after the method with the suffix 'Query', since a C# member cannot have the name of its enclosing class.",
    "The non-nullable string property Name is kept as in the input without an initializer; this gives at most a nullable warning (CS8618), assumed not to be treated as an error.",
    "The code was not compiled or run."
  ]
}
```