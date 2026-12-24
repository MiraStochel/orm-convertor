FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public enum ShipmentStatus : byte
{
    Pending = 0,
    Shipped = 1,
    Delivered = 2
}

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
        const string sql = @"
            SELECT s.[ShipmentId], s.[CompanyId], s.[OrderId], s.[Status], s.[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.[CompanyId] = @companyId AND s.[OrderId] = @orderId";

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
        const string sql = @"
            SELECT s.[ShipmentId], s.[CompanyId], s.[OrderId], s.[Status], s.[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.[Status] = @status";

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
        const string sql = @"
            SELECT s.[ShipmentId], s.[CompanyId], s.[OrderId], s.[Status], s.[ShippedAt]
            FROM [{{schema}}].[ShopShipments] AS s
            WHERE s.[Status] < @status";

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
        const string sql = @"
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[CustomerId] = @customerId";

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
        const string sql = @"
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[PlacedAt] >= @since";

        var parameters = new DynamicParameters();
        parameters.Add("since", since, dbType: DbType.DateTime2);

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
        // "orders" is kept only so that the signature has one parameter per source parameter:
        // an IQueryable cannot be composed into an SQL text, so the query reads the table ShopOrders.
        _ = orders;

        const string sql = @"
            SELECT TOP (@count) o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[IsCancelled] = CAST(0 AS bit)
            ORDER BY o.[PlacedAt]";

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
        const string sql = @"
            SELECT c.[CustomerId], c.[Name], c.[Notes]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Notes] IS NOT NULL";

        return connection.Query<ShopCustomer>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface with the email address of the user's account: ignored, not used in the translation and not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name): ignored, except for the model name, which is reported in the field 'model'."
  ],
  "assumptions": [
    "The input does not define the enum ShipmentStatus, although ShopShipment.Status and two queries use it. I defined it in Shop.cs as 'public enum ShipmentStatus : byte { Pending = 0, Shipped = 1, Delivered = 2 }'. The underlying type byte follows from the TINYINT column; the member Pending and all three numeric values are guesses.",
    "FindDeliveredShipments and FindUnshippedShipments pass the enum value as a tinyint parameter (@status) rather than writing a literal into the SQL, so the SQL follows the enum definition. If the real enum has other numeric values, only the enum in Shop.cs has to be corrected.",
    "The input shows no DbContext configuration and therefore no global query filter. I assumed that none exists, so IgnoreQueryFilters() in FindAllOrdersOfCustomer changes nothing and no other query on ShopOrders, ShopShipments or ShopCustomers gets a hidden predicate. If the real model has a filter (for example on IsCancelled), it must be added to every query except FindAllOrdersOfCustomer.",
    "FindFirstOpenOrders takes an IQueryable<ShopOrder> 'orders' in the source. Dapper cannot compose an SQL text over an IQueryable, so I assumed that 'orders' is ctx.ShopOrders (the whole table ShopOrders, with no filter). The parameter is kept in the signature under the same name and in the same position, declared nullable and not used; the caller can pass null.",
    "FindFirstOpenOrders orders only by PlacedAt, as the source does, and adds no tie-breaker. When several open orders share the same PlacedAt at the TOP boundary, which of them are returned and in what order is not determined in the source either.",
    "In FindRecentOrders the parameter 'since' is sent as datetime2 through DynamicParameters with DbType.DateTime2, the type EF Core uses for a DateTime parameter. Left as the legacy datetime type, the value would be rounded to 1/300 of a second and the comparison with the DATETIME2(3) column could return other rows.",
    "The queries without OrderBy in the source have no ORDER BY in the translation; I assumed that their rows are compared without regard to order.",
    "The input query files are method fragments without a class. I wrapped each in a public static class named <MethodName>Query in the namespace Shop and kept the input file names (*.query.cs).",
    "The non-nullable string property ShopCustomer.Name is initialised with 'null!' only to avoid nullable warning CS8618; Dapper overwrites it from the NOT NULL column.",
    "The schema placeholder is written in brackets, [{{schema}}], as in the DDL of the task, on the assumption that it is replaced with a bare schema name without brackets."
  ]
}
```