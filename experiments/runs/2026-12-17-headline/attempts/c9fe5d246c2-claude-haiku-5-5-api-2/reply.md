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
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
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
    public string Name { get; set; } = null!;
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
            SELECT o.CompanyId, o.OrderId,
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNearTopQuery
{
    public static List<ShopDepartment> FindDepartmentsNearTop(IDbConnection connection)
    {
        const string sql = """
            SELECT DepartmentId, ParentDepartmentId, Name
            FROM {{schema}}.ShopDepartments
            WHERE COALESCE(ParentDepartmentId, 0) <= 1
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
            SELECT TOP (1) CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM {{schema}}.ShopOrders
            ORDER BY IsCancelled DESC, PlacedAt DESC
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
                    FROM {{schema}}.ShopOrders o
                    WHERE o.CustomerId = @customerId AND o.IsCancelled = 1)
                THEN 1 ELSE 0 END AS bit) AS HasCancelled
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
            FROM {{schema}}.ShopOrderLines ol
            GROUP BY ol.ProductId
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
            SELECT o.CompanyId, o.OrderId, a.AllocationId, a.AllocatedQuantity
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindNameMarkersQuery
{
    public static List<dynamic> FindNameMarkers(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId, CHARINDEX('e', p.ProductName) - 1 AS FirstE
            FROM {{schema}}.ShopProducts p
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
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM {{schema}}.ShopOrders
            WHERE CAST(PlacedAt AS time) > '12:00:00'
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
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            WHERE Sku = @sku
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not certain to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is in its own file named after the class. The [Table] attributes with {{schema}} are kept and [Key] is kept where the input has it. The EF-only [PrimaryKey] attribute is omitted because Dapper does not use it.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; their types are unchanged.",
    "Query classes are named <QueryName>Query because a C# member cannot share the name of its enclosing type; the public static method carries the file's name.",
    "Queries with a projection or a single value return List<dynamic> (Query<dynamic>); the single-value query returns one row with column HasCancelled, cast to bit so that it arrives as bool.",
    "FindAllocationCounts: the EF correlated Count is a scalar subquery, so orders without allocations get 0.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a null int? yields 0, so rows with NULL ParentDepartmentId are included; translated as COALESCE(ParentDepartmentId, 0) <= 1.",
    "FindLastCancelledOrder: EF's LastOrDefault reverses the ordering, so the SQL orders IsCancelled DESC, PlacedAt DESC and takes TOP (1). No primary-key tie-breaker was added, so rows tied on both keys may differ from EF's arbitrary choice.",
    "FindLargeLineCounts: COUNT(CASE WHEN ... THEN 1 END) gives 0-counts as int; groups exist only for products that appear in ShopOrderLines.",
    "FindOrderAllocations: the 'into ... DefaultIfEmpty' join is a LEFT JOIN on CompanyId and OrderId; unmatched orders produce NULL AllocationId and AllocatedQuantity.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX('e', ProductName) - 1, which EF Core uses for SQL Server. CHARINDEX follows the column collation (usually case-insensitive), so the SQL matches EF's rows, not .NET's case-sensitive IndexOf. The literal is kept in the SQL rather than passed as a parameter.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated as CAST(PlacedAt AS time), and the comparison is strictly greater than 12:00:00.",
    "FindProductsBySku: Sku = @sku uses the database collation for equality, as EF does. Null sku is not handled specially.",
    "Queries without parameters are called without a parameter object; those with parameters pass an anonymous object whose property names match the SQL parameter names.",
    "The method parameters are named after the source's free variables: customerId (int) and sku (string).",
    "Raw string literals (C# 11+) hold the SQL, and the {{schema}} placeholder is written in every SQL text.",
    "System.Linq and System.Collections.Generic come from the caller's implicit usings, so the files do not repeat them."
  ]
}
```