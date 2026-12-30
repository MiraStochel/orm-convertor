FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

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

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
}
```

FILE: FindAllocationCounts.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = @"
SELECT o.CompanyId AS CompanyId,
       o.OrderId   AS OrderId,
       (SELECT COUNT(*)
          FROM {{schema}}.ShopOrderLineAllocations AS a
         WHERE a.CompanyId = o.CompanyId
           AND a.OrderId = o.OrderId) AS Allocations
  FROM {{schema}}.ShopOrders AS o;";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsNearTop.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = @"
SELECT d.DepartmentId       AS DepartmentId,
       d.ParentDepartmentId AS ParentDepartmentId,
       d.Name               AS Name
  FROM {{schema}}.ShopDepartments AS d
 WHERE COALESCE(d.ParentDepartmentId, 0) <= 1;";

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

FILE: FindLastCancelledOrder.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        const string sql = @"
SELECT TOP (1)
       o.CompanyId   AS CompanyId,
       o.OrderId     AS OrderId,
       o.CustomerId  AS CustomerId,
       o.PlacedAt    AS PlacedAt,
       o.IsCancelled AS IsCancelled
  FROM {{schema}}.ShopOrders AS o
 ORDER BY o.IsCancelled DESC, o.PlacedAt DESC;";

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: HasCancelledOrders.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class HasCancelledOrdersQuery
{
    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT CASE WHEN EXISTS (
                SELECT 1
                  FROM {{schema}}.ShopOrders AS o
                 WHERE o.CustomerId = @customerId
                   AND o.IsCancelled = 1)
            THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
       END AS HasCancelled;";

        return connection.Query<dynamic>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindLargeLineCounts.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLargeLineCountsQuery
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.ProductId AS ProductId,
       SUM(CASE WHEN ol.Quantity > 5 THEN 1 ELSE 0 END) AS LargeLines
  FROM {{schema}}.ShopOrderLines AS ol
 GROUP BY ol.ProductId;";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrderAllocations.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        const string sql = @"
SELECT o.CompanyId         AS CompanyId,
       o.OrderId           AS OrderId,
       a.AllocationId      AS AllocationId,
       a.AllocatedQuantity AS AllocatedQuantity
  FROM {{schema}}.ShopOrders AS o
  LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
         ON a.CompanyId = o.CompanyId
        AND a.OrderId = o.OrderId;";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindNameMarkers.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId AS ProductId,
       CHARINDEX('e', p.ProductName) - 1 AS FirstE
  FROM {{schema}}.ShopProducts AS p;";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindAfternoonOrders.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT o.CompanyId   AS CompanyId,
       o.OrderId     AS OrderId,
       o.CustomerId  AS CustomerId,
       o.PlacedAt    AS PlacedAt,
       o.IsCancelled AS IsCancelled
  FROM {{schema}}.ShopOrders AS o
 WHERE CAST(o.PlacedAt AS TIME) > '12:00:00';";

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: FindProductsBySku.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsBySkuQuery
{
    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
    {
        const string sql = @"
SELECT p.ProductId      AS ProductId,
       p.ProductName    AS ProductName,
       p.Sku            AS Sku,
       p.UnitPrice      AS UnitPrice,
       p.IsDiscontinued AS IsDiscontinued
  FROM {{schema}}.ShopProducts AS p
 WHERE p.Sku = @sku;";

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "claude (Sonnet 4.5)",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query classes are named after their file with the suffix Query (e.g. FindNameMarkersQuery), because a C# member may not carry the name of its enclosing type; the method names stay exactly as the files name them (FindAllocationCounts, FindDepartmentsNearTop, ...).",
    "The entity classes are plain POCOs without data-annotations; non-nullable string properties get '= null!;' initializers so that nullable reference types are satisfied without warnings.",
    "Projections (FindAllocationCounts, FindLargeLineCounts, FindOrderAllocations, FindNameMarkers) return List<dynamic>, and the single-value query HasCancelledOrders returns a one-row List<dynamic> whose column is named HasCancelled; it is cast to BIT so Dapper materialises a Boolean, as the source Any() does.",
    "LastOrDefault() over OrderBy(IsCancelled).ThenBy(PlacedAt) is translated as SELECT TOP (1) ... ORDER BY IsCancelled DESC, PlacedAt DESC, and is returned as a list of at most one row; ties on both keys are resolved arbitrarily by SQL Server, as in the source.",
    "ParentDepartmentId.GetValueOrDefault() <= 1 is translated as COALESCE(ParentDepartmentId, 0) <= 1, and PlacedAt.TimeOfDay > new TimeSpan(12,0,0) as CAST(PlacedAt AS TIME) > '12:00:00'.",
    "ProductName.IndexOf(\"e\") is translated as CHARINDEX('e', ProductName) - 1, matching the 0-based, not-found-is-minus-one semantics of .NET under the database's case-insensitive collation.",
    "No ORDER BY was added to the unordered queries, and the literal {{schema}} placeholder is written verbatim in every table name of every SQL text."
  ]
}
```