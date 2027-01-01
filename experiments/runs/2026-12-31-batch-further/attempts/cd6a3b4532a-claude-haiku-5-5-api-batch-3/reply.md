FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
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
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
            ORDER BY [ShipmentId]
            """;
        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] = @delivered
            ORDER BY [ShipmentId]
            """;
        return connection.Query<ShopShipment>(sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
            FROM [{{schema}}].[ShopShipments]
            WHERE [Status] < @shipped
            ORDER BY [ShipmentId]
            """;
        return connection.Query<ShopShipment>(sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [CustomerId] = @customerId
            ORDER BY [CompanyId], [OrderId]
            """;
        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrders.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] >= @since
            ORDER BY [CompanyId], [OrderId]
            """;
        return connection.Query<ShopOrder>(sql, new { since }).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT TOP (@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = 0
            ORDER BY [PlacedAt], [CompanyId], [OrderId]
            """;
        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT [CustomerId], [Name], [Notes]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Notes] IS NOT NULL
            ORDER BY [CustomerId]
            """;
        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is not in the input. It is defined in ShopShipment.cs as byte with Pending = 0, Shipped = 1, Delivered = 2. Only Delivered and Shipped are named by the input; Pending and the byte underlying type (matching TINYINT) are assumptions. If the application's enum differs in values or underlying type, the stored values and the enum must be reconciled.",
    "Dapper maps the TINYINT column to the byte-based enum property; the enum-typed parameters are passed as (byte) values, so the comparisons use the underlying tinyint values.",
    "EF Core's [PrimaryKey] attribute on ShopOrder is dropped because the translation has no EF Core package. The composite key (CompanyId, OrderId) is kept only in the SQL text and the entity shape.",
    "The DataAnnotations [Table] and [Key] attributes are kept, with Schema = \"{{schema}}\", since they need only the framework and do not affect Dapper.",
    "Name in ShopCustomer is initialised to string.Empty to avoid a nullable warning; the column is NOT NULL, so Dapper always overwrites it.",
    "FindFirstOpenOrders cannot take an IQueryable with Dapper. The IQueryable parameter is removed, and the query runs over the whole ShopOrders table, as the source would with ctx.ShopOrders as its argument. The query method signature is therefore (IDbConnection connection, int count).",
    "The source has no ORDER BY, so each query adds an ORDER BY on the clustered or primary key (ShipmentId, CompanyId and OrderId, or CustomerId) to make the row order deterministic. These additions do not change the row set.",
    "FindFirstOpenOrders orders by PlacedAt and then by CompanyId and OrderId as a tie-breaker. Where PlacedAt values tie at the cut-off of TOP(count), the rows returned by the source are arbitrary, so the tie-breaker may select a different row than the source does.",
    "TOP (@count) is used for Take(count). A negative count is not handled specially and would make SQL Server fail, which is an assumption about the caller's data.",
    "The query has no IgnoreQueryFilters-related filter, since the model defines no global query filter; FindAllOrdersOfCustomer is therefore a plain filter on CustomerId.",
    "The IDbConnection methods are called with no explicit command timeout; the 120-second timeout is taken to be configured by the caller on the connection.",
    "Each query class is named <MethodName>Query, because a class with the same name as its method would not compile.",
    "Parameter names in SQL match the C# parameter names (companyId, orderId, customerId, since, count), and anonymous-object member inference supplies them.",
    "The date comparison in FindRecentOrders passes DateTime as the SqlClient default (datetime2), which is the same as the EF Core behaviour for this column.",
    "The excerpts of the Dapper documentation were used as reference only; no behaviour beyond them (for example the enum mapping from a byte column) was verified against the library source."
  ]
}
```