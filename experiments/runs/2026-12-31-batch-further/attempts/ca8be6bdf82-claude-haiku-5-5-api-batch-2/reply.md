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
                    FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                    WHERE a.[CompanyId] = o.[CompanyId]
                      AND a.[OrderId] = o.[OrderId]) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] AS o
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
            ORDER BY [IsCancelled] DESC, [PlacedAt] DESC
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
            SELECT CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[ShopOrders] AS o
                       WHERE o.[CustomerId] = @customerId
                         AND o.[IsCancelled] = 1)
                   THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCancelled]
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
            FROM [{{schema}}].[ShopOrders] AS o
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                   ON a.[CompanyId] = o.[CompanyId]
                  AND a.[OrderId] = o.[OrderId]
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
            WHERE CAST([PlacedAt] AS time(7)) > CAST('12:00:00' AS time(7))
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
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file holding all six entity classes in the namespace Shop; the entity classes are plain classes without attributes, so the schema placeholder appears only in the SQL texts, each as [{{schema}}].[Table].",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are string? and int?.",
    "Each query class is named <QueryName>Query because a C# class cannot share the name of its own method.",
    "Queries that return a projection or a single value return List<dynamic>; a scalar result is one row whose column carries the variable name with an upper-case first letter (HasCancelled).",
    "FindAllocationCounts: the Count of allocations is a correlated scalar subquery returning int for every order, matching the let/Count of the source.",
    "FindDepartmentsNearTop: GetValueOrDefault() on int? is translated as COALESCE(ParentDepartmentId, 0), so NULL parents are included, as the source does.",
    "FindLastCancelledOrder: LastOrDefault over an ordered query is translated as the reversed ordering with TOP (1), i.e. ORDER BY IsCancelled DESC, PlacedAt DESC, with no further tie-breaker, as the source has none.",
    "FindLargeLineCounts: the group Count with predicate is translated as COUNT(CASE WHEN Quantity > 5 THEN 1 END); groups with no large lines appear with 0.",
    "FindOrderAllocations: the DefaultIfEmpty group join is a LEFT JOIN on CompanyId and OrderId; orders without allocations yield one row with NULL AllocationId and AllocatedQuantity.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, which, under the column collation SQL_Latin1_General_CP1_CI_AS, is case-insensitive and returns -1 when there is no match.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated as CAST(PlacedAt AS time(7)), which keeps the milliseconds of DATETIME2(3), and the comparison with 12:00:00 is strict.",
    "FindProductsBySku: the string parameter is sent as nvarchar, so the comparison with the varchar column follows the column collation, as in EF Core.",
    "No ORDER BY is added where the source has none; the order of rows of those queries is left to SQL Server, as in the source.",
    "The parameters are passed as anonymous objects whose property names equal the source parameter names (customerId, sku), which Dapper matches to @customerId and @sku.",
    "DATETIME2 is read as DateTime and BIT as bool by the default Dapper and SqlClient mappings; DECIMAL(18,4) is read as decimal."
  ]
}
```