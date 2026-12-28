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
public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
{
    // ASSUMPTION: the input does not declare the enumeration ShipmentStatus.
    // The stored value of ShipmentStatus.Delivered is assumed to be 2
    // (Pending = 0, Shipped = 1, Delivered = 2). Set the real value here.
    const byte ShipmentStatus_Delivered = 2;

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
public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
{
    // ASSUMPTION: the input does not declare the enumeration ShipmentStatus.
    // The stored value of ShipmentStatus.Shipped is assumed to be 1
    // (Pending = 0, Shipped = 1, Delivered = 2). Set the real value here.
    const byte ShipmentStatus_Shipped = 1;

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
    // ASSUMPTION: the input does not hold the global query filter of ShopOrder;
    // IgnoreQueryFilters() in FindAllOrdersOfCustomer only reveals that one exists.
    // It is assumed to be "o => !o.IsCancelled", written here as the first predicate.
    // Replace or remove that predicate if the real filter is another one.

    // The parameter is sent as datetime2, as the source sends it; Dapper's default
    // for DateTime is the type datetime, which rounds to 1/300 of a second.
    var parameters = new DynamicParameters();
    parameters.Add("since", since, dbType: DbType.DateTime2);

    return connection.Query<ShopOrder>(
        """
        SELECT *
        FROM {{schema}}.ShopOrders AS o
        WHERE o.IsCancelled = CAST(0 AS bit) AND o.PlacedAt >= @since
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
public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
{
    // ASSUMPTION: the source method starts at the parameter "orders", an
    // IQueryable<ShopOrder> whose content the input does not state. It is assumed
    // to be ctx.ShopOrders, unchanged: the whole table under the global query filter
    // of ShopOrder. That filter is assumed to be "o => !o.IsCancelled", which the
    // predicate of this query already covers. Dapper has no query provider that
    // could take an IQueryable, so the method has no parameter "orders".
    return connection.Query<ShopOrder>(
        """
        SELECT TOP (@count) *
        FROM {{schema}}.ShopOrders AS o
        WHERE o.IsCancelled = CAST(0 AS bit)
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied an account context with the user's email address; it was ignored and is not repeated here.",
    "The interface supplied a description of its environment (working directory, platform, shell, current date, model name); it was ignored except for the model name stated in this report."
  ],
  "assumptions": [
    "Nothing in this answer was compiled or run by me, and no rows were compared with the rows of the source queries.",
    "FindDeliveredShipments: the input does not hold what the query needs. It does not declare the enumeration ShipmentStatus, so the stored value of ShipmentStatus.Delivered is unknown. I assumed Pending = 0, Shipped = 1, Delivered = 2 and wrote 2 as a constant inside the method. The query returns the rows of the source only if the real value is 2. The extra method parameter ShipmentStatus_Delivered of the program was removed, so the method takes only the connection, as the source method takes no parameter; the SQL text is unchanged.",
    "FindUnshippedShipments: the input does not hold what the query needs, for the same reason. The stored value of ShipmentStatus.Shipped is assumed to be 1 and is a constant inside the method. The query returns the rows of the source only if the real value is 1. The extra method parameter ShipmentStatus_Shipped was removed; the SQL text is unchanged.",
    "ShopShipment.Status stays typed byte, the stored TINYINT value, as the program wrote it. The input does not declare ShipmentStatus, and a declaration invented here could contradict or collide with the real one. A comparison with the enumeration values of the source has to compare the numbers.",
    "FindRecentOrders: the input does not hold what the query needs. It contains no DbContext configuration, so the global query filter of ShopOrder is not stated; only IgnoreQueryFilters() in FindAllOrdersOfCustomer indicates that one exists. I assumed the filter is 'o => !o.IsCancelled' and added 'o.IsCancelled = CAST(0 AS bit)' to the WHERE clause. If the real filter is another one (for example one on CompanyId), or if there is none, the rows differ and that predicate has to be replaced or removed.",
    "FindRecentOrders: the parameter since is sent as DbType.DateTime2 through DynamicParameters, because Dapper's default for DateTime is assumed to be DbType.DateTime, which rounds to 1/300 of a second and could change the result of the comparison with the DATETIME2(3) column.",
    "FindFirstOpenOrders: the input does not hold what the query needs. The source method starts at its parameter 'orders', an IQueryable<ShopOrder> whose content the input does not state. I assumed the caller passes ctx.ShopOrders unchanged. If the caller passes anything else (a pre-filtered query, a query with IgnoreQueryFilters, another ordering), the rows differ.",
    "FindFirstOpenOrders: the method has the parameters (IDbConnection connection, int count) and no parameter 'orders', because Dapper has no query provider that could take an IQueryable. This deviates from the rule of one parameter per source parameter. A caller that binds an argument named 'orders' will not find it.",
    "FindFirstOpenOrders: the global query filter of ShopOrder is again assumed to be 'o => !o.IsCancelled', which the query's own predicate already covers. If the real filter is another one, it is missing here.",
    "FindFirstOpenOrders: the SQL orders by PlacedAt only, as the source does. Where several rows share a PlacedAt at the cut of TOP (@count), which of them is returned is undefined in the source and in the translation alike.",
    "FindAllOrdersOfCustomer: reservation reviewed and the query left unchanged. IgnoreQueryFilters() removes the global query filter, so the source reads all rows of ShopOrders with the given CustomerId, which is exactly what the SQL without any filter predicate returns. Leaving the call out loses nothing.",
    "FindShipmentsOfOrder, FindCustomersWithNotes and the three entity classes stand as the program wrote them.",
    "The files SqlQuery.sql to SqlQuery5.sql with the role SqlQuery, which the program emitted, are left out: the form of the task allows only the roles CSharpEntity and CSharpQuery. Their SQL text stands unchanged inside the query files.",
    "The entity classes are plain classes; Dapper has no place to record table name, schema, primary keys, the identity of ShopCustomers.CustomerId or nullability. Table and schema ({{schema}}) stand in the SQL text. SELECT * relies on the column names being equal to the property names, which the given DDL confirms.",
    "The schema placeholder is written unbracketed ({{schema}}.Table) in the new queries, in the style of the program's queries, which ran in that form; this assumes the real schema name is a regular identifier."
  ]
}
```