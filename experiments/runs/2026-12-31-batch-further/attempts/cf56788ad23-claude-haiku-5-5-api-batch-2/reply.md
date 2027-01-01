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
            WHERE s.Status = @status";

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Delivered }).ToList();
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
            WHERE s.Status < @status";

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Shipped }).ToList();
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
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder> orders, int count)
    {
        const string sql = @"
            SELECT TOP (@count) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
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
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Notes IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is referenced by the input but not defined in it. I defined it in Shop.cs as byte with the members Pending = 0, Shipped = 1, Delivered = 2. The numeric values are guesses; if the application's enum uses other values, change the enum. The queries use the enum members cast to byte, so they follow the enum definition.",
    "The byte underlying type matches the TINYINT column, so Dapper can map Status to the enum without conversion.",
    "FindFirstOpenOrders receives an IQueryable<ShopOrder> that Dapper cannot execute. I kept the parameter, as the call convention requires, but it is not used. The query runs over the whole ShopOrders table, which corresponds to passing ctx.ShopOrders as orders. A filtered base set cannot be translated and would diverge silently.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Rows with equal PlacedAt have no defined order in either version, so ties may differ.",
    "FindFirstOpenOrders uses TOP (@count), the SQL Server form of Take(count).",
    "FindRecentOrders passes since through DynamicParameters with DbType.DateTime2 instead of an anonymous object. A plain DateTime is sent as datetime, which rounds to about 3 ms and could change the comparison. DateTime2 matches the datetime2 parameter that EF Core sends.",
    "The input has no query filters, so IgnoreQueryFilters in FindAllOrdersOfCustomer has no effect and the SQL has no extra filter.",
    "c.Notes != null is translated as Notes IS NOT NULL, and the Status comparisons as < and = on the tinyint column, with the same meaning.",
    "Each query selects explicit columns that match the entity properties, and every table name is written as [{{schema}}].[Table] with brackets.",
    "Each query class is named after its source file, as in the worked example (for example FindRecentOrdersQuery), and each method keeps the source method name.",
    "The entity classes drop the EF attributes, since Dapper needs none. The nullable reference types follow the input: Notes and ShippedAt are nullable, and the other strings are not.",
    "Duplicate using directives in the query files are harmless and are kept so that each file is self-contained.",
    "No projection queries exist in the input, so every query returns the entity class."
  ]
}
```