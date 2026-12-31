FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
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
                   (
                       SELECT COUNT(*)
                       FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                       WHERE a.[CompanyId] = o.[CompanyId]
                         AND a.[OrderId] = o.[OrderId]
                   ) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] AS o;
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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
            SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE COALESCE(d.[ParentDepartmentId], 0) <= 1;
            """;

        return connection.Query<ShopDepartment>(sql, commandTimeout: 120).ToList();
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
            SELECT TOP (1) o.[CompanyId], o.[OrderId], o.[CustomerId],
                           o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            ORDER BY o.[IsCancelled] DESC, o.[PlacedAt] DESC;
            """;

        return connection.Query<ShopOrder>(sql, commandTimeout: 120).ToList();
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
            SELECT CAST(CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[ShopOrders] AS o
                WHERE o.[CustomerId] = @customerId
                  AND o.[IsCancelled] = 1
            ) THEN 1 ELSE 0 END AS bit) AS [HasCancelled];
            """;

        return connection.Query<dynamic>(sql, new { customerId }, commandTimeout: 120).ToList();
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

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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
            SELECT o.[CompanyId], o.[OrderId], a.[AllocationId], a.[AllocatedQuantity]
            FROM [{{schema}}].[ShopOrders] AS o
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                ON a.[CompanyId] = o.[CompanyId]
               AND a.[OrderId] = o.[OrderId];
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId],
                   o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE CONVERT(time, o.[PlacedAt]) > CAST('12:00:00' AS time);
            """;

        return connection.Query<ShopOrder>(sql, commandTimeout: 120).ToList();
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
            SELECT p.[ProductId], p.[ProductName], p.[Sku],
                   p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[Sku] = @sku;
            """;

        return connection.Query<ShopProduct>(sql, new { sku }, commandTimeout: 120).ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-6 (Codex)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex instructions, a local project path, shell and environment details, filesystem permissions, previously approved command prefixes, and tool and skill listings. I ignored these for the translation."
  ],
  "assumptions": [
    "The supplied EF Core model has no additional configuration or global query filters. In particular, Sku uses EF Core's default Unicode string parameter mapping, so the Dapper query passes sku as a .NET string even though the database column is varchar(32).",
    "FindLastCancelledOrder returns the latest non-cancelled order when there are no cancelled orders and an empty list when there are no orders. If multiple orders tie on both sort keys, SQL Server may choose any tied row, as the source specifies no further ordering.",
    "Queries without an explicit ordering may return rows in any order.",
    "The translation was reviewed without compiling or executing it, as requested."
  ]
}
```