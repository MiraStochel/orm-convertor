FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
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
        const string sql = @"
SELECT [o].[CompanyId] AS [CompanyId],
       [o].[OrderId] AS [OrderId],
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
using System.Data;
using Dapper;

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
using System.Data;
using Dapper;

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
using System.Data;
using Dapper;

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
using System.Data;
using Dapper;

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        const string sql = @"
SELECT [o].[CompanyId] AS [CompanyId],
       [o].[OrderId] AS [OrderId],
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[ProductId] AS [ProductId],
       CAST(CHARINDEX(N'e', [p].[ProductName]) AS int) - 1 AS [FirstE]
FROM [{{schema}}].[ShopProducts] AS [p]";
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
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
WHERE CAST([o].[PlacedAt] AS time) > CAST('12:00:00' AS time)";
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
        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[Sku] = @sku";
        var skuParameter = new DbString { Value = sku, IsAnsi = true };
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
    "No tools were used, no sources consulted and no extra context was supplied by the interface.",
    "Entity classes keep the [Table] and [Key] annotations from System.ComponentModel.DataAnnotations (Dapper ignores them). The EF Core [PrimaryKey] attributes and the Microsoft.EntityFrameworkCore using were removed because that package is not referenced. Non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "Each query class is named <Query>Query (for example FindNameMarkersQuery) because a C# member cannot have the same name as its enclosing class. The method names and parameter names are as in the input.",
    "Queries that return a projection or a single value return List<dynamic> (connection.Query(sql).ToList()). HasCancelledOrders returns one row with a bit column HasCancelled.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a null ParentDepartmentId gives 0, so COALESCE(ParentDepartmentId, 0) <= 1 includes root departments.",
    "FindLastCancelledOrder: LastOrDefault() on OrderBy(IsCancelled).ThenBy(PlacedAt) is translated as the reversed ordering (IsCancelled DESC, PlacedAt DESC) with TOP(1), as EF Core does. I added no tie-breaker, so ties are resolved by SQL Server as they would be for the EF query.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, which gives -1 when not found and uses the database collation, as EF Core does.",
    "FindAfternoonOrders: TimeOfDay > 12:00:00 is translated as CAST(PlacedAt AS time) > CAST('12:00:00' AS time).",
    "FindProductsBySku: the Sku column is VARCHAR(32), so the parameter is passed as an ANSI DbString without a fixed length. This avoids an nvarchar implicit conversion and does not truncate long values.",
    "FindAllocationCounts counts allocations per order with a correlated subquery (int). FindLargeLineCounts uses COUNT(CASE WHEN Quantity > 5 THEN 1 END). FindOrderAllocations is a LEFT JOIN on CompanyId and OrderId, so AllocationId and AllocatedQuantity are null for orders without allocations."
  ]
}
```