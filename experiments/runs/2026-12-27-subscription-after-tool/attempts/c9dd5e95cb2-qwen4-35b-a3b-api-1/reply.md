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

FILE: FindAllocationCountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   (SELECT COUNT(*)
                    FROM {{schema}}.ShopOrderLineAllocations AS a
                    WHERE a.CompanyId = o.CompanyId
                      AND a.OrderId = o.OrderId) AS Allocations
            FROM {{schema}}.ShopOrders AS o
            """).ToList();
    }
}
```

FILE: FindDepartmentsNearTopQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        return connection.Query<ShopDepartment>(
            """
            SELECT *
            FROM {{schema}}.ShopDepartments AS d
            WHERE COALESCE(d.ParentDepartmentId, 0) <= 1
            """).ToList();
    }
}
```

FILE: FindLastCancelledOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        return connection.Query<ShopOrder>(
            """
            SELECT TOP (1) *
            FROM {{schema}}.ShopOrders AS o
            ORDER BY o.IsCancelled DESC, o.PlacedAt DESC
            """).ToList();
    }
}
```

FILE: HasCancelledOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class HasCancelledOrdersQuery
{
    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
    {
        return connection.Query(
            """
            SELECT CASE WHEN EXISTS (SELECT 1
                                     FROM {{schema}}.ShopOrders AS o
                                     WHERE o.CustomerId = @customerId
                                       AND o.IsCancelled = 1)
                        THEN CAST(1 AS BIT)
                        ELSE CAST(0 AS BIT)
                   END AS HasCancelled
            """, new { customerId }).ToList();
    }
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
            SELECT ol.ProductId AS ProductId,
                   COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END) AS LargeLines
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            """).ToList();
    }
}
```

FILE: FindOrderAllocationsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   a.AllocationId AS AllocationId,
                   a.AllocatedQuantity AS AllocatedQuantity
            FROM {{schema}}.ShopOrders AS o
            LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                ON a.CompanyId = o.CompanyId
               AND a.OrderId = o.OrderId
            """).ToList();
    }
}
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
            SELECT p.ProductId AS ProductId,
                   CHARINDEX('e', p.ProductName) - 1 AS FirstE
            FROM {{schema}}.ShopProducts AS p
            """).ToList();
    }
}
```

FILE: FindAfternoonOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
    {
        return connection.Query<ShopOrder>(
            """
            SELECT *
            FROM {{schema}}.ShopOrders AS o
            WHERE CAST(o.PlacedAt AS TIME(7)) > CAST('12:00:00' AS TIME(7))
            """).ToList();
    }
}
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

REPORT:

```json
{
  "model": "Claude (Anthropic) - the exact model name and version were not reported to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Scope: only the CSharpEntity and CSharpQuery files are written; the program's side artefacts SqlQuery.sql, SqlQuery2.sql and SqlQuery3.sql (role SqlQuery) are not part of the answer form and were dropped - their text is carried inline in the query files.",
    "Query FindAllocationCounts: the correlated count is written as a scalar subquery in T-SQL, so it returns one row per order, with Allocations = 0 where the order has no allocation line (COUNT over an empty group would not appear at all, so a subquery is used rather than a JOIN + GROUP BY).",
    "Query FindDepartmentsNearTop: GetValueOrDefault() is taken to be the EF Core translation COALESCE(column, 0), so the predicate is COALESCE(d.ParentDepartmentId, 0) <= 1; NULL rows with ParentDepartmentId NULL count as 0 and are returned.",
    "Query FindLastCancelledOrder: LastOrDefault() over OrderBy(IsCancelled).ThenBy(PlacedAt) is written as SELECT TOP (1) ... ORDER BY IsCancelled DESC, PlacedAt DESC. Where several orders share the same IsCancelled and PlacedAt the ordering has no tie-breaker and the source query is equally arbitrary, so the chosen row cannot be pinned down; the query returns a list of at most one row and an empty list when there is no order.",
    "Query HasCancelledOrders: Any() is written as EXISTS inside a CASE, and the result is cast to BIT so the single column is read as a Boolean; the column is named HasCancelled, after the variable it is assigned to, with an upper-case first letter.",
    "Query FindLargeLineCounts: the conditional count g.Count(ol => ol.Quantity > 5) is written as COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END), which keeps every ProductId of the group and yields 0 where no line has Quantity > 5.",
    "Query FindOrderAllocations: the GroupJoin + DefaultIfEmpty is written as a LEFT JOIN, and the nullable projections (int?)a.AllocationId and (int?)a.AllocatedQuantity fall out of the nullable columns, giving NULL rows where an order has no allocation.",
    "Query FindNameMarkers: p.ProductName.IndexOf(\"e\") is written as CHARINDEX('e', p.ProductName) - 1, which is the EF Core translation; the literal takes the collation of the column, so under SQL_Latin1_General_CP1_CI_AS the search is case-insensitive, as in the source.",
    "Query FindAfternoonOrders: o.PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0) is written as CAST(o.PlacedAt AS TIME(7)) > CAST('12:00:00' AS TIME(7)); TIME(7) keeps the full precision of DATETIME2(3), and the comparison is strict, so exactly 12:00:00 is excluded.",
    "Every entity query reads its columns with SELECT * from the table in {{schema}}; {{schema}} is written literally in every SQL text and is replaced before compilation.",
    "Projections return List<dynamic> with column names taken from the source projection members (CompanyId, OrderId, Allocations, ProductId, LargeLines, AllocationId, AllocatedQuantity, FirstE, HasCancelled); Dapper's MatchNamesWithUnderscores stays false, so no name is altered.",
    "No information the queries need is missing from the input; customerId is the free variable of HasCancelledOrders (a 32-bit integer) and sku the free variable of FindProductsBySku (a string).",
    "Entity files are left as the program wrote them: plain public classes in namespace Shop with public get/set properties, no table annotation, because Dapper maps by property and column name and the schema is carried by the SQL text.",
    "I used no tool, consulted no source and received no context beyond this message."
  ]
}
```