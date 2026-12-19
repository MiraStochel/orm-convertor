FILE: Shop.cs | CSharpEntity
```csharp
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
        const string sql = """
            SELECT o.[CompanyId],
                   o.[OrderId],
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                    WHERE a.[CompanyId] = o.[CompanyId]
                      AND a.[OrderId] = o.[OrderId]) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] AS o;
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
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE COALESCE(d.[ParentDepartmentId], 0) <= 1;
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
            ORDER BY o.[IsCancelled] DESC, o.[PlacedAt] DESC;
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
                         THEN 1 ELSE 0 END AS bit) AS [HasCancelled];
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
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId];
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
               AND a.[OrderId] = o.[OrderId];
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
            FROM [{{schema}}].[ShopProducts] AS p;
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
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE CAST(o.[PlacedAt] AS time) > CAST(N'12:00:00' AS time);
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
            WHERE p.[Sku] = @sku;
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs holds all six entity classes in one file; [Table] attributes are kept with the placeholder schema {{schema}}; [PrimaryKey] is dropped because it is an EF Core attribute that needs EF Core; [Key] is kept on the single-key classes (ShopCustomer, ShopProduct, ShopDepartment) and omitted on the composite-key classes, since Dapper does not use it.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the types otherwise follow the columns.",
    "Each query class is named <MethodName>Query because a class and a method cannot share a name in C#; the public static method carries the name of the query file.",
    "Dapper matches columns to properties case-insensitively; anonymous-object parameters use the names of the source's free variables (customerId, sku).",
    "No ORDER BY is added where the source has none, so row order is whatever SQL Server returns; the comparison is assumed to be order-insensitive or to rely on the same plan.",
    "FindLastCancelledOrder: LastOrDefault over OrderBy/ThenBy is translated as TOP (1) with the ordering reversed (IsCancelled DESC, PlacedAt DESC), as EF Core does. Rows tied on both keys have no defined order, as in EF Core.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a nullable int is translated as COALESCE(ParentDepartmentId, 0), so rows with a NULL parent are included, as they are in EF Core.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, the translation EF Core uses. CHARINDEX follows the column collation, so the match is case-insensitive under a typical collation, as in EF Core; it is not C# ordinal or culture IndexOf.",
    "FindAfternoonOrders: PlacedAt.TimeOfDay is translated as CAST(PlacedAt AS time), and the constant new TimeSpan(12, 0, 0) as CAST(N'12:00:00' AS time), as EF Core does.",
    "FindLargeLineCounts: the predicate count is translated as COUNT(CASE WHEN Quantity > 5 THEN 1 END), which returns int and 0 for groups without large lines.",
    "HasCancelledOrders: the Any(...) result is returned as a bit column aliased HasCancelled and read as dynamic (bool), in a one-row list.",
    "FindOrderAllocations: the join with DefaultIfEmpty is translated as LEFT JOIN on CompanyId and OrderId; orders with no allocation yield one row with NULL AllocationId and AllocatedQuantity, which read as null in dynamic rows.",
    "FindAllocationCounts: the let-count is translated as a correlated COUNT(*) subquery, returning int.",
    "FindProductsBySku: the string parameter is sent as NVARCHAR, as EF Core does, so the comparison with the VARCHAR column uses the same implicit conversion and collation.",
    "Projections return List<dynamic> with the member names of the source projection as column aliases; no connection is opened or closed by the methods, which use the connection they are given."
  ]
}
```