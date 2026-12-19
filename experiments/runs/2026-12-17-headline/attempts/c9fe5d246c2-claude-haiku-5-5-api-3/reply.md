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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    [Key, Column(Order = 3)]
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
                    FROM {{schema}}.ShopOrderLineAllocations a
                    WHERE a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId) AS Allocations
            FROM {{schema}}.ShopOrders o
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
            SELECT d.DepartmentId,
                   d.ParentDepartmentId,
                   d.Name
            FROM {{schema}}.ShopDepartments d
            WHERE ISNULL(d.ParentDepartmentId, 0) <= 1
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
            SELECT TOP (1) o.CompanyId,
                           o.OrderId,
                           o.CustomerId,
                           o.PlacedAt,
                           o.IsCancelled
            FROM {{schema}}.ShopOrders o
            ORDER BY o.IsCancelled DESC, o.PlacedAt DESC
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
            SELECT CAST(CASE WHEN EXISTS (
                           SELECT 1
                           FROM {{schema}}.ShopOrders o
                           WHERE o.CustomerId = @customerId AND o.IsCancelled = 1
                       ) THEN 1 ELSE 0 END AS bit) AS HasCancelled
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
            FROM {{schema}}.ShopOrderLines ol
            GROUP BY ol.ProductId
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
            SELECT o.CompanyId,
                   o.OrderId,
                   a.AllocationId,
                   a.AllocatedQuantity
            FROM {{schema}}.ShopOrders o
            LEFT JOIN {{schema}}.ShopOrderLineAllocations a
                   ON a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId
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
            SELECT p.ProductId,
                   CHARINDEX(N'e', p.ProductName) - 1 AS FirstE
            FROM {{schema}}.ShopProducts p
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
            SELECT o.CompanyId,
                   o.OrderId,
                   o.CustomerId,
                   o.PlacedAt,
                   o.IsCancelled
            FROM {{schema}}.ShopOrders o
            WHERE CAST(o.PlacedAt AS time) > CAST('12:00:00' AS time)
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
            SELECT p.ProductId,
                   p.ProductName,
                   p.Sku,
                   p.UnitPrice,
                   p.IsDiscontinued
            FROM {{schema}}.ShopProducts p
            WHERE p.Sku = @sku
            """;
        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input class became its own entity file (ShopCustomer.cs, ShopOrder.cs, etc.) in namespace Shop; the [Table] attributes keep the table names with Schema = \"{{schema}}\".",
    "The EF-only [PrimaryKey] attribute was dropped because the build references no EF Core; composite keys are expressed with [Key] and [Column(Order = n)] from System.ComponentModel.DataAnnotations(.Schema).",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this has no effect on mapped data.",
    "Each query class is named <QueryName>Query, because a class cannot share the name of its method; the public static method carries the query name.",
    "Queries with no ordering in the source have no ORDER BY, matching EF Core, so row order follows SQL Server's default.",
    "FindAllocationCounts: the let-subquery becomes a correlated COUNT(*) scalar subquery; the result columns are CompanyId, OrderId and Allocations.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a nullable int is translated as ISNULL(ParentDepartmentId, 0), so rows with a NULL parent are included.",
    "FindLastCancelledOrder: LastOrDefault over OrderBy/ThenBy is translated as TOP (1) with the orderings reversed (IsCancelled DESC, PlacedAt DESC) and no further tie-breaker, as EF Core does; ties are therefore unspecified in both versions.",
    "HasCancelledOrders: the single-value Any() result is returned as one row with a bit column HasCancelled, so Dapper yields a bool; it is returned as List<dynamic>.",
    "FindLargeLineCounts: the grouping is by ProductId over ShopOrderLines, and LargeLines is COUNT(CASE WHEN Quantity > 5 THEN 1 END), which gives 0 for groups without large lines.",
    "FindOrderAllocations: the DefaultIfEmpty group join is a LEFT JOIN on CompanyId and OrderId; AllocationId and AllocatedQuantity are NULL for orders without allocations.",
    "FindNameMarkers: IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, as EF Core does, so the comparison follows the database collation rather than the C# culture comparison.",
    "FindAfternoonOrders: TimeOfDay > 12:00:00 is translated as CAST(PlacedAt AS time) > CAST('12:00:00' AS time), a strict comparison.",
    "FindProductsBySku: the C# == on strings is translated as a SQL equality, which follows the database collation as EF Core does.",
    "Dapper maps the DB NULLs of projected columns to null in dynamic rows; the rows are compared with the EF results under the same convention.",
    "The method parameters are named after the source variables (customerId, sku) and passed to Dapper through anonymous objects with the same property names."
  ]
}
```