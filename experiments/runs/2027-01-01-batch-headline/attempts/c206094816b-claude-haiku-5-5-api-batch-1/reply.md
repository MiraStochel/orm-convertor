FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}

public enum ShipmentStatus
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2,
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
            """;

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] = @status
            """;

        return connection.Query<ShopShipment>(sql, new { status = (int)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] < @shipped
            """;

        return connection.Query<ShopShipment>(sql, new { shipped = (int)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            """;

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] >= @since
            """;

        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    // The orders parameter is kept for the signature of the source method.
    // Dapper cannot execute an IQueryable, so the rows are read from the
    // ShopOrders table, which is the set the source queries over.
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder> orders, int count)
    {
        const string sql = """
            SELECT TOP (@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = 0
            ORDER BY [PlacedAt]
            """;

        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT [CustomerId], [Name], [Notes]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Notes] IS NOT NULL
            """;

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is not defined in the input. It is defined in Shop.cs as an int-based enum with Pending = 0, Shipped = 1, Delivered = 2. The real member values are unknown; the unshipped filter (Status < Shipped) is assumed to mean Pending only.",
    "The Status column is stored as int, as EF Core stores enums by default. Dapper maps the int to the enum property.",
    "Column names equal the property names. Dapper matches columns to properties by name, case-insensitively, and DefaultTypeMap.MatchNamesWithUnderscores is false.",
    "The DbContext is not in the input. No global query filter is assumed on ShopOrders or any other table, so IgnoreQueryFilters() is treated as a no-op and FindRecentOrders and the other queries apply no hidden filter.",
    "The [PrimaryKey] attribute of ShopOrder is an EF Core attribute and is not available with the Dapper-only build. Its composite key is expressed with [Key] on CompanyId and OrderId.",
    "The [Table] attributes are kept, with the schema placeholder, for documentation. Dapper ignores them; the SQL text names the tables with the same placeholder schema.",
    "FindFirstOpenOrders: Dapper cannot execute the IQueryable<ShopOrder> parameter, so it is kept in the signature but not used. The method reads the non-cancelled rows from [{{schema}}].[ShopOrders] with TOP (@count) ordered by PlacedAt. It is equivalent to the source only when the caller's orders set is the ShopOrders table. The caller must pass that same data, or the result may differ.",
    "FindFirstOpenOrders orders by PlacedAt only, with no tie-breaker, as the source does. Rows with equal PlacedAt at the cut-off may come back in any order, as in EF Core.",
    "Queries without an ORDER BY in the source have no ORDER BY in the SQL either. The row order is whatever SQL Server returns, as in EF Core, and rows are compared without relying on order.",
    "Parameters are typed as in the source: count, companyId, orderId, customerId and since are int or DateTime. A DateTime is sent as datetime2 by SqlClient, as EF Core also does. Enum comparisons send the enum's int value.",
    "Column lists are explicit. Each query selects every property of its entity.",
    "Name is a non-nullable string with the initializer null!, so a NULL value read from the database is stored without conversion.",
    "Each query class is named after its method with the suffix Query, e.g. FindRecentOrdersQuery, because the file-level naming of the input does not name a class.",
    "The translation assumes SQL Server 2022 with the environment stated in the task. TOP (@count) with a negative count raises an error, as the EF Core translation of Take with a negative count also does."
  ]
}
```