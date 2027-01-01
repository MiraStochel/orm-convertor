FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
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
              FROM [{{schema}}].[ShopOrders] AS o
             ORDER BY o.CompanyId, o.OrderId;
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
             WHERE ISNULL(d.ParentDepartmentId, 0) <= 1
             ORDER BY d.DepartmentId;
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
                        THEN 1 ELSE 0 END AS bit) AS HasCancelled;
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
             GROUP BY ol.ProductId
             ORDER BY ol.ProductId;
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
               AND a.OrderId = o.OrderId
             ORDER BY o.CompanyId, o.OrderId, a.AllocationId;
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
                   CHARINDEX('e', p.ProductName) - 1 AS FirstE
              FROM [{{schema}}].[ShopProducts] AS p
             ORDER BY p.ProductId;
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
             WHERE CAST(o.PlacedAt AS time(7)) > CAST('12:00:00' AS time(7))
             ORDER BY o.CompanyId, o.OrderId;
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
             WHERE p.Sku = @sku
             ORDER BY p.ProductId;
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are kept in one file, Shop.cs, as in the input. Table attributes are kept with schema {{schema}}; the EF-only PrimaryKey and Key attributes are dropped because Dapper does not use them.",
    "Each query class is named <QueryName>Query, because C# does not allow a member with the same name as its enclosing type.",
    "A query that ends in a single value returns List<dynamic> with one column named after the variable, as the rules require. HasCancelled is a bit, so it reads back as bool, like EF Any.",
    "Where EF emits no ORDER BY, an ORDER BY on the primary key (or on the key plus AllocationId) is added so that the row order is deterministic; the set of rows is unchanged.",
    "FindLastCancelledOrder: EF's LastOrDefault reverses the ordering and takes the first row, so the translation uses ORDER BY IsCancelled DESC, PlacedAt DESC with TOP (1). Rows tied on both keys have no defined order in EF or in SQL Server.",
    "GetValueOrDefault() on a nullable int yields 0 for NULL, so ISNULL(ParentDepartmentId, 0) <= 1 keeps the NULL rows as EF does.",
    "string.IndexOf(\"e\") is translated as CHARINDEX('e', column) - 1, which is EF's server-side translation; the column collation SQL_Latin1_General_CP1_CI_AS makes the match case-insensitive, as it is in EF.",
    "DateTime.TimeOfDay is translated as CAST(PlacedAt AS time(7)), and the constant 12:00:00 is compared as time(7); milliseconds count.",
    "Count with a predicate inside a group is translated as COUNT(CASE WHEN ... THEN 1 END), which gives int and 0-free counts for every group that exists.",
    "The left join of FindOrderAllocations returns NULL for AllocationId and AllocatedQuantity when an order has no allocations; Dapper's dynamic rows return null for SQL NULL.",
    "String parameters go to SQL Server as nvarchar, Dapper's default, and EF also sends nvarchar; equality on the VARCHAR(32) Sku column gives the same rows in both.",
    "SQL is written as C# 14 raw string literals; the placeholder {{schema}} appears literally in every table reference and is replaced before compilation.",
    "No transaction, connection handling or type mapping is added; the methods use the connection they are given."
  ]
}
```