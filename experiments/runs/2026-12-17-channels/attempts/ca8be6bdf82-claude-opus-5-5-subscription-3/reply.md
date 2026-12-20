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
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT [o].[CompanyId], [o].[OrderId],
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
                    WHERE [a].[CompanyId] = [o].[CompanyId] AND [a].[OrderId] = [o].[OrderId]) AS [Allocations]
            FROM [{{schema}}].[ShopOrders] AS [o]
            """;
        return connection.Query(sql).ToList();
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
using System.Data;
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
                           FROM [{{schema}}].[ShopOrders] AS [o]
                           WHERE [o].[CustomerId] = @customerId AND [o].[IsCancelled] = CAST(1 AS bit))
                       THEN CAST(1 AS bit)
                       ELSE CAST(0 AS bit)
                   END AS [HasCancelled]
            """;
        return connection.Query(sql, new { customerId }).ToList();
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
            SELECT [ol].[ProductId] AS [ProductId],
                   COUNT(CASE WHEN [ol].[Quantity] > 5 THEN 1 END) AS [LargeLines]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            GROUP BY [ol].[ProductId]
            """;
        return connection.Query(sql).ToList();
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
            SELECT [o].[CompanyId], [o].[OrderId],
                   [a].[AllocationId] AS [AllocationId],
                   [a].[AllocatedQuantity] AS [AllocatedQuantity]
            FROM [{{schema}}].[ShopOrders] AS [o]
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS [a]
                ON [o].[CompanyId] = [a].[CompanyId] AND [o].[OrderId] = [a].[OrderId]
            """;
        return connection.Query(sql).ToList();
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
            SELECT [p].[ProductId],
                   CAST(CHARINDEX(N'e', [p].[ProductName]) AS int) - 1 AS [FirstE]
            FROM [{{schema}}].[ShopProducts] AS [p]
            """;
        return connection.Query(sql).ToList();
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
            SELECT [o].[CompanyId], [o].[OrderId], [o].[CustomerId], [o].[PlacedAt], [o].[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS [o]
            WHERE CONVERT(time, [o].[PlacedAt]) > CAST('12:00:00' AS time)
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
  "model": "Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system reminder with the user's email address. It was ignored, and its value is withheld here because it is private.",
    "The interface supplied environment information: working directory, platform, OS version, shell, current date and model identity. It was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "All entity classes stay in one file, Shop.cs, as in the input. The EF-specific [PrimaryKey] attribute and the Microsoft.EntityFrameworkCore using were dropped. [Table] (with schema {{schema}}) and [Key] from System.ComponentModel.DataAnnotations were kept as documentation; Dapper maps columns to properties by name.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; values read from the database overwrite them.",
    "Each query's static class is named <QueryName>Query, because a method cannot have the same name as its enclosing class (CS0542).",
    "The SQL mirrors what EF Core 10 generates. GetValueOrDefault() becomes COALESCE(col, 0). LastOrDefault after OrderBy/ThenBy becomes TOP(1) with the orderings reversed. Any becomes CASE WHEN EXISTS ... returning a bit. Count with a predicate inside a group becomes COUNT(CASE WHEN ... THEN 1 END). IndexOf(\"e\") becomes CHARINDEX(N'e', col) - 1. TimeOfDay becomes CONVERT(time, col). The let subquery becomes a correlated scalar COUNT(*). The group join with DefaultIfEmpty becomes a LEFT JOIN.",
    "FindLastCancelledOrder has no tiebreaker beyond IsCancelled and PlacedAt, like the EF query. If rows tie on both, the chosen row is as unspecified as in EF.",
    "No ORDER BY is added where the source query has none. The caller is assumed to compare such results without relying on row order.",
    "The sku parameter is passed as a plain string, so Dapper sends it as nvarchar(4000). This matches EF's default mapping of an unannotated string property, so the comparison against the varchar Sku column behaves the same as in EF.",
    "HasCancelledOrders returns List<dynamic> with one row and one bit column named HasCancelled. Projections return List<dynamic> whose column names are the projection member names."
  ]
}
```