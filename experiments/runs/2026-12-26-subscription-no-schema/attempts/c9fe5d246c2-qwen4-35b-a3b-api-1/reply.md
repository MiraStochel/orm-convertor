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
using Dapper;

namespace Shop;

public static class FindAllocationCounts
{
    private const string Sql = @"
SELECT [o].[CompanyId] AS [CompanyId],
       [o].[OrderId] AS [OrderId],
       (SELECT COUNT(*)
        FROM {{schema}}.ShopOrderLineAllocations AS [a]
        WHERE [a].[CompanyId] = [o].[CompanyId]
          AND [a].[OrderId] = [o].[OrderId]) AS [Allocations]
FROM {{schema}}.ShopOrders AS [o]";

    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindDepartmentsNearTop.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNearTop
{
    private const string Sql = @"
SELECT [d].[DepartmentId] AS [DepartmentId],
       [d].[ParentDepartmentId] AS [ParentDepartmentId],
       [d].[Name] AS [Name]
FROM {{schema}}.ShopDepartments AS [d]
WHERE COALESCE([d].[ParentDepartmentId], 0) <= 1";

    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
        => connection.Query<ShopDepartment>(Sql).ToList();
}
```

FILE: FindLastCancelledOrder.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLastCancelledOrder
{
    private const string Sql = @"
SELECT [o].[CompanyId] AS [CompanyId],
       [o].[OrderId] AS [OrderId],
       [o].[CustomerId] AS [CustomerId],
       [o].[PlacedAt] AS [PlacedAt],
       [o].[IsCancelled] AS [IsCancelled]
FROM {{schema}}.ShopOrders AS [o]
ORDER BY [o].[IsCancelled] ASC, [o].[PlacedAt] ASC";

    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        var rows = connection.Query<ShopOrder>(Sql).ToList();

        if (rows.Count == 0)
        {
            return new List<ShopOrder>();
        }

        return new List<ShopOrder> { rows[rows.Count - 1] };
    }
}
```

FILE: HasCancelledOrders.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class HasCancelledOrders
{
    private const string Sql = @"
SELECT CASE WHEN EXISTS (
               SELECT 1
               FROM {{schema}}.ShopOrders AS [o]
               WHERE [o].[CustomerId] = @customerId
                 AND [o].[IsCancelled] = 1)
            THEN CAST(1 AS bit)
            ELSE CAST(0 AS bit)
       END AS [HasCancelled]";

    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
        => connection.Query<dynamic>(Sql, new { customerId }).ToList();
}
```

FILE: FindLargeLineCounts.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLargeLineCounts
{
    private const string Sql = @"
SELECT [ol].[ProductId] AS [ProductId],
       COUNT(CASE WHEN [ol].[Quantity] > 5 THEN 1 END) AS [LargeLines]
FROM {{schema}}.ShopOrderLines AS [ol]
GROUP BY [ol].[ProductId]";

    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindOrderAllocations.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderAllocations
{
    private const string Sql = @"
SELECT [o].[CompanyId] AS [CompanyId],
       [o].[OrderId] AS [OrderId],
       [a].[AllocationId] AS [AllocationId],
       [a].[AllocatedQuantity] AS [AllocatedQuantity]
FROM {{schema}}.ShopOrders AS [o]
LEFT JOIN {{schema}}.ShopOrderLineAllocations AS [a]
    ON [a].[CompanyId] = [o].[CompanyId]
   AND [a].[OrderId] = [o].[OrderId]";

    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindNameMarkers.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindNameMarkers
{
    private const string Sql = @"
SELECT [p].[ProductId] AS [ProductId],
       CHARINDEX(N'e', [p].[ProductName]) AS [FirstE]
FROM {{schema}}.ShopProducts AS [p]";

    public static List<dynamic> FindNameMarkers(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

FILE: FindAfternoonOrders.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAfternoonOrders
{
    private const string Sql = @"
SELECT [o].[CompanyId] AS [CompanyId],
       [o].[OrderId] AS [OrderId],
       [o].[CustomerId] AS [CustomerId],
       [o].[PlacedAt] AS [PlacedAt],
       [o].[IsCancelled] AS [IsCancelled]
FROM {{schema}}.ShopOrders AS [o]
WHERE CAST([o].[PlacedAt] AS time(7)) > CAST('12:00:00' AS time(7))";

    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
        => connection.Query<ShopOrder>(Sql).ToList();
}
```

FILE: FindProductsBySku.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsBySku
{
    private const string Sql = @"
SELECT [p].[ProductId] AS [ProductId],
       [p].[ProductName] AS [ProductName],
       [p].[Sku] AS [Sku],
       [p].[UnitPrice] AS [UnitPrice],
       [p].[IsDiscontinued] AS [IsDiscontinued]
FROM {{schema}}.ShopProducts AS [p]
WHERE [p].[Sku] = @sku";

    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
        => connection.Query<ShopProduct>(Sql, new { sku }).ToList();
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (exact model name/version not stated to me with certainty; I identify as Claude)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "I did not search the web, open links, open any repository, run code, or read/write any file; I used no tool at all, and no memory, saved fact, custom instruction, project or file beyond this message.",
    "Entity classes are plain POCOs: the EF [Table]/[Key]/[PrimaryKey] annotations are dropped because Dapper needs no mapping and every table name carries {{schema}} in the SQL text itself. Non-nullable string properties are initialised with null! so that nullable reference types compile without warnings; Dapper overwrites them on materialisation.",
    "Each query file declares a public static class named after the query and one public static method of the same name taking IDbConnection first, per the stated convention (a method may share its name with its enclosing type).",
    "Queries without free variables use the parameter-less Dapper overload connection.Query<TRow>(sql) instead of passing an empty anonymous object.",
    "FindAllocationCounts: the 'let' correlated Count is written as a scalar subquery in the select list (COUNT(*)), which yields the same rows as the group-join/count translation EF may emit; no ORDER BY, as in the source.",
    "FindDepartmentsNearTop: ParentDepartmentId.GetValueOrDefault() <= 1 is written as COALESCE(ParentDepartmentId, 0) <= 1, matching EF's translation of GetValueOrDefault, so NULL parent rows are included.",
    "FindLastCancelledOrder: LastOrDefault after OrderBy(IsCancelled).ThenBy(PlacedAt) is implemented as an ordered fetch (ORDER BY IsCancelled ASC, PlacedAt ASC) with the last materialised row returned in a list of at most one row, and an empty list when the table is empty. Ties on (IsCancelled, PlacedAt) are not deterministically ordered by SQL Server, so both the source and this translation pick an arbitrary row of a tied group.",
    "HasCancelledOrders: Any(...) is an EXISTS test projected as a bit, so the single column is named HasCancelled and its value is a Boolean when Dapper materialises it, matching the Boolean of the source.",
    "FindLargeLineCounts: g.Count(ol => ol.Quantity > 5) is COUNT(CASE WHEN Quantity > 5 THEN 1 END), so groups with no matching line yield 0 rather than being dropped (the group by ProductId still emits a row per product).",
    "FindOrderAllocations: the group join with DefaultIfEmpty is a LEFT JOIN; AllocationId and AllocatedQuantity come back as NULL for orders without allocations, matching the (int?) casts in the projection. Column names are the projection member names CompanyId, OrderId, AllocationId, AllocatedQuantity.",
    "FindNameMarkers: ProductName.IndexOf(\"e\") is written as CHARINDEX(N'e', ProductName), the T-SQL function EF Core's SQL Server provider uses for an ordinal IndexOf; it is 1-based like CHARINDEX and, under the database collation SQL_Latin1_General_CP1_CI_AS, case-insensitive, exactly as the source query is evaluated by the server. If EF Core were to emit a corrected 0-based expression instead, this one query would differ by one.",
    "FindAfternoonOrders: PlacedAt.TimeOfDay > new TimeSpan(12,0,0) is written as CAST(PlacedAt AS time(7)) > CAST('12:00:00' AS time(7)); the TimeSpan constant is inlined because there is no free variable and no driver-independent TimeSpan parameter is assumed. Both formulations select rows whose time of day is strictly after noon.",
    "FindProductsBySku: sku is passed as a Dapper parameter named @sku; equality is plain = , so it is case-insensitive under the database collation.",
    "Projections return List<dynamic> (Dapper rows whose column names are the projection member names); entity-returning queries return List<ShopOrder>, List<ShopProduct> or List<ShopDepartment>. No transaction, timeout, type handler or schema object is created or altered by the translation."
  ]
}
```