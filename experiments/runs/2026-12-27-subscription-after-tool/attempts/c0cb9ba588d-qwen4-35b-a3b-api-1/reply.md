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
    // ShipmentStatus is not declared in the input; 2 is the assumed value of ShipmentStatus.Delivered.
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(
            """
            SELECT *
            FROM {{schema}}.ShopShipments AS s
            WHERE s.Status = 2
            """).ToList();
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
    // ShipmentStatus is not declared in the input; 1 is the assumed value of ShipmentStatus.Shipped.
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(
            """
            SELECT *
            FROM {{schema}}.ShopShipments AS s
            WHERE s.Status < 1
            """).ToList();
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
        return connection.Query<ShopOrder>(
            """
            SELECT *
            FROM {{schema}}.ShopOrders AS o
            WHERE o.PlacedAt >= @since
            """, new { since }).ToList();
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
    // The source starts from the IQueryable the caller passes; Dapper cannot read one,
    // so the parameter is kept for the calling convention and left unused.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder> orders, int count)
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
  "model": "Claude (Anthropic) - the exact version string is not stated to me in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query FindDeliveredShipments: the input does not declare ShipmentStatus - neither its members nor their numbers - and the source method takes no argument, while the program's method took the parameter ShipmentStatus_Delivered that no source method has. The corrected method takes the connection alone and compares Status with a literal.",
    "Query FindDeliveredShipments: the literal 2 is assumed to be ShipmentStatus.Delivered. The only facts in the input are that Status is a TINYINT column and that Status < ShipmentStatus.Shipped is called 'unshipped'; the smallest declaration order keeping Delivered after Shipped is 0, Shipped = 1, Delivered = 2. If the source declares other numbers, this query returns the wrong rows.",
    "Query FindUnshippedShipments: the same enum and the same assumption - ShipmentStatus.Shipped = 1 - so the query asks for Status < 1; its method likewise takes the connection alone, the source method having no parameter.",
    "ShopShipment.Status stays typed byte, the type of the TINYINT column, as the program wrote it: no file of the answer may hold an enumeration (the roles are entity classes and query files), the framework accepts the mapping as it stands, and the two queries compare the column with numbers rather than with the missing enum.",
    "Query FindRecentOrders: the input states no global query filter on ShopOrder; the program read one into the source from the call to IgnoreQueryFilters() in FindAllOrdersOfCustomer. The predicate of such a filter, if any, is not in the input, so the query applies only PlacedAt >= @since. With no filter it returns the same rows; with one it can return rows the source leaves out. The input does not hold what the query would need.",
    "Query FindRecentOrders: the parameter reaches SqlClient as a plain value with no SqlDbType set, which sends a DateTime as datetime (3.33 ms), where the source sends datetime2; a row could differ only where a PlacedAt falls in the rounding gap around since.",
    "Query FindFirstOpenOrders: the source method takes IQueryable<ShopOrder> orders and the input does not say what that query holds; Dapper cannot read an IQueryable. The method keeps the parameter under its name, leaves it unused, and reads the whole table {{schema}}.ShopOrders, so it returns the same rows only when the caller's orders covers the whole of that table. The input does not hold what the query would need.",
    "Query FindFirstOpenOrders: Take(count) is written as TOP (@count) and the ordering has no tie-breaker, as in the source; where several rows share a PlacedAt the rows taken at the cut may differ between the two runs.",
    "Query FindAllOrdersOfCustomer: the dropped IgnoreQueryFilters() does not change the rows. Where a filter exists the source ignores it and this query applies none; where none exists the call does nothing. The query stays as the program wrote it.",
    "The SqlQuery.sql files the program wrote carry no role of the answer; the SQL they hold stands inline in each query file, so they are not part of the translation.",
    "The query files keep the names the program gave them; the task fixes only the extension of a file name.",
    "Nothing was searched, opened, run or read: no tool, no source, and no context beyond this message was used."
  ]
}
```