FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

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

public static class FindShipmentsOfOrder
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

public static class FindDeliveredShipments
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

public static class FindUnshippedShipments
{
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
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomer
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

public static class FindRecentOrders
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

public static class FindFirstOpenOrders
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

public static class FindCustomersWithNotes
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
    "ShipmentStatus is referenced by the input (Shop.cs uses it for ShopShipment.Status and two queries compare against its members) but is not defined in any input file. It is defined in Shop.cs as an int-backed enum with Unshipped = 0, Shipped = 1, Delivered = 2, inferred from the semantics ('Status < Shipped' selects the unshipped ones, Delivered is a later stage) and from the TINYINT column. The numeric values are what the stored data holds; the member names only matter if a comparison is made by name.",
    "ShopShipment.Status is read as CAST([Status] AS INT) so that the reader hands Dapper an Int32, matching the int-backed enum's underlying type; the column value itself is unchanged. Likewise the status parameters are passed as (int)ShipmentStatus.X so that Dapper and SqlClient send plain Int32 parameters instead of enum values.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> parameter that no caller outside an EF DbContext can supply. The parameter carries no predicate in the source (nothing is applied to the incoming queryable there), so it was dropped and the method queries {{schema}}.[ShopOrders] directly; the signature is FindFirstOpenOrders(IDbConnection connection, int count). Take(count) is translated as SELECT TOP(@count) with the same ORDER BY [PlacedAt].",
    "IgnoreQueryFilters() in FindAllOrdersOfCustomer is translated as 'no filter': the input defines no global query filter (no OnModelCreating is given and the DDL has no filter column), so the query is a plain WHERE [CustomerId] = @customerId.",
    "Entity classes are plain POCOs with no mapping attributes, because Dapper needs none and the build references only Dapper; the {{schema}} schema is written in every SQL text.",
    "Query result classes are named after their method (FindShipmentsOfOrder, FindDeliveredShipments, ...) and hold one public static method of the same name, mirroring the input file names.",
    "No ORDER BY was added where the source query had none, so row order is whatever SQL Server returns; FindFirstOpenOrders keeps only the source's ORDER BY [PlacedAt] with no tiebreaker, exactly as EF would.",
    "The @since DateTime parameter is passed as a plain DateTime; Microsoft.Data.SqlClient infers SqlDbType.DateTime for it, so a 'since' value with precision finer than SQL Server datetime's ~3.33 ms rounding could differ from the EF datetime2 parameter at the boundary. Test data with millisecond-or-coarser timestamps is unaffected.",
    "Column lists are explicit and named exactly as the properties, so Dapper's case-insensitive name matching maps every value; BIT maps to bool and nullable DATETIME2 to DateTime? with no configuration.",
    "public string Name in ShopCustomer is non-nullable while the property is never assigned, which can produce a nullable-analysis warning (CS8618) under the caller's nullable reference types setting; it is a warning only, and the column is NOT NULL."
  ]
}
```