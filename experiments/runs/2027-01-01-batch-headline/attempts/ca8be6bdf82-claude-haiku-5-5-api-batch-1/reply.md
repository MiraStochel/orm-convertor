FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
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
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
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
        const string sql = """
            SELECT o.[CompanyId], o.[OrderId],
                   (SELECT COUNT(*)
                      FROM [{{schema}}].[ShopOrderLineAllocations] a
                     WHERE a.[CompanyId] = o.[CompanyId]
                       AND a.[OrderId] = o.[OrderId]) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] o
            ORDER BY o.[CompanyId], o.[OrderId];
            """;
        return connection.Query(sql, new { }).ToList();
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
        const string sql = """
            SELECT [DepartmentId], [ParentDepartmentId], [Name]
            FROM [{{schema}}].[ShopDepartments]
            WHERE COALESCE([ParentDepartmentId], 0) <= 1
            ORDER BY [DepartmentId];
            """;
        return connection.Query<ShopDepartment>(sql, new { }).ToList();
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
        const string sql = """
            SELECT TOP (1) [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            ORDER BY [IsCancelled] DESC, [PlacedAt] DESC;
            """;
        return connection.Query<ShopOrder>(sql, new { }).ToList();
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
        const string sql = """
            SELECT CAST(CASE WHEN EXISTS (
                       SELECT 1
                         FROM [{{schema}}].[ShopOrders] o
                        WHERE o.[CustomerId] = @customerId
                          AND o.[IsCancelled] = 1)
                     THEN 1 ELSE 0 END AS BIT) AS [HasCancelled];
            """;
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
        const string sql = """
            SELECT [ProductId],
                   COUNT(CASE WHEN [Quantity] > 5 THEN 1 END) AS [LargeLines]
            FROM [{{schema}}].[ShopOrderLines]
            GROUP BY [ProductId]
            ORDER BY [ProductId];
            """;
        return connection.Query(sql, new { }).ToList();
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
        const string sql = """
            SELECT o.[CompanyId], o.[OrderId], a.[AllocationId], a.[AllocatedQuantity]
            FROM [{{schema}}].[ShopOrders] o
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] a
                   ON a.[CompanyId] = o.[CompanyId]
                  AND a.[OrderId] = o.[OrderId]
            ORDER BY o.[CompanyId], o.[OrderId], a.[LineNumber], a.[AllocationId];
            """;
        return connection.Query(sql, new { }).ToList();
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
        const string sql = """
            SELECT [ProductId],
                   CHARINDEX(N'e', [ProductName]) - 1 AS [FirstE]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductId];
            """;
        return connection.Query(sql, new { }).ToList();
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
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE CAST([PlacedAt] AS TIME) > CAST('12:00:00' AS TIME)
            ORDER BY [CompanyId], [OrderId];
            """;
        return connection.Query<ShopOrder>(sql, new { }).ToList();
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
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [Sku] = @sku
            ORDER BY [ProductId];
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
    "Shop.cs is translated into one entity file Shop.cs holding all six classes; the EF-only attributes [Key] and [PrimaryKey] are dropped because Dapper does not use them, while [Table(..., Schema = \"{{schema}}\")] is kept.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) keep nullable types.",
    "Each query class is named with a Query suffix (for example FindNameMarkersQuery) so that its class name does not clash with the method name.",
    "Queries whose source has no ordering receive an ORDER BY on their key columns (primary key or join keys) so that the row order is deterministic; EF itself guarantees no order.",
    "FindAllocationCounts: the let-bound Count becomes a correlated scalar subquery returning an int column named Allocations; the result is List<dynamic>.",
    "FindDepartmentsNearTop: GetValueOrDefault() on the nullable ParentDepartmentId is translated as COALESCE(ParentDepartmentId, 0) <= 1, so rows with a NULL parent are included, as in EF.",
    "FindLastCancelledOrder: LastOrDefault reverses the ordering, giving ORDER BY IsCancelled DESC, PlacedAt DESC with TOP (1). No tiebreaker is added; rows tied on both keys are ambiguous in EF too.",
    "HasCancelledOrders: the single value is returned as a one-row dynamic result with a BIT column named HasCancelled, built from CAST(CASE WHEN EXISTS(...) ...). The parameter is the int customerId.",
    "FindLargeLineCounts: Count with a predicate becomes COUNT(CASE WHEN Quantity > 5 THEN 1 END), which yields 0 for groups without large lines, as EF does; only products that have order lines appear.",
    "FindOrderAllocations: the grouped join with DefaultIfEmpty becomes a LEFT JOIN; orders without allocations yield NULL AllocationId and AllocatedQuantity, which Dapper returns as null in dynamic rows.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, which is what EF Core produces on SQL Server. The database collation SQL_Latin1_General_CP1_CI_AS makes the search case-insensitive, so 'E' also matches, as in EF; this is not .NET ordinal semantics.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated as CAST(PlacedAt AS TIME) and compared with CAST('12:00:00' AS TIME) using '>', which keeps the strict comparison of the source.",
    "FindProductsBySku: the string parameter sku is passed by Dapper as a string parameter; equality with the VARCHAR(32) column uses the database's case-insensitive collation, as EF does.",
    "Parameter names in the SQL match the anonymous-object members (@customerId, @sku); no Dapper type handler or type map is used."
  ]
}
```