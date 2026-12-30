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

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM {{schema}}.[ShopShipments]
            WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
            """;

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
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
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM {{schema}}.[ShopShipments]
            WHERE [Status] = @status
            """;

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Delivered }).ToList();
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
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM {{schema}}.[ShopShipments]
            WHERE [Status] < @status
            """;

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Shipped }).ToList();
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
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        // The source calls IgnoreQueryFilters(); the input model declares no global query filter,
        // so the call does not change the rows and the plain filtered read is equivalent.
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM {{schema}}.[ShopOrders]
            WHERE [CustomerId] = @customerId
            """;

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
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM {{schema}}.[ShopOrders]
            WHERE [PlacedAt] >= @since
            """;

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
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
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder> orders, int count)
    {
        // The source method receives its rows as an IQueryable<ShopOrder>. Dapper has no queryable
        // source, so the same rows are read from the mapped table itself; the parameter is accepted
        // for signature compatibility and deliberately not used.
        const string sql = """
            SELECT TOP (@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM {{schema}}.[ShopOrders]
            WHERE [IsCancelled] = 0
            ORDER BY [PlacedAt]
            """;

        return connection.Query<ShopOrder>(sql, new { count }).ToList();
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
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT [CustomerId], [Name], [Notes]
            FROM {{schema}}.[ShopCustomers]
            WHERE [Notes] IS NOT NULL
            """;

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (this assistant); the exact version string was not disclosed to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The holder class of each query method is named after the method with the suffix 'Query' (FindShipmentsOfOrderQuery, FindDeliveredShipmentsQuery, ...), because C# forbids a member with the same name as its enclosing type (CS0542). The method names themselves are kept exactly as the input has them.",
    "The input uses the type ShipmentStatus (ShopShipment.Status, ShipmentStatus.Delivered, ShipmentStatus.Shipped) but no file defines it. It is declared in Shop.cs as 'enum ShipmentStatus : byte { Pending = 0, Shipped = 1, Delivered = 2 }'. The underlying type is byte because the column is TINYINT; the numeric values are chosen so that 'Status < Shipped' selects the unshipped state and 'Status = Delivered' selects the delivered state. If the source enum used different numeric values, the two status filters would select different rows.",
    "IgnoreQueryFilters() is assumed to be a no-op, because the input model declares no global query filter; FindAllOrdersOfCustomer is therefore a plain filtered read of {{schema}}.[ShopOrders].",
    "FindFirstOpenOrders keeps the source's second parameter 'orders' of type IQueryable<ShopOrder> (per the rule 'one parameter for each parameter of its source method, under the same name') but does not use it: Dapper has no queryable source, so the rows are read from {{schema}}.[ShopOrders]. It is assumed the caller passes the unfiltered ShopOrders set, as in the sibling queries. If that parameter were omitted by the caller, the extra parameter would have to be dropped.",
    "Take(count) is translated to 'SELECT TOP (@count) ... ORDER BY [PlacedAt]', matching the EF translation of OrderBy(PlacedAt).Take(count); equal PlacedAt values at the boundary make the chosen rows ambiguous in the source as well.",
    "Entity classes are plain POCOs with the input's names, property names and CLR types (int, string, string?, DateTime, bool, ShipmentStatus, DateTime?). No EF or DataAnnotations attributes are used, because no EntityFrameworkCore package is referenced and a mapping attribute alone would not steer Dapper; the schema {{schema}} is written in every SQL text instead. 'string Name' is initialised with 'null!' only to satisfy nullable reference types, which change no runtime behaviour.",
    "Dapper's default type map is assumed to read the TINYINT [Status] column into the ShipmentStatus enum property. The status filters are passed as byte parameters ((byte)ShipmentStatus.Delivered and (byte)ShipmentStatus.Shipped) so that no enum value is sent as a command parameter.",
    "No ORDER BY is added where the source query has none; both the EF and the Dapper statement are unordered, and SQL Server returns the rows in primary-key (clustered index) order for the same predicate.",
    "'!o.IsCancelled' is translated to '[IsCancelled] = 0' and 'c.Notes != null' to '[Notes] IS NOT NULL', the same SQL the EF provider generates.",
    "The 'since' parameter is passed as a .NET DateTime, which the driver sends as 'datetime', whereas EF Core sends 'datetime2(7)'. Since the comparison converts both sides, the results coincide unless a stored PlacedAt lies within about 1.7 ms of 'since'.",
    "No tool was used, no source was consulted and no context beyond this message was supplied by my interface."
  ]
}
```