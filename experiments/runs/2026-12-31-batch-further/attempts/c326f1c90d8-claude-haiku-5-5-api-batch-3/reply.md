FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: FindAllocationCounts.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId],
                   o.[OrderId],
                   (SELECT COUNT(*)
                      FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                     WHERE a.[CompanyId] = o.[CompanyId]
                       AND a.[OrderId] = o.[OrderId]) AS [Allocations]
              FROM [{{schema}}].[ShopOrders] AS o
             ORDER BY o.[CompanyId], o.[OrderId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsNearTop.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId],
                   d.[ParentDepartmentId],
                   d.[Name]
              FROM [{{schema}}].[ShopDepartments] AS d
             WHERE ISNULL(d.[ParentDepartmentId], 0) <= 1
             ORDER BY d.[DepartmentId]
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

FILE: FindLastCancelledOrder.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        const string sql = """
            SELECT TOP (1) o.[CompanyId],
                           o.[OrderId],
                           o.[CustomerId],
                           o.[PlacedAt],
                           o.[IsCancelled]
              FROM [{{schema}}].[ShopOrders] AS o
             ORDER BY o.[IsCancelled] DESC,
                      o.[PlacedAt] DESC,
                      o.[CompanyId] DESC,
                      o.[OrderId] DESC
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: HasCancelledOrders.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class HasCancelledOrdersQuery
{
    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT CAST(CASE WHEN EXISTS (
                           SELECT 1
                             FROM [{{schema}}].[ShopOrders] AS o
                            WHERE o.[CustomerId] = @customerId
                              AND o.[IsCancelled] = 1)
                        THEN 1 ELSE 0 END AS bit) AS [HasCancelled]
            """;

        return connection.Query(sql, new { customerId }).ToList();
    }
}
```

FILE: FindLargeLineCounts.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLargeLineCountsQuery
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[ProductId],
                   COUNT(CASE WHEN ol.[Quantity] > 5 THEN 1 END) AS [LargeLines]
              FROM [{{schema}}].[ShopOrderLines] AS ol
             GROUP BY ol.[ProductId]
             ORDER BY ol.[ProductId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindOrderAllocations.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId],
                   o.[OrderId],
                   a.[AllocationId],
                   a.[AllocatedQuantity]
              FROM [{{schema}}].[ShopOrders] AS o
              LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                ON a.[CompanyId] = o.[CompanyId]
               AND a.[OrderId] = o.[OrderId]
             ORDER BY o.[CompanyId], o.[OrderId], a.[LineNumber], a.[AllocationId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindNameMarkers.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductId],
                   CHARINDEX(N'e', p.[ProductName]) - 1 AS [FirstE]
              FROM [{{schema}}].[ShopProducts] AS p
             ORDER BY p.[ProductId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindAfternoonOrders.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId],
                   o.[OrderId],
                   o.[CustomerId],
                   o.[PlacedAt],
                   o.[IsCancelled]
              FROM [{{schema}}].[ShopOrders] AS o
             WHERE CAST(o.[PlacedAt] AS time) > CAST('12:00:00' AS time)
             ORDER BY o.[CompanyId], o.[OrderId]
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: FindProductsBySku.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsBySkuQuery
{
    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
    {
        const string sql = """
            SELECT p.[ProductId],
                   p.[ProductName],
                   p.[Sku],
                   p.[UnitPrice],
                   p.[IsDiscontinued]
              FROM [{{schema}}].[ShopProducts] AS p
             WHERE p.[Sku] = @sku
             ORDER BY p.[ProductId]
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (the exact model version is not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain classes without EF or Dapper attributes; Dapper maps columns to properties by name. The schema {{schema}} appears only in the SQL texts, where every table is written as [{{schema}}].[Table].",
    "The entity file Shop.cs keeps 'using System;' for DateTime; it duplicates the caller's implicit using, which only yields a hidden diagnostic.",
    "Non-nullable reference properties get string.Empty initializers to avoid nullable warnings; this does not change what Dapper maps.",
    "Each query class is named <MethodName>Query, because a C# member may not have the same name as its enclosing type.",
    "The source queries have no ORDER BY, so ORDER BY clauses on the primary keys (or on the join keys and allocation key) were added to make row order deterministic. If the caller compares rows in order, the source order is itself unspecified.",
    "FindAllocationCounts: the let-bound Count becomes a correlated COUNT(*) subquery returning int; the projection is returned as List<dynamic> with columns CompanyId, OrderId, Allocations.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a nullable int is assumed to translate to ISNULL(column, 0), so departments with a NULL parent are included, as in EF Core. A plain comparison would drop them.",
    "FindLastCancelledOrder: LastOrDefault after OrderBy/ThenBy is assumed to reverse the ordering and take one row (ORDER BY ... DESC with TOP (1)). The source gives no tie-breaker, so CompanyId DESC and OrderId DESC were added; on ties the source's choice is undefined.",
    "HasCancelledOrders: the single value is returned as one row of List<dynamic> with one column HasCancelled of type bit (a bool in .NET), built with CASE WHEN EXISTS. The parameter customerId is an int.",
    "FindLargeLineCounts: Count with a predicate is assumed to translate to a SUM(CASE ...) or equivalent int count; COUNT(CASE WHEN ... THEN 1 END) gives 0 for groups with no matching line, which matches the source. The group key is ProductId.",
    "FindOrderAllocations: the join into an anonymous-type key with DefaultIfEmpty becomes a LEFT JOIN on CompanyId and OrderId; the projected AllocationId and AllocatedQuantity are NULL where there is no allocation and are returned as null in dynamic rows.",
    "FindNameMarkers: string.IndexOf(\"e\") is assumed to translate to CHARINDEX(N'e', ProductName) - 1, evaluated with the database collation SQL_Latin1_General_CP1_CI_AS, so the match is case-insensitive and returns -1 when absent. The literal 'e' is inlined because it is a constant, not a free variable.",
    "FindAfternoonOrders: DateTime.TimeOfDay is assumed to translate to CAST(PlacedAt AS time), and the TimeSpan constant 12:00:00 is inlined. The comparison is strict, and the milliseconds of DATETIME2(3) are kept.",
    "FindProductsBySku: the string comparison uses '=' with the database collation, so it is case-insensitive and ignores trailing spaces, as the EF translation does. The parameter is sent as Dapper's default string parameter (nvarchar), as EF does by default; DbString with IsAnsi was not used, to keep EF's comparison semantics.",
    "Scalar and projection results are returned as List<dynamic>; null columns arrive as null. Entity-returning queries use explicit column lists rather than SELECT *.",
    "The query methods take only the parameters the source queries have as free variables, in the order of the rule: connection first, then the parameter (customerId or sku)."
  ]
}
```