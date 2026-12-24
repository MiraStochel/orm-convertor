FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}
```

FILE: FindAllocationCounts.query.cs | CSharpQuery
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
        const string sql = @"
            SELECT o.[CompanyId] AS [CompanyId],
                   o.[OrderId] AS [OrderId],
                   (
                       SELECT COUNT(*)
                       FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                       WHERE a.[CompanyId] = o.[CompanyId] AND a.[OrderId] = o.[OrderId]
                   ) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] AS o";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsNearTop.query.cs | CSharpQuery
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
        const string sql = @"
            SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE COALESCE(d.[ParentDepartmentId], 0) <= 1";

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

FILE: FindLastCancelledOrder.query.cs | CSharpQuery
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
        const string sql = @"
            SELECT TOP(1) o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            ORDER BY o.[IsCancelled] DESC, o.[PlacedAt] DESC";

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: HasCancelledOrders.query.cs | CSharpQuery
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
        const string sql = @"
            SELECT CASE
                       WHEN EXISTS (
                           SELECT 1
                           FROM [{{schema}}].[ShopOrders] AS o
                           WHERE o.[CustomerId] = @customerId AND o.[IsCancelled] = CAST(1 AS bit)
                       ) THEN CAST(1 AS bit)
                       ELSE CAST(0 AS bit)
                   END AS [HasCancelled]";

        return connection.Query(sql, new { customerId }).ToList();
    }
}
```

FILE: FindLargeLineCounts.query.cs | CSharpQuery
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
        const string sql = @"
            SELECT ol.[ProductId] AS [ProductId],
                   COUNT(CASE WHEN ol.[Quantity] > 5 THEN 1 END) AS [LargeLines]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindOrderAllocations.query.cs | CSharpQuery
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
        const string sql = @"
            SELECT o.[CompanyId] AS [CompanyId],
                   o.[OrderId] AS [OrderId],
                   a.[AllocationId] AS [AllocationId],
                   a.[AllocatedQuantity] AS [AllocatedQuantity]
            FROM [{{schema}}].[ShopOrders] AS o
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                ON a.[CompanyId] = o.[CompanyId] AND a.[OrderId] = o.[OrderId]";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindNameMarkers.query.cs | CSharpQuery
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
        const string sql = @"
            SELECT p.[ProductId] AS [ProductId],
                   CAST(CHARINDEX(N'e', p.[ProductName]) AS int) - 1 AS [FirstE]
            FROM [{{schema}}].[ShopProducts] AS p";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindAfternoonOrders.query.cs | CSharpQuery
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
        const string sql = @"
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE CONVERT(time, o.[PlacedAt]) > CAST('12:00:00' AS time)";

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: FindProductsBySku.query.cs | CSharpQuery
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
        const string sql = @"
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[Sku] = @sku";

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that contained the user's e-mail address; it was ignored and not used in the translation.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name stated in this report."
  ],
  "assumptions": [
    "Each query file keeps its input name (for example FindNameMarkers.query.cs). Its static class is named <QueryName>Query, because a C# method cannot carry the name of its enclosing type; the method itself is named exactly after the query.",
    "The schema is written as [{{schema}}], on the assumption that the placeholder is replaced with a bare, unbracketed schema name, as in the DDL of the task.",
    "Entity classes keep the non-nullable string properties of the input without initializers, as in the worked example; the resulting nullable warnings (CS8618) are assumed not to be treated as errors.",
    "FindDepartmentsNearTop: GetValueOrDefault() is translated as COALESCE(ParentDepartmentId, 0), as EF Core does, so departments with a NULL parent are returned.",
    "FindLastCancelledOrder: LastOrDefault is translated as EF Core does, by reversing the ordering and taking TOP(1) (IsCancelled DESC, PlacedAt DESC). If several orders tie on both columns, the source query's row is itself non-deterministic, so no tie-breaker was added.",
    "HasCancelledOrders returns one dynamic row with one bit column named HasCancelled.",
    "FindLargeLineCounts uses COUNT(CASE WHEN Quantity > 5 THEN 1 END), as EF Core does; products with no large line are returned with 0. The 'null value eliminated by an aggregate' warning is informational and is assumed not to disturb the caller.",
    "FindOrderAllocations: orders without an allocation are returned with NULL in AllocationId and AllocatedQuantity.",
    "FindNameMarkers: IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1. It is evaluated on the server under the case-insensitive column collation, as the EF Core query is, so 'E' matches as well and -1 means not found.",
    "FindAfternoonOrders: TimeOfDay is translated as CONVERT(time, PlacedAt) and compared with 12:00:00, strictly greater.",
    "FindProductsBySku: the sku parameter is passed with Dapper's default string mapping (nvarchar(4000)). EF Core also sends it as nvarchar here, because the model does not declare the column as varchar, so the comparison follows the same Unicode collation rules as the source query. A null sku returns no rows in both.",
    "Rows are returned in the order the server delivers them; no ORDER BY was added where the source query has none.",
    "Neither I nor the interface used any tool or performed any search for this answer."
  ]
}
```