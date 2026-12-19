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
                 WHERE a.[CompanyId] = o.[CompanyId] AND a.[OrderId] = o.[OrderId]) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] o
            ORDER BY o.[CompanyId], o.[OrderId]
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
            ORDER BY [DepartmentId]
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
            ORDER BY [IsCancelled] DESC, [PlacedAt] DESC, [CompanyId] DESC, [OrderId] DESC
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
                WHERE o.[CustomerId] = @customerId AND o.[IsCancelled] = 1
            ) THEN 1 ELSE 0 END AS BIT) AS [HasCancelled]
            """;

        return connection.Query<dynamic>(sql, new { customerId }).ToList();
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
            SELECT ol.[ProductId], COUNT(CASE WHEN ol.[Quantity] > 5 THEN 1 END) AS [LargeLines]
            FROM [{{schema}}].[ShopOrderLines] ol
            GROUP BY ol.[ProductId]
            ORDER BY ol.[ProductId]
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
                ON a.[CompanyId] = o.[CompanyId] AND a.[OrderId] = o.[OrderId]
            ORDER BY o.[CompanyId], o.[OrderId], a.[AllocationId]
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
            SELECT [ProductId], CHARINDEX(N'e', [ProductName]) - 1 AS [FirstE]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductId]
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
            WHERE CAST([PlacedAt] AS TIME) > '12:00:00'
            ORDER BY [CompanyId], [OrderId]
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
            ORDER BY [ProductId]
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry [Table] attributes with Schema \"{{schema}}\" for documentation only; Dapper maps by column name and does not read them. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "Query class names are <MethodName>Query, because a class cannot carry the same name as its method. Each method name equals its file name without the .query.cs suffix, as required.",
    "Queries with no ORDER BY in the source get a deterministic ORDER BY on their key columns (primary key or grouping key), since EF gives no order guarantee; the order is an assumption about what the comparison expects.",
    "FindLastCancelledOrder: LastOrDefault over OrderBy(IsCancelled).ThenBy(PlacedAt) becomes TOP (1) with the order reversed. Ties are not defined in the source, so CompanyId DESC and OrderId DESC are added as tie-breakers.",
    "FindDepartmentsNearTop: ParentDepartmentId.GetValueOrDefault() <= 1 means NULL counts as 0, so rows with NULL parents are included. Translated as COALESCE([ParentDepartmentId], 0) <= 1 to keep the C# semantics.",
    "FindNameMarkers: C# string.IndexOf(\"e\") is culture-sensitive and case-sensitive, but the EF SQL translation is CHARINDEX, which follows the database collation. The translation mirrors the EF SQL (CHARINDEX(N'e', ProductName) - 1) so it returns the rows the EF query returns; under a case-insensitive collation 'E' also matches. Result is -1 when not found, as in C#.",
    "FindProductsBySku: string equality is translated as SQL = with the database collation, as EF does, not as C# ordinal equality. The sku parameter is a string, sent by Dapper as NVARCHAR, as EF does.",
    "FindAfternoonOrders: DateTime.TimeOfDay > 12:00:00 is translated as CAST([PlacedAt] AS TIME) > '12:00:00', which is strictly after noon, with millisecond precision of DATETIME2(3) kept.",
    "FindAllocationCounts: Count subquery becomes a correlated COUNT(*) subquery, which returns 0 for orders without allocations, as EF does. Result is int.",
    "FindOrderAllocations: the join uses only CompanyId and OrderId, as in the source, so an order with several allocations yields several rows; orders without allocations yield one row with NULL AllocationId and AllocatedQuantity (LEFT JOIN).",
    "FindLargeLineCounts: g.Count(predicate) becomes COUNT(CASE WHEN Quantity > 5 THEN 1 END), which yields int and 0 for groups without matches.",
    "HasCancelledOrders: a single bool value is returned as a dynamic row with column HasCancelled (BIT, read as bool), from CASE WHEN EXISTS. customerId is a 32-bit integer parameter.",
    "All queries take an already open IDbConnection; no transaction, connection string or repository is created. Dapper is used with its default settings and with no custom type handlers.",
    "Projections return List<dynamic> whose members carry the names of the projection members in the source (CompanyId, OrderId, Allocations, ProductId, LargeLines, AllocationId, AllocatedQuantity, FirstE)."
  ]
}
```