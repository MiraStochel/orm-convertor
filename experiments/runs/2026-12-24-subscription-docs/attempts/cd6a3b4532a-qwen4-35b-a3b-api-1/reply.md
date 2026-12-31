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

public class ShopShipment
{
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

public static class FindShipmentsOfOrderQuery
{
    public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
    {
        const string sql = @"
SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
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

public static class FindDeliveredShipmentsQuery
{
    public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection)
    {
        const string sql = @"
SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
FROM [{{schema}}].[ShopShipments]
WHERE [Status] = @status";

        return connection.Query<ShopShipment>(sql, new { status = ShipmentStatus.Delivered }).ToList();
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

public static class FindUnshippedShipmentsQuery
{
    public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection)
    {
        const string sql = @"
SELECT [ShipmentId], [CompanyId], [OrderId], [Status], [ShippedAt]
FROM [{{schema}}].[ShopShipments]
WHERE [Status] < @status";

        return connection.Query<ShopShipment>(sql, new { status = ShipmentStatus.Shipped }).ToList();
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

public static class FindAllOrdersOfCustomerQuery
{
    public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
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

public static class FindRecentOrdersQuery
{
    public static List<ShopOrder> FindRecentOrders(IDbConnection connection, DateTime since)
    {
        const string sql = @"
SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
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

public static class FindFirstOpenOrdersQuery
{
    public static List<ShopOrder> FindFirstOpenOrders(IDbConnection connection, int count)
    {
        const string sql = @"
SELECT TOP (@count) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
FROM [{{schema}}].[ShopOrders]
WHERE [IsCancelled] = 0
ORDER BY [PlacedAt]";

        return connection.Query<ShopOrder>(sql, new { count }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model name and version are not stated anywhere in my context, so I cannot name them with certainty.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShipmentStatus is referenced by the input (ShopShipment.Status, ShipmentStatus.Delivered, ShipmentStatus.Shipped) but never defined. I defined it in Shop.cs as a byte-backed enum with Pending = 0, Shipped = 1, Delivered = 2. The underlying type is byte because the column is TINYINT (EF Core maps byte-backed enums to TINYINT); Delivered is ordered after Shipped because the source compares Status < ShipmentStatus.Shipped for unshipped rows and Status = Delivered for delivered ones. The numeric values must agree with the values stored in the data, which the input does not reveal.",
    "The EF attributes ([Table], [Key], [PrimaryKey], [Schema]) were dropped: Dapper maps by column name, so the entity classes are plain POCOs and the schema {{schema}} appears in every SQL text instead.",
    "Row order: no ORDER BY was added where the source LINQ query has none (FindShipmentsOfOrder, FindDeliveredShipments, FindUnshippedShipments, FindAllOrdersOfCustomer, FindRecentOrders), so those methods do not promise an order, exactly as the source does not. FindFirstOpenOrders keeps ORDER BY [PlacedAt] because the source ends with .OrderBy(o => o.PlacedAt).",
    "FindFirstOpenOrders takes IQueryable<ShopOrder> orders in the source. Dapper has no equivalent of a passed-in queryable (and the caller's project references no EF package), so that parameter was dropped and the method signature is (IDbConnection connection, int count). The SQL reads {{schema}}.[ShopOrders], i.e. the same table the source's orders queryable was rooted at (ctx.ShopOrders).",
    ".IgnoreQueryFilters() in FindAllOrdersOfCustomer has no effect here: the input declares no global query filters, so the SQL carries only the CustomerId predicate.",
    "Parameters are passed as anonymous objects with the source parameter names (companyId, orderId, customerId, since, count) plus a status parameter for the two enum comparisons in the parameterless shipment queries; Dapper sends an enum parameter as its underlying value.",
    "DateTime parameters are passed as plain DateTime values, so the driver sends them with its default DateTime mapping. A 'since' value that is not an exact multiple of 1/300 s could therefore round slightly differently than a datetime2 parameter would; test values are assumed to be exact timestamps.",
    "SELECT TOP (@count) is used for .Take(count); count is assumed to be >= 0 (a negative count would be an error in T-SQL, just as it would be an error in the source pipeline's SQL translation).",
    "Column lists are written out explicitly, matching the DDL columns of each table one-to-one; no computed, aliased or extra columns are selected, so no projection type was needed and every query returns its entity class.",
    "ShopCustomer.Name is declared as non-nullable string exactly as in the input; with nullable reference types enabled this may produce a CS8618 warning, which does not prevent compilation."
  ]
}
```