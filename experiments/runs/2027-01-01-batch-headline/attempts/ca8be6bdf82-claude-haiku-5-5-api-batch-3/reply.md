FILE: ShopCustomer.cs | CSharpEntity
```csharp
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
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindAllocationCountsQuery
{
    public static List<dynamic> FindAllocationCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT o.CompanyId,
                   o.OrderId,
                   (SELECT COUNT(*)
                      FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                     WHERE a.CompanyId = o.CompanyId
                       AND a.OrderId = o.OrderId) AS Allocations
              FROM [{{schema}}].[ShopOrders] AS o;
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsNearTop.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId,
                   d.ParentDepartmentId,
                   d.Name
              FROM [{{schema}}].[ShopDepartments] AS d
             WHERE ISNULL(d.ParentDepartmentId, 0) <= 1;
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

FILE: FindLastCancelledOrder.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
              FROM [{{schema}}].[ShopOrders] AS o
             ORDER BY o.IsCancelled DESC, o.PlacedAt DESC;
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: HasCancelledOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class HasCancelledOrdersQuery
{
    public static List<dynamic> HasCancelledOrders(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT CAST(CASE WHEN EXISTS (
                            SELECT 1
                              FROM [{{schema}}].[ShopOrders] AS o
                             WHERE o.CustomerId = @customerId
                               AND o.IsCancelled = 1)
                        THEN 1 ELSE 0 END AS BIT) AS HasCancelled;
            """;

        return connection.Query<dynamic>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindLargeLineCounts.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindLargeLineCountsQuery
{
    public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.ProductId,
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
using Dapper;
using System.Data;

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
              FROM [{{schema}}].[ShopOrders] AS o
              LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                ON a.CompanyId = o.CompanyId
               AND a.OrderId = o.OrderId;
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindNameMarkers.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId,
                   CHARINDEX(N'e', p.ProductName) - 1 AS FirstE
              FROM [{{schema}}].[ShopProducts] AS p;
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindAfternoonOrders.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
              FROM [{{schema}}].[ShopOrders] AS o
             WHERE CAST(o.PlacedAt AS TIME(7)) > CAST('12:00:00' AS TIME(7));
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

FILE: FindProductsBySku.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is in its own file. The EF-only PrimaryKey attributes are dropped because Microsoft.EntityFrameworkCore is not referenced; Table and Key attributes are kept with the schema placeholder.",
    "Entity properties for NOT NULL string columns are initialised to string.Empty to avoid nullable warnings; mapping is unaffected.",
    "Each query class is named <MethodName>Query because a member cannot share the name of its enclosing type; the method name equals the query file name without extension as required.",
    "Queries that end in a projection or a single value return List<dynamic>; the single value query FindNameMarkers-style scalar HasCancelledOrders returns one row with column HasCancelled, typed BIT and therefore read as bool.",
    "HasCancelledOrders: Any() is translated to CAST(CASE WHEN EXISTS(...) THEN 1 ELSE 0 END AS BIT) so the value is a bool, not an int.",
    "FindLastCancelledOrder: LastOrDefault() over OrderBy/ThenBy is translated as the reversed ordering (IsCancelled DESC, PlacedAt DESC) with TOP (1), as EF does. No tie-breaker is added, so rows tied on both keys are picked arbitrarily, as in EF. The result is a list of at most one row.",
    "Queries without an explicit ordering (FindAllocationCounts, FindDepartmentsNearTop, FindLargeLineCounts, FindOrderAllocations, FindNameMarkers, FindAfternoonOrders, FindProductsBySku) carry no ORDER BY, as in the source; row order is not guaranteed by SQL Server.",
    "FindDepartmentsNearTop: GetValueOrDefault() on int? is translated to ISNULL(ParentDepartmentId, 0), so NULL parents are included.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated to CHARINDEX(N'e', ProductName) - 1, the way EF Core translates it for SQL Server; the comparison follows the database collation SQL_Latin1_General_CP1_CI_AS (case-insensitive), which matches the EF result rather than the .NET culture-sensitive C# result. Not found gives -1.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated to CAST(PlacedAt AS TIME(7)), compared with CAST('12:00:00' AS TIME(7)).",
    "FindProductsBySku: string equality is done by SQL Server (collation CI, trailing spaces ignored), as EF does; Dapper sends the string parameter as NVARCHAR with default settings.",
    "FindLargeLineCounts: groups exist for every ProductId present in ShopOrderLines; LargeLines counts rows with Quantity > 5 and is 0 for groups without such rows.",
    "FindOrderAllocations: the EF group join with DefaultIfEmpty is a LEFT JOIN on (CompanyId, OrderId); AllocationId and AllocatedQuantity are NULL for orders without allocations.",
    "Dapper maps columns to properties by name with default settings (case-insensitive, no underscore matching); no type handlers are registered.",
    "The {{schema}} placeholder is written unchanged in every table annotation and SQL text."
  ]
}
```