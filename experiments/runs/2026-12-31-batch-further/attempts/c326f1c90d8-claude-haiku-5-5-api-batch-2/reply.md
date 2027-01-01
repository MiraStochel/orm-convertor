FILE: Shop.cs | CSharpEntity
```csharp
using System;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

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
        const string sql = @"
SELECT o.CompanyId,
       o.OrderId,
       (SELECT COUNT(*)
          FROM [{{schema}}].[ShopOrderLineAllocations] AS a
         WHERE a.CompanyId = o.CompanyId
           AND a.OrderId = o.OrderId) AS Allocations
  FROM [{{schema}}].[ShopOrders] AS o";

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
        const string sql = @"
SELECT d.DepartmentId,
       d.ParentDepartmentId,
       d.Name
  FROM [{{schema}}].[ShopDepartments] AS d
 WHERE ISNULL(d.ParentDepartmentId, 0) <= 1";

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
        const string sql = @"
SELECT TOP (1) o.CompanyId,
               o.OrderId,
               o.CustomerId,
               o.PlacedAt,
               o.IsCancelled
  FROM [{{schema}}].[ShopOrders] AS o
 ORDER BY o.IsCancelled DESC, o.PlacedAt DESC";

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
        const string sql = @"
SELECT CAST(CASE WHEN EXISTS (
                 SELECT 1
                   FROM [{{schema}}].[ShopOrders] AS o
                  WHERE o.CustomerId = @customerId
                    AND o.IsCancelled = 1)
            THEN 1 ELSE 0 END AS BIT) AS HasCancelled";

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
        const string sql = @"
SELECT ol.ProductId,
       COUNT(CASE WHEN ol.Quantity > 5 THEN 1 END) AS LargeLines
  FROM [{{schema}}].[ShopOrderLines] AS ol
 GROUP BY ol.ProductId";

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
        const string sql = @"
SELECT o.CompanyId,
       o.OrderId,
       a.AllocationId,
       a.AllocatedQuantity
  FROM [{{schema}}].[ShopOrders] AS o
  LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
    ON a.CompanyId = o.CompanyId
   AND a.OrderId = o.OrderId";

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
        const string sql = @"
SELECT p.ProductId,
       CHARINDEX(N'e', p.ProductName) - 1 AS FirstE
  FROM [{{schema}}].[ShopProducts] AS p";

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
        const string sql = @"
SELECT o.CompanyId,
       o.OrderId,
       o.CustomerId,
       o.PlacedAt,
       o.IsCancelled
  FROM [{{schema}}].[ShopOrders] AS o
 WHERE CAST(o.PlacedAt AS TIME) > CAST('12:00:00' AS TIME)";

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
        const string sql = @"
SELECT p.ProductId,
       p.ProductName,
       p.Sku,
       p.UnitPrice,
       p.IsDiscontinued
  FROM [{{schema}}].[ShopProducts] AS p
 WHERE p.Sku = @sku";

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are all in one file, Shop.cs, with the namespace Shop; every table annotation keeps Schema = \"{{schema}}\".",
    "The EF-only [PrimaryKey] attributes are dropped, since they need the EF Core package. Composite keys are expressed with [Key] and [Column(Order = n)] from System.ComponentModel.DataAnnotations; Dapper ignores them.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this does not change the mapped values.",
    "Each query class is named <MethodName>Query, because a C# method cannot share its name with the enclosing class.",
    "FindAllocationCounts, FindLargeLineCounts, FindNameMarkers, FindOrderAllocations and HasCancelledOrders return List<dynamic> because their result is a projection or a single value. For the single value, the column is aliased HasCancelled (type BIT, so the value is a bool).",
    "FindLastCancelledOrder: LastOrDefault after OrderBy/ThenBy is translated as the reversed ordering with TOP (1), that is ORDER BY IsCancelled DESC, PlacedAt DESC. Ties in those two columns are resolved arbitrarily, as they are in EF, so the data is assumed to have no such ties.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a nullable int yields 0 for NULL, so the condition is translated as ISNULL(ParentDepartmentId, 0) <= 1, which keeps the rows with a NULL parent.",
    "FindNameMarkers: string.IndexOf(\"e\") is translated as CHARINDEX(N'e', ProductName) - 1, as EF Core does for SQL Server. The column's case-insensitive collation applies, as it does for EF.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated as CAST(PlacedAt AS TIME) compared with CAST('12:00:00' AS TIME), with the literal inlined.",
    "FindProductsBySku: the string parameter is sent by Dapper's default mapping (nvarchar), the same as EF Core's default for string parameters. The comparison is case-insensitive through the collation.",
    "Queries without an OrderBy in the source have no ORDER BY in the translation; the row order is unspecified in both, so the caller is assumed to compare rows as a multiset.",
    "The literals 1, 5 and 12 and the constant 0 are inlined in the SQL text, as they are in the source; no literal replacement with {=...} is used.",
    "Rows read by Dapper use its default buffered mode and the default command timeout; no transaction is started.",
    "Projection columns named in the SQL match the member names of the source projection (CompanyId, OrderId, Allocations, ProductId, LargeLines, AllocationId, AllocatedQuantity, FirstE)."
  ]
}
```