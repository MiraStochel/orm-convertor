FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string Sku { get; set; }

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }

}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; }

}
```

FILE: FindAllocationCountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllocationCountsQuery
{
public static List<dynamic> FindAllocationCounts(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT o.CompanyId AS CompanyId,
               o.OrderId AS OrderId,
               (SELECT COUNT(*)
                FROM {{schema}}.ShopOrderLineAllocations AS a
                WHERE a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId) AS Allocations
        FROM {{schema}}.ShopOrders AS o
        """).ToList();
}
}
```

FILE: FindDepartmentsNearTopQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
{
    return connection.Query<ShopDepartment>(
        """
        SELECT d.DepartmentId AS DepartmentId,
               d.ParentDepartmentId AS ParentDepartmentId,
               d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        WHERE COALESCE(d.ParentDepartmentId, 0) <= 1
        """).ToList();
}
}
```

FILE: FindLastCancelledOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLastCancelledOrderQuery
{
public static List<ShopOrder> FindLastCancelledOrder(IDbConnection connection)
{
    return connection.Query<ShopOrder>(
        """
        SELECT TOP(1) o.CompanyId AS CompanyId,
               o.OrderId AS OrderId,
               o.CustomerId AS CustomerId,
               o.PlacedAt AS PlacedAt,
               o.IsCancelled AS IsCancelled
        FROM {{schema}}.ShopOrders AS o
        ORDER BY o.IsCancelled DESC, o.PlacedAt DESC
        """).ToList();
}
}
```

FILE: HasCancelledOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class HasCancelledOrdersQuery
{
public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
{
    return connection.Query(
        """
        SELECT CASE
                   WHEN EXISTS (
                       SELECT 1
                       FROM {{schema}}.ShopOrders AS o
                       WHERE o.CustomerId = @customerId AND o.IsCancelled = CAST(1 AS bit))
                   THEN CAST(1 AS bit)
                   ELSE CAST(0 AS bit)
               END AS HasCancelled
        """, new { customerId }).ToList();
}
}
```

FILE: FindLargeLineCountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLargeLineCountsQuery
{
public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT ol.ProductId AS ProductId,
               COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END) AS LargeLines
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        """).ToList();
}
}
```

FILE: FindOrderAllocationsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderAllocationsQuery
{
public static List<dynamic> FindOrderAllocations(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT o.CompanyId AS CompanyId,
               o.OrderId AS OrderId,
               a.AllocationId AS AllocationId,
               a.AllocatedQuantity AS AllocatedQuantity
        FROM {{schema}}.ShopOrders AS o
        LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
            ON o.CompanyId = a.CompanyId AND o.OrderId = a.OrderId
        """).ToList();
}
}
```

FILE: FindNameMarkersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
public static List<dynamic> FindNameMarkers(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT p.ProductId AS ProductId,
               CHARINDEX(N'e', p.ProductName) - 1 AS FirstE
        FROM {{schema}}.ShopProducts AS p
        """).ToList();
}
}
```

FILE: FindAfternoonOrdersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAfternoonOrdersQuery
{
public static List<ShopOrder> FindAfternoonOrders(IDbConnection connection)
{
    return connection.Query<ShopOrder>(
        """
        SELECT o.CompanyId AS CompanyId,
               o.OrderId AS OrderId,
               o.CustomerId AS CustomerId,
               o.PlacedAt AS PlacedAt,
               o.IsCancelled AS IsCancelled
        FROM {{schema}}.ShopOrders AS o
        WHERE CAST(o.PlacedAt AS time) > CAST('12:00:00' AS time)
        """).ToList();
}
}
```

FILE: FindProductsBySkuQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsBySkuQuery
{
public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.Sku = @sku
        """, new { sku }).ToList();
}
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied a description of its environment (working directory, platform, shell, OS version, current date); it was ignored."
  ],
  "assumptions": [
    "Nothing in this answer was compiled or run; the queries are written from the known SQL Server translation of EF Core 10 and from the table definitions of the task.",
    "File and class naming follows the program's output, which the caller compiled and called: file FindXQuery.cs, static class FindXQuery, method FindX.",
    "The program's files SqlQuery.sql, SqlQuery2.sql and SqlQuery3.sql (role SqlQuery) are left out: the task allows only the roles CSharpEntity and CSharpQuery with the extension .cs, and each SQL text stands in its query file.",
    "The entity classes are unchanged. Dapper has no place for table name, schema, primary key or key strategy; table and schema are written in each SQL text as {{schema}}.<table>, the way the program's running queries write them.",
    "FindAllocationCounts (newly written): the let clause becomes a correlated scalar subquery SELECT COUNT(*) per order, as EF Core translates it; Allocations is an int and is 0 for an order without allocations.",
    "FindDepartmentsNearTop (newly written): EF Core translates Nullable<int>.GetValueOrDefault() to COALESCE(ParentDepartmentId, 0), so departments without a parent are returned as well.",
    "FindLastCancelledOrder (newly written): LastOrDefault() over OrderBy(IsCancelled).ThenBy(PlacedAt) becomes TOP(1) with both keys reversed, as EF Core translates it. If several orders share the top IsCancelled and PlacedAt values, the row is not determined in the source either; no tie-breaker was added so that the statement stays the one EF Core sends.",
    "HasCancelledOrders (newly written): returns List<dynamic> with one row and one bit column HasCancelled (read as bool), computed with CASE WHEN EXISTS; the parameter customerId is an int.",
    "FindLargeLineCounts (corrected): the program's query did not return the same rows because it dropped the column LargeLines. It is added as COUNT(CASE WHEN Quantity > 5 THEN 1 END), an int, 0 for a product with no such line. The 'null value is eliminated by an aggregate' warning this raises is an informational message, not an error.",
    "FindOrderAllocations (newly written): the GroupJoin with DefaultIfEmpty() is a LEFT JOIN on CompanyId and OrderId; AllocationId and AllocatedQuantity are NULL for an order without allocations.",
    "FindNameMarkers (corrected): the program's query did not return the same rows because it dropped the column FirstE. It is added as CHARINDEX(N'e', ProductName) - 1, an int, as EF Core translates IndexOf with a constant non-empty pattern. It is evaluated on the server under the case-insensitive collation, so an upper-case 'E' matches too, and -1 means no match.",
    "FindAfternoonOrders (newly written): DateTime.TimeOfDay is translated as CAST(PlacedAt AS time) and compared strictly greater than 12:00:00, so an order placed at exactly 12:00:00.000 is not returned.",
    "FindProductsBySku (left as the program wrote it): Dapper sends the string parameter as nvarchar, as EF Core does for the source model, which declares no column type for Sku; the comparison against the varchar(32) column is therefore the same in both.",
    "No ORDER BY was added to a query whose source has none; the order of rows in those lists is not determined on either side.",
    "The input holds everything each query needs: the only free variables are customerId (HasCancelledOrders) and sku (FindProductsBySku), and the task gives the type of both."
  ]
}
```