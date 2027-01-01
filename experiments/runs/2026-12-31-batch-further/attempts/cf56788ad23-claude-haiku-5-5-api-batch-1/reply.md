FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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

public enum ShipmentStatus : byte
{
    Pending = 0,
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

FILE: FindShipmentsOfOrderQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.CompanyId = @companyId AND s.OrderId = @orderId";

        return connection.Query<ShopShipment>(sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipmentsQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.Status = @delivered";

        return connection.Query<ShopShipment>(sql, new { delivered = (byte)ShipmentStatus.Delivered }).ToList();
    }
}
```

FILE: FindUnshippedShipmentsQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT s.ShipmentId, s.CompanyId, s.OrderId, s.Status, s.ShippedAt
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.Status < @shipped";

        return connection.Query<ShopShipment>(sql, new { shipped = (byte)ShipmentStatus.Shipped }).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomerQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.CustomerId = @customerId";

        return connection.Query<ShopOrder>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrdersQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.PlacedAt >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(sql, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrdersQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = @"
            SELECT TOP (@count) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.IsCancelled = 0
            ORDER BY o.PlacedAt";

        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotesQuery.cs | CSharpQuery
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
        const string sql = @"
            SELECT c.CustomerId, c.Name, c.Notes
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Notes IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum ShipmentStatus is used by the input but defined in no input file. It is defined in Shop.cs as 'enum ShipmentStatus : byte' (TINYINT) with the assumed members Pending = 0, Shipped = 1, Delivered = 2. The filters pass the enum values as parameters, so the SQL follows the real enum only if the real enum has the same numeric values and the caller does not define a second ShipmentStatus.",
    "Dapper maps the TINYINT column to the enum property ShipmentStatus by its numeric value.",
    "The entity classes carry no attributes: no table mapping and no key, since Dapper maps by column name and the queries name the tables. Each SQL text uses the schema placeholder in the form [{{schema}}].[Table].",
    "Column lists are explicit and follow the property order of the entity; SELECT * was not used.",
    "FindFirstOpenOrders: the source parameter 'orders' (IQueryable<ShopOrder>) cannot be passed to Dapper. It is dropped, and the method reads the ShopOrders table, which is taken to be the source's ctx.ShopOrders. The method signature is (IDbConnection connection, int count).",
    "FindFirstOpenOrders: ORDER BY PlacedAt has no tie-breaker, as the EF query has none, so rows with equal PlacedAt may come in any order, in the source as well. A negative count produces an error in SQL Server, as TOP does with a negative value.",
    "FindRecentOrders: the 'since' parameter is sent as DbType.DateTime2 with the default precision 7, as EF Core does for DateTime. Sent as a plain DateTime, SqlClient would use datetime and round the value to 1/300 second before comparing it with the datetime2(3) column.",
    "FindAllOrdersOfCustomer: IgnoreQueryFilters() has no effect here, since the input defines no global query filters, so no filter is applied.",
    "The query methods return the entity classes, since the source queries return entities; no projection was needed.",
    "The query files list System.Collections.Generic and System.Linq explicitly, as the example does, although the caller supplies them as implicit usings.",
    "Non-nullable reference properties (Name) keep the source's form without initialisers, so the build may report CS8618 warnings but no errors."
  ]
}
```