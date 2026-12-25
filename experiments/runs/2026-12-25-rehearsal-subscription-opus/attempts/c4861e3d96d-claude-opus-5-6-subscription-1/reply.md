FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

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
using System;

namespace Shop;

public class ShopShipment
{
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}
```

FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// ASSUMPTION: the input uses this enum but does not declare it. The numeric values
// below are inferred, not known, and must be checked against the original declaration.
public enum ShipmentStatus : byte
{
    Shipped = 2,
    Delivered = 3
}
```

FILE: FindShipmentsOfOrder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    private const string Sql = """
        SELECT s.[ShipmentId], s.[CompanyId], s.[OrderId], s.[Status], s.[ShippedAt]
        FROM [{{schema}}].[ShopShipments] AS s
        WHERE s.[CompanyId] = @companyId AND s.[OrderId] = @orderId
        """;

    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopShipment>(Sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    private const string Sql = """
        SELECT s.[ShipmentId], s.[CompanyId], s.[OrderId], s.[Status], s.[ShippedAt]
        FROM [{{schema}}].[ShopShipments] AS s
        WHERE s.[Status] = @delivered
        """;

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    private const string Sql = """
        SELECT s.[ShipmentId], s.[CompanyId], s.[OrderId], s.[Status], s.[ShippedAt]
        FROM [{{schema}}].[ShopShipments] AS s
        WHERE s.[Status] < @shipped
        """;

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    // The source calls IgnoreQueryFilters(): cancelled orders are returned as well.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[CustomerId] = @customerId
        """;

    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrders.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    // ASSUMPTION: the DbContext has a global query filter on ShopOrder that hides cancelled
    // orders. The input does not show it; the condition on IsCancelled stands for it.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = CAST(0 AS bit) AND o.[PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Sent as datetime2: the default would be datetime, which rounds to 1/300 s.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // ASSUMPTION: the source parameter "orders" (IQueryable<ShopOrder>) is the plain set
    // ctx.ShopOrders. Dapper cannot compose SQL from an IQueryable, so the parameter is
    // dropped and the query starts from the table ShopOrders.
    private const string Sql = """
        SELECT TOP (@count) o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = CAST(0 AS bit)
        ORDER BY o.[PlacedAt]
        """;

    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        return connection.Query<ShopOrder>(Sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    private const string Sql = """
        SELECT c.[CustomerId], c.[Name], c.[Notes]
        FROM [{{schema}}].[ShopCustomers] AS c
        WHERE c.[Notes] IS NOT NULL
        """;

    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        return connection.Query<ShopCustomer>(Sql).ToList();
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
    "The interface supplied the e-mail address of the user's account; it was not used for the translation.",
    "The interface supplied a system prompt with environment information (agent framework, working directory, operating system, shells, handling of downloaded files, model name, current date, a note on writing speed); only the model name was used, for this report.",
    "The user's message contained, besides the task, an earlier answer to it and the result of a check of that answer; both were used for this corrected answer."
  ],
  "assumptions": [
    "UNVERIFIED, AFFECTS ROWS: the enum ShipmentStatus is used by the input but not declared in it. The earlier guess (Shipped = 1, Delivered = 2) returned wrong rows in both status queries. I now declare Shipped = 2 and Delivered = 3, which assumes consecutive values with two states before Shipped if the enum starts at 0, or one if it starts at 1. The check only rules out the earlier values; it does not confirm these. If the original values differ, FindDeliveredShipments and FindUnshippedShipments still return wrong rows; correcting ShipmentStatus.cs is enough, because both queries take their values from the enum.",
    "ShipmentStatus has the underlying type byte, to match the TINYINT column. The input does not name the members below Shipped, so I declared none; status values without a named member are still read as their numeric value.",
    "UNVERIFIED, AFFECTS ROWS: I assumed that the DbContext defines a global query filter on ShopOrder equivalent to !IsCancelled, and added IsCancelled = 0 to FindRecentOrders. The input does not show the filter. It is inferred from the call of IgnoreQueryFilters() in FindAllOrdersOfCustomer, from the column IsCancelled, and from the check, in which FindRecentOrders differed without a filter while FindAllOrdersOfCustomer agreed. A filter with another or a further condition would have to be added to the SQL of FindRecentOrders and FindFirstOpenOrders.",
    "FindAllOrdersOfCustomer returns all orders of the customer, cancelled ones included, because the source calls IgnoreQueryFilters().",
    "No filter is assumed on ShopShipment or ShopCustomer: FindShipmentsOfOrder and FindCustomersWithNotes agreed with the source without one.",
    "UNVERIFIED, AFFECTS ROWS: FindFirstOpenOrders receives an IQueryable<ShopOrder> in the source, whose content the input does not show and which Dapper cannot translate. I assumed that it is ctx.ShopOrders without further filter, ordering or paging. The parameter orders is dropped from the method, a deviation from the rule of one parameter for each source parameter, because the check showed that the caller supplies only count.",
    "The assumed query filter on ShopOrder needs no additional condition in FindFirstOpenOrders, which already requires IsCancelled = 0.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Among orders with the same PlacedAt, which rows fall within the first count rows, and in which order, is undefined in both versions; I added no tie-breaker.",
    "The parameter since is sent explicitly as datetime2, as EF Core does by default; Dapper's default would let the driver send datetime, whose rounding could change which rows match.",
    "The queries without an ORDER BY in the source have none in the translation, so their row order is undefined in both versions.",
    "The static class of each query file is named after its method with the suffix Query, because a C# class cannot contain a method with the class's own name.",
    "The mapping attributes [Table], [Key] and [PrimaryKey] are omitted, since Dapper does not use them; the schema and table names stand in the SQL texts.",
    "ShopCustomer.Name is initialised with null! only to avoid a nullable-reference warning; the column is NOT NULL.",
    "I neither compiled nor ran this corrected code; the check applied to the earlier answer only."
  ]
}
```