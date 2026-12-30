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

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2,
    Returned = 3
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

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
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

FILE: FindDeliveredShipments.query.cs | CSharpQuery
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
            WHERE s.Status = @status";

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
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
            WHERE s.Status < @status";

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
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
            FROM {{schema}}.ShopOrders AS o
            WHERE o.CustomerId = @customerId";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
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
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.PlacedAt >= @since";

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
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
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE o.IsCancelled = 0
            ORDER BY o.PlacedAt
            OFFSET 0 ROWS FETCH NEXT @count ROWS ONLY";

        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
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
  "model": "Qwen (Alibaba). I am not able to state the exact version string with certainty from inside this conversation.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is referenced by the input (Shop.cs property type, FindDeliveredShipments, FindUnshippedShipments) but is not defined in any input file. I declared it in Shop.cs with a byte underlying type to match the TINYINT column, and with the values Pending = 0, Shipped = 1, Delivered = 2, Returned = 3. Only the numbers of Shipped and Delivered affect results; if the original enum numbered them differently, the two status filters select different rows. Nothing in the given input reveals the original numbering.",
    "Reads map the TINYINT Status column onto the ShipmentStatus property through Dapper's default handling of enum members (enum value taken as its underlying type); no type handler or type map is registered, as the environment fixes.",
    "The enum is passed to SQL Server already converted to its underlying byte ((byte)ShipmentStatus.Delivered, (byte)ShipmentStatus.Shipped) so that the parameter is an ordinary numeric value; the comparison against the TINYINT column is unchanged.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> orders parameter in the source. That parameter names the query source rather than a value, so the translated method takes only the connection and count; orders becomes the FROM of the SQL.",
    "Entity Framework's OrderBy(PlacedAt).Take(count) is rendered as ORDER BY o.PlacedAt OFFSET 0 ROWS FETCH NEXT @count ROWS ONLY. With ties in PlacedAt both forms pick an arbitrary subset, as the source does.",
    "IgnoreQueryFilters() is translated to nothing: the input declares no global query filter on ShopOrders, so the call removes no predicate.",
    "!o.IsCancelled becomes o.IsCancelled = 0 on the BIT column; c.Notes != null becomes c.Notes IS NOT NULL.",
    "Column lists are written out explicitly instead of SELECT *; the columns are exactly the entity properties, so Dapper maps them by name.",
    "Every table is qualified with {{schema}}, which the caller replaces before compilation; no object is created, altered or dropped.",
    "Class names follow the worked example's convention <MethodName>Query, one public static class per query file; the query method names, parameter names (companyId, orderId, customerId, since, count) and their types are exactly as in the input. The input file names are kept unchanged (they end in .cs).",
    "Entity property types and nullability annotations are copied verbatim from the source (string Name is non-nullable, string? Notes, DateTime? ShippedAt); under nullable reference types this yields only the CS8618 initialiser warning on Name, which Dapper does not need suppressed since it sets properties by reflection."
  ]
}
```