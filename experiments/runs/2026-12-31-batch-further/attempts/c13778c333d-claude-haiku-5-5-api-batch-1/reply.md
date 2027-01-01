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
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId,
                   (SELECT COUNT(*)
                    FROM {{schema}}.ShopOrderLineAllocations AS a
                    WHERE a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId) AS Allocations
            FROM {{schema}}.ShopOrders AS o";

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
            SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
            FROM {{schema}}.ShopDepartments AS d
            WHERE COALESCE(d.ParentDepartmentId, 0) <= 1";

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
            SELECT TOP (1) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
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
            SELECT CAST(CASE WHEN EXISTS (
                    SELECT 1
                    FROM {{schema}}.ShopOrders AS o
                    WHERE o.CustomerId = @customerId AND o.IsCancelled = 1)
                THEN 1 ELSE 0 END AS BIT) AS HasCancelled";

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
            FROM {{schema}}.ShopOrderLines AS ol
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
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId,
                   a.AllocationId AS AllocationId,
                   a.AllocatedQuantity AS AllocatedQuantity
            FROM {{schema}}.ShopOrders AS o
            LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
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
            FROM {{schema}}.ShopProducts AS p";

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
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM {{schema}}.ShopOrders AS o
            WHERE CAST(o.PlacedAt AS TIME(7)) > CAST('12:00:00' AS TIME(7))";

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
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            WHERE p.Sku = @sku";

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each query method is a static method in a static class named after the method with the suffix Query (for example FindNameMarkersQuery), because a member cannot have the name of its enclosing type; the input gives no class names.",
    "Query files keep the input file names, which end in .cs. The entity file is Shop.cs. Namespace is Shop throughout.",
    "Entity files carry using System; for DateTime, since the caller supplies no implicit usings for the entity shape. Query files carry only using System.Data and using Dapper, because System, System.Collections.Generic and System.Linq are implicit.",
    "Entity properties are plain get/set properties without initializers, as in the example; non-nullable reference properties may produce nullable warnings but no errors.",
    "All six tables are mapped to entity classes with the names of the input classes, and every SQL text writes its tables as {{schema}}.TableName, unbracketed, as in the example.",
    "FindAllocationCounts: the correlated Count subquery is written as a scalar subquery, returns a COUNT(*) int named Allocations, and returns List<dynamic> since it is a projection.",
    "FindDepartmentsNearTop: GetValueOrDefault on the nullable ParentDepartmentId is translated by EF Core as COALESCE(column, 0), so rows with a NULL parent are included; the SQL uses COALESCE(d.ParentDepartmentId, 0) <= 1 and not ParentDepartmentId <= 1, which would drop those rows.",
    "FindLastCancelledOrder: LastOrDefault after OrderBy and ThenBy reverses the ordering, so the SQL is TOP (1) with ORDER BY IsCancelled DESC, PlacedAt DESC. No tie-breaker is added, as the source has none; rows tied on both keys may differ, as they may in EF. It returns List<ShopOrder>, at most one row.",
    "HasCancelledOrders: the Any call is an EXISTS subquery, wrapped in a CASE and CAST to BIT, so the single column HasCancelled comes back as a bool in a List<dynamic> with one row. The customerId parameter is an int passed as an anonymous object property.",
    "FindLargeLineCounts: the Count with a predicate is COUNT(CASE WHEN Quantity > 5 THEN 1 END) per ProductId group, so products with no large lines get 0, as in LINQ. The column names are ProductId and LargeLines.",
    "FindOrderAllocations: the join-into and DefaultIfEmpty pattern is a LEFT JOIN on CompanyId and OrderId only, not on LineNumber, so one row per order-allocation pair and orders without allocations appear with NULL allocation columns. The (int?) casts are represented by NULL from the outer join.",
    "FindNameMarkers: EF Core translates IndexOf with a string argument to CHARINDEX(pattern, column) - 1, which is case-insensitive under the database collation SQL_Latin1_General_CP1_CI_AS, so the SQL keeps that behaviour rather than the case-sensitive .NET IndexOf. The pattern is the Unicode literal N'e'. The column names are ProductId and FirstE.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated as CAST(PlacedAt AS TIME(7)), and the TimeSpan 12:00:00 becomes CAST('12:00:00' AS TIME(7)); the comparison is strict, as in the source, and milliseconds count.",
    "FindProductsBySku: the string parameter sku is sent by Dapper as NVARCHAR, as EF Core also does, so the comparison is p.Sku = @sku under the database collation, which is case-insensitive and ignores trailing spaces, as EF's translation does. The sku value is assumed not to be null.",
    "Dapper dynamic rows keep the column names from the SQL aliases, which equal the projection member names of the source. A NULL in SQL comes back as null in the dynamic row.",
    "All queries take the open IDbConnection as the first parameter; none opens, closes or wraps a transaction, and no command timeout is set beyond the caller's default.",
    "No tool, search, file or saved context was used to produce this translation; the lists of tools, sources and context are empty."
  ]
}
```