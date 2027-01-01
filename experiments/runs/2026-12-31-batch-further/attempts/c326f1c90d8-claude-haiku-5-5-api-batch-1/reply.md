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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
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
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    [Key]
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
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    [Key]
    public int LineNumber { get; set; }
    [Key]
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
        const string sql = @"
SELECT o.[CompanyId], o.[OrderId],
       (SELECT COUNT(*)
        FROM [{{schema}}].[ShopOrderLineAllocations] AS a
        WHERE a.[CompanyId] = o.[CompanyId] AND a.[OrderId] = o.[OrderId]) AS [Allocations]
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
SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
FROM [{{schema}}].[ShopDepartments] AS d
WHERE COALESCE(d.[ParentDepartmentId], 0) <= 1";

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
SELECT TOP (1) o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
ORDER BY o.[IsCancelled] DESC, o.[PlacedAt] DESC, o.[CompanyId] DESC, o.[OrderId] DESC";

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
    public static List<bool> HasCancelledOrders(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT CASE WHEN EXISTS (
           SELECT 1
           FROM [{{schema}}].[ShopOrders] AS o
           WHERE o.[CustomerId] = @customerId AND o.[IsCancelled] = 1)
       THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS [HasCancelled]";

        return connection.Query<bool>(sql, new { customerId }).ToList();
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
SELECT ol.[ProductId] AS [ProductId],
       COUNT(CASE WHEN ol.[Quantity] > 5 THEN 1 END) AS [LargeLines]
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.[ProductId]";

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
SELECT o.[CompanyId], o.[OrderId], a.[AllocationId], a.[AllocatedQuantity]
FROM [{{schema}}].[ShopOrders] AS o
LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
    ON a.[CompanyId] = o.[CompanyId] AND a.[OrderId] = o.[OrderId]";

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
SELECT p.[ProductId] AS [ProductId],
       CHARINDEX(N'e', p.[ProductName]) - 1 AS [FirstE]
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
SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE CAST(o.[PlacedAt] AS TIME(7)) > CAST('12:00:00' AS TIME(7))";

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
SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[Sku] = @sku";

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are one file per input class, in file-scoped namespace Shop; the [Table] attribute is kept with Schema = \"{{schema}}\" (Dapper ignores it); [Key] is kept on key properties; the EF-only [PrimaryKey] attribute is dropped because it does not exist in System.ComponentModel.DataAnnotations; the composite key is expressed by [Key] on each key property.",
    "Non-nullable string properties are initialized to string.Empty only to avoid nullable-reference warnings; nullable properties keep the input types.",
    "Each query static class is named <MethodName>Query because a class cannot have the same name as a member inside it; the method name equals the query file name without the extension.",
    "Queries without free variables are called without an anonymous parameter object; Dapper's optional parameter is omitted.",
    "Projection queries return List<dynamic> built with Query<dynamic>(...).ToList(); NULL column values come back as null in the dynamic rows.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a nullable int is translated as COALESCE(ParentDepartmentId, 0), so rows with a NULL parent are included, as in EF Core.",
    "FindLastCancelledOrder: LastOrDefault over OrderBy/ThenBy is translated as the reversed ordering with TOP (1). Ties in (IsCancelled, PlacedAt) are undefined in the source; I added CompanyId DESC, OrderId DESC as deterministic tie-breakers, which may differ from EF on tied data. The result is returned as a list of at most one ShopOrder.",
    "HasCancelledOrders: Any(...) is translated as CASE WHEN EXISTS(...) returning one bit column named HasCancelled; the method returns List<bool> with one row. customerId is an int parameter.",
    "FindLargeLineCounts: the grouped conditional Count is translated as COUNT(CASE WHEN Quantity > 5 THEN 1 END), which yields the same int values as EF's SUM of 0/1 values, including 0 for groups without matches.",
    "FindOrderAllocations: the group join with DefaultIfEmpty is translated as a LEFT JOIN on CompanyId and OrderId; the nullable casts of the allocation columns are expressed by NULLs of the left join.",
    "FindAllocationCounts: the let-bound Count is translated as a correlated scalar subquery COUNT(*) returning int named Allocations.",
    "FindNameMarkers: string.IndexOf(string) is translated as CHARINDEX(N'e', ProductName) - 1, the SQL Server translation used by EF Core; the comparison is case-insensitive under the database collation SQL_Latin1_General_CP1_CI_AS, and the result is -1 when there is no match.",
    "FindAfternoonOrders: DateTime.TimeOfDay is translated as CAST(PlacedAt AS TIME(7)) and compared strictly greater than 12:00:00.",
    "FindProductsBySku: sku is passed by Dapper as a string parameter, which SQL Server types as nvarchar, the same default as EF Core; equality with the VARCHAR column uses the database collation and ignores trailing spaces.",
    "No ORDER BY is added to the queries whose source has none; the row order of those results is not guaranteed by either version, so the caller must compare them as multisets.",
    "All SQL uses explicit column lists and bracketed names; the schema is written as {{schema}} in every table name and attribute.",
    "The ShopCustomers table has no query in the input; its entity class is still provided, since every input file is translated.",
    "Dapper maps by column name with default settings; no type handler or type map is registered, so the explicit column aliases in the SQL carry the property names."
  ]
}
```