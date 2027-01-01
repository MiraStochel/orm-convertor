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
using System;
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
            SELECT o.CompanyId, o.OrderId,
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
using System;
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
            SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE COALESCE(d.ParentDepartmentId, 0) <= 1";

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

FILE: FindLastCancelledOrder.query.cs | CSharpQuery
```csharp
using System;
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
            SELECT TOP (1) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            ORDER BY o.IsCancelled DESC, o.PlacedAt DESC, o.CompanyId DESC, o.OrderId DESC";

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: HasCancelledOrders.query.cs | CSharpQuery
```csharp
using System;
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
            SELECT CAST(CASE WHEN EXISTS (
                SELECT 1
                FROM [{{schema}}].[ShopOrders] AS o
                WHERE o.CustomerId = @customerId AND o.IsCancelled = 1
            ) THEN 1 ELSE 0 END AS BIT) AS HasCancelled";

        return connection.Query(sql, new { customerId }).ToList();
    }
}
```

FILE: FindLargeLineCounts.query.cs | CSharpQuery
```csharp
using System;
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
using System;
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
            SELECT o.CompanyId, o.OrderId,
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
using System;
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
            SELECT p.ProductId AS ProductId,
                CHARINDEX(N'e', p.ProductName) - 1 AS FirstE
            FROM [{{schema}}].[ShopProducts] AS p";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindAfternoonOrders.query.cs | CSharpQuery
```csharp
using System;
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
            SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE CAST(o.PlacedAt AS TIME) > CAST('12:00:00' AS TIME)";

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: FindProductsBySku.query.cs | CSharpQuery
```csharp
using System;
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
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.Sku = @sku";

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table reference is written as [{{schema}}].[Table] with brackets; the placeholder is replaced before compilation.",
    "Entity classes are plain classes named as the source entities (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment) with the column-named properties and the same CLR types; no DataAnnotations, since Dapper does not use them. Non-nullable string properties are kept as in the source, so the compiler may report CS8618 warnings.",
    "Query classes are named <FileName>Query (for example FindAllocationCountsQuery) because a class named after the method would clash with the method name inside it.",
    "Query files keep the input file names (for example FindAllocationCounts.query.cs).",
    "Queries with no ordering in the source get no ORDER BY, so row order is whatever SQL Server returns; the comparison is taken as order-insensitive for them.",
    "FindLastCancelledOrder: LastOrDefault over OrderBy(IsCancelled).ThenBy(PlacedAt) becomes ORDER BY IsCancelled DESC, PlacedAt DESC with TOP (1). CompanyId DESC and OrderId DESC are added as tie-breakers, which the source does not have; among rows tied on both keys the source's choice is not defined.",
    "HasCancelledOrders returns a single value as one dynamic row with a column HasCancelled. The value is produced as CAST(... AS BIT) so that the row holds a bool, like the source. customerId is an int parameter.",
    "FindDepartmentsNearTop: GetValueOrDefault() on int? becomes COALESCE(ParentDepartmentId, 0), so rows with a NULL parent are included, as the source does.",
    "FindAllocationCounts: the let-bound Count becomes a correlated COUNT(*) subquery on the same CompanyId and OrderId columns, returned as the column Allocations.",
    "FindLargeLineCounts: GroupBy(ProductId) becomes GROUP BY ProductId, with COUNT(CASE WHEN Quantity > 5 THEN 1 END) for LargeLines, so groups without large lines show 0.",
    "FindOrderAllocations: the grouped join and DefaultIfEmpty become a LEFT JOIN on CompanyId and OrderId only (LineNumber is not part of the source join). The nullable AllocationId and AllocatedQuantity come back as NULL when there is no match.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as EF Core translates it on SQL Server, CHARINDEX(N'e', ProductName) - 1. Because the column collation SQL_Latin1_General_CP1_CI_AS is case-insensitive, an upper-case E matches, which differs from the case-sensitive .NET IndexOf; the translation follows the EF result, since that is what the source query returns.",
    "FindAfternoonOrders: TimeOfDay > new TimeSpan(12, 0, 0) becomes CAST(PlacedAt AS TIME) > CAST('12:00:00' AS TIME), which keeps milliseconds as DATETIME2(3) does.",
    "FindProductsBySku: the string parameter sku is compared with the VARCHAR(32) column Sku. The comparison follows SQL Server's data-type precedence and CI_AS collation, the same as the EF translation.",
    "Each file keeps the usings the source needs (System, System.Collections.Generic, System.Data, System.Linq, Dapper). The duplicate System, System.Collections.Generic and System.Linq usings repeat the implicit usings and are harmless.",
    "Projection results are returned as List<dynamic>, and their column names are the aliases written in the SQL (CompanyId, OrderId, Allocations, ProductId, LargeLines, AllocationId, AllocatedQuantity, FirstE, Goods, ShipperId where applicable).",
    "Dapper's default type map matches column names to properties case-insensitively, and all SQL column aliases match the property names of the entity classes."
  ]
}
```