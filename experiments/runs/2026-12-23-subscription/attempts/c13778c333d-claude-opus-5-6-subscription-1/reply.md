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
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                    WHERE a.[CompanyId] = o.[CompanyId] AND a.[OrderId] = o.[OrderId]) AS [Allocations]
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
                           WHERE o.[CustomerId] = @customerId AND o.[IsCancelled] = 1)
                       THEN CAST(1 AS bit)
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
                   CHARINDEX(N'e', p.[ProductName]) - 1 AS [FirstE]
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
            WHERE CAST(o.[PlacedAt] AS time) > CAST('12:00:00' AS time)";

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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was not used and is not repeated here.",
    "The interface supplied a system prompt with environment information (working directory, platform, shell, operating system version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "The query files keep their input names (*.query.cs). Each static class is named after its query with the suffix Query, because a C# class cannot contain a method with the class's own name.",
    "FindLastCancelledOrder: LastOrDefault is translated as TOP(1) with both sort directions reversed. As in the source, no filter on IsCancelled is applied, so an order that is not cancelled is returned when no cancelled one exists. No tie-breaker was added, so the choice between orders equal in IsCancelled and PlacedAt is as undefined as in the source.",
    "FindNameMarkers: IndexOf is evaluated by the database in the source, so CHARINDEX - 1 is used under the column's case-insensitive collation: it also finds an upper-case E, and yields -1 when there is no match.",
    "FindDepartmentsNearTop: GetValueOrDefault() treats a NULL ParentDepartmentId as 0, so root departments are returned.",
    "FindProductsBySku: the source entity does not mark Sku as non-Unicode, so Entity Framework Core sends an nvarchar parameter. Dapper's default nvarchar string parameter is kept to preserve the same comparison semantics, although the column is VARCHAR(32).",
    "Queries without an ORDER BY in the source have none in the translation; their row order is undefined in both.",
    "The non-nullable string properties are left without initializers, as in the input; the compiler may report nullable warnings (CS8618) for them, but no errors under default settings.",
    "The code was neither compiled nor run."
  ]
}
```