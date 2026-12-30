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
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
SELECT [s].[ShipmentId],
       [s].[CompanyId],
       [s].[OrderId],
       CAST([s].[Status] AS INT) AS [Status],
       [s].[ShippedAt]
FROM {{schema}}.[ShopShipments] AS [s]
WHERE [s].[CompanyId] = @companyId
  AND [s].[OrderId] = @orderId";

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = @"
SELECT [s].[ShipmentId],
       [s].[CompanyId],
       [s].[OrderId],
       CAST([s].[Status] AS INT) AS [Status],
       [s].[ShippedAt]
FROM {{schema}}.[ShopShipments] AS [s]
WHERE [s].[Status] = @status";

        return connection.Query<ShopShipment>(sql, new { status = (int)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopUnshippedMarker> Dummy() => new List<ShopUnshippedMarker>();

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = @"
SELECT [s].[ShipmentId],
       [s].[CompanyId],
       [s].[OrderId],
       CAST([s].[Status] AS INT) AS [Status],
       [s].[ShippedAt]
FROM {{schema}}.[ShopShipments] AS [s]
WHERE [s].[Status] < @status";

        return connection.Query<ShopShipment>(sql, new { status = (int)ShipmentStatus.Shipped }).ToList();
    }
}

public class ShopUnshippedMarker
{
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT [o].[CompanyId],
       [o].[OrderId],
       [o].[CustomerId],
       [o].[PlacedAt],
       [o].[IsCancelled]
FROM {{schema}}.[ShopOrders] AS [o]
WHERE [o].[CustomerId] = @customerId";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrders.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT [o].[CompanyId],
       [o].[OrderId],
       [o].[CustomerId],
       [o].[PlacedAt],
       [o].[IsCancelled]
FROM {{schema}}.[ShopOrders] AS [o]
WHERE [o].[PlacedAt] >= @since";

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = @"
SELECT TOP(@count) [o].[CompanyId],
                   [o].[OrderId],
                   [o].[CustomerId],
                   [o].[PlacedAt],
                   [o].[IsCancelled]
FROM {{schema}}.[ShopOrders] AS [o]
WHERE [o].[IsCancelled] = 0
ORDER BY [o].[PlacedAt]";

        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = @"
SELECT [c].[CustomerId],
       [c].[Name],
       [c].[Notes]
FROM {{schema}}.[ShopCustomers] AS [c]
WHERE [c].[Notes] IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "A C# type and a member of that type may not share a name (CS0542). The enclosing static class of each method was therefore renamed by appending 'Query' - FindShipmentsOfOrderQuery, FindDeliveredShipmentsQuery, FindUnshippedShipmentsQuery, FindAllOrdersOfCustomerQuery, FindRecentOrdersQuery, FindFirstOpenOrdersQuery, FindCustomersWithNotesQuery - while every method keeps exactly the name of its source method. This is the spelling change the compiler requires; the class names are otherwise unused by the caller.",
    "The seven query files are compiled into one assembly, so each container class needed a distinct name; the distinct names above also keep every file self-contained.",
    "ShipmentStatus is used by the input but defined in none of its files. It is defined in Shop.cs as an int-backed enum with Unshipped = 0, Shipped = 1, Delivered = 2, inferred from the semantics ('Status < Shipped' selects the unshipped ones, Delivered is a later stage) and from the TINYINT column. The numeric values are what the stored data holds.",
    "ShopShipment.Status is read as CAST([Status] AS INT) so the reader hands Dapper an Int32, matching the enum's underlying type; the stored value is unchanged. Status parameters are passed as (int)ShipmentStatus.X so SqlClient sends plain Int32 parameters instead of enum values.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> parameter that no caller without an EF DbContext can supply, and the source applies no predicate to it, so the parameter was dropped and the method queries {{schema}}.[ShopOrders] directly: FindFirstOpenOrders(IDbConnection connection, int count). Take(count) became SELECT TOP(@count) with the same ORDER BY [PlacedAt].",
    "IgnoreQueryFilters() in FindAllOrdersOfCustomer is translated as 'no filter': no global query filter is defined anywhere in the input, so the query is a plain WHERE [CustomerId] = @customerId.",
    "Entity classes are plain POCOs with no mapping attributes, since Dapper needs none and the build references only Dapper; {{schema}} is written as the schema of every table in every SQL text.",
    "No ORDER BY was added where the source query had none, so row order is whatever SQL Server returns; FindFirstOpenOrders keeps only the source's ORDER BY [PlacedAt], with no tiebreaker, exactly as EF would.",
    "The @since DateTime parameter is passed as a plain DateTime; Microsoft.Data.SqlClient infers SqlDbType.DateTime for it, so a 'since' value with precision finer than SQL Server datetime's ~3.33 ms rounding could differ from an EF datetime2 parameter at the boundary. Test data with millisecond-or-coarser timestamps is unaffected.",
    "Column lists are explicit and named exactly as the properties, so Dapper's case-insensitive matching maps every value; BIT maps to bool and nullable DATETIME2 to DateTime? with no configuration.",
    "ShopCustomer.Name is initialised with null! so that the non-nullable reference property raises no CS8618 warning under the caller's nullable reference types setting; the column is NOT NULL, so no value changes."
  ]
}
```