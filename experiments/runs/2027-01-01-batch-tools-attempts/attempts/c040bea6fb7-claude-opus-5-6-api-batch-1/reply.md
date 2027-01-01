FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public ShopDepartment? Parent { get; set; }
    public string Name { get; set; } = null!;
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId]
        FROM [{{schema}}].[ShopDepartments] d
        INNER JOIN [{{schema}}].[ShopDepartments] p ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> N'Tools'
        """;

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLineTotalsQuery
{
    // NHibernate types the product as Int32 and rounds it half to even.
    private const string Sql = """
        SELECT t.[LineNumber] AS [LineNumber],
               CAST(CASE WHEN ABS(t.[Value] % 1) = 0.5
                         THEN ROUND(t.[Value] / 2, 0) * 2
                         ELSE ROUND(t.[Value], 0) END AS INT) AS [Total]
        FROM (
            SELECT ol.[LineNumber], ol.[Quantity] * ol.[UnitPrice] AS [Value]
            FROM [{{schema}}].[ShopOrderLines] ol
        ) t
        """;

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] d
        INNER JOIN [{{schema}}].[ShopDepartments] p ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE @parentName IS NULL OR p.[Name] <> @parentName
        """;

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderTotalsQuery
{
    // NHibernate types the sum as Int64 and rounds it half to even, after summing the exact values.
    private const string Sql = """
        SELECT t.[CompanyId] AS [CompanyId], t.[OrderId] AS [OrderId],
               CAST(CASE WHEN ABS(t.[Value] % 1) = 0.5
                         THEN ROUND(t.[Value] / 2, 0) * 2
                         ELSE ROUND(t.[Value], 0) END AS BIGINT) AS [Total]
        FROM (
            SELECT ol.[CompanyId], ol.[OrderId], SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Value]
            FROM [{{schema}}].[ShopOrderLines] ol
            GROUP BY ol.[CompanyId], ol.[OrderId]
        ) t
        """;

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] d
        INNER JOIN [{{schema}}].[ShopDepartments] p ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL
        """;

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQuery
{
    // NHibernate types the maximum as Int32 and rounds it half to even.
    private const string Sql = """
        SELECT t.[ProductId] AS [ProductId],
               CAST(CASE WHEN ABS(t.[Value] % 1) = 0.5
                         THEN ROUND(t.[Value] / 2, 0) * 2
                         ELSE ROUND(t.[Value], 0) END AS INT) AS [TopLineValue]
        FROM (
            SELECT ol.[ProductId], MAX(ol.[Quantity] * ol.[UnitPrice]) AS [Value]
            FROM [{{schema}}].[ShopOrderLines] ol
            GROUP BY ol.[ProductId]
        ) t
        """;

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] d
        INNER JOIN [{{schema}}].[ShopDepartments] p ON p.[DepartmentId] = d.[ParentDepartmentId]
        INNER JOIN [{{schema}}].[ShopDepartments] g ON g.[DepartmentId] = p.[ParentDepartmentId]
        WHERE g.[Name] <> N'Tools'
        """;

    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindInstallmentsQuery
{
    // NHibernate types the quotient as Int32 and rounds it half to even.
    private const string Sql = """
        SELECT t.[ProductId] AS [ProductId],
               CAST(CASE WHEN ABS(t.[Value] % 1) = 0.5
                         THEN ROUND(t.[Value] / 2, 0) * 2
                         ELSE ROUND(t.[Value], 0) END AS INT) AS [Installment]
        FROM (
            SELECT p.[ProductId], p.[UnitPrice] / 4 AS [Value]
            FROM [{{schema}}].[ShopProducts] p
        ) t
        """;

    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate resolves the HQL arithmetic between an Int32 and the mapped Decimal(18,4) to Int32 (and its sum to Int64), so the source returns whole numbers converted with Convert.ToInt32/ToInt64. The translation reproduces this in SQL with rounding half to even and a cast to INT or BIGINT. The first check, with plain decimal results, differed for these four queries; the check with the rounding agreed for all of them. If the application was meant to return the exact decimals, this is a defect of the source that the translation keeps.",
    "NHibernate's LINQ provider uses inner joins for navigations compared with != in a where clause, so departments without a parent (or without a grandparent) are not returned. The translation keeps the inner joins.",
    "In FindDepartmentsBesideBranch a parent that is itself a root (its ParentDepartmentId is NULL) counts as different from departmentId, so its children are returned.",
    "If parentName is null in FindDepartmentsNotUnder, NHibernate is taken to translate the comparison to IS NOT NULL, so every department that has a parent is returned. This comes from knowledge of NHibernate; the check does not say whether it covers a null argument.",
    "The entity classes are plain classes: virtual, [Serializable] and the Equals/GetHashCode overrides that NHibernate needs for composite identifiers were dropped. ShopDepartment.Parent is kept for its name, but Dapper does not fill it.",
    "The source queries have no order, so the translation adds no ORDER BY.",
    "Each query class is named after its query with the suffix Query, because a C# class cannot contain a method with its own name."
  ]
}
```