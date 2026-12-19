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
using Dapper;
using System.Data;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId],
       (SELECT COUNT(*)
          FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
         WHERE [a].[CompanyId] = [o].[CompanyId] AND [a].[OrderId] = [o].[OrderId]) AS [Allocations]
FROM [{{schema}}].[ShopOrders] AS [o]";
        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsNearTop.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = @"
SELECT [d].[DepartmentId], [d].[ParentDepartmentId], [d].[Name]
FROM [{{schema}}].[ShopDepartments] AS [d]
WHERE COALESCE([d].[ParentDepartmentId], 0) <= 1";
        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

FILE: FindLastCancelledOrder.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        const string sql = @"
SELECT TOP(1) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
ORDER BY [o].[IsCancelled] DESC, [o].[PlacedAt] DESC";
        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: HasCancelledOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class HasCancelledOrdersQuery
{
    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [{{schema}}].[ShopOrders] AS [o]
        WHERE [o].[CustomerId] = @customerId AND [o].[IsCancelled] = 1)
    THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [HasCancelled]";
        return connection.Query(sql, new { customerId }).ToList();
    }
}
```

FILE: FindLargeLineCounts.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindLargeLineCountsQuery
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
    {
        const string sql = @"
SELECT [ol].[ProductId] AS [ProductId],
       COUNT(CASE WHEN [ol].[Quantity] > 5 THEN 1 END) AS [LargeLines]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
GROUP BY [ol].[ProductId]";
        return connection.Query(sql).ToList();
    }
}
```

FILE: FindOrderAllocations.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId],
       [a].[AllocationId] AS [AllocationId],
       [a].[AllocatedQuantity] AS [AllocatedQuantity]
FROM [{{schema}}].[ShopOrders] AS [o]
LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS [a]
    ON [o].[CompanyId] = [a].[CompanyId] AND [o].[OrderId] = [a].[OrderId]";
        return connection.Query(sql).ToList();
    }
}
```

FILE: FindNameMarkers.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[ProductId], CHARINDEX(N'e', [p].[ProductName]) - 1 AS [FirstE]
FROM [{{schema}}].[ShopProducts] AS [p]";
        return connection.Query(sql).ToList();
    }
}
```

FILE: FindAfternoonOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
    {
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
WHERE CONVERT(time, [o].[PlacedAt]) > '12:00:00'";
        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: FindProductsBySku.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsBySkuQuery
{
    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
    {
        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[Sku] = @sku";
        var skuParameter = new DbString { Value = sku, IsAnsi = true, IsFixedLength = false, Length = 32 };
        return connection.Query<ShopProduct>(sql, new { sku = skuParameter }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF mapping attributes were dropped from the entity classes. Dapper maps by column name and every query SQL names the table with the {{schema}} schema. Non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "Each query class is named <Query>Query (for example FindNameMarkersQuery) because a method cannot share its enclosing class's name. The method names, the parameter names and the column names are as in the input.",
    "FindLastCancelledOrder: LastOrDefault is translated the way EF does it, by reversing the ordering (IsCancelled DESC, PlacedAt DESC) and taking TOP(1). No tie-breaker was added, so ties are as undetermined as in the source.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a null ParentDepartmentId gives 0, so COALESCE(ParentDepartmentId, 0) <= 1 includes root departments.",
    "FindNameMarkers: C# IndexOf is 0-based and returns -1 when not found, so CHARINDEX(N'e', ProductName) - 1 is used. The comparison follows the database collation, as in EF.",
    "FindAfternoonOrders: TimeOfDay > 12:00 is translated to CONVERT(time, PlacedAt) > '12:00:00'.",
    "FindProductsBySku: Sku is VARCHAR(32), so the parameter is sent as an ANSI string of length 32 with DbString, as EF sends it. Dapper's default would be NVARCHAR and would convert the column.",
    "HasCancelledOrders returns one row with a bit column HasCancelled (bool). FindLargeLineCounts uses COUNT(CASE ...) so that LargeLines is an int, and groups with no large lines give 0.",
    "No ORDER BY was added to the queries that have none in the source, so row order is unspecified, as in EF.",
    "No tools were used, nothing was consulted, and my interface supplied no extra context."
  ]
}
```