FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[CompanyId] AS [CompanyId],
                   [o].[OrderId] AS [OrderId],
                   (SELECT COUNT(*)
                      FROM {{schema}}.[ShopOrderLineAllocations] AS [a]
                     WHERE [a].[CompanyId] = [o].[CompanyId]
                       AND [a].[OrderId] = [o].[OrderId]) AS [Allocations]
              FROM {{schema}}.[ShopOrders] AS [o];
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsNearTop.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = """
            SELECT [d].[DepartmentId],
                   [d].[ParentDepartmentId],
                   [d].[Name]
              FROM {{schema}}.[ShopDepartments] AS [d]
             WHERE COALESCE([d].[ParentDepartmentId], 0) <= 1;
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

FILE: FindLastCancelledOrder.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        const string sql = """
            SELECT TOP (1) [o].[CompanyId],
                           [o].[OrderId],
                           [o].[CustomerId],
                           [o].[PlacedAt],
                           [o].[IsCancelled]
              FROM {{schema}}.[ShopOrders] AS [o]
             ORDER BY [o].[IsCancelled] DESC, [o].[PlacedAt] DESC;
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: HasCancelledOrders.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class HasCancelledOrdersQuery
{
    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT CAST(CASE WHEN EXISTS (
                        SELECT 1
                          FROM {{schema}}.[ShopOrders] AS [o]
                         WHERE [o].[CustomerId] = @customerId
                           AND [o].[IsCancelled] = 1)
                     THEN 1 ELSE 0 END AS BIT) AS [HasCancelled];
            """;

        return connection.Query<dynamic>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindLargeLineCounts.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLargeLineCountsQuery
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ol].[ProductId] AS [ProductId],
                   COUNT(CASE WHEN [ol].[Quantity] > 5 THEN 1 END) AS [LargeLines]
              FROM {{schema}}.[ShopOrderLines] AS [ol]
             GROUP BY [ol].[ProductId];
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrderAllocations.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[CompanyId] AS [CompanyId],
                   [o].[OrderId] AS [OrderId],
                   [a].[AllocationId] AS [AllocationId],
                   [a].[AllocatedQuantity] AS [AllocatedQuantity]
              FROM {{schema}}.[ShopOrders] AS [o]
              LEFT JOIN {{schema}}.[ShopOrderLineAllocations] AS [a]
                ON [a].[CompanyId] = [o].[CompanyId]
               AND [a].[OrderId] = [o].[OrderId];
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindNameMarkers.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[ProductId] AS [ProductId],
                   CHARINDEX(N'e', [p].[ProductName]) - 1 AS [FirstE]
              FROM {{schema}}.[ShopProducts] AS [p];
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindAfternoonOrders.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[CompanyId],
                   [o].[OrderId],
                   [o].[CustomerId],
                   [o].[PlacedAt],
                   [o].[IsCancelled]
              FROM {{schema}}.[ShopOrders] AS [o]
             WHERE CAST([o].[PlacedAt] AS TIME) > CAST('12:00:00' AS TIME(0));
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: FindProductsBySku.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsBySkuQuery
{
    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
    {
        const string sql = """
            SELECT [p].[ProductId],
                   [p].[ProductName],
                   [p].[Sku],
                   [p].[UnitPrice],
                   [p].[IsDiscontinued]
              FROM {{schema}}.[ShopProducts] AS [p]
             WHERE [p].[Sku] = @sku;
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - operating as the assistant for this translation task",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The task asks for a class per query file and for a method named after the file, but C# forbids a member with the same name as its enclosing type (CS0542). The method names are therefore kept exactly as the task requires (FindAllocationCounts, FindDepartmentsNearTop, FindLastCancelledOrder, HasCancelledOrders, FindLargeLineCounts, FindOrderAllocations, FindNameMarkers, FindAfternoonOrders, FindProductsBySku) and the enclosing static classes are named with a 'Query' suffix (FindAllocationCountsQuery, ... FindProductsBySkuQuery) so that the code compiles; each file still holds one public static class with one public static method.",
    "All six entity classes stay in the single file Shop.cs (namespace Shop); they are plain POCOs with no EF or mapping attributes, so every table's schema {{schema}} is written in the SQL texts instead, which cover all six tables (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments).",
    "Non-nullable string properties carry a 'null!' initializer only to stay silent under nullable reference types; names and types are unchanged.",
    "Queries with no free variable call connection.Query<TRow>(sql) without a parameter object; queries with a free variable pass 'new { customerId }' or 'new { sku }' with the source's parameter names.",
    "Projections return List<dynamic> whose column names are exactly the names the source projection or the assigned variable gives (CompanyId, OrderId, Allocations / ProductId, LargeLines / AllocationId, AllocatedQuantity / ProductId, FirstE / HasCancelled); entity queries return the entity type, and a query ending in a single entity returns a list of at most one row.",
    "FindLastCancelledOrder: OrderBy(IsCancelled).ThenBy(PlacedAt).LastOrDefault() is read as the last row of that ordering, translated to SELECT TOP (1) ... ORDER BY IsCancelled DESC, PlacedAt DESC (at most one row). If several rows tie on both keys, which one is picked is arbitrary, as in the source.",
    "FindDepartmentsNearTop: ParentDepartmentId.GetValueOrDefault() <= 1 is translated to COALESCE(ParentDepartmentId, 0) <= 1, so NULL parents are treated as 0 and included.",
    "FindNameMarkers: ProductName.IndexOf(\"e\") is translated to CHARINDEX(N'e', ProductName) - 1, which yields the 0-based position and -1 when absent; as with the source, the search follows the column collation (case-insensitive under SQL_Latin1_General_CP1_CI_AS).",
    "FindAfternoonOrders: PlacedAt.TimeOfDay > new TimeSpan(12,0,0) is translated to CAST(PlacedAt AS TIME) > CAST('12:00:00' AS TIME(0)), i.e. the time-of-day part is compared strictly, so exactly 12:00:00.000 is excluded.",
    "FindAllocationCounts keeps the correlated COUNT subquery form of the source's 'let allocations = ...Count(...)'; FindLargeLineCounts uses COUNT(CASE WHEN Quantity > 5 THEN 1 END) for the filtered count in the group, which yields the same int values as a conditional sum.",
    "FindOrderAllocations: the group-join with DefaultIfEmpty() becomes a LEFT JOIN; unmatched rows produce NULL in AllocationId and AllocatedQuantity, matching the (int?) casts of the source.",
    "HasCancelledOrders returns one row whose single column HasCancelled is cast to BIT so that Dapper materialises a Boolean, matching the Boolean the source's Any() produces.",
    "No ORDER BY was added where the source query has none; the row order of such queries is unspecified in both the source and the translation. Columns are listed explicitly so the mapped types follow the table definitions (BIT to bool, DATETIME2(3) to DateTime, DECIMAL(18,4) to decimal).",
    "Nothing was created, altered or dropped: the translation only issues SELECT statements against the existing {{schema}} tables and configures no connection, transaction, type handler or SqlMapper setting."
  ]
}
```