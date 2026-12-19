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
        const string sql = """
            SELECT o.CompanyId,
                   o.OrderId,
                   (SELECT COUNT(*)
                    FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                    WHERE a.CompanyId = o.CompanyId AND a.OrderId = o.OrderId) AS Allocations
            FROM [{{schema}}].[ShopOrders] AS o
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
            SELECT DepartmentId, ParentDepartmentId, Name
            FROM [{{schema}}].[ShopDepartments]
            WHERE COALESCE(ParentDepartmentId, 0) <= 1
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
            SELECT TOP (1) CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            ORDER BY IsCancelled DESC, PlacedAt DESC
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
            SELECT CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[ShopOrders] AS o
                       WHERE o.CustomerId = @customerId AND o.IsCancelled = 1)
                   THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS HasCancelled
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
            SELECT ProductId,
                   COUNT(CASE WHEN Quantity > 5 THEN 1 END) AS LargeLines
            FROM [{{schema}}].[ShopOrderLines]
            GROUP BY ProductId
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
            FROM [{{schema}}].[ShopOrders] AS o
            LEFT JOIN [{{schema}}].[ShopOrderLineAllocations] AS a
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
            SELECT ProductId,
                   CHARINDEX(N'e', ProductName) - 1 AS FirstE
            FROM [{{schema}}].[ShopProducts]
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
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE CAST(PlacedAt AS TIME(3)) > CAST('12:00:00' AS TIME(3))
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
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM [{{schema}}].[ShopProducts]
            WHERE Sku = @sku
            """;
        return connection.Query<ShopProduct>(sql, new { sku }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The six entity classes of Shop.cs are kept in one file Shop.cs with the same namespace Shop; and the same property names. Properties are typed after the columns; the non-nullable string properties get an empty-string initializer to avoid nullable warnings, which does not change the mapping.",
    "[Table(..., Schema = \"{{schema}}\")] and [Key] are kept; the EF-only [PrimaryKey] attribute is dropped because Dapper and the file set have no EF Core reference. Dapper maps columns to properties by name, so the attributes do not affect the mapping.",
    "Each query is a static method in a static class named <Name>Query, because a member cannot share the name of its enclosing type. The method names equal the query file names without the extension, as required.",
    "Entity queries select explicit column lists from the table, so each row carries the table's columns; projections are returned as List<dynamic> with the projection member names as column names.",
    "The source queries have no ORDER BY, so no ordering is imposed on them; the caller is assumed to compare rows as a multiset or in the order the data source yields. Only FindLastCancelledOrder has an ordering, which is kept as ORDER BY with the directions reversed, because EF's LastOrDefault reverses the order and takes the first row.",
    "Ties in FindLastCancelledOrder (equal IsCancelled and PlacedAt) are left undefined, as in the source; no tie-breaker is added, so the row returned on a tie may differ from EF's choice.",
    "GetValueOrDefault() on a nullable int yields 0 for NULL, so FindDepartmentsNearTop translates to COALESCE(ParentDepartmentId, 0) <= 1, which includes rows whose parent is NULL.",
    "string.IndexOf(\"e\") is translated to CHARINDEX(N'e', ProductName) - 1, which is how EF Core translates it for SQL Server. It is therefore subject to the column collation (case-insensitive under the usual default), and it returns -1 when not found, as IndexOf does.",
    "DateTime.TimeOfDay is translated to CAST(PlacedAt AS TIME(3)), which is exact for DATETIME2(3); the comparison with 12:00:00 is strict, as in the source.",
    "HasCancelledOrders returns a single row with one column HasCancelled; the EXISTS result is cast to BIT so that Dapper returns a boolean, as EF returns for Any. The parameter customerId is an int.",
    "Counts (COUNT) return int, matching the C# int of Count and of the projected count.",
    "FindOrderAllocations uses a LEFT JOIN on CompanyId and OrderId; unmatched orders yield NULL for AllocationId and AllocatedQuantity, matching the (int?) casts in the source.",
    "FindLargeLineCounts groups over ShopOrderLines, so only products having at least one line appear, as with GroupBy; the count of lines with Quantity > 5 is computed with COUNT(CASE ...), which yields 0 for groups without such lines.",
    "FindProductsBySku passes sku as a Dapper string parameter (NVARCHAR), and the VARCHAR column is compared as the EF parameter would be; trailing-space equality follows the column collation in both cases.",
    "Dapper's Query and ToList buffer the result; no connection state handling is added, as the caller supplies an open connection.",
    "Table names are written with the placeholder {{schema}} in every SQL text and every Table attribute, as the rules require."
  ]
}
```