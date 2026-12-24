FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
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
    public string Description { get; set; } = "";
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
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = "";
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
SELECT [o].[CompanyId] AS [CompanyId],
       [o].[OrderId] AS [OrderId],
       (
           SELECT COUNT(*)
           FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
           WHERE [a].[CompanyId] = [o].[CompanyId] AND [a].[OrderId] = [o].[OrderId]
       ) AS [Allocations]
FROM [{{schema}}].[ShopOrders] AS [o]";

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
SELECT [d].[DepartmentId], [d].[ParentDepartmentId], [d].[Name]
FROM [{{schema}}].[ShopDepartments] AS [d]
WHERE COALESCE([d].[ParentDepartmentId], 0) <= 1";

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
SELECT TOP(1) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
ORDER BY [o].[IsCancelled] DESC, [o].[PlacedAt] DESC";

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
               FROM [{{schema}}].[ShopOrders] AS [o]
               WHERE [o].[CustomerId] = @customerId AND [o].[IsCancelled] = CAST(1 AS bit)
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
SELECT [p].[ProductId] AS [ProductId],
       CHARINDEX(N'e', [p].[ProductName]) - 1 AS [FirstE]
FROM [{{schema}}].[ShopProducts] AS [p]";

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
SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS [o]
WHERE CONVERT(time, [o].[PlacedAt]) > CAST('12:00:00' AS time)";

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
        // The parameter is deliberately sent as Dapper's default Unicode string (nvarchar(4000)),
        // exactly as EF Core sends it for the unannotated string property Sku; an ANSI (varchar)
        // parameter would compare under different rules and could return other rows.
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's email address; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored except for naming the model in this report."
  ],
  "assumptions": [
    "Dapper core has no table or mapping attributes, so the entity classes are plain classes without annotations; the schema {{schema}} and the table names appear only in the SQL texts.",
    "All entity classes stay in one file Shop.cs, as in the input; non-nullable string properties are initialised to \"\" only to avoid nullable warnings.",
    "Each query file keeps its input name (X.query.cs) and holds one public static class named XQuery with the public static method X, because a C# method cannot carry the name of its enclosing type.",
    "FindDepartmentsNearTop: EF Core translates Nullable<int>.GetValueOrDefault() to COALESCE(column, 0), so departments with a NULL ParentDepartmentId are returned (0 <= 1).",
    "FindLastCancelledOrder: EF Core translates OrderBy/ThenBy + LastOrDefault into TOP(1) with both orderings reversed (IsCancelled DESC, PlacedAt DESC) and no tie-breaker; the same SQL is used, so if several orders tie on both columns the returned row is as undetermined as in the source. The result is a list of at most one ShopOrder.",
    "HasCancelledOrders returns one dynamic row with one bit (bool) column named HasCancelled.",
    "FindLargeLineCounts: the predicate count is translated as COUNT(CASE WHEN Quantity > 5 THEN 1 END), as EF Core does; products with no large line are returned with 0. The resulting 'null value eliminated by an aggregate' warning is only an informational message.",
    "FindOrderAllocations: left join; AllocationId and AllocatedQuantity are NULL for orders without allocations.",
    "FindNameMarkers: EF Core translates IndexOf(\"e\") to CHARINDEX(N'e', ProductName) - 1, evaluated on the server under the column's collation (case-insensitive in SQL_Latin1_General_CP1_CI_AS, so 'E' also matches); the result is -1 when there is no match and has type int.",
    "FindAfternoonOrders: EF Core translates DateTime.TimeOfDay to CONVERT(time, PlacedAt) and compares strictly greater than 12:00:00; an order placed at exactly 12:00:00.000 is not returned.",
    "FindProductsBySku: the EF model does not declare Sku as non-Unicode, so EF Core sends @sku as nvarchar(4000) and SQL Server compares after converting the VARCHAR column to nvarchar. Dapper's default string parameter is also nvarchar(4000), so it is kept and DbString with IsAnsi = true is deliberately not used, to keep the comparison semantics and the returned rows identical. A null sku returns no rows in both.",
    "Queries without an ORDER BY in the source return rows in no guaranteed order; the translation adds no ordering.",
    "Projection and scalar queries return List<dynamic> via the non-generic connection.Query; entity queries return lists of the entity class with explicit column lists."
  ]
}
```