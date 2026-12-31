FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

public class ShopShipment
{
    public int ShipmentId { get; set; }

    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public byte Status { get; set; }

    public DateTime? ShippedAt { get; set; }

}
```

FILE: FindShipmentsOfOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopShipment>(
            """
            SELECT *
            FROM {{schema}}.ShopShipments AS s
            WHERE s.CompanyId = @companyId AND s.OrderId = @orderId
            """, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindDeliveredShipmentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(
            """
            SELECT *
            FROM {{schema}}.ShopShipments AS s
            WHERE s.Status = 2
            """).ToList();
    }
}
```

FILE: FindUnshippedShipmentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        return connection.Query<ShopShipment>(
            """
            SELECT *
            FROM {{schema}}.ShopShipments AS s
            WHERE s.Status < 1
            """).ToList();
    }
}
```

FILE: FindAllOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<ShopOrder>(
            """
            SELECT *
            FROM {{schema}}.ShopOrders AS s
            WHERE s.CustomerId = @customerId
            """, new { customerId }).ToList();
    }
}
```

FILE: FindRecentOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(
            """
            SELECT *
            FROM {{schema}}.ShopOrders AS o
            WHERE o.PlacedAt >= @since
              AND o.IsCancelled = 0
            """, parameters).ToList();
    }
}
```

FILE: FindFirstOpenOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, IQueryable<ShopOrder> orders, int count)
    {
        if (count <= 0)
        {
            return new List<ShopOrder>();
        }

        return connection.Query<ShopOrder>(
            """
            SELECT TOP (@count) *
            FROM {{schema}}.ShopOrders AS o
            WHERE o.IsCancelled = 0
            ORDER BY o.PlacedAt
            """, new { count }).ToList();
    }
}
```

FILE: FindCustomersWithNotesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
    public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
    {
        return connection.Query<ShopCustomer>(
            """
            SELECT *
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Notes IS NOT NULL
            """).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (model version not supplied by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindDeliveredShipments and FindUnshippedShipments: the input references ShipmentStatus but declares neither that enumeration nor its numeric values. It is assumed that the statuses progress from an unshipped value 0 to Shipped = 1 and Delivered = 2; consequently Delivered is compared with 2 and Status < Shipped with Status < 1.",
    "FindRecentOrders: the input does not state the definition of the global query filter on ShopOrder, but its existence is revealed by IgnoreQueryFilters and the only suitable property in the input is IsCancelled. It is assumed that the filter is !IsCancelled, so FindRecentOrders restricts the query to IsCancelled = 0.",
    "FindFirstOpenOrders: the input does not state what IQueryable<ShopOrder> the caller passes as orders. It is assumed to be the unfiltered ShopOrders DbSet, subject only to the global filter, so the Dapper query reads ShopOrders directly and applies the explicit !IsCancelled condition. An arbitrary prefiltered IQueryable cannot be composed into static Dapper SQL from the available input; the parameter is therefore not inspected.",
    "FindAllOrdersOfCustomer: no correction was needed after IgnoreQueryFilters was left out, because the Dapper SQL has no global query filter and therefore already returns all matching rows.",
    "FindRecentOrders: since is bound as DbType.DateTime2 so that the comparison against DATETIME2(3) preserves the DateTime value instead of using Dapper's default DateTime parameter type."
  ]
}
```