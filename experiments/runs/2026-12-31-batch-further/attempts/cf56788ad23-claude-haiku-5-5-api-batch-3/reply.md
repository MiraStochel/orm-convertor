FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
            FROM [{{schema}}].[ShopShipments] AS s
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
            FROM [{{schema}}].[ShopShipments] AS s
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
            FROM [{{schema}}].[ShopShipments] AS s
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
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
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
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.PlacedAt >= @since";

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
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Notes IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is referenced by the input but not defined in it. It is defined here in Shop.cs as 'enum ShipmentStatus : byte' with Pending = 0, Shipped = 1, Delivered = 2. These numeric values are guesses; they must equal the stored codes the source enum uses, or FindDeliveredShipments and FindUnshippedShipments will return different rows.",
    "The byte backing follows from the TINYINT column. Dapper maps the tinyint column to the enum property via its enum support.",
    "Query classes are named with a Query suffix (e.g. FindShipmentsOfOrderQuery) because a class cannot share its name with its method. Files are named after their classes, as in the worked example.",
    "The schema is written in square brackets around {{schema}} in every SQL text, so the placeholder is substituted inside brackets.",
    "FindShipmentsOfOrder, FindDeliveredShipments, FindUnshippedShipments, FindAllOrdersOfCustomer, FindCustomersWithNotes: the parameters are passed as anonymous objects, and the enum comparisons use (byte) casts of the enum values as parameters.",
    "IgnoreQueryFilters in FindAllOrdersOfCustomer has no effect: the input defines no global query filters, so the translation applies none.",
    "FindRecentOrders sends 'since' as DbType.DateTime2 through DynamicParameters rather than as an anonymous object. This matches EF Core's datetime2 mapping of DateTime and avoids the rounding to 1/300 s that a datetime parameter would cause in the comparison with the DATETIME2(3) column. This is the one deviation from the 'connection.Query<TRow>(sql, new { ... })' form.",
    "FindFirstOpenOrders: Dapper cannot execute an IQueryable, so the parameter 'orders' is translated as IEnumerable<ShopOrder>, and the filter, the ordering and the Take are applied in memory with LINQ to Objects. The caller must pass the order rows the source query would start from. The connection parameter is unused by this method, and no SQL is run.",
    "FindFirstOpenOrders: in-memory OrderBy is stable, while SQL Server's ORDER BY on PlacedAt leaves ties in undefined order. A negative count gives an empty list in LINQ, whereas the source's SQL TOP would fail. Both points matter only for duplicate PlacedAt values or a negative count.",
    "No ORDER BY is added to the SQL of the other queries, as the source EF queries have none; the row order is the order the server returns.",
    "Non-nullable string properties (Name, Notes-free columns) are declared as in the input; the compiler may emit nullability warnings, which are not errors.",
    "Nothing in the input defines the table names beyond the given {{schema}} placeholder, so every table is read from [{{schema}}] as stated in the task."
  ]
}
```