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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAllocationCounts
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = @"
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId   AS OrderId,
                   (SELECT COUNT(*)
                    FROM {{schema}}.ShopOrderLineAllocations AS a
                    WHERE a.CompanyId = o.CompanyId
                      AND a.OrderId   = o.OrderId) AS Allocations
            FROM {{schema}}.ShopOrders AS o";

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

public static class FindDepartmentsNearTop
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = @"
            SELECT *
            FROM {{schema}}.ShopDepartments AS d
            WHERE COALESCE(d.ParentDepartmentId, 0) <= 1";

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

public static class FindLastCancelledOrder
{
    public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
    {
        const string sql = @"
            SELECT *
            FROM {{schema}}.ShopOrders AS o
            ORDER BY o.IsCancelled, o.PlacedAt";

        var rows = connection.Query<ShopOrder>(sql).ToList();

        return rows.Count == 0
            ? new List<ShopOrder>()
            : new List<ShopOrder> { rows[rows.Count - 1] };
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

public static class HasCancelledOrders
{
    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
    {
        const string sql = @"
            SELECT CAST(CASE WHEN EXISTS (
                        SELECT 1
                        FROM {{schema}}.ShopOrders AS o
                        WHERE o.CustomerId = @customerId
                          AND o.IsCancelled = 1)
                    THEN CAST(1 AS BIT)
                    ELSE CAST(0 AS BIT)
                END AS BIT) AS HasCancelled";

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

public static class FindLargeLineCounts
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
    {
        const string sql = @"
            SELECT ol.ProductId AS ProductId,
                   SUM(CASE WHEN ol.Quantity > 5 THEN 1 ELSE 0 END) AS LargeLines
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId";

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

public static class FindOrderAllocations
{
    public static List<dynamic> FindOrderAllocations(IDbConnection connection)
    {
        const string sql = @"
            SELECT o.CompanyId       AS CompanyId,
                   o.OrderId         AS OrderId,
                   a.AllocationId    AS AllocationId,
                   a.AllocatedQuantity AS AllocatedQuantity
            FROM {{schema}}.ShopOrders AS o
            LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                ON a.CompanyId = o.CompanyId
               AND a.OrderId   = o.OrderId";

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

public static class FindNameMarkers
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindAfternoonOrders
{
    public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
    {
        const string sql = @"
            SELECT *
            FROM {{schema}}.ShopOrders AS o
            WHERE CAST(o.PlacedAt AS TIME(3)) > CAST('12:00:00' AS TIME(3))";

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

public static class FindProductsBySku
{
    public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
    {
        const string sql = @"
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            WHERE p.Sku = @sku";

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen (Alibaba's Qwen model family; no exact version number was disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain POCOs; table names, schemas and keys of the input are dropped, but every property name and type is kept, so Dapper maps columns by name (MatchNamesWithUnderscores is false and the column names equal the property names).",
    "Queries returning entities use SELECT * plus Dapper name-based mapping into the entity class; queries returning anonymous projections use connection.Query(sql) and return List<dynamic>.",
    "FindDepartmentsNearTop: Nullable<int>.GetValueOrDefault() <= 1 is translated as COALESCE(ParentDepartmentId, 0) <= 1, which keeps NULL parents (treated as 0) in the result, as the source does. ISNULL would be equivalent.",
    "FindLastCancelledOrder: OrderBy(...).ThenBy(...).LastOrDefault() is translated as the same ordered query with the last row taken in C#, so the method returns a list of at most one row (empty when the table has no rows). Ties in (IsCancelled, PlacedAt) are ordered arbitrarily by SQL Server, exactly as in the source.",
    "HasCancelledOrders: Any(...) is translated as an EXISTS test; the result is CAST to BIT so that Dapper yields a Boolean like the source's bool, in a single column named HasCancelled (upper-case first letter of hasCancelled).",
    "FindLargeLineCounts: GroupBy with a filtered Count is translated as SUM(CASE WHEN Quantity > 5 THEN 1 ELSE 0 END) grouped by ProductId; groups without a matching line yield 0, as in the source.",
    "FindOrderAllocations: the group join followed by DefaultIfEmpty() is translated as a LEFT JOIN, so an order without allocations appears once with NULL AllocationId and NULL AllocatedQuantity, matching the (int?) casts of the projection.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, i.e. 0-based like .NET (and -1 when absent). The literal is N'...' because ProductName is NVARCHAR. Under the CI collation CHARINDEX matches 'e' and 'E' alike, which is what an EF Core CHARINDEX-based translation of IndexOf would do; I assumed EF Core translates IndexOf rather than throwing.",
    "FindAfternoonOrders: PlacedAt.TimeOfDay > new TimeSpan(12,0,0) is translated as CAST(PlacedAt AS TIME(3)) > CAST('12:00:00' AS TIME(3)); PlacedAt is DATETIME2(3), so the cast loses no precision and keeps the strict '>' semantics (12:00:00.000 exactly is excluded).",
    "Free variables became method parameters: FindProductsBySku takes string sku, HasCancelledOrders takes int customerId; all other methods take only the connection. Parameter names are passed as the source spells them.",
    "Queries without ORDER BY have no defined row order in either the source or the translation; the caller's row comparison is assumed to be order-insensitive or to compare against the same unordered set.",
    "The class of each query file is named after the file (FindAllocationCounts.query.cs -> class FindAllocationCounts with method FindAllocationCounts), matching the source method names and the file-to-method rule.",
    "No database objects are created or altered; {{schema}} is written into every table reference and is substituted before compilation."
  ]
}
```