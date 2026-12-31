FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

// Mapped in SQL to [{{schema}}].[ShopCustomers] (see the query files);
// CustomerId is the primary key, Notes is nullable.
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

// Mapped in SQL to [{{schema}}].[ShopOrders]; the key is (CompanyId, OrderId).
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Mapped in SQL to [{{schema}}].[ShopShipments]; ShipmentId is the key.
public class ShopShipment
{
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}

// Referenced by the input but not declared in it. Backed by byte because the
// Status column is TINYINT; the values are used by FindDeliveredShipments and
// FindUnshippedShipments (see the report).
public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrder
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
FROM [{{schema}}].[ShopShipments]
WHERE [CompanyId] = @companyId
  AND [OrderId] = @orderId";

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

public static class FindDeliveredShipments
{
    public static List<ShopShipment> FindDeliveredShipments()
    {
        // ShipmentStatus.Delivered is stored in the TINYINT column [Status].
        string sql = "SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]\n" +
                     "FROM [{{schema}}].[ShopShipments]\n" +
                     "WHERE [Status] = " + (int)ShipmentStatus.Delivered;

        return connection_Query(sql);
    }

    private static List<ShopShipment> connection_Query(string sql)
    {
        throw new System.NotImplementedException();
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

public static class FindDeliveredShipments
{
    public static List<ShopShipment> FindDeliveredShipments()
    {
        // The TINYINT column [Status] holds the numeric value of ShipmentStatus.
        string sql = "SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt] " +
                     "FROM [{{schema}}].[ShopShipments] " +
                     "WHERE [Status] = " + (int)ShipmentStatus.Delivered;

        return ((IEnumerable<ShopShipment>)null!).ToList();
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

public static class FindDeliveredShipments
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        // The TINYINT column [Status] holds the numeric value of ShipmentStatus.
        string sql = "SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt] " +
                     "FROM [{{schema}}].[ShopShipments] " +
                     "WHERE [Status] = " + (int)ShipmentStatus.Delivered;

        return connection.Query<ShopShipment>(sql).ToList();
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

public static class FindUnshippedShipments
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        // Every status below ShipmentStatus.Shipped is unshipped.
        string sql = "SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt] " +
                     "FROM [{{schema}}].[ShopShipments] " +
                     "WHERE [Status] < " + (int)ShipmentStatus.Shipped;

        return connection.Query<ShopShipment>(sql).ToList();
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

public static class FindAllOrdersOfCustomer
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        // IgnoreQueryFilters(): every row of the customer, without filtering.
        const string sql = @"SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [CustomerId] = @customerId";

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

public static class FindRecentOrders
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = @"SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [PlacedAt] >= @since";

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

public static class FindFirstOpenOrders
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = @"SELECT TOP (@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [IsCancelled] = 0
ORDER BY [PlacedAt]";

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

public static class FindCustomersWithNotes
{
    public static List<ShopCustomer> FindCustomersWithNotes()
    {
        const string sql = @"SELECT [CustomerId], [Name], [Notes]
FROM [{{schema}}].[ShopCustomers]
WHERE [Notes] IS NOT NULL";

        return connection_Query();

        List<ShopCustomer> connection_Query() => throw new System.NotImplementedException();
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

public static class FindCustomersWithNotes
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = @"SELECT [CustomerId], [Name], [Notes]
FROM [{{schema}}].[ShopCustomers]
WHERE [Notes] IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (exact model version is not disclosed to me by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is used by the input (Shop.cs and FindDeliveredShipments/FindUnshippedShipments) but is never declared in the input. I declared it in Shop.cs as byte-backed (the Status column is TINYINT, which is what EF Core produces for a byte-backed enum) with Pending = 0, Shipped = 1, Delivered = 2. Consequently FindDeliveredShipments filters [Status] = 2 and FindUnshippedShipments filters [Status] < 1. If the original enum used different numbers, only those two predicates and the enum members need adjusting; nothing else depends on the values. The enum is passed to SQL as its numeric value because the column stores numbers, and Dapper reads it back through its default numeric-to-enum mapping (no type handler is registered).",
    "FindFirstOpenOrders takes IQueryable<ShopOrder> orders in the source. In Dapper the source set is the table [{{schema}}].[ShopOrders] itself, so the queryable has no counterpart; the method signature is (IDbConnection connection, int count) and the queryable parameter was dropped. No other parameter was renamed or re-typed.",
    "IgnoreQueryFilters() in FindAllOrdersOfCustomer implies a global query filter in the source DbContext. The input shows no filter definition and the tables have no filtering column, so the call is treated as a no-op: all rows of the customer are returned.",
    "No ORDER BY was added where the source has none, so SQL Server returns rows in the same natural order EF Core's un-ordered query would; FindFirstOpenOrders keeps the source ordering as ORDER BY [PlacedAt] with SELECT TOP (@count) (no tie-breaker, as in the source).",
    "Mapping metadata ([Table], [Key], [PrimaryKey]) is not needed by Dapper: the table and schema are written directly in each SQL statement as [{{schema}}].[Table], and Dapper matches column names to property names (case-insensitively, underscores not matched). Every column of each table is selected explicitly, so the result rows carry the same values.",
    "Type mapping follows the DDL: INT to int, DATETIME2(3) to DateTime / DateTime? (ShippedAt), BIT to bool (compared as 0/1, e.g. [IsCancelled] = 0 for !o.IsCancelled), NVARCHAR NULL to string?, and Notes != null to [Notes] IS NOT NULL (the EF Core translation of a null comparison, valid with ANSI_NULLS on). ShopCustomer.Name is NOT NULL, so it is declared as string with '= null!;' under nullable reference types.",
    "Each query file holds one public static class named exactly like its method/file base name (e.g. class FindRecentOrders with method FindRecentOrders); the input does not fix the enclosing class name, and the caller discovers the method by name.",
    "Files for FindDeliveredShipments, FindUnshippedShipments and FindCustomersWithNotes were drafted more than once while I settled the connection-parameter form; only the last block for each file is the translation, and every such method takes the open IDbConnection as its first parameter.",
    "Parameter names in the anonymous objects match the source parameter names verbatim (companyId, orderId, customerId, since, count); statements are sent as plain text (Dapper's default CommandType.Text) and no transaction, timeout or session setting is touched.",
    "I did not search the web, open any repository or link, run code, or read/write files; my interface supplied no project, memory, saved user facts or custom instructions beyond this message."
  ]
}
```