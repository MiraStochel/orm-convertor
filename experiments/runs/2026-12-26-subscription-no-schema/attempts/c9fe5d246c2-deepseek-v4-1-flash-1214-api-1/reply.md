FILE: Shop.cs | CSharpEntity
```csharp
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
        const string sql = """
            SELECT
                o.CompanyId,
                o.OrderId,
                (
                    SELECT COUNT(*)
                    FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                    WHERE a.CompanyId = o.CompanyId
                      AND a.OrderId = o.OrderId
                ) AS Allocations
            FROM [{{schema}}].[ShopOrders] AS o;
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT
                d.DepartmentId,
                d.ParentDepartmentId,
                d.Name
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE COALESCE(d.ParentDepartmentId, 0) <= 1;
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
            SELECT TOP (1)
                o.CompanyId,
                o.OrderId,
                o.CustomerId,
                o.PlacedAt,
                o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            ORDER BY o.IsCancelled DESC, o.PlacedAt DESC;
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
            SELECT CAST(
                CASE WHEN EXISTS (
                    SELECT 1
                    FROM [{{schema}}].[ShopOrders] AS o
                    WHERE o.CustomerId = @customerId
                      AND o.IsCancelled = 1
                ) THEN 1 ELSE 0 END
            AS bit) AS HasCancelled;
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
            SELECT
                ol.ProductId,
                COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END) AS LargeLines
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.ProductId;
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT
                o.CompanyId,
                o.OrderId,
                a.AllocationId,
                a.AllocatedQuantity
            FROM [{{schema}}].[ShopOrders] AS o
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                ON o.CompanyId = a.CompanyId
               AND o.OrderId = a.OrderId;
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT
                p.ProductId,
                CAST(CHARINDEX(N'e', p.ProductName) - 1 AS int) AS FirstE
            FROM [{{schema}}].[ShopProducts] AS p;
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT
                o.CompanyId,
                o.OrderId,
                o.CustomerId,
                o.PlacedAt,
                o.IsCancelled
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE CAST(o.PlacedAt AS time) > CAST('12:00:00' AS time);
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
            SELECT
                p.ProductId,
                p.ProductName,
                p.Sku,
                p.UnitPrice,
                p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.Sku = @sku;
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-5 (exact version not exposed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table and column names follow the input entity names and EF Core conventions; the plain entity classes do not retain EF annotations.",
    "The literal {{schema}} is used as the schema qualifier in every SQL table reference and is replaced by the caller before compilation.",
    "Unordered source queries remain unordered in SQL because no ordering is defined by the source.",
    "The scalar Any query returns a single dynamic row with a bit column aliased HasCancelled.",
    "LastOrDefault is translated by reversing both sort keys and selecting TOP (1).",
    "DateTime.TimeOfDay is translated with CAST(... AS time), and string.IndexOf is translated with CHARINDEX(...) - 1 cast to int to preserve the projected Int32 type."
  ]
}
```