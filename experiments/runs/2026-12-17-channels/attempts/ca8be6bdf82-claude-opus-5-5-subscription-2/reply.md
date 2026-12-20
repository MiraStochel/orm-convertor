FILE: Shop.cs | CSharpEntity
```csharp
using System;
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
            SELECT [d].[DepartmentId], [d].[ParentDepartmentId], [d].[Name]
            FROM [{{schema}}].[ShopDepartments] AS [d]
            WHERE COALESCE([d].[ParentDepartmentId], 0) <= 1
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
            SELECT TOP(1) [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            ORDER BY [o].[IsCancelled] DESC, [o].[PlacedAt] DESC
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
                    FROM [{{schema}}].[ShopOrders] AS [o]
                    WHERE [o].[CustomerId] = @customerId AND [o].[IsCancelled] = CAST(1 AS bit))
                THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END AS [HasCancelled]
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
            SELECT [ol].[ProductId] AS [ProductId],
                   COUNT(CASE WHEN [ol].[Quantity] > 5 THEN 1 END) AS [LargeLines]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            GROUP BY [ol].[ProductId]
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
            SELECT [o].[CompanyId], [o].[OrderId],
                   [a].[AllocationId] AS [AllocationId],
                   [a].[AllocatedQuantity] AS [AllocatedQuantity]
            FROM [{{schema}}].[ShopOrders] AS [o]
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS [a]
                ON [o].[CompanyId] = [a].[CompanyId] AND [o].[OrderId] = [a].[OrderId]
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
            SELECT [p].[ProductId],
                   CAST(CHARINDEX(N'e', [p].[ProductName]) AS int) - 1 AS [FirstE]
            FROM [{{schema}}].[ShopProducts] AS [p]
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
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE CONVERT(time, [o].[PlacedAt]) > '12:00:00'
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a 'userEmail' context block (the user's email address) as a system reminder; it was ignored and not used in the translation. Its value is not repeated here because it is private."
  ],
  "assumptions": [
    "Each query class is named <MethodName>Query because C# forbids a method with the same name as its enclosing class; the methods carry the query file names.",
    "The entity classes stay in one file Shop.cs. The EF-specific [PrimaryKey] attribute and the Microsoft.EntityFrameworkCore using are removed. [Table] (with Schema = \"{{schema}}\") and [Key] from System.ComponentModel.DataAnnotations are kept as documentation only; they are part of the base library and Dapper ignores them.",
    "Non-nullable string properties are initialised with string.Empty so the code builds without nullable warnings; Dapper overwrites them with the column values.",
    "FindAllocationCounts: the 'let' Count is translated as a correlated scalar subquery SELECT COUNT(*), which returns an int, as EF Core does.",
    "FindDepartmentsNearTop: GetValueOrDefault() is translated as COALESCE(col, 0), as EF Core does, so departments with a NULL parent are included.",
    "FindLastCancelledOrder: LastOrDefault is translated the way EF Core does it, by reversing the ordering (IsCancelled DESC, PlacedAt DESC) and taking TOP(1). No extra tie-breaker is added so the SQL matches EF's; when rows tie on both keys, which row comes back is as undefined as in the source. The method returns a list of at most one ShopOrder.",
    "HasCancelledOrders: Any is translated as CASE WHEN EXISTS(...) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END in a single bit column named HasCancelled. customerId is passed as an int.",
    "FindLargeLineCounts: g.Count(predicate) is translated as COUNT(CASE WHEN Quantity > 5 THEN 1 END), so products with no large lines return 0.",
    "FindOrderAllocations: the group join with DefaultIfEmpty is a LEFT JOIN on (CompanyId, OrderId). AllocationId and AllocatedQuantity are NULL for orders without allocations.",
    "FindNameMarkers: IndexOf with the constant \"e\" is translated as CAST(CHARINDEX(N'e', ProductName) AS int) - 1, as EF Core does for a non-empty constant. Matching follows the column/database collation, as in the source, and returns -1 when the letter is absent.",
    "FindAfternoonOrders: TimeOfDay is translated as CONVERT(time, PlacedAt) and the TimeSpan constant as the time literal '12:00:00'. The comparison is strict, so 12:00:00.000 is excluded.",
    "FindProductsBySku: the source entity does not mark Sku as non-Unicode, so EF sends sku as nvarchar(4000). Dapper's default string parameter is also nvarchar(4000), so the comparison semantics match. It is deliberately not sent as an ANSI DbString, because that could change matching for characters outside the varchar code page. A null sku returns no rows, as in the source.",
    "Rows of queries without ORDER BY are returned in server order, as in the source; the comparison is assumed to be insensitive to row order."
  ]
}
```