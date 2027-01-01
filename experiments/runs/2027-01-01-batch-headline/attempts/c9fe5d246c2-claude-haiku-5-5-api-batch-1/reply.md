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
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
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
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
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
            SELECT o.CompanyId,
                   o.OrderId,
                   (SELECT COUNT(*)
                      FROM [{{schema}}].[ShopOrderLineAllocations] a
                     WHERE a.CompanyId = o.CompanyId
                       AND a.OrderId = o.OrderId) AS Allocations
            FROM [{{schema}}].[ShopOrders] o
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
            SELECT d.DepartmentId,
                   d.ParentDepartmentId,
                   d.Name
            FROM [{{schema}}].[ShopDepartments] d
            WHERE COALESCE(d.ParentDepartmentId, 0) <= 1
            """;

        return connection.Query<ShopDepartment>(sql, new { }).ToList();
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
            SELECT TOP (1) o.CompanyId,
                           o.OrderId,
                           o.CustomerId,
                           o.PlacedAt,
                           o.IsCancelled
            FROM [{{schema}}].[ShopOrders] o
            ORDER BY o.IsCancelled DESC, o.PlacedAt DESC
            """;

        return connection.Query<ShopOrder>(sql, new { }).ToList();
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
            SELECT CAST(
                     CASE WHEN EXISTS (SELECT 1
                                         FROM [{{schema}}].[ShopOrders] o
                                        WHERE o.CustomerId = @customerId
                                          AND o.IsCancelled = 1)
                          THEN 1 ELSE 0 END
                   AS bit) AS HasCancelled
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
            SELECT ol.ProductId,
                   COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END) AS LargeLines
            FROM [{{schema}}].[ShopOrderLines] ol
            GROUP BY ol.ProductId
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
            SELECT o.CompanyId,
                   o.OrderId,
                   a.AllocationId,
                   a.AllocatedQuantity
            FROM [{{schema}}].[ShopOrders] o
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] a
                   ON a.CompanyId = o.CompanyId
                  AND a.OrderId = o.OrderId
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
            SELECT p.ProductId,
                   CHARINDEX(N'e', p.ProductName) - 1 AS FirstE
            FROM [{{schema}}].[ShopProducts] p
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
            SELECT o.CompanyId,
                   o.OrderId,
                   o.CustomerId,
                   o.PlacedAt,
                   o.IsCancelled
            FROM [{{schema}}].[ShopOrders] o
            WHERE CAST(o.PlacedAt AS time) > CAST('12:00:00' AS time)
            """;

        return connection.Query<ShopOrder>(sql, new { }).ToList();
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
            SELECT p.ProductId,
                   p.ProductName,
                   p.Sku,
                   p.UnitPrice,
                   p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] p
            WHERE (p.Sku = @sku OR (p.Sku IS NULL AND @sku IS NULL))
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic; the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes are kept in one file, Shop.cs, in namespace Shop. The Table attributes with the schema placeholder are kept; the Microsoft.EntityFrameworkCore using is dropped because Dapper and the entity classes do not need it.",
    "Non-nullable string properties carry the null-forgiving initializer = null! to avoid nullable warnings; their types are unchanged.",
    "Each query class is named with a Query suffix (for example FindAllocationCountsQuery) because a member cannot share the name of its enclosing type; the public static method carries the file name as required.",
    "Queries that end in a projection return List<dynamic> with the projection member names as column aliases. The single-value query HasCancelledOrders returns one row with column HasCancelled, cast to bit so that Dapper yields a bool as EF does.",
    "FindLastCancelledOrder reproduces EF's LastOrDefault by reversing the ordering (IsCancelled DESC, PlacedAt DESC) and taking TOP (1); it returns at most one ShopOrder.",
    "FindDepartmentsNearTop uses COALESCE(ParentDepartmentId, 0) so that null parents are included, as GetValueOrDefault() yields 0 for them in C#.",
    "FindLargeLineCounts uses COUNT(CASE WHEN Quantity > 5 THEN 1 END), which returns an int per group and equals the count of matching lines.",
    "FindOrderAllocations uses a LEFT JOIN; unmatched orders yield NULL for AllocationId and AllocatedQuantity, corresponding to the nullable casts in the source.",
    "FindNameMarkers uses CHARINDEX(N'e', ProductName) - 1, the translation EF Core uses for string.IndexOf. Case-insensitive matching comes from the database collation SQL_Latin1_General_CP1_CI_AS. ProductName is assumed to be non-null, since EF would fail to read a null into the int member.",
    "FindAfternoonOrders translates TimeOfDay as CAST(PlacedAt AS time) compared with the constant 12:00:00, which keeps fractional seconds as EF does.",
    "FindProductsBySku treats a null sku like C# equality does, matching rows whose Sku is NULL; for a non-null sku this is the same as Sku = @sku. The sku parameter is typed as string as the spec requires.",
    "No ORDER BY is added where the source LINQ has none, so the row order is whatever SQL Server returns for the same query shape; the comparison is assumed not to depend on order except where the source orders.",
    "Column lists are spelled out explicitly and every table reference is written as [{{schema}}].[TableName] with brackets around the schema and the table name.",
    "Raw string literals (C# 11 and later) hold the SQL text, and new { } is passed for queries without parameters.",
    "Entity property types are taken from the input: int, string, DateTime, bool, decimal and int? as declared."
  ]
}
```