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
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = @"
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                    WHERE a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId) AS Allocations
            FROM [{{schema}}].[ShopOrders] AS o";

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
        const string sql = @"
            SELECT d.DepartmentId AS DepartmentId,
                   d.ParentDepartmentId AS ParentDepartmentId,
                   d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE ISNULL(d.ParentDepartmentId, 0) <= 1";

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
        const string sql = @"
            SELECT TOP (1) o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   o.CustomerId AS CustomerId,
                   o.PlacedAt AS PlacedAt,
                   o.IsCancelled AS IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            ORDER BY o.IsCancelled DESC, o.PlacedAt DESC";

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
        const string sql = @"
            SELECT CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[ShopOrders] AS o
                       WHERE o.CustomerId = @customerId AND o.IsCancelled = 1)
                   THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasCancelled";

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
        const string sql = @"
            SELECT ol.ProductId AS ProductId,
                   COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END) AS LargeLines
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.ProductId";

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
        const string sql = @"
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   a.AllocationId AS AllocationId,
                   a.AllocatedQuantity AS AllocatedQuantity
            FROM [{{schema}}].[ShopOrders] AS o
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                ON a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId";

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
        const string sql = @"
            SELECT p.ProductId AS ProductId,
                   CHARINDEX(N'e', p.ProductName) - 1 AS FirstE
            FROM [{{schema}}].[ShopProducts] AS p";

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
        const string sql = @"
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   o.CustomerId AS CustomerId,
                   o.PlacedAt AS PlacedAt,
                   o.IsCancelled AS IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE CAST(o.PlacedAt AS time) > CAST('12:00:00' AS time)";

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
        const string sql = @"
            SELECT p.ProductId AS ProductId,
                   p.ProductName AS ProductName,
                   p.Sku AS Sku,
                   p.UnitPrice AS UnitPrice,
                   p.IsDiscontinued AS IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.Sku = @sku";

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "File names are kept from the input. Each query class is named <Query>Query because a class may not share the name of its own method; the method keeps the query's name, as the caller expects.",
    "Entity classes keep the input's class names, property names, types and nullability, without Dapper attributes; Dapper maps columns to properties by name, case-insensitively, since MatchNamesWithUnderscores is false and every column name equals its property name.",
    "Entity-returning queries select their columns explicitly, so the column names equal the property names.",
    "Result row order is not guaranteed; no ORDER BY is added where the source has none.",
    "FindLastCancelledOrder: LastOrDefault over OrderBy IsCancelled, ThenBy PlacedAt is translated as ORDER BY IsCancelled DESC, PlacedAt DESC with TOP (1), as EF Core reverses the order. Ties on both columns are not resolved by any tiebreaker, as in EF Core; the list has at most one row. A row is returned, so a null result in the source corresponds to an empty list.",
    "HasCancelledOrders: Any becomes a CASE WHEN EXISTS, returned as bit, which Dapper's dynamic row gives as bool; the single column is HasCancelled and the parameter is customerId, an int.",
    "FindDepartmentsNearTop: GetValueOrDefault() on int? yields 0 for NULL, so the translation uses ISNULL(ParentDepartmentId, 0) <= 1, which keeps rows whose parent is NULL.",
    "FindAllocationCounts: the let-bound Count becomes a correlated scalar subquery, so one row per order is returned, with 0 where no allocations exist; the rows are dynamic with CompanyId, OrderId and Allocations.",
    "FindOrderAllocations: the group join with DefaultIfEmpty becomes a LEFT JOIN on both key columns; AllocationId and AllocatedQuantity are NULL when no allocation exists, and dynamic rows give null for them.",
    "FindLargeLineCounts: GroupBy ProductId with Count(predicate) becomes COUNT(CASE WHEN Quantity > 5 THEN 1 END), which yields 0 for groups without matches, as LINQ Count does; one row per ProductId that has lines.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, as EF Core does on SQL Server, so the 0-based position is -1 when absent, and the comparison follows the column collation SQL_Latin1_General_CP1_CI_AS (case-insensitive), not the .NET culture-sensitive comparison.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated as CAST(PlacedAt AS time) compared with CAST('12:00:00' AS time), with a strict greater-than.",
    "FindProductsBySku: C# string equality is translated as SQL equality under the column collation, so it is case-insensitive and trailing-space-insensitive, as EF Core's SQL is. Dapper sends the string parameter as nvarchar.",
    "Schema placeholder {{schema}} is written in square brackets in every SQL text, as [{{schema}}].[Table]; SQL statements are plain text and are not parameterised beyond the named parameters.",
    "Non-nullable string properties are kept without initialisers, as in the input; with nullable reference types enabled this may give CS8618 warnings, which are not errors.",
    "All queries use the caller's connection and no transaction; no SQL writes are made."
  ]
}
```