FILE: Shop.cs | CSharpEntity
```csharp
using System;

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

FILE: FindAllocationCounts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], (
                SELECT COUNT(*)
                FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
                WHERE [a].[CompanyId] = [o].[CompanyId] AND [a].[OrderId] = [o].[OrderId]) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] AS [o]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsNearTop.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = """
            SELECT [d].[DepartmentId], [d].[ParentDepartmentId], [d].[Name]
            FROM [{{schema}}].[ShopDepartments] AS [d]
            WHERE COALESCE([d].[ParentDepartmentId], 0) <= 1
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

FILE: FindLastCancelledOrder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        const string sql = """
            SELECT TOP(1) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            ORDER BY [o].[IsCancelled] DESC, [o].[PlacedAt] DESC
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: HasCancelledOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
                    FROM [{{schema}}].[ShopOrders] AS [o]
                    WHERE [o].[CustomerId] = @customerId AND [o].[IsCancelled] = CAST(1 AS bit)) THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END AS [HasCancelled]
            """;

        return connection.Query(sql, new { customerId }).ToList();
    }
}
```

FILE: FindLargeLineCounts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLargeLineCountsQuery
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ol].[ProductId], COUNT(CASE WHEN [ol].[Quantity] > 5 THEN 1 END) AS [LargeLines]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            GROUP BY [ol].[ProductId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindOrderAllocations.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [a].[AllocationId], [a].[AllocatedQuantity]
            FROM [{{schema}}].[ShopOrders] AS [o]
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS [a]
                ON [o].[CompanyId] = [a].[CompanyId] AND [o].[OrderId] = [a].[OrderId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindNameMarkers.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = """
            SELECT [p].[ProductId], CAST(CHARINDEX(N'e', [p].[ProductName]) AS int) - 1 AS [FirstE]
            FROM [{{schema}}].[ShopProducts] AS [p]
            """;

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindAfternoonOrders.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE CONVERT(time, [o].[PlacedAt]) > CAST('12:00:00' AS time)
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: FindProductsBySku.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsBySkuQuery
{
    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
    {
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[Sku] = @sku
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent identity, model name, a note on how to state time estimates, and general handling instructions; not used for the translation",
    "Environment information supplied by the interface: working directory, operating system, shell, current date; not used for the translation",
    "The user's email address, attached automatically by the interface; not used for the translation"
  ],
  "assumptions": [
    "Each query class is named after its query with the suffix 'Query', because a C# class cannot contain a method with its own name; the method keeps the exact query name.",
    "The mapping attributes of the input (Table, Key, PrimaryKey) are omitted because Dapper does not read them; schema and table names stand in the SQL texts.",
    "Non-nullable string properties are initialized with null! only to avoid nullable warnings; their types are unchanged.",
    "FindLastCancelledOrder: LastOrDefault is translated as TOP(1) with both orderings reversed. The source has no unique tie-breaker, so none was added; if several orders tie on IsCancelled and PlacedAt, the row returned is not determined, as in the source.",
    "FindDepartmentsNearTop: GetValueOrDefault() treats a NULL ParentDepartmentId as 0, so root departments are included.",
    "FindNameMarkers: IndexOf runs in the database as CHARINDEX minus 1, so it follows the case-insensitive column collation (an upper-case 'E' matches too) and gives -1 where there is no match.",
    "FindProductsBySku: the input does not mark Sku as non-Unicode, so EF Core sends an nvarchar parameter. Dapper's default string parameter is also nvarchar and was kept to preserve the comparison semantics, although the column is VARCHAR(32) and an ANSI parameter could use an index on Sku if one existed.",
    "Queries without an ordering in the source have no ORDER BY in the translation; their row order is not guaranteed in either version."
  ]
}
```