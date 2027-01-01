FILE: Shop.cs | CSharpEntity
```csharp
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
                      FROM [{{schema}}].[ShopOrderLineAllocations] a
                     WHERE a.[CompanyId] = o.[CompanyId]
                       AND a.[OrderId] = o.[OrderId]) AS [Allocations]
              FROM [{{schema}}].[ShopOrders] o
             ORDER BY o.[CompanyId], o.[OrderId]
            """;
        return connection.Query<dynamic>(sql).ToList();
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
              FROM [{{schema}}].[ShopDepartments] d
             WHERE COALESCE(d.[ParentDepartmentId], 0) <= 1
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
              FROM [{{schema}}].[ShopOrders] o
             ORDER BY o.[IsCancelled] DESC, o.[PlacedAt] DESC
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
                             FROM [{{schema}}].[ShopOrders] o
                            WHERE o.[CustomerId] = @customerId
                              AND o.[IsCancelled] = 1)
                         THEN 1 ELSE 0 END AS bit) AS [HasCancelled]
            """;
        return connection.Query<dynamic>(sql, new { customerId }).ToList();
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
              FROM [{{schema}}].[ShopOrderLines] ol
             GROUP BY ol.[ProductId]
             ORDER BY ol.[ProductId]
            """;
        return connection.Query<dynamic>(sql).ToList();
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
              FROM [{{schema}}].[ShopOrders] o
              LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] a
                ON a.[CompanyId] = o.[CompanyId]
               AND a.[OrderId] = o.[OrderId]
             ORDER BY o.[CompanyId], o.[OrderId], a.[AllocationId]
            """;
        return connection.Query<dynamic>(sql).ToList();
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
              FROM [{{schema}}].[ShopProducts] p
             ORDER BY p.[ProductId]
            """;
        return connection.Query<dynamic>(sql).ToList();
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
              FROM [{{schema}}].[ShopOrders] o
             WHERE CAST(o.[PlacedAt] AS time(7)) > CAST('12:00:00' AS time(7))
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
              FROM [{{schema}}].[ShopProducts] p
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
  "model": "Claude (Anthropic), large language model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are written in one file Shop.cs with plain properties and no EF or Dapper attributes; table mapping lives in the SQL text with the schema {{schema}}.",
    "Each query class is named <Method>Query so that it does not clash with the method name; the method has the name of its query file.",
    "Queries without an entity result return dynamic rows (List<dynamic>) whose columns carry the projection member names; the single-value query HasCancelledOrders returns one dynamic row with the column HasCancelled as a bit.",
    "FindDepartmentsNearTop: EF's GetValueOrDefault() on a nullable int yields 0 for NULL, so the translation uses COALESCE(ParentDepartmentId, 0) <= 1, which keeps rows with a NULL parent.",
    "FindLastCancelledOrder: EF's LastOrDefault over an ordered query reverses the ordering, so the SQL orders by IsCancelled DESC, PlacedAt DESC with TOP (1) and returns a list of at most one entity; ties are left unordered as in the source.",
    "FindNameMarkers: EF translates string.IndexOf to CHARINDEX(...) - 1 (0-based, -1 when absent) and the column collation SQL_Latin1_General_CP1_CI_AS makes the search case-insensitive; the translation reproduces that CHARINDEX form rather than the C# ordinal/culture semantics.",
    "FindAfternoonOrders: TimeOfDay is translated as CAST(PlacedAt AS time(7)) compared strictly with 12:00:00, matching the source's strict >.",
    "FindProductsBySku: the equality is the SQL equality under the column collation (case-insensitive, trailing spaces ignored), as the source query's rows are produced by SQL; the string parameter is sent as nvarchar by Dapper.",
    "FindAllocationCounts and FindOrderAllocations use a correlated COUNT and a LEFT JOIN respectively, reproducing the EF translation of the let-subquery and the DefaultIfEmpty group join.",
    "The source queries have no ORDER BY; explicit ORDER BY clauses on the primary keys were added so the row order is deterministic and matches the clustered key order; this is an assumption about how rows are compared.",
    "Non-null string properties are initialized with string.Empty to avoid nullable warnings; this does not change the mapped values because the columns are NOT NULL.",
    "No tool of the request was needed beyond the single check call; no documentation search was made."
  ]
}
```