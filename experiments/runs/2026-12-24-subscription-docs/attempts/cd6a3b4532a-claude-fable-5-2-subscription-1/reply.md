FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// The input uses ShipmentStatus but does not define it.
// The members and their numeric values below are an assumption (see the report).
// Both status queries read their values from this declaration.
public enum ShipmentStatus : byte
{
    Pending = 0,
    Packed = 1,
    Shipped = 2,
    Delivered = 3,
}

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
        const string sql =
            "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
            "FROM [{{schema}}].[ShopShipments] AS [s] " +
            "WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId";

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
        const string sql =
            "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
            "FROM [{{schema}}].[ShopShipments] AS [s] " +
            "WHERE [s].[Status] = @status";

        // Sent as tinyint, the type of the column.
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
        const string sql =
            "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
            "FROM [{{schema}}].[ShopShipments] AS [s] " +
            "WHERE [s].[Status] < @status";

        // Sent as tinyint, the type of the column.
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
        // IgnoreQueryFilters(): no filter is applied; all orders of the customer are read.
        const string sql =
            "SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] AS [o] " +
            "WHERE [o].[CustomerId] = @customerId";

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
        const string sql =
            "SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] AS [o] " +
            "WHERE [o].[PlacedAt] >= @since";

        // Dapper sends a DateTime as DbType.DateTime (SQL datetime, 1/300 s) by default.
        // That would round the value and change the comparison with the DATETIME2(3) column.
        // EF Core sends datetime2, so the parameter is typed as datetime2 here too.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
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
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
    {
        // The source composes over the queryable it is given.
        // Dapper has no queryable source, so the rows are read from the ShopOrders table
        // and the argument is not used (see the report).
        _ = orders;

        const string sql =
            "SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] AS [o] " +
            "WHERE [o].[IsCancelled] = CAST(0 AS bit) " +
            "ORDER BY [o].[PlacedAt]";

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
        const string sql =
            "SELECT [c].[CustomerId], [c].[Name], [c].[Notes] " +
            "FROM [{{schema}}].[ShopCustomers] AS [c] " +
            "WHERE [c].[Notes] IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a note with the user's e-mail address; it was ignored and is not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored, except that the model name is reported above."
  ],
  "assumptions": [
    "The input uses the enum ShipmentStatus but does not define it. I declared it in Shop.cs as 'enum ShipmentStatus : byte { Pending = 0, Packed = 1, Shipped = 2, Delivered = 3 }'. The byte base follows the TINYINT column. The member names other than Shipped and Delivered, and all numeric values, are a guess. FindDeliveredShipments and FindUnshippedShipments take their values from this declaration, so if the real enum differs, those two queries return different rows until that one declaration is corrected.",
    "The input shows no DbContext configuration, so I assumed no global query filter exists on any entity. IgnoreQueryFilters() in FindAllOrdersOfCustomer is therefore treated as having no effect, and no hidden filter is added to FindRecentOrders or any other query. If the real model defines a filter on ShopOrder (for example on IsCancelled), the other ShopOrders queries would need that predicate added.",
    "FindFirstOpenOrders keeps the source parameter 'orders' (declared as IQueryable<ShopOrder>?, so null is accepted) to follow the rule of one parameter per source parameter, but does not use it. I assumed the source is called with ctx.ShopOrders, i.e. the whole ShopOrders table, and the SQL reads from that table.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does, with no added tie-breaker. If several open orders share the PlacedAt value at the cut-off, which of them is returned is not determined, in the source or in the translation.",
    "In FindRecentOrders the parameter 'since' is sent as DbType.DateTime2 through DynamicParameters. Dapper's default for DateTime is DbType.DateTime, which rounds to 1/300 s and would compare differently against the DATETIME2(3) column than the datetime2 parameter EF Core sends.",
    "Queries without OrderBy in the source have no ORDER BY in the translation; their row order is unspecified on both sides and I assumed the caller compares them without regard to order.",
    "The entity classes carry no mapping attributes, because Dapper core has none; [Table], [Key] and the EF Core [PrimaryKey] attribute were dropped, and the schema placeholder {{schema}} appears in every SQL text instead. The composite key of ShopOrders needs no mapping for these read-only queries.",
    "ShopCustomer.Name is initialised to string.Empty only to avoid a nullable warning; the column is NOT NULL, so Dapper always overwrites it.",
    "The three entity classes and the enum stay in one file, Shop.cs, as in the input; the query files keep the input file names. Each query class is named after its method with the suffix 'Query', because a C# class cannot contain a member with its own name.",
    "The explicit usings for System, System.Collections.Generic and System.Linq repeat the caller's implicit usings; this is harmless and keeps each file self-contained."
  ]
}
```