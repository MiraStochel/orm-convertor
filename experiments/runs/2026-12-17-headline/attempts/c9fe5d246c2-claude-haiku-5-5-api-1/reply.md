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
                    FROM {{schema}}.ShopOrderLineAllocations AS a
                    WHERE a.CompanyId = o.CompanyId
                      AND a.OrderId = o.OrderId) AS Allocations
            FROM {{schema}}.ShopOrders AS o
            """;
        return connection.Query(sql).ToList();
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
            FROM {{schema}}.ShopDepartments AS d
            WHERE COALESCE(d.ParentDepartmentId, 0) <= 1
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
            FROM {{schema}}.ShopOrders AS o
            ORDER BY o.IsCancelled DESC,
                     o.PlacedAt DESC,
                     o.CompanyId DESC,
                     o.OrderId DESC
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
                            FROM {{schema}}.ShopOrders AS o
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
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            """;
        return connection.Query(sql).ToList();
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
            FROM {{schema}}.ShopOrders AS o
            LEFT JOIN {{schema}}.ShopOrderLineAllocations AS a
                   ON a.CompanyId = o.CompanyId
                  AND a.OrderId = o.OrderId
            """;
        return connection.Query(sql).ToList();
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
            FROM {{schema}}.ShopProducts AS p
            """;
        return connection.Query(sql).ToList();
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
            FROM {{schema}}.ShopOrders AS o
            WHERE CAST(o.PlacedAt AS time(7)) > CAST('12:00:00' AS time(7))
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
            FROM {{schema}}.ShopProducts AS p
            WHERE p.Sku = @sku
            """;
        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity property names equal the column names of their tables; Dapper maps columns to properties by name, case-insensitively.",
    "Entity classes keep the [Table] attribute with the {{schema}} placeholder and the [Key] attribute from System.ComponentModel.DataAnnotations, which are in the base class library. The EF Core-only [PrimaryKey] attribute is dropped because it is not available without EF Core; composite keys therefore have no attribute, which Dapper does not need.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the database columns are assumed NOT NULL for those properties.",
    "The single-value query HasCancelledOrders returns List<dynamic> with one row whose column HasCancelled is a bit cast, so Dapper yields a bool; the source's Any returns bool.",
    "Projections return List<dynamic>; their column names are the member names of the source projections (CompanyId, OrderId, Allocations, ProductId, LargeLines, AllocationId, AllocatedQuantity, FirstE, and the ShopProducts columns for queries that return entities).",
    "FindLastCancelledOrder: EF Core's LastOrDefault on the ordered query is translated as the reversed ordering with TOP (1), i.e. IsCancelled DESC, PlacedAt DESC. Ties in the source are undefined, so CompanyId DESC and OrderId DESC were added as a deterministic tie-break; it returns a list of at most one ShopOrder.",
    "FindDepartmentsNearTop: GetValueOrDefault() on int? maps to COALESCE(ParentDepartmentId, 0), so NULL parents are included.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, as EF Core does on SQL Server; the case sensitivity therefore follows the database collation, as in the source. ProductName is assumed NOT NULL.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated as CAST(PlacedAt AS time(7)), and the TimeSpan 12:00:00 as the literal CAST('12:00:00' AS time(7)) so that no TimeSpan parameter has to be passed through the driver.",
    "FindProductsBySku: sku is assumed non-null (a non-nullable string in the source), so the comparison is a plain equality that follows the database collation.",
    "The source queries have no ORDER BY except FindLastCancelledOrder, so none is added to the others; row order is therefore undefined, as in the source.",
    "The query methods take their free variables as parameters with the names of the source (customerId as int, sku as string) and bind them through anonymous objects with the same names.",
    "Each query class is named <QueryName>Query because a class may not carry the same name as its method.",
    "Queries run on the connection as given, without an explicit transaction, and open or close nothing.",
    "The {{schema}} placeholder is used literally in every table reference of the SQL texts and the table attributes, as instructed."
  ]
}
```