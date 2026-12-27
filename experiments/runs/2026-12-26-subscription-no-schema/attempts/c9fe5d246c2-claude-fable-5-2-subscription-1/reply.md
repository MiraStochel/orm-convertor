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
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[CompanyId], [s].[OrderId], (
                SELECT COUNT(*)
                FROM [{{schema}}].[ShopOrderLineAllocations] AS [s0]
                WHERE [s0].[CompanyId] = [s].[CompanyId] AND [s0].[OrderId] = [s].[OrderId]) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] AS [s]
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
            SELECT [s].[DepartmentId], [s].[Name], [s].[ParentDepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS [s]
            WHERE COALESCE([s].[ParentDepartmentId], 0) <= 1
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
            SELECT TOP(1) [s].[CompanyId], [s].[OrderId], [s].[CustomerId], [s].[IsCancelled], [s].[PlacedAt]
            FROM [{{schema}}].[ShopOrders] AS [s]
            ORDER BY [s].[IsCancelled] DESC, [s].[PlacedAt] DESC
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
            SELECT CASE
                WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[ShopOrders] AS [s]
                    WHERE [s].[CustomerId] = @customerId AND [s].[IsCancelled] = CAST(1 AS bit)) THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END AS [HasCancelled]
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
            SELECT [s].[ProductId], COUNT(CASE
                WHEN [s].[Quantity] > 5 THEN 1
            END) AS [LargeLines]
            FROM [{{schema}}].[ShopOrderLines] AS [s]
            GROUP BY [s].[ProductId]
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
            SELECT [s].[CompanyId], [s].[OrderId], [s0].[AllocationId] AS [AllocationId], [s0].[AllocatedQuantity] AS [AllocatedQuantity]
            FROM [{{schema}}].[ShopOrders] AS [s]
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS [s0]
                ON [s].[CompanyId] = [s0].[CompanyId] AND [s].[OrderId] = [s0].[OrderId]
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
            SELECT [s].[ProductId], CAST(CHARINDEX(N'e', [s].[ProductName]) AS int) - 1 AS [FirstE]
            FROM [{{schema}}].[ShopProducts] AS [s]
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
            SELECT [s].[CompanyId], [s].[OrderId], [s].[CustomerId], [s].[IsCancelled], [s].[PlacedAt]
            FROM [{{schema}}].[ShopOrders] AS [s]
            WHERE CAST([s].[PlacedAt] AS time) > CAST('12:00:00' AS time)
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
            SELECT [s].[ProductId], [s].[IsDiscontinued], [s].[ProductName], [s].[Sku], [s].[UnitPrice]
            FROM [{{schema}}].[ShopProducts] AS [s]
            WHERE [s].[Sku] = @sku
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context entry with the user's email address; it was ignored and is not used anywhere in the translation.",
    "The interface's system prompt supplied environment information (working directory, platform, shell, OS version, current date, model name); none of it was used for the translation, except the model name for this report."
  ],
  "assumptions": [
    "Each query method lives in a public static class named after the method with the suffix 'Query' (e.g. FindNameMarkersQuery.FindNameMarkers), because C# forbids a member with the name of its enclosing type.",
    "Entity classes are plain classes without mapping attributes, since Dapper does not read them; the table and the schema [{{schema}}] are written in every SQL text.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings; their types match the input.",
    "The SQL texts mirror what EF Core 10 generates for SQL Server; no ORDER BY was added where the source has none, so row order is whatever the server returns, as for the source query.",
    "FindLastCancelledOrder: OrderBy(IsCancelled).ThenBy(PlacedAt).LastOrDefault() is translated as TOP(1) with both orderings reversed (DESC, DESC), as EF Core does; no tie-breaker was added, so ties are resolved by the server as in the source.",
    "FindDepartmentsNearTop: GetValueOrDefault() is translated as COALESCE(ParentDepartmentId, 0), so departments with a NULL parent are returned.",
    "FindNameMarkers: IndexOf(\"e\") is translated as CAST(CHARINDEX(N'e', ProductName) AS int) - 1 (zero-based, -1 when absent, int column); matching follows the column's collation (case-insensitive under the stated collation), as in the EF Core translation.",
    "FindAfternoonOrders: TimeOfDay is translated as CAST(PlacedAt AS time), compared strictly greater than 12:00:00.",
    "FindLargeLineCounts: Count(predicate) inside a group is translated as COUNT(CASE WHEN Quantity > 5 THEN 1 END), so products with no large line return 0.",
    "HasCancelledOrders returns one dynamic row with a single bit (bool) column named HasCancelled.",
    "FindOrderAllocations: AllocationId and AllocatedQuantity are NULL for orders without allocations (left join).",
    "FindProductsBySku: the parameter is sent by Dapper as nvarchar, as EF Core sends it; a null sku returns no rows in both, assuming the Sku column is NOT NULL as the model declares.",
    "No command timeout, transaction or Dapper setting is configured by the translation; the caller's environment is relied upon.",
    "Integer results of COUNT and of the CAST(... AS int) expression are returned as 32-bit integers, matching the int members of the source projections."
  ]
}
```