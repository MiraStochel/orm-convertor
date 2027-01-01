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
            SELECT TOP(1)
                   o.[CompanyId],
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
                           FROM [{{schema}}].[ShopOrders] AS o
                           WHERE o.[CustomerId] = @customerId
                             AND o.[IsCancelled] = CAST(1 AS bit))
                       THEN CAST(1 AS bit)
                       ELSE CAST(0 AS bit)
                   END AS [HasCancelled];
            """;

        return connection.Query<dynamic>(sql, new { customerId }).ToList();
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
            SELECT o.[CompanyId],
                   o.[OrderId],
                   o.[CustomerId],
                   o.[PlacedAt],
                   o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE CAST(o.[PlacedAt] AS time) > CAST('12:00:00' AS time);
            """;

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
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction supplied by the interface about how to word time estimates; it had no influence on the translation."
  ],
  "assumptions": [
    "Each query class is named after its query with the suffix 'Query', because a C# class cannot contain a method with the class's own name (CS0542).",
    "All entity classes stay in one file, Shop.cs, as in the input. The EF mapping attributes are dropped because Dapper does not use them and the EF package is not referenced; the schema and table names stand in the SQL texts.",
    "Non-nullable string properties are initialized with null! only to avoid nullable warnings.",
    "FindLastCancelledOrder: LastOrDefault is translated as TOP(1) with both orderings reversed. As in the source, no tie-breaker is applied, so the row is not determined if several orders share the same IsCancelled and PlacedAt.",
    "FindDepartmentsNearTop: GetValueOrDefault() treats a NULL ParentDepartmentId as 0, so root departments are returned.",
    "FindNameMarkers: IndexOf is evaluated on the server with CHARINDEX - 1, so it follows the case-insensitive column collation, as the EF Core translation does, and gives -1 where there is no match.",
    "FindProductsBySku: the source maps Sku without a non-Unicode setting, so EF Core sends an nvarchar parameter. Dapper's default for a string is also nvarchar, and it is kept so that the comparison semantics are the same, although the column is VARCHAR(32).",
    "Queries without an ordering in the source have no ORDER BY in the translation; their row order is taken as unspecified."
  ]
}
```