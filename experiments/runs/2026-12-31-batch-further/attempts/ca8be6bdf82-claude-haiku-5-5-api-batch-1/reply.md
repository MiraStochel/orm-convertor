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
        SELECT [DepartmentId], [ParentDepartmentId], [Name]
          FROM [{{schema}}].[ShopDepartments]
         WHERE COALESCE([ParentDepartmentId], 0) <= 1
         ORDER BY [DepartmentId]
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
        SELECT TOP (1) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
          FROM [{{schema}}].[ShopOrders]
         ORDER BY [IsCancelled] DESC, [PlacedAt] DESC, [CompanyId] DESC, [OrderId] DESC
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
        SELECT [ProductId],
               COUNT(CASE WHEN [Quantity] > 5 THEN 1 END) AS [LargeLines]
          FROM [{{schema}}].[ShopOrderLines]
         GROUP BY [ProductId]
         ORDER BY [ProductId]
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
        SELECT [ProductId],
               CHARINDEX(N'e', [ProductName]) - 1 AS [FirstE]
          FROM [{{schema}}].[ShopProducts]
         ORDER BY [ProductId]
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
        SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
          FROM [{{schema}}].[ShopOrders]
         WHERE CAST([PlacedAt] AS time) > CAST('12:00:00' AS time)
         ORDER BY [CompanyId], [OrderId]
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
        SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
          FROM [{{schema}}].[ShopProducts]
         WHERE [Sku] = @sku
         ORDER BY [ProductId]
        """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each query class is named <MethodName>Query, because a class and a method of the same name inside it would not compile (CS0542); the method names are kept as the input has them.",
    "All six entity classes are in one file, Shop.cs, which keeps the input file name. The EF attributes ([Table], [Key], [PrimaryKey]) are dropped because Dapper does not read them; the table names appear in the SQL texts with {{schema}}.",
    "Entity string properties that are not nullable are initialised to string.Empty to avoid nullable-reference warnings; Dapper overwrites them with column values.",
    "The source queries have no ordering where EF Core emits none; each SQL text gets an ORDER BY on the primary key (or the grouping key) so that the row order is deterministic. The row set does not depend on this.",
    "FindLastCancelledOrder: EF Core's LastOrDefault after OrderBy/ThenBy reverses the ordering, so the SQL uses IsCancelled DESC, PlacedAt DESC with TOP (1). Ties on those two columns are not decided by the source; CompanyId DESC, OrderId DESC is assumed as a tie-breaker.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated by EF Core into CHARINDEX(N'e', ProductName) - 1, so the result is 0-based, -1 when absent, and case-insensitive under the CI collation, as the database translation gives. The C# in-memory meaning is not used.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated as CAST(PlacedAt AS time), and the TimeSpan constant as CAST('12:00:00' AS time); the comparison is strict.",
    "FindDepartmentsNearTop: GetValueOrDefault() on int? is translated as COALESCE(ParentDepartmentId, 0), so rows with a NULL parent are included.",
    "FindAllocationCounts: the let-bound Count becomes a correlated COUNT(*) subquery, so orders without allocations return 0.",
    "FindOrderAllocations: the join-into with DefaultIfEmpty becomes a LEFT JOIN on both key columns; unmatched orders return NULL for AllocationId and AllocatedQuantity.",
    "FindLargeLineCounts: COUNT(CASE WHEN Quantity > 5 THEN 1 END) gives int counts, 0 for products without large lines, matching the EF Core translation of the conditional count.",
    "HasCancelledOrders: Any is translated as EXISTS, returned as a bit column named HasCancelled in a single dynamic row; customerId is an int parameter.",
    "FindProductsBySku: sku is passed by Dapper as a string parameter, compared with = against the VARCHAR(32) column under the CI collation, as EF Core does.",
    "Dapper's dynamic rows give bool for bit columns, int for int columns (including COUNT results), and null for NULL values, which the comparison is assumed to accept.",
    "Queries without parameters use the Query overload without a parameter object; no extra packages, type handlers or settings are used."
  ]
}
```