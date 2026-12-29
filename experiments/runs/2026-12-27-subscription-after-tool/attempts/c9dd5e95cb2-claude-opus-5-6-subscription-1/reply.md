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
        SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, (
            SELECT COUNT(*)
            FROM {{schema}}.ShopOrderLineAllocations AS a
            WHERE a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId
        ) AS Allocations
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
        SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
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
        SELECT TOP(1) o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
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
                WHERE o.CustomerId = @customerId AND o.IsCancelled = CAST(1 AS bit)
            ) THEN CAST(1 AS bit)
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
        SELECT ol.ProductId AS ProductId, COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END) AS LargeLines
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
        SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, a.AllocationId AS AllocationId, a.AllocatedQuantity AS AllocatedQuantity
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
        SELECT p.ProductId AS ProductId, CAST(CHARINDEX(N'e', p.ProductName) AS int) - 1 AS FirstE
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
        SELECT o.CompanyId, o.OrderId, o.CustomerId, o.PlacedAt, o.IsCancelled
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): instructions, working directory, platform, shell and current date; not used for the translation",
    "Context attached by Claude Code: the user's email address; not used for the translation"
  ],
  "assumptions": [
    "The files SqlQuery.sql, SqlQuery2.sql and SqlQuery3.sql of the program's translation are left out: their role SqlQuery is not one the answer may contain, and their SQL only repeats the text inside the query methods.",
    "The entity classes and FindProductsBySku are kept as the program wrote them. The entity classes rely on the implicit using System that the caller supplies, and their non-nullable string properties give compiler warnings, not errors.",
    "Table names, schema and keys are not recorded in the entity classes, because plain Dapper has no mapping for them; the table and schema stand in the SQL texts.",
    "FindLargeLineCounts: the program had dropped the member LargeLines; it is added as a conditional COUNT, which returns 0 for a product without a line of Quantity over 5.",
    "FindNameMarkers: the program had dropped the member FirstE; it is added as CHARINDEX - 1, as EF Core translates IndexOf. The search therefore follows the case-insensitive collation of the database, not the ordinal comparison of .NET, and gives -1 where there is no match.",
    "FindDepartmentsNearTop: GetValueOrDefault() is translated as COALESCE(ParentDepartmentId, 0), so departments without a parent are returned.",
    "FindLastCancelledOrder: LastOrDefault() is translated as TOP(1) with both ordering keys reversed. The input gives no tie-breaker, so among orders with equal IsCancelled and PlacedAt the row is undetermined, as it is in the source query. An empty table gives an empty list.",
    "HasCancelledOrders: the input does not declare customerId; it is an int as the task states. The query returns one row with the bit column HasCancelled.",
    "FindProductsBySku: the input does not declare sku; it is a string as the task states.",
    "FindAfternoonOrders: the time of day is compared as the SQL type time, strictly later than 12:00:00.",
    "No ordering is added where the source query has none; the order of those rows is undetermined.",
    "The code was neither compiled nor run while this answer was written."
  ]
}
```