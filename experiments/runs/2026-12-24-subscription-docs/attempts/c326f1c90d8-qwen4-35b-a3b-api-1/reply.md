FILE: Shop.cs | CSharpEntity

```csharp
using System;

// Dapper entity classes: every property name matches the column name of the table it reads,
// so Dapper maps the columns by name. The tables already exist and are not created or changed here.
// Tables read by the translated queries:
//   {{schema}}.[ShopCustomers], {{schema}}.[ShopOrders], {{schema}}.[ShopOrderLines],
//   {{schema}}.[ShopOrderLineAllocations], {{schema}}.[ShopProducts], {{schema}}.[ShopDepartments]

namespace Shop;

// {{schema}}.[ShopCustomers]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

// {{schema}}.[ShopOrders]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// {{schema}}.[ShopOrderLines]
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

// {{schema}}.[ShopOrderLineAllocations]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

// {{schema}}.[ShopProducts]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

// {{schema}}.[ShopDepartments]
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

// from o in ctx.ShopOrders
// let allocations = ctx.ShopOrderLineAllocations.Count(a => a.CompanyId == o.CompanyId && a.OrderId == o.OrderId)
// select new { o.CompanyId, o.OrderId, Allocations = allocations }
public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = @"
SELECT [o].[CompanyId] AS [CompanyId],
       [o].[OrderId]   AS [OrderId],
       (SELECT COUNT(*)
          FROM {{schema}}.[ShopOrderLineAllocations] AS [a]
         WHERE [a].[CompanyId] = [o].[CompanyId]
           AND [a].[OrderId]   = [o].[OrderId]) AS [Allocations]
  FROM {{schema}}.[ShopOrders] AS [o]";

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

// ctx.ShopDepartments.Where(d => d.ParentDepartmentId.GetValueOrDefault() <= 1)
public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = @"
SELECT [d].[DepartmentId],
       [d].[ParentDepartmentId],
       [d].[Name]
  FROM {{schema}}.[ShopDepartments] AS [d]
 WHERE COALESCE([d].[ParentDepartmentId], 0) <= 1";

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

// ctx.ShopOrders.OrderBy(o => o.IsCancelled).ThenBy(o => o.PlacedAt).LastOrDefault()
public static class FindLastCancelledOrderQuery
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        const string sql = @"
SELECT TOP (1)
       [o].[CompanyId],
       [o].[OrderId],
       [o].[CustomerId],
       [o].[PlacedAt],
       [o].[IsCancelled]
  FROM {{schema}}.[ShopOrders] AS [o]
 ORDER BY [o].[IsCancelled] DESC,
          [o].[PlacedAt]    DESC";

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

// var hasCancelled = ctx.ShopOrders.Any(o => o.CustomerId == customerId && o.IsCancelled);
public static class HasCancelledOrdersQuery
{
    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT CASE WHEN EXISTS (
               SELECT 1 AS [one]
                 FROM {{schema}}.[ShopOrders] AS [o]
                WHERE [o].[CustomerId] = @customerId
                  AND [o].[IsCancelled] = 1)
            THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
       END AS [HasCancelled]";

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

// ctx.ShopOrderLines.GroupBy(ol => ol.ProductId)
//                   .Select(g => new { ProductId = g.Key, LargeLines = g.Count(ol => ol.Quantity > 5) })
public static class FindLargeLineCountsQuery
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
    {
        const string sql = @"
SELECT [ol].[ProductId] AS [ProductId],
       SUM(CASE WHEN [ol].[Quantity] > 5 THEN 1 ELSE 0 END) AS [LargeLines]
  FROM {{schema}}.[ShopOrderLines] AS [ol]
 GROUP BY [ol].[ProductId]";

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

// from o in ctx.ShopOrders
// join a in ctx.ShopOrderLineAllocations
//     on new { o.CompanyId, o.OrderId } equals new { a.CompanyId, a.OrderId } into allocations
// from a in allocations.DefaultIfEmpty()
// select new { o.CompanyId, o.OrderId, AllocationId = (int?)a.AllocationId, AllocatedQuantity = (int?)a.AllocatedQuantity }
public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        const string sql = @"
SELECT [o].[CompanyId]         AS [CompanyId],
       [o].[OrderId]           AS [OrderId],
       [a].[AllocationId]      AS [AllocationId],
       [a].[AllocatedQuantity] AS [AllocatedQuantity]
  FROM {{schema}}.[ShopOrders] AS [o]
  LEFT JOIN {{schema}}.[ShopOrderLineAllocations] AS [a]
    ON [a].[CompanyId] = [o].[CompanyId]
   AND [a].[OrderId]   = [o].[OrderId]";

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

// ctx.ShopProducts.Select(p => new { p.ProductId, FirstE = p.ProductName.IndexOf("e") })
public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[ProductId] AS [ProductId],
       CHARINDEX(N'e', [p].[ProductName]) AS [FirstE]
  FROM {{schema}}.[ShopProducts] AS [p]";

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

// ctx.ShopOrders.Where(o => o.PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0))
public static class FindAfternoonOrdersQuery
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT [o].[CompanyId],
       [o].[OrderId],
       [o].[CustomerId],
       [o].[PlacedAt],
       [o].[IsCancelled]
  FROM {{schema}}.[ShopOrders] AS [o]
 WHERE CAST([o].[PlacedAt] AS TIME(7)) > CAST('12:00:00' AS TIME(7))";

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

// ctx.ShopProducts.Where(p => p.Sku == sku)
public static class FindProductsBySkuQuery
{
    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
    {
        const string sql = @"
SELECT [p].[ProductId],
       [p].[ProductName],
       [p].[Sku],
       [p].[UnitPrice],
       [p].[IsDiscontinued]
  FROM {{schema}}.[ShopProducts] AS [p]
 WHERE [p].[Sku] = @sku";

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen (Alibaba Group); the exact model version is not identifiable from my own context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain POCOs: the build references no EF package, so [Table]/[Key]/[PrimaryKey] attributes cannot be used. Dapper maps columns to properties by name, so every property keeps the column name of the table it reads; the schema {{schema}} is written into every SQL text.",
    "Query method signatures: the open IDbConnection first, then one parameter per free variable (HasCancelledOrders takes int customerId, FindProductsBySku takes string sku); queries without free variables take only the connection.",
    "Each query file holds one public static class named <QueryName>Query (names must be unique in the assembly) and one public static method named exactly after its file, as the specification requires; the caller is assumed to locate the method by its name.",
    "Queries whose source ends in ToList() and returns an anonymous projection return List<dynamic> (Dapper rows) with column aliases identical to the projected member names; queries ending in entities return List<Entity>; FindLastCancelledOrder returns a list of at most one row because Query (not QuerySingle) is used so that an empty result yields an empty list, like LastOrDefault yielding null.",
    "No ORDER BY was added where the source query has none, so the row order matches the (unspecified) order of the source query; the caller is assumed to compare rows as sets/multisets.",
    "FindLastCancelledOrder: OrderBy(IsCancelled).ThenBy(PlacedAt).LastOrDefault() is translated as SELECT TOP (1) ... ORDER BY IsCancelled DESC, PlacedAt DESC, which yields the last row of the source ordering. Where (IsCancelled, PlacedAt) ties exist the picked row is non-deterministic for both queries.",
    "HasCancelledOrders: the single value is returned as one column named HasCancelled (variable hasCancelled with an upper-case first letter). It is produced with CAST(... AS BIT) so that the Dapper dynamic value is a Boolean, matching the Boolean the source query's hasCancelled holds.",
    "FindDepartmentsNearTop: ParentDepartmentId.GetValueOrDefault() <= 1 is translated as COALESCE(ParentDepartmentId, 0) <= 1, so rows with a NULL parent are included.",
    "FindLargeLineCounts: the filtered aggregate g.Count(ol => ol.Quantity > 5) is translated as SUM(CASE WHEN Quantity > 5 THEN 1 ELSE 0 END), which gives 0 for groups without a matching line, as the source does.",
    "FindOrderAllocations: the group join followed by DefaultIfEmpty() is translated as a LEFT JOIN; the (int?) casts of the source are plain nullable columns, so unmatched orders yield null AllocationId and null AllocatedQuantity.",
    "FindNameMarkers: string.IndexOf(\"e\") has no exact T-SQL counterpart. It is assumed that Entity Framework translates it to CHARINDEX, and the raw 1-based CHARINDEX result (0 when the character is absent) is emitted, without shifting it to the .NET 0-based / -1 convention. Under the CI_AS collation CHARINDEX matches 'E' as well as 'e', as a translated CHARINDEX would.",
    "FindAfternoonOrders: PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0) is translated as CAST(PlacedAt AS TIME(7)) > CAST('12:00:00' AS TIME(7)); both sides are cast explicitly to avoid any implicit-conversion ambiguity. Fractional seconds of the DATETIME2(3) column are preserved, so exactly 12:00:00.000 is excluded, as in the source.",
    "FindProductsBySku: sku is passed as an ordinary .NET string (Dapper sends it as NVarChar) while Sku is VARCHAR(32). The comparison returns the same rows as the source query (Entity Framework parameterizes strings as NVarChar too); no DbString/ANSI parameter was used to avoid fixed-length truncation.",
    "All SQL is plain T-SQL for SQL Server 2022 with no session, SET, schema or object changes; the {{schema}} placeholder is left verbatim in every SQL text."
  ]
}
```