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

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string Sku { get; set; }

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }

}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; }

}
```

FILE: FindLargeLineCountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLargeLineCountsQuery
{
public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT ol.ProductId AS ProductId
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        """).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

FILE: FindNameMarkersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
public static List<dynamic> FindNameMarkers(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT p.ProductId AS ProductId
        FROM {{schema}}.ShopProducts AS p
        """).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId
FROM {{schema}}.ShopProducts AS p
```

FILE: FindProductsBySkuQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsBySkuQuery
{
public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.Sku = @sku
        """, new { sku }).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopProducts AS p
WHERE p.Sku = @sku
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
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
    "Loss (ShopOrderLine): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocatedQuantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.Notes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.DepartmentId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.ParentDepartmentId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.DepartmentId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Failure (query FindAllocationCounts, unit FindAllocationCounts.query.cs, artifact CSharpQuery): The clause 'let allocations = ctx.ShopOrderLineAllocations\n                 .Count(a => a.CompanyId == o.CompanyId && a.OrderId == o.OrderId)' introduces a computed range variable, which the query representation has no place for; no artifact was generated.",
    "Failure (query FindDepartmentsNearTop, unit FindDepartmentsNearTop.query.cs, artifact CSharpQuery): The predicate 'd.ParentDepartmentId.GetValueOrDefault() <= 1' uses the method GetValueOrDefault() in 'd.ParentDepartmentId.GetValueOrDefault()', which is outside the vocabulary of expressions the query representation carries, and a query emitted without its filter would return different rows; no artifact was generated.",
    "Failure (query FindLastCancelledOrder, unit FindLastCancelledOrder.query.cs, artifact CSharpQuery): LastOrDefault() selects the last row of the ordering, which the query representation could carry only by reversing every ordering key, and an artifact emitted without it would answer something else; no artifact was generated.",
    "Failure (query HasCancelledOrders, unit HasCancelledOrders.query.cs, artifact CSharpQuery): Any() decides what the query returns and the representation does not carry it, so an artifact emitted without it would answer something else; no artifact was generated.",
    "Loss (query FindLargeLineCounts, unit FindLargeLineCounts.query.cs, artifact CSharpQuery): The projected expression 'g.Count(ol => ol.Quantity > 5)' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Failure (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): GroupJoin() decides what the query returns and the representation does not carry it, so an artifact emitted without it would answer something else; no artifact was generated.",
    "Failure (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): SelectMany() over 't.allocations.DefaultIfEmpty()', which is neither an association path from the row nor a query root, is not a join the query representation carries, and a query emitted without its join would return different rows; no artifact was generated.",
    "Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression 't1.t.o.CompanyId' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression 't1.t.o.OrderId' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression '(int?)t1.a.AllocationId' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression '(int?)t1.a.AllocatedQuantity' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query FindNameMarkers, unit FindNameMarkers.query.cs, artifact CSharpQuery): The projected expression 'p.ProductName.IndexOf(\"e\")' uses the method IndexOf() in 'p.ProductName.IndexOf(\"e\")', which is outside the vocabulary of expressions the query representation carries, and was dropped.",
    "Failure (query FindAfternoonOrders, unit FindAfternoonOrders.query.cs, artifact CSharpQuery): The predicate 'o.PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0)' uses a construct the condition tree cannot carry, and a query emitted without its filter would return different rows; no artifact was generated."
  ]
}
```
