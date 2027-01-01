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
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column(Order = 3)]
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
                      FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                     WHERE a.CompanyId = o.CompanyId
                       AND a.OrderId = o.OrderId) AS Allocations
              FROM [{{schema}}].[ShopOrders] AS o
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
              FROM [{{schema}}].[ShopDepartments] AS d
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
              FROM [{{schema}}].[ShopOrders] AS o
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
                              FROM [{{schema}}].[ShopOrders] AS o
                             WHERE o.CustomerId = @customerId
                               AND o.IsCancelled = 1)
                        THEN 1 ELSE 0 END AS bit) AS HasCancelled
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
              FROM [{{schema}}].[ShopOrderLines] AS ol
             GROUP BY ol.ProductId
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
              FROM [{{schema}}].[ShopOrders] AS o
              LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                ON a.CompanyId = o.CompanyId
               AND a.OrderId = o.OrderId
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
                   CHARINDEX('e', p.ProductName) - 1 AS FirstE
              FROM [{{schema}}].[ShopProducts] AS p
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
              FROM [{{schema}}].[ShopOrders] AS o
             WHERE CAST(o.PlacedAt AS time(7)) > CAST('12:00:00' AS time(7))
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
              FROM [{{schema}}].[ShopProducts] AS p
             WHERE p.Sku = @sku
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not reported by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column names equal the property names of the entity classes, since the input has no Column mappings; column types are inferred (int, nvarchar, datetime2, bit, decimal) and Dapper maps them regardless of exact SQL type.",
    "Properties of non-nullable reference or value type correspond to NOT NULL columns; nullable properties (Notes, ParentDepartmentId, Notes of allocations) correspond to NULL-able columns. Non-nullable reference properties are initialised with null! so the file compiles warning-free; Dapper sets them from the row.",
    "Shop.cs is kept as one entity file. The [PrimaryKey] attribute is EF Core-only and is dropped, since referencing it would need the EF Core package; the key is kept as [Key] with [Column(Order)] on composite keys. The [Table] attributes keep the schema placeholder.",
    "Each query class is named <QueryName>Query so that it does not carry the same name as the method it holds (a member cannot share its enclosing type's name).",
    "FindNameMarkers: EF Core translates string.IndexOf(string) to CHARINDEX(pattern, column) - 1 and the column collation SQL_Latin1_General_CP1_CI_AS is case-insensitive, so the translation uses the column's collation as EF does on this database; this differs from the case-sensitive C# IndexOf. The translation follows the source's SQL behaviour, not the C# semantics.",
    "FindAfternoonOrders: TimeOfDay is translated as CAST(PlacedAt AS time(7)) compared with 12:00:00, which keeps fractional seconds and makes the comparison strictly greater, as in C#.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a nullable int yields 0 for NULL, so ISNULL(ParentDepartmentId, 0) <= 1 keeps rows with a NULL parent, as the source does.",
    "FindLastCancelledOrder: LastOrDefault on an ordered query reverses the ordering, so the SQL orders by IsCancelled DESC, PlacedAt DESC and takes TOP (1). Rows tied on both keys may be returned in any order, as in the source.",
    "HasCancelledOrders: the single value is returned as a one-row dynamic result with column HasCancelled, cast to bit so that it arrives as a boolean like the source's bool.",
    "FindLargeLineCounts: COUNT(CASE WHEN ... THEN 1 END) is used so a group with no matching lines yields 0, not NULL.",
    "FindOrderAllocations: the LEFT JOIN on CompanyId and OrderId reproduces DefaultIfEmpty; AllocationId and AllocatedQuantity are NULL for orders without allocations, and Dapper's dynamic rows give null for those.",
    "Queries without an ORDER BY in the source have none in the translation; the comparison is assumed to be independent of row order.",
    "Parameters are passed as anonymous-object members named after the C# parameters (customerId, sku), which Dapper matches to @customerId and @sku.",
    "The entity and query files are intended to be compiled with the implicit usings System, System.Collections.Generic and System.Linq, so they carry no using directive for them."
  ]
}
```