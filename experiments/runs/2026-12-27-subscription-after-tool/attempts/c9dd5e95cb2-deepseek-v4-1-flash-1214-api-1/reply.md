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
        return connection.Query<dynamic>(
            """
            SELECT
                o.CompanyId AS CompanyId,
                o.OrderId AS OrderId,
                (
                    SELECT COUNT(*)
                    FROM {{schema}}.ShopOrderLineAllocations AS a
                    WHERE a.CompanyId = o.CompanyId
                      AND a.OrderId = o.OrderId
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
            SELECT *
            FROM {{schema}}.ShopDepartments AS d
            WHERE ISNULL(d.ParentDepartmentId, 0) <= 1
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
            SELECT TOP (1) *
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
        return connection.Query<dynamic>(
            """
            SELECT CAST(
                CASE WHEN EXISTS (
                    SELECT 1
                    FROM {{schema}}.ShopOrders AS o
                    WHERE o.CustomerId = @customerId
                      AND o.IsCancelled = 1
                ) THEN 1 ELSE 0 END AS bit) AS HasCancelled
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
        return connection.Query<dynamic>(
            """
            SELECT
                ol.ProductId AS ProductId,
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
        return connection.Query<dynamic>(
            """
            SELECT
                o.CompanyId AS CompanyId,
                o.OrderId AS OrderId,
                a.AllocationId AS AllocationId,
                a.AllocatedQuantity AS AllocatedQuantity
            FROM {{schema}}.ShopOrders AS o
            LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                ON o.CompanyId = a.CompanyId
               AND o.OrderId = a.OrderId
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
        return connection.Query<dynamic>(
            """
            SELECT
                p.ProductId AS ProductId,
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
            SELECT *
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
  "model": "OpenAI ChatGPT (exact version not exposed to the assistant)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No concrete schema name was supplied; the literal placeholder {{schema}} is retained as required.",
    "The auxiliary SqlQuery.sql artifacts present in the supplied translation were not reproduced because the required answer form admits only CSharpEntity and CSharpQuery files.",
    "FindAllocationCounts uses a correlated COUNT(*) subquery over CompanyId and OrderId, returning zero when no allocations exist.",
    "FindDepartmentsNearTop treats Nullable<int>.GetValueOrDefault() as zero for NULL, so ISNULL(ParentDepartmentId, 0) <= 1 reproduces the source predicate.",
    "FindLastCancelledOrder reverses both ordering keys and uses TOP (1). The input supplies no tie-breaker for equal IsCancelled and PlacedAt values, so the source's nondeterministic tie behavior is retained.",
    "HasCancelledOrders always returns one row whose bit column is named HasCancelled, as required for the single-value query result.",
    "FindLargeLineCounts counts qualifying rows per ProductId with COUNT(CASE WHEN Quantity > 5 THEN 1 END), yielding zero for groups with no qualifying rows.",
    "FindOrderAllocations uses a LEFT JOIN on the composite CompanyId and OrderId keys so unmatched orders are retained with NULL allocation columns.",
    "FindNameMarkers translates string.IndexOf(\"e\") using CHARINDEX(N'e', ProductName) - 1, matching EF Core's SQL Server translation under the database collation.",
    "FindAfternoonOrders translates DateTime.TimeOfDay with CAST(PlacedAt AS time) and retains the strict comparison against 12:00:00.",
    "Queries whose source has no ordering were given no ORDER BY."
  ]
}
```