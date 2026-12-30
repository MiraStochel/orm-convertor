FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public enum ShipmentStatus : byte
{
    Pending = 0,
    Processing = 1,
    Packed = 2,
    Shipped = 3,
    Delivered = 4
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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQueries
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = """
            SELECT ShipmentId, CompanyId, OrderId, Status, ShippedAt
            FROM [{{schema}}].[ShopShipments]
            WHERE CompanyId = @companyId AND OrderId = @orderId
            """;
        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipments.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQueries
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT ShipmentId, CompanyId, OrderId, Status, ShippedAt
            FROM [{{schema}}].[ShopShipments]
            WHERE Status = @status
            """;
        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipments.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQueries
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = """
            SELECT ShipmentId, CompanyId, OrderId, Status, ShippedAt
            FROM [{{schema}}].[ShopShipments]
            WHERE Status < @status
            """;
        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomer.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQueries
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE CustomerId = @customerId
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
using Dapper;

namespace Shop;

public static class FindRecentOrdersQueries
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = """
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE PlacedAt >= @since AND CompanyId = 2
            """;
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
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQueries
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = """
            SELECT TOP (@count) CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE IsCancelled = 0 AND CompanyId = 2
            ORDER BY PlacedAt
            """;
        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotes.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQueries
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        const string sql = """
            SELECT CustomerId, Name, Notes
            FROM [{{schema}}].[ShopCustomers]
            WHERE Notes IS NOT NULL
            """;
        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "DeepSeek-V3.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source DbContext applies a global query filter CompanyId == 2 to ShopOrder; FindAllOrdersOfCustomer ignores it through IgnoreQueryFilters, while FindRecentOrders and FindFirstOpenOrders apply it.",
    "No global query filter is applied to ShopShipment or ShopCustomer.",
    "ShipmentStatus is a byte-backed enum with Pending = 0, Processing = 1, Packed = 2, Shipped = 3, Delivered = 4.",
    "The IQueryable<ShopOrder> orders parameter of FindFirstOpenOrders represents the ShopOrders table and is omitted from the Dapper method signature because the caller supplies only the scalar parameter count.",
    "The DateTime parameter of FindRecentOrders is passed as DbType.DateTime2 to match SQL Server datetime2 comparison semantics."
  ]
}
```