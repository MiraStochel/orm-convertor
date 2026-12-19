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
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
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
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId],
       (SELECT COUNT(*)
        FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
        WHERE [a].[CompanyId] = [o].[CompanyId] AND [a].[OrderId] = [o].[OrderId]) AS [Allocations]
FROM [{{schema}}].[ShopOrders] AS [o]";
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
        const string sql = @"
SELECT [ol].[ProductId] AS [ProductId],
       COUNT(CASE WHEN [ol].[Quantity] > 5 THEN 1 END) AS [LargeLines]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
GROUP BY [ol].[ProductId]";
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
        const string sql = @"
SELECT [o].[CompanyId], [o].[OrderId],
       [a].[AllocationId] AS [AllocationId],
       [a].[AllocatedQuantity] AS [AllocatedQuantity]
FROM [{{schema}}].[ShopOrders] AS [o]
LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS [a]
    ON [o].[CompanyId] = [a].[CompanyId] AND [o].[OrderId] = [a].[OrderId]";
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
        const string sql = @"
SELECT [p].[ProductId],
       CHARINDEX(N'e', [p].[ProductName]) - 1 AS [FirstE]
FROM [{{schema}}].[ShopProducts] AS [p]";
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
        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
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
    "Each query class is named <QueryName>Query (e.g. FindNameMarkersQuery) because a C# method cannot have the same name as its enclosing class; the method keeps the query name.",
    "All entities are in one file, Shop.cs, as in the input. EF-specific attributes ([PrimaryKey], using Microsoft.EntityFrameworkCore) were removed. [Table] and [Key] were kept as harmless metadata with the {{schema}} placeholder. Non-nullable string properties default to string.Empty to avoid nullable warnings.",
    "FindLastCancelledOrder: LastOrDefault is translated the way EF does it, by reversing the ordering (IsCancelled DESC, PlacedAt DESC) and taking TOP(1). I added no tie-breaker, so ties are decided by SQL Server exactly as in EF's SQL.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a null int? gives 0, so the SQL uses COALESCE(ParentDepartmentId, 0) <= 1 and root departments are included.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, which is 0-based, gives -1 when absent, and follows the database collation, as EF does.",
    "FindAfternoonOrders: TimeOfDay > 12:00:00 is translated as CONVERT(time, PlacedAt) > '12:00:00'.",
    "FindProductsBySku: the parameter is passed as a plain string, which Dapper sends as nvarchar, as EF does by default. I did not use an ANSI DbString.",
    "HasCancelledOrders returns one row with a bit column HasCancelled, which arrives as a bool. FindLargeLineCounts uses COUNT(CASE ...), which returns an int, like EF's Count.",
    "Queries without an ORDER BY in the source have none in the translation, so row order is unspecified, as in the source.",
    "Projection queries return List<dynamic> built with connection.Query<dynamic>(...).ToList(). Nullable columns (AllocationId, AllocatedQuantity) come back as null from the left join."
  ]
}
```