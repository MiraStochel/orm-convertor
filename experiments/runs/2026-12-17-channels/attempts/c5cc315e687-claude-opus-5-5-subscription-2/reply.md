FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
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
        const string sql = @"
SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
FROM [{{schema}}].[ShopShipments] AS [s]
WHERE [s].[CompanyId] = @companyId AND [s].[OrderId] = @orderId";

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).AsList();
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
        const string sql = @"
SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
FROM [{{schema}}].[ShopShipments] AS [s]
WHERE [s].[Status] = @status";

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Delivered }).AsList();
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
        const string sql = @"
SELECT [s].[ShipmentId], [s].[CompanyId], [s].[OrderId], [s].[Status], [s].[ShippedAt]
FROM [{{schema}}].[ShopShipments] AS [s]
WHERE [s].[Status] < @status";

        return connection.Query<ShopShipment>(sql, new { status = (byte)ShipmentStatus.Shipped }).AsList();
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
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
WHERE [o].[CustomerId] = @customerId";

        return connection.Query<ShopOrder>(sql, new { customerId }).AsList();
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
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
WHERE [o].[PlacedAt] >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).AsList();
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
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder>? orders, int count)
    {
        if (orders is not null)
        {
            return orders
                .Where(o => !o.IsCancelled)
                .OrderBy(o => o.PlacedAt)
                .Take(count)
                .ToList();
        }

        const string sql = @"
SELECT TOP (@count) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
WHERE [o].[IsCancelled] = CAST(0 AS bit)
ORDER BY [o].[PlacedAt]";

        return connection.Query<ShopOrder>(sql, new { count }).AsList();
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
        const string sql = @"
SELECT [c].[CustomerId], [c].[Name], [c].[Notes]
FROM [{{schema}}].[ShopCustomers] AS [c]
WHERE [c].[Notes] IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached the user's account email address as context. It was ignored and is not reproduced here.",
    "The interface supplied environment information: working directory, platform, shell, OS version, today's date and the model name. Only the model name was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "The enum ShipmentStatus is not defined in the input. I defined it in Shop.cs as 'enum ShipmentStatus : byte' to match the TINYINT column, with the guessed values Pending = 0, Shipped = 1 and Delivered = 2. FindDeliveredShipments and FindUnshippedShipments pass (byte)ShipmentStatus.Delivered and (byte)ShipmentStatus.Shipped as parameters. If the real enum has other numeric values, correct only the enum and the queries follow.",
    "The input shows no OnModelCreating and no global query filter. I therefore assumed that no filter exists on ShopOrders: IgnoreQueryFilters() in FindAllOrdersOfCustomer has no effect, and FindRecentOrders applies no hidden filter. If the real model has a filter on ShopOrders, for example !IsCancelled, then FindRecentOrders and FindFirstOpenOrders lack that condition.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> in the source, which cannot become SQL. I kept the parameter name 'orders', typed it as IQueryable<ShopOrder>? and placed it after the connection. If the caller passes a sequence, the same LINQ (Where, OrderBy, Take) runs over it. If the caller passes null, the method runs the SQL equivalent of ctx.ShopOrders.Where(!IsCancelled).OrderBy(PlacedAt).Take(count) against the table.",
    "When several orders have the same PlacedAt, which rows TOP(@count) returns among them is not deterministic, both in EF Core and in this translation. This matches the source.",
    "The model does not configure the precision of PlacedAt, so EF Core sends the 'since' parameter as datetime2 at full precision. The translation passes it explicitly as DbType.DateTime2, because Dapper's default DbType.DateTime would round it to datetime precision and could change which rows match.",
    "Dapper ignores mapping attributes. I kept [Table] (with schema {{schema}}) and [Key] from System.ComponentModel.DataAnnotations, which compile without EF. I removed the EF Core-only [PrimaryKey] attribute and the using Microsoft.EntityFrameworkCore.",
    "ShopCustomer.Name is initialized to string.Empty to avoid nullable warnings. Values read from the database always overwrite it.",
    "Each static class is named <MethodName>Query, because C# forbids a member with the same name as its enclosing class.",
    "No ORDER BY was added where the source has none. Row order in those queries is therefore unspecified, as in the source."
  ]
}
```