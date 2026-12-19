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
using System;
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
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2,
}
```

FILE: FindShipmentsOfOrder.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    private const string Sql = """
        SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
        FROM [{{schema}}].[ShopShipments]
        WHERE [CompanyId] = @companyId AND [OrderId] = @orderId
        """;

    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopShipment>(Sql, new { companyId, orderId }).ToList();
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
    private const string Sql = """
        SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
        FROM [{{schema}}].[ShopShipments]
        WHERE [Status] = @status
        """;

    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { status = (byte)ShipmentStatus.Delivered }).ToList();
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
    private const string Sql = """
        SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
        FROM [{{schema}}].[ShopShipments]
        WHERE [Status] < @shipped
        """;

    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(Sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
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
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM [{{schema}}].[ShopOrders]
        WHERE [CustomerId] = @customerId
        """;

    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(Sql, new { customerId }).ToList();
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
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
        FROM [{{schema}}].[ShopOrders]
        WHERE [PlacedAt] >= @since
        """;

    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);
        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrders.query.cs | CSharpQuery
```csharp
using System.Data;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IEnumerable<ShopOrder> orders, int count)
    {
        return orders
            .Where(o => !o.IsCancelled)
            .OrderBy(o => o.PlacedAt)
            .Take(count)
            .ToList();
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
    private const string Sql = """
        SELECT [CustomerId], [Name], [Notes]
        FROM [{{schema}}].[ShopCustomers]
        WHERE [Notes] IS NOT NULL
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
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is referenced by the input but not defined in it. I defined it in ShopShipment.cs as 'enum ShipmentStatus : byte' with Pending = 0, Shipped = 1, Delivered = 2. The real member values are unknown; the queries pass (byte)ShipmentStatus.Shipped and (byte)ShipmentStatus.Delivered as parameters, so the SQL follows the enum's values.",
    "Shop.cs is split into three entity files (ShopCustomer.cs, ShopOrder.cs, ShopShipment.cs). Each keeps its class name, properties and [Table] annotation with Schema = \"{{schema}}\". Column names equal property names, so Dapper maps by name.",
    "The [PrimaryKey] attribute on ShopOrder is dropped because it belongs to Microsoft.EntityFrameworkCore, which is not referenced. Dapper does not need key attributes; [Key] on the customer and shipment IDs is kept as a BCL attribute.",
    "ShopCustomer.Name is initialised to string.Empty to satisfy nullable reference types for a NOT NULL column. This has no effect on rows read from the database.",
    "Status is mapped to the enum ShipmentStatus, as in the source. I assumed Dapper maps the TINYINT column to a byte-based enum property.",
    "FindFirstOpenOrders cannot take an IQueryable through Dapper. Its parameter 'orders' is typed IEnumerable<ShopOrder>, and the filter (!IsCancelled), the ordering (PlacedAt) and Take(count) are applied in memory with LINQ over the rows the caller passes. This method therefore runs no SQL and does not use the connection. Rows with equal PlacedAt may come back in a different order than an SQL TOP query would give.",
    "FindRecentOrders sends 'since' through DynamicParameters with DbType.DateTime2 instead of an anonymous object. A plain DateTime parameter is sent as datetime, which rounds to about 3.33 ms and can change the >= comparison against the DATETIME2(3) column. The other methods use anonymous objects.",
    "FindAllOrdersIgnoreQueryFilters is dropped as IgnoreQueryFilters() in FindAllOrdersOfCustomer: the model defines no global query filters, so the SQL has no filter to remove.",
    "No ORDER BY is added to the SQL queries, matching the source, which has no ordering. Row order is therefore unspecified, as in EF Core; the comparison should be made as a set or with the same ordering.",
    "Each query class is named <MethodName>Query because a method cannot share its enclosing type's name. File names of the queries keep the input names, ending in .query.cs, which ends in .cs as the role requires.",
    "The SQL uses the schema placeholder inside bracketed names, e.g. [{{schema}}].[ShopShipments], in raw string literals with no interpolation.",
    "Only the using directives each file needs are written. System, System.Collections.Generic and System.Linq are supplied by the caller as implicit usings and are not repeated."
  ]
}
```