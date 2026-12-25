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

// ASSUMPTION: the input uses ShipmentStatus but does not define it. The numeric
// values below are assumed and must be checked against the original enum.
// The queries take their values from here, so a correction is needed only here.
public enum ShipmentStatus : byte
{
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
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId
            """;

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
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] = @delivered
            """;

        return connection.Query<ShopShipment>(sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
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
        const string sql = """
            SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS [s]
            WHERE [s].[Status] < @shipped
            """;

        return connection.Query<ShopShipment>(sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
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
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[CustomerId] = @customerId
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
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[PlacedAt] >= @since
            """;

        // Sent as datetime2, as EF Core does; Dapper's default for DateTime is
        // the SQL type datetime, which rounds to 1/300 of a second.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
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
    // The source parameter "IQueryable<ShopOrder> orders" has no counterpart in
    // Dapper; the query reads the whole table ShopOrders in its place.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT TOP(@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE [o].[IsCancelled] = CAST(0 AS bit)
            ORDER BY [o].[PlacedAt]
            """;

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
        const string sql = """
            SELECT [c].[CustomerId], [c].[Name], [c].[Notes]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Notes] IS NOT NULL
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
    "Supplied by the interface, not used for the translation: the user's account email address (value not repeated here)",
    "Supplied by the interface, not used for the translation: environment details (working directory, platform, shell, OS version, current date) and general agent instructions, including a note on time estimates",
    "Supplied by the interface and used only for the model field of this report: the model name and ID"
  ],
  "assumptions": [
    "UNVERIFIED, affects results: the enum ShipmentStatus is used by the input but its definition is missing. I declared it with Shipped = 1 and Delivered = 2; these numbers are a guess. If the original values differ, FindDeliveredShipments and FindUnshippedShipments return wrong rows until the enum in ShopShipment.cs is corrected; both queries take their values from it. Only the two member names seen in the input are declared; other stored values are still read as unnamed enum values.",
    "ShipmentStatus is declared with the underlying type byte because the column Status is TINYINT, and it is assumed that the source stores the enum's numeric value without a custom value converter.",
    "UNVERIFIED, affects results: FindAllOrdersOfCustomer calls IgnoreQueryFilters(), which suggests that the DbContext defines a global query filter, but the DbContext configuration is not in the input. I invented no filter. If one exists on ShopOrder, its predicate must be added to FindRecentOrders and, where the queryable passed in is subject to it, to FindFirstOpenOrders; a filter on ShopShipment or ShopCustomer would likewise have to be added to the queries on those tables. FindAllOrdersOfCustomer is correct without it.",
    "FindFirstOpenOrders deviates from the rule of one parameter per source parameter: the parameter orders (IQueryable<ShopOrder>) is dropped, because Dapper cannot compose SQL from an IQueryable. The method takes (connection, count) and assumes that the source is called with the unfiltered ctx.ShopOrders. Any filter, ordering or paging already applied to the queryable passed in is not reproduced.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does. Where several orders share the same PlacedAt, their order and the choice of rows at the TOP boundary are not determined in either version; no tie-breaker was added.",
    "The other queries have no ORDER BY in the source and have none here, so their row order is not guaranteed.",
    "The parameter since is sent explicitly as datetime2, matching EF Core, instead of Dapper's default datetime, which would round the value.",
    "The mapping attributes of the source ([Table], [Key], [PrimaryKey]) are omitted because Dapper does not use them; schema and table names stand in the SQL texts.",
    "ShopCustomer.Name is initialised with null! only to avoid a nullable warning; the column is NOT NULL.",
    "The static classes are named after the query with the suffix Query, because a C# method cannot have the same name as its enclosing class.",
    "The code was not compiled or run."
  ]
}
```