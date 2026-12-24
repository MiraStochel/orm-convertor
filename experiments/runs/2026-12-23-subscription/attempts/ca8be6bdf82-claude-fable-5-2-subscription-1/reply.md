FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT
                o.[CompanyId] AS [CompanyId],
                o.[OrderId] AS [OrderId],
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                    WHERE a.[CompanyId] = o.[CompanyId] AND a.[OrderId] = o.[OrderId]
                ) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] AS o
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

FILE: FindDepartmentsNearTop.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = """
            SELECT
                d.[DepartmentId] AS [DepartmentId],
                d.[ParentDepartmentId] AS [ParentDepartmentId],
                d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE COALESCE(d.[ParentDepartmentId], 0) <= 1
            """;

        return connection.Query<ShopDepartment>(sql).AsList();
    }
}
```

FILE: FindLastCancelledOrder.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        const string sql = """
            SELECT TOP (1)
                o.[CompanyId] AS [CompanyId],
                o.[OrderId] AS [OrderId],
                o.[CustomerId] AS [CustomerId],
                o.[PlacedAt] AS [PlacedAt],
                o.[IsCancelled] AS [IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            ORDER BY o.[IsCancelled] DESC, o.[PlacedAt] DESC
            """;

        return connection.Query<ShopOrder>(sql).AsList();
    }
}
```

FILE: HasCancelledOrders.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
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
                    FROM [{{schema}}].[ShopOrders] AS o
                    WHERE o.[CustomerId] = @customerId AND o.[IsCancelled] = CAST(1 AS bit)
                ) THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END AS [HasCancelled]
            """;

        return connection.Query<dynamic>(sql, new { customerId }).AsList();
    }
}
```

FILE: FindLargeLineCounts.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLargeLineCountsQuery
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT
                ol.[ProductId] AS [ProductId],
                COUNT(CASE WHEN ol.[Quantity] > 5 THEN 1 END) AS [LargeLines]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

FILE: FindOrderAllocations.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderAllocationsQuery
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        const string sql = """
            SELECT
                o.[CompanyId] AS [CompanyId],
                o.[OrderId] AS [OrderId],
                a.[AllocationId] AS [AllocationId],
                a.[AllocatedQuantity] AS [AllocatedQuantity]
            FROM [{{schema}}].[ShopOrders] AS o
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                ON o.[CompanyId] = a.[CompanyId] AND o.[OrderId] = a.[OrderId]
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

FILE: FindNameMarkers.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = """
            SELECT
                p.[ProductId] AS [ProductId],
                CHARINDEX(N'e', p.[ProductName]) - 1 AS [FirstE]
            FROM [{{schema}}].[ShopProducts] AS p
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

FILE: FindAfternoonOrders.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
    {
        const string sql = """
            SELECT
                o.[CompanyId] AS [CompanyId],
                o.[OrderId] AS [OrderId],
                o.[CustomerId] AS [CustomerId],
                o.[PlacedAt] AS [PlacedAt],
                o.[IsCancelled] AS [IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE CAST(o.[PlacedAt] AS time) > CAST('12:00:00' AS time)
            """;

        return connection.Query<ShopOrder>(sql).AsList();
    }
}
```

FILE: FindProductsBySku.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsBySkuQuery
{
    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
    {
        const string sql = """
            SELECT
                p.[ProductId] AS [ProductId],
                p.[ProductName] AS [ProductName],
                p.[Sku] AS [Sku],
                p.[UnitPrice] AS [UnitPrice],
                p.[IsDiscontinued] AS [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[Sku] = @sku
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).AsList();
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
    "A system reminder attached by the interface containing the user's e-mail address; it was ignored for the translation and is not reproduced here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name and knowledge cutoff); only the model name was used, for the model field of this report."
  ],
  "assumptions": [
    "All entity classes stay in one file Shop.cs, as in the input, as plain classes without mapping attributes; the schema {{schema}} is written in every SQL text instead.",
    "Non-nullable string properties are initialised with string.Empty only to avoid nullable warnings; the columns are NOT NULL, so Dapper always overwrites them.",
    "Each query file keeps the input file name (X.query.cs) and holds a static class named XQuery with the method X, because a C# member cannot carry the name of its enclosing type.",
    "No query has an ORDER BY the source does not have; the order of the rows is undefined in the source as well.",
    "FindLastCancelledOrder: OrderBy(IsCancelled).ThenBy(PlacedAt).LastOrDefault() is translated as EF Core does it, to TOP (1) with both orderings reversed and no further tie-breaker; if several orders share the highest (IsCancelled, PlacedAt), the row chosen is arbitrary in both the source and the translation. An empty table gives an empty list.",
    "FindDepartmentsNearTop: GetValueOrDefault() is translated to COALESCE(ParentDepartmentId, 0), so departments without a parent are returned.",
    "FindNameMarkers: IndexOf is evaluated by the server as CHARINDEX(N'e', ProductName) - 1, as EF Core does, so under the case-insensitive collation an upper-case E also matches; -1 means not found.",
    "FindAfternoonOrders: TimeOfDay > 12:00:00 is translated to CAST(PlacedAt AS time) > '12:00:00'; an order placed exactly at noon is not returned.",
    "FindLargeLineCounts: Count with a predicate is translated to COUNT(CASE WHEN Quantity > 5 THEN 1 END), which returns 0 for products without such lines.",
    "FindProductsBySku: the sku parameter is passed with Dapper's default string type (nvarchar), which matches the nvarchar parameter EF Core sends for the unannotated string property Sku, so the VARCHAR column is compared under the same Unicode rules as in the source. A null sku returns no rows.",
    "HasCancelledOrders returns one dynamic row with one bit column HasCancelled (bool); projections and the single-value query return List<dynamic> with the column names of the source members; COUNT and CHARINDEX results are int, like the source members.",
    "No command timeout, transaction or Dapper setting is set by the translated code; the caller's environment is used as given."
  ]
}
```