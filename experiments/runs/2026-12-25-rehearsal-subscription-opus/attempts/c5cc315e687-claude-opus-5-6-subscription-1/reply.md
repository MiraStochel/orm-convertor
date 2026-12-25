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
// below are guesses and must be checked against the original declaration.
public enum ShipmentStatus : byte
{
    Shipped = 1,
    Delivered = 2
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
    // ASSUMPTION: no global query filter is applied here, because the input shows none.
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] >= @since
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
    private const string Sql = """
        SELECT TOP (@count) o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[IsCancelled] = CAST(0 AS bit)
        ORDER BY o.[PlacedAt]
        """;

    // ASSUMPTION: "orders" is NOT read. Dapper cannot compose SQL from an IQueryable, so the
    // query always starts from the whole table ShopOrders; any filter, ordering or paging
    // already contained in "orders" has to be added to the SQL text above.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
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
    "The interface supplied a system prompt with environment information (agent framework, working directory, operating system, shells, handling of downloaded files, model name, current date, a note on writing speed); only the model name was used, for this report."
  ],
  "assumptions": [
    "UNVERIFIED, AFFECTS ROWS: the enum ShipmentStatus is used by the input but not declared in it. I declared it with the guessed values Shipped = 1 and Delivered = 2. If the original values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows; correcting ShipmentStatus.cs is enough, because both queries take their values from the enum.",
    "ShipmentStatus has the underlying type byte, to match the TINYINT column. The input names no member below Shipped, although FindUnshippedShipments implies that one exists; I invented no name for it. Status values without a named member are still read as their numeric value.",
    "UNVERIFIED, AFFECTS ROWS: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that the DbContext defines a global query filter on ShopOrder, but the DbContext configuration is not in the input. I invented no filter: FindRecentOrders applies only the PlacedAt condition. If a filter exists (for example !IsCancelled), its condition must be added to the SQL of FindRecentOrders, and also to FindFirstOpenOrders where it is not already covered by IsCancelled = 0. Possible filters on ShopShipment and ShopCustomer are likewise unknown and not applied.",
    "FindAllOrdersOfCustomer needs no counterpart of IgnoreQueryFilters(): Dapper has no query filters, so the SQL returns all orders of the customer, cancelled ones included.",
    "UNVERIFIED, AFFECTS ROWS: FindFirstOpenOrders receives an IQueryable<ShopOrder> whose content the input does not show and which Dapper cannot translate. I assumed that it is the unfiltered set ctx.ShopOrders. The parameter orders is kept, as nullable, because the task requires one parameter for each source parameter, but it is not read; any filter, ordering or paging in the passed query is ignored.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Among orders with the same PlacedAt, which rows fall within the first count rows, and in which order, is undefined in both versions; I added no tie-breaker.",
    "The parameter since is sent explicitly as datetime2, as EF Core does; Dapper's default would let the driver send datetime, whose rounding could change which rows match.",
    "The queries without an ORDER BY in the source have none in the translation, so their row order is undefined in both versions.",
    "The static class of each query file is named after its method with the suffix Query, because a C# class cannot contain a method with the class's own name.",
    "The mapping attributes [Table], [Key] and [PrimaryKey] are omitted, since Dapper does not use them; the schema and table names stand in the SQL texts.",
    "ShopCustomer.Name is initialised with null! only to avoid a nullable-reference warning; the column is NOT NULL.",
    "The code was neither compiled nor run."
  ]
}
```