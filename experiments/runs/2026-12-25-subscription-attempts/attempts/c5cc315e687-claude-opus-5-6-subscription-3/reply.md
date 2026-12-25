FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

// The input uses this enum but does not declare it. The numeric values are assumed (see the report).
public enum ShipmentStatus : byte
{
    Shipped = 1,
    Delivered = 2
}
```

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

FILE: FindShipmentsOfOrder.cs | CSharpQuery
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
        const string sql = """
            SELECT s.[ShipmentId], s.[CompanyId], s.[OrderId], s.[Status], s.[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.[CompanyId] = @companyId AND s.[OrderId] = @orderId
            """;

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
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
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT s.[ShipmentId], s.[CompanyId], s.[OrderId], s.[Status], s.[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.[Status] = @delivered
            """;

        return connection.Query<ShopShipment>(sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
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
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT s.[ShipmentId], s.[CompanyId], s.[OrderId], s.[Status], s.[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.[Status] < @shipped
            """;

        return connection.Query<ShopShipment>(sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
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
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[CustomerId] = @customerId
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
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
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[PlacedAt] >= @since
            """;

        // Dapper sends a DateTime as the SQL type datetime by default, which rounds to 1/300 s;
        // datetime2 keeps the full precision, as the EF Core parameter does.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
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
    // The source parameter "orders" (IQueryable<ShopOrder>) has no Dapper counterpart;
    // the query reads the whole table ShopOrders instead (see the report).
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT TOP (@count) o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[IsCancelled] = CAST(0 AS bit)
            ORDER BY o.[PlacedAt]
            """;

        return connection.Query<ShopOrder>(sql, new { count }).ToList();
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
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId], c.[Name], c.[Notes]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Notes] IS NOT NULL
            """;

        return connection.Query<ShopCustomer>(sql).ToList();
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
    "The interface supplied the user's email address; it was ignored and is not reproduced here.",
    "The interface supplied a description of the working environment (working directory, platform, shell, operating system, handling of downloaded files) and the current date; it was ignored.",
    "The interface supplied system instructions about the agent's identity, its model name and time estimates; only the model name was used, for this report."
  ],
  "assumptions": [
    "UNVERIFIED, AFFECTS RESULTS: the input uses the enum ShipmentStatus but does not declare it, so its numeric values cannot be known from the input. I declared it with Shipped = 1 and Delivered = 2, which is a guess. FindDeliveredShipments and FindUnshippedShipments return the right rows only if these values match the original enum. If they differ, correct them in ShipmentStatus.cs; both queries take their values from there.",
    "ShipmentStatus declares only the two members the input names. Other members of the original enum are unknown and were not invented; any other stored status is still read as its numeric enum value. The underlying type byte was chosen after the TINYINT column, and I assumed that no value converter is configured.",
    "UNVERIFIED, MAY AFFECT RESULTS: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that the DbContext configures a global query filter on ShopOrder, but the input contains no DbContext configuration. I invented no filter. If one exists, for example on IsCancelled or CompanyId, its condition must be added to the WHERE clause of FindRecentOrders and, where it is not already covered, of FindFirstOpenOrders. Filters on the other entities would likewise have to be added to their queries.",
    "FindAllOrdersOfCustomer returns all orders of the customer, cancelled ones included, because the source ignores query filters.",
    "DEVIATION FROM THE SIGNATURE RULE: the parameter orders (IQueryable<ShopOrder>) of FindFirstOpenOrders was dropped, because Dapper cannot compose SQL over an IQueryable. The method takes connection and count, and I assumed that the source is called with the unmodified ctx.ShopOrders. Any filter, ordering or paging the original caller had already applied to orders is not reproduced.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Where several orders share the PlacedAt value at the TOP boundary, SQL Server may choose any of them, in the source as in the translation; no tie-breaker was added.",
    "The parameter since is sent as datetime2, because Dapper's default for DateTime is the SQL type datetime, whose rounding could change which rows match the DATETIME2(3) column.",
    "Queries without OrderBy have no ORDER BY, so their row order is undefined, as in the source.",
    "The mapping attributes of the input were left out, because Dapper does not use them; the table names and the schema are in the SQL texts. ShopCustomer.Name is initialised with null! only to avoid a nullable warning.",
    "Each static class is named after its method with the suffix Query, because a C# class cannot contain a method with its own name.",
    "The code was neither compiled nor run."
  ]
}
```