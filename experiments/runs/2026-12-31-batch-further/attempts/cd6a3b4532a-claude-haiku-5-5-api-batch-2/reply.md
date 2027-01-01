FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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

FILE: ShipmentStatus.cs | CSharpEntity
```csharp
namespace Shop;

public enum ShipmentStatus : byte
{
    Pending = 0,
    Packed = 1,
    Shipped = 2,
    Delivered = 3,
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
            WHERE [Status] = @delivered
            """;
        return connection.Query<ShopShipment>(sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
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
        return connection.Query<ShopShipment>(sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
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
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [IsCancelled] = 0
            ORDER BY [PlacedAt]
            OFFSET 0 ROWS FETCH NEXT @count ROWS ONLY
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
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is referenced but not defined in the input. I defined it in ShipmentStatus.cs as a byte-based enum so that it matches the TINYINT column. The member values (Pending=0, Packed=1, Shipped=2, Delivered=3) are invented; only the names Shipped and Delivered come from the input. If the real enum differs in values or underlying type, the filters and the Status values will not match the source.",
    "The caller's project must not already define ShipmentStatus in namespace Shop, or the compilation will report a duplicate type.",
    "FindFirstOpenOrders: the parameter 'orders' is an EF IQueryable that Dapper cannot compose or receive, so I removed it from the signature. The method is now FindFirstOpenOrders(IDbConnection connection, int count) and reads all rows of ShopOrders. The caller must compare it against the source run over the unfiltered ShopOrders set; passing a filtered set to the source would not be reproduced.",
    "FindFirstOpenOrders orders by PlacedAt only, as the source does, and uses OFFSET 0 ROWS FETCH NEXT @count ROWS ONLY, which is how EF Core translates Take on SQL Server. Rows with equal PlacedAt may come back in any order, as they may in the source.",
    "IgnoreQueryFilters in FindAllOrdersOfCustomer has no effect, because the input defines no global query filters.",
    "The enum mapping relies on Dapper converting a TINYINT column to an enum whose underlying type is byte. I did not verify this against the Dapper source, which I did not consult.",
    "Entity classes carry no EF attributes, since EF is not available to the caller. Non-nullable string properties are initialized to string.Empty to avoid nullable warnings.",
    "Query methods take the connection as IDbConnection and use anonymous-object parameters named after the source parameters. Every query selects the explicit column list of its table, and the table name is written as [{{schema}}].[TableName].",
    "The DateTime parameter 'since' is sent as Dapper's default DateTime mapping (datetime2), which compares against the datetime2(3) column as EF does.",
    "Query class names are the method names with the suffix Query, and file names keep the input names with the .cs extension."
  ]
}
```