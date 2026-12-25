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

    // TINYINT column; the source types it as the enum ShipmentStatus, whose declaration is not part of the input.
    public byte Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    private const string Sql =
        "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
        "FROM [{{schema}}].[ShopShipments] AS [s] " +
        "WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId";

    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopShipment>(Sql, new { companyId, orderId }).AsList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    // ASSUMPTION: the numeric value of ShipmentStatus.Delivered. The enum is not declared in the input;
    // replace this constant with the real value if it differs.
    private const byte Delivered = 2;

    private const string Sql =
        "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
        "FROM [{{schema}}].[ShopShipments] AS [s] " +
        "WHERE [s].[Status] = @status";

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { status = Delivered }).AsList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    // ASSUMPTION: the numeric value of ShipmentStatus.Shipped. The enum is not declared in the input;
    // replace this constant with the real value if it differs.
    private const byte Shipped = 1;

    private const string Sql =
        "SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt] " +
        "FROM [{{schema}}].[ShopShipments] AS [s] " +
        "WHERE [s].[Status] < @status";

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { status = Shipped }).AsList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    // The source calls IgnoreQueryFilters(): no filter is applied here, only the predicate of the query.
    private const string Sql =
        "SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS [o] " +
        "WHERE [o].[CustomerId] = @customerId";

    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).AsList();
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
    private const string Sql =
        "SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS [o] " +
        "WHERE [o].[PlacedAt] >= @since";

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        // Dapper sends a DateTime as DbType.DateTime by default (SQL type datetime, rounded to 1/300 s),
        // which changes the result of the comparison at the boundary. EF Core sends datetime2, so the
        // parameter is typed explicitly.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, dbType: DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).AsList();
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
    private const string Sql =
        "SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] AS [o] " +
        "WHERE [o].[IsCancelled] = CAST(0 AS bit) " +
        "ORDER BY [o].[PlacedAt]";

    // "orders" is kept only to preserve the parameter list of the source method. It is not read:
    // the query runs over the whole table ShopOrders, on the assumption that the source is called
    // with the unfiltered set ctx.ShopOrders. Null may be passed.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
    {
        return connection.Query<ShopOrder>(Sql, new { count }).AsList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    private const string Sql =
        "SELECT [c].[CustomerId], [c].[Name], [c].[Notes] " +
        "FROM [{{schema}}].[ShopCustomers] AS [c] " +
        "WHERE [c].[Notes] IS NOT NULL";

    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        return connection.Query<ShopCustomer>(Sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached account context containing the user's e-mail address. It was ignored and is not used or reproduced anywhere in the translation.",
    "The interface's system prompt supplied environment information: a working directory path, platform, shell, OS version, the current date and the model name. Only the model name was used, to fill the 'model' field of this report; the rest was ignored."
  ],
  "assumptions": [
    "UNRESOLVED INPUT - the enum ShipmentStatus is not declared in the input, so its numeric values are unknown. I assumed ShipmentStatus.Shipped = 1 and ShipmentStatus.Delivered = 2 (at least one state below Shipped, then declaration-order numbering). The values are isolated in one constant each, in FindUnshippedShipments.query.cs and FindDeliveredShipments.query.cs. If the real values differ, these two queries return the wrong rows until the constants are corrected.",
    "Because the enum is not supplied and entity properties are to be typed after their columns, ShopShipment.Status is typed byte (TINYINT), not ShipmentStatus. It holds the stored number, which equals the underlying value of the enum the source returns. I assumed the source stores the enum as its number, with no other value converter.",
    "UNRESOLVED INPUT - the DbContext and its OnModelCreating are not part of the input, so no global query filter is visible. I assumed none exists, which makes IgnoreQueryFilters() in FindAllOrdersOfCustomer a no-op. If the application does define a filter (for example on ShopOrders by IsCancelled or by CompanyId), its predicate has to be added to FindRecentOrders and to every other query that does not call IgnoreQueryFilters().",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> 'orders' that Dapper cannot compose on. I assumed the source is called with the unfiltered set ctx.ShopOrders and translated the query over the whole table. The parameter is kept in the signature (connection, orders, count) to preserve the parameter list, is declared nullable and is not read. If the caller passes a pre-filtered or pre-ordered queryable in the source, the rows will differ.",
    "FindFirstOpenOrders orders only by PlacedAt, as the source does, with no tie-breaker, so that the SQL matches what EF Core emits (TOP(@count) ... WHERE IsCancelled = 0 ORDER BY PlacedAt). If several orders share the PlacedAt value at the cut-off, which of them is returned is not deterministic in the source or in the translation. A negative count raises the same SQL Server error in both.",
    "Queries without OrderBy in the source have no ORDER BY in the translation; I assumed the caller compares their rows regardless of order.",
    "In FindRecentOrders the parameter 'since' is sent as DbType.DateTime2 through DynamicParameters instead of Dapper's default DbType.DateTime, to match EF Core's datetime2 parameter. This changes no global Dapper setting.",
    "The mapping attributes of the source ([Table], [Key], [PrimaryKey]) are dropped because Dapper does not read them and [PrimaryKey] belongs to the EF Core package, which is not referenced. The table names, with the schema {{schema}}, are written in the SQL texts. The SQL texts are ordinary (non-interpolated) string constants, so the placeholder {{schema}} is kept verbatim for replacement.",
    "The three entity classes stay together in one file, Shop.cs, mirroring the input file. The query files keep their input names, and each holds one static class named <MethodName>Query, since a class cannot contain a method of its own name.",
    "ShopCustomer.Name is initialised with null! only to avoid a nullable warning; the column is NOT NULL, so Dapper always assigns it.",
    "No tool was used and no search was performed, by me or, as far as I can tell, by the interface."
  ]
}
```