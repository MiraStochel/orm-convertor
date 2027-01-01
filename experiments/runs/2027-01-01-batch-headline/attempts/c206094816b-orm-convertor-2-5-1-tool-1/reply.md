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

    public ShipmentStatus Status { get; set; }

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

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopShipments AS s
WHERE s.CompanyId = @companyId AND s.OrderId = @orderId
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

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopOrders AS s
WHERE s.CustomerId = @customerId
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

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopCustomers AS c
WHERE c.Notes IS NOT NULL
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness (ShopShipment.Status): The type 'ShipmentStatus' of the property is neither a scalar of the neutral type model, nor a collection of one, nor an entity of the conversion; the output repeats the name as the source wrote it, which a target outside the source's ecosystem need not accept (decisions 014 and 075).",
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Notes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.ShipmentId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.Status): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.ShippedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.ShipmentId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Failure (query FindDeliveredShipments, unit FindDeliveredShipments.query.cs, artifact CSharpQuery): The scalar of the parameter 'ShipmentStatus_Delivered' does not follow from what it is compared against, so the generated method cannot type it; no artifact was generated.",
    "Failure (query FindUnshippedShipments, unit FindUnshippedShipments.query.cs, artifact CSharpQuery): The scalar of the parameter 'ShipmentStatus_Shipped' does not follow from what it is compared against, so the generated method cannot type it; no artifact was generated.",
    "Loss (query FindAllOrdersOfCustomer, unit FindAllOrdersOfCustomer.query.cs, artifact CSharpQuery): The query calls IgnoreQueryFilters(), which the query representation does not carry; the call was left out.",
    "Failure (query FindRecentOrders, unit FindRecentOrders.query.cs, artifact CSharpQuery): The query reads the entity 'ShopOrder', whose rows the source filters by a global query filter, which IgnoreQueryFilters() in a query over it reveals, which the query representation does not carry; a query emitted without it would return rows the source leaves out; no artifact was generated.",
    "Failure (query FindFirstOpenOrders, unit FindFirstOpenOrders.query.cs, artifact CSharpQuery): The chain starts at 'orders', a parameter the unit declares as IQueryable<ShopOrder>: the query that reaches the provider begins with what the caller passes, which the text does not state; no artifact was generated."
  ]
}
```
