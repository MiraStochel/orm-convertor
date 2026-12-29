FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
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

FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public int ShipmentId { get; set; }

    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public byte Status { get; set; }

    public DateTime? ShippedAt { get; set; }

}
```

FILE: FindShipmentsOfOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
{
    return connection.Query<ShopShipment>(
        """
        SELECT *
        FROM {{schema}}.ShopShipments AS s
        WHERE s.CompanyId = @companyId AND s.OrderId = @orderId
        """, new { companyId, orderId }).ToList();
}
}
```

FILE: FindDeliveredShipmentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
// The number behind ShipmentStatus.Delivered. The input does not declare the enumeration: this value is assumed.
private const byte ShipmentStatus_Delivered = 2;

public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
{
    return connection.Query<ShopShipment>(
        """
        SELECT *
        FROM {{schema}}.ShopShipments AS s
        WHERE s.Status = @ShipmentStatus_Delivered
        """, new { ShipmentStatus_Delivered }).ToList();
}
}
```

FILE: FindUnshippedShipmentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
// The number behind ShipmentStatus.Shipped. The input does not declare the enumeration: this value is assumed.
private const byte ShipmentStatus_Shipped = 1;

public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
{
    return connection.Query<ShopShipment>(
        """
        SELECT *
        FROM {{schema}}.ShopShipments AS s
        WHERE s.Status < @ShipmentStatus_Shipped
        """, new { ShipmentStatus_Shipped }).ToList();
}
}
```

FILE: FindAllOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
{
    return connection.Query<ShopOrder>(
        """
        SELECT *
        FROM {{schema}}.ShopOrders AS s
        WHERE s.CustomerId = @customerId
        """, new { customerId }).ToList();
}
}
```

FILE: FindRecentOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
{
    // Sent as datetime2, as Entity Framework Core sends it; the default, datetime, would round the value.
    var parameters = new DynamicParameters();
    parameters.Add("since", since, DbType.DateTime2);

    // IsCancelled = 0 stands for the global query filter of ShopOrder. The input does not declare the filter: it is assumed.
    return connection.Query<ShopOrder>(
        """
        SELECT *
        FROM {{schema}}.ShopOrders AS o
        WHERE o.IsCancelled = 0 AND o.PlacedAt >= @since
        """, parameters).ToList();
}
}
```

FILE: FindFirstOpenOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
// The source method also takes IQueryable<ShopOrder> orders; it is assumed to be the whole table ShopOrders.
public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
{
    return connection.Query<ShopOrder>(
        """
        SELECT TOP (@count) *
        FROM {{schema}}.ShopOrders AS o
        WHERE o.IsCancelled = 0
        ORDER BY o.PlacedAt
        """, new { count }).ToList();
}
}
```

FILE: FindCustomersWithNotesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
{
    return connection.Query<ShopCustomer>(
        """
        SELECT *
        FROM {{schema}}.ShopCustomers AS c
        WHERE c.Notes IS NOT NULL
        """).ToList();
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
    "The interface supplied the user's email address; it was not used in the translation.",
    "The interface supplied a system prompt with the agent identity, a note on output speed for time estimates, the working directory, platform, shell and operating system, the model name and the current date; only the model name was used, for this report."
  ],
  "assumptions": [
    "FindDeliveredShipments: the input does not hold the number of ShipmentStatus.Delivered, because the enumeration ShipmentStatus is declared nowhere in it. The value 2 is a guess, from an assumed declaration Pending = 0, Shipped = 1, Delivered = 2. If the real number differs, the query returns wrong rows; correct the constant ShipmentStatus_Delivered in the query file.",
    "FindUnshippedShipments: the input does not hold the number of ShipmentStatus.Shipped, for the same reason. The value 1 is a guess, from the same assumed declaration. If the real number differs (for example because a further status stands before Shipped), the query returns wrong rows; correct the constant ShipmentStatus_Shipped in the query file.",
    "FindDeliveredShipments, FindUnshippedShipments: the source methods take no parameter, so the parameters the program had added for the enumeration values were removed and the values are constants of the query classes.",
    "ShopShipment.Status stays a byte, the stored value of the TINYINT column, because the members of ShipmentStatus are not known.",
    "FindRecentOrders: the input does not hold the global query filter of ShopOrder. That one exists is inferred from IgnoreQueryFilters() in FindAllOrdersOfCustomer; the DbContext configuration is not given. The filter is assumed to be !IsCancelled, written as IsCancelled = 0, because IsCancelled is the only flag of the entity. If there is no filter, or a different one (for example on CompanyId), the query returns wrong rows.",
    "FindRecentOrders: the parameter since is sent as DbType.DateTime2, as Entity Framework Core sends it, so that it is not rounded to the precision of datetime.",
    "FindFirstOpenOrders: the input does not hold what the caller passes as orders, an IQueryable<ShopOrder>. It is assumed to be ctx.ShopOrders without a further condition or ordering. An IQueryable cannot be carried into an SQL text run by Dapper, so the parameter orders is left out of the method, which takes the connection and count.",
    "FindFirstOpenOrders: the assumed global query filter of ShopOrder is the same condition as the query's own !IsCancelled, so it is written once.",
    "FindFirstOpenOrders: the source orders by PlacedAt alone, so which of several orders with an equal PlacedAt come first, or fall within the first count, is not determined in the source or in the translation; no tie-breaker was added.",
    "FindAllOrdersOfCustomer: the reservation needs no correction. IgnoreQueryFilters() switches the global filter off, and the SQL text applies none, so it returns all orders of the customer, as the source does.",
    "ShopShipment and ShopCustomer are assumed to have no global query filter, because nothing in the input points to one.",
    "The files SqlQuery.sql to SqlQuery5.sql of the program were left out: the task allows only the roles CSharpEntity and CSharpQuery, and the files only repeated the SQL texts of the query classes.",
    "Nothing was compiled or run for this answer."
  ]
}
```