FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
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
                      FROM {{schema}}.ShopOrderLineAllocations AS a
                     WHERE a.CompanyId = o.CompanyId
                       AND a.OrderId = o.OrderId) AS Allocations
              FROM {{schema}}.ShopOrders AS o;
            """;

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
        const string sql = """
            SELECT d.DepartmentId,
                   d.ParentDepartmentId,
                   d.Name
              FROM {{schema}}.ShopDepartments AS d
             WHERE ISNULL(d.ParentDepartmentId, 0) <= 1;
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
              FROM {{schema}}.ShopOrders AS o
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
            SELECT CAST(CASE WHEN EXISTS (
                           SELECT 1
                             FROM {{schema}}.ShopOrders AS o
                            WHERE o.CustomerId = @customerId
                              AND o.IsCancelled = 1)
                         THEN 1 ELSE 0 END AS bit) AS HasCancelled;
            """;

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
        const string sql = """
            SELECT ol.ProductId,
                   COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END) AS LargeLines
              FROM {{schema}}.ShopOrderLines AS ol
             GROUP BY ol.ProductId;
            """;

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
        const string sql = """
            SELECT o.CompanyId,
                   o.OrderId,
                   a.AllocationId,
                   a.AllocatedQuantity
              FROM {{schema}}.ShopOrders AS o
              LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                ON a.CompanyId = o.CompanyId
               AND a.OrderId = o.OrderId;
            """;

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
        const string sql = """
            SELECT p.ProductId,
                   CHARINDEX(N'e', p.ProductName) - 1 AS FirstE
              FROM {{schema}}.ShopProducts AS p;
            """;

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
        const string sql = """
            SELECT o.CompanyId,
                   o.OrderId,
                   o.CustomerId,
                   o.PlacedAt,
                   o.IsCancelled
              FROM {{schema}}.ShopOrders AS o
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
            SELECT p.ProductId,
                   p.ProductName,
                   p.Sku,
                   p.UnitPrice,
                   p.IsDiscontinued
              FROM {{schema}}.ShopProducts AS p
             WHERE p.Sku = @sku;
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each query file holds a static class named <MethodName>Query, because a C# member cannot have the same name as its enclosing type.",
    "All entity classes are in one file, Shop.cs, in namespace Shop. The [Table] attributes keep the {{schema}} placeholder. The EF-only [PrimaryKey] attributes are dropped, since Dapper does not need them; composite keys are not declared anywhere.",
    "Non-nullable reference properties use '= null!' to avoid nullable warnings. Nullability follows the input: string? for Notes, int? for ParentDepartmentId.",
    "Column names equal property names, and column types match the CLR types (int, bit, datetime2, decimal, nvarchar/varchar). Dapper's default mapping is used.",
    "Non-nullable string and bool properties correspond to NOT NULL columns, so plain equality is used for Sku and no null-semantics branch is added.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a null ParentDepartmentId yields 0, so the translation uses ISNULL(ParentDepartmentId, 0) <= 1 and keeps rows with a NULL parent.",
    "FindLastCancelledOrder: LastOrDefault over an OrderBy reverses the ordering, so the translation uses ORDER BY IsCancelled DESC, PlacedAt DESC with TOP (1). No extra tie-breaking key is added, as in EF; ties are resolved by SQL Server.",
    "HasCancelledOrders: the scalar is returned as a bit column named HasCancelled, so the row value is a bool. It is returned as List<dynamic> because it is a one-column row whose name is HasCancelled. customerId is an int parameter.",
    "FindLargeLineCounts: COUNT(CASE WHEN ... THEN 1 END) returns 0 for groups without large lines, matching a conditional Count.",
    "FindOrderAllocations: the join is a LEFT JOIN on CompanyId and OrderId. Unmatched allocation columns are NULL, which Dapper's dynamic rows expose as null.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, as EF Core does. Under the database collation SQL_Latin1_General_CP1_CI_AS this is case-insensitive, unlike the invariant-culture IndexOf in .NET. The translation follows the database result. A NULL ProductName gives NULL.",
    "FindAfternoonOrders: TimeOfDay is translated as CAST(PlacedAt AS time), compared with CAST('12:00:00' AS time) using strict greater-than.",
    "FindProductsBySku: sku is a string parameter, compared with plain equality under the CI_AS collation, as in EF.",
    "The source queries have no ORDER BY, so the translations have none either. Row order is unspecified, and the caller is assumed to compare rows as a multiset.",
    "Query results are returned as entity lists (List<ShopX>) for entity results and as List<dynamic> for projections and scalars. Dapper is called with its defaults, without type handlers or column mapping changes."
  ]
}
```