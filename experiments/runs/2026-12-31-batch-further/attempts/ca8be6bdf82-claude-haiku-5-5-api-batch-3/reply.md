FILE: ShopCustomer.entity.cs | CSharpEntity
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
```

FILE: ShopOrder.entity.cs | CSharpEntity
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

FILE: ShopOrderLine.entity.cs | CSharpEntity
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

FILE: ShopOrderLineAllocation.entity.cs | CSharpEntity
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

FILE: ShopProduct.entity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.entity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
            SELECT o.[CompanyId],
                   o.[OrderId],
                   (SELECT COUNT(*)
                      FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                     WHERE a.[CompanyId] = o.[CompanyId]
                       AND a.[OrderId] = o.[OrderId]) AS [Allocations]
              FROM [{{schema}}].[ShopOrders] AS o
             ORDER BY o.[CompanyId], o.[OrderId]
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
            SELECT d.[DepartmentId],
                   d.[ParentDepartmentId],
                   d.[Name]
              FROM [{{schema}}].[ShopDepartments] AS d
             WHERE COALESCE(d.[ParentDepartmentId], 0) <= 1
             ORDER BY d.[DepartmentId]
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
            SELECT TOP (1) o.[CompanyId],
                           o.[OrderId],
                           o.[CustomerId],
                           o.[PlacedAt],
                           o.[IsCancelled]
              FROM [{{schema}}].[ShopOrders] AS o
             ORDER BY o.[IsCancelled] DESC,
                      o.[PlacedAt] DESC,
                      o.[CompanyId] DESC,
                      o.[OrderId] DESC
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
                              WHERE o.[CustomerId] = @customerId
                                AND o.[IsCancelled] = 1)
                        THEN 1 ELSE 0 END AS BIT) AS [HasCancelled]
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
            SELECT ol.[ProductId],
                   COUNT(CASE WHEN ol.[Quantity] > 5 THEN 1 END) AS [LargeLines]
              FROM [{{schema}}].[ShopOrderLines] AS ol
             GROUP BY ol.[ProductId]
             ORDER BY ol.[ProductId]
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
            SELECT o.[CompanyId],
                   o.[OrderId],
                   a.[AllocationId],
                   a.[AllocatedQuantity]
              FROM [{{schema}}].[ShopOrders] AS o
              LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
                ON a.[CompanyId] = o.[CompanyId]
               AND a.[OrderId] = o.[OrderId]
             ORDER BY o.[CompanyId], o.[OrderId], a.[AllocationId]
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
            SELECT p.[ProductId],
                   CHARINDEX(N'e', p.[ProductName]) - 1 AS [FirstE]
              FROM [{{schema}}].[ShopProducts] AS p
             ORDER BY p.[ProductId]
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
            SELECT o.[CompanyId],
                   o.[OrderId],
                   o.[CustomerId],
                   o.[PlacedAt],
                   o.[IsCancelled]
              FROM [{{schema}}].[ShopOrders] AS o
             WHERE CAST(o.[PlacedAt] AS TIME) > CAST('12:00:00' AS TIME)
             ORDER BY o.[CompanyId], o.[OrderId]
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
            SELECT p.[ProductId],
                   p.[ProductName],
                   p.[Sku],
                   p.[UnitPrice],
                   p.[IsDiscontinued]
              FROM [{{schema}}].[ShopProducts] AS p
             WHERE p.[Sku] = @sku
             ORDER BY p.[ProductId]
            """;

        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities are one file each. Column names equal property names, so Dapper maps them without any mapping configuration. Only the [Table] annotation with Schema {{schema}} is kept from the input; the EF Core [Key] and [PrimaryKey] attributes are dropped because they belong to EF Core and Dapper does not use them. Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings.",
    "Query classes are named <Method>Query because a C# method cannot carry the name of its enclosing class. Each method is public static and takes IDbConnection connection first, followed by the free variables of the source query.",
    "Projections and single-value queries return List<dynamic>; their columns carry the member names of the projection (CompanyId, OrderId, Allocations, ProductId, LargeLines, AllocationId, AllocatedQuantity, FirstE) or the variable name with an upper-case first letter (HasCancelled). Entity queries return List<ShopX>.",
    "Order is not stated in the source for most queries. I added ORDER BY clauses, normally on the primary key, so that the output order is deterministic. I expect this to match the rows of the source when the comparison is order-insensitive, and the typical clustered-index order when it is ordered.",
    "FindLastCancelledOrder: EF Core's LastOrDefault reverses the ordering and takes the first row. The translation therefore uses ORDER BY IsCancelled DESC, PlacedAt DESC, CompanyId DESC, OrderId DESC with TOP (1). The two trailing keys are my tie-breaker; the source does not define a tie-breaker, so ties are undefined in the source itself.",
    "FindDepartmentsNearTop: GetValueOrDefault() on a nullable int yields 0 for NULL, so rows with a NULL ParentDepartmentId satisfy the condition. The translation uses COALESCE(ParentDepartmentId, 0) <= 1, which keeps those rows.",
    "FindNameMarkers: string.IndexOf(string) is translated by EF Core for SQL Server to CHARINDEX(pattern, column) - 1, which is evaluated under the column collation SQL_Latin1_General_CP1_CI_AS. It is therefore case-insensitive, so 'E' counts as well as 'e', and the result is -1 when no match is found. I follow the database behaviour, which is what the source returns, and not the C# culture-based semantics. The literal is written as N'e'.",
    "FindLargeLineCounts: the groups come from all ShopOrderLines rows and the count is conditional. COUNT(CASE WHEN Quantity > 5 THEN 1 END) returns 0 for groups without matches, which matches g.Count(predicate) in EF Core.",
    "FindOrderAllocations: the group join with DefaultIfEmpty is a LEFT JOIN. Orders without allocations yield NULL for AllocationId and AllocatedQuantity, which Dapper's dynamic rows return as null.",
    "FindAllocationCounts: the let-bound Count is a correlated scalar subquery, so orders without allocations yield 0.",
    "FindAfternoonOrders: TimeSpan comparison is translated as CAST(PlacedAt AS TIME) > CAST('12:00:00' AS TIME). The comparison is strict, so 12:00:00.000 itself is excluded.",
    "HasCancelledOrders: the bool result is produced as CAST(CASE WHEN EXISTS(...) THEN 1 ELSE 0 END AS BIT), so the dynamic row's HasCancelled value is a boolean. The customerId parameter is int and is passed by name via an anonymous object.",
    "FindProductsBySku: Dapper passes the string parameter as NVARCHAR, while the column is VARCHAR(32). Under the database collation, equality is case-insensitive and ignores trailing spaces in both cases; I expect the same rows as EF Core, which sends the parameter with the column's type. For ASCII values there is no difference in the matched rows.",
    "All raw SQL uses the schema placeholder {{schema}} for every table. The SQL is T-SQL for SQL Server 2022 at compatibility level 160.",
    "Entity files and query files carry only the using directives they need beyond the implicit usings. Query files have using Dapper and using System.Data; entity files have using System.ComponentModel.DataAnnotations.Schema.",
    "No file creates, alters or drops a table, and no connection, configuration or repository code is written, as the rules require."
  ]
}
```