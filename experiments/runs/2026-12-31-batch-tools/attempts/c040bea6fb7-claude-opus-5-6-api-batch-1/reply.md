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
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> N'Tools'
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        // NHibernate types the product as Int32 and converts it with Convert.ToInt32 (half to even).
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   CAST(CASE WHEN ABS(x.[Value] % 1) = 0.5
                             THEN 2 * ROUND(x.[Value] / 2, 0)
                             ELSE ROUND(x.[Value], 0) END AS INT) AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            CROSS APPLY (SELECT ol.[Quantity] * ol.[UnitPrice] AS [Value]) AS x
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> @parentName
            """;
        return connection.Query<dynamic>(sql, new { parentName }).AsList();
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
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        // NHibernate types the sum of an Int32 expression as Int64 and converts it with Convert.ToInt64 (half to even).
        const string sql = """
            SELECT t.[CompanyId] AS [CompanyId], t.[OrderId] AS [OrderId],
                   CAST(CASE WHEN ABS(t.[Value] % 1) = 0.5
                             THEN 2 * ROUND(t.[Value] / 2, 0)
                             ELSE ROUND(t.[Value], 0) END AS BIGINT) AS [Total]
            FROM (
                SELECT ol.[CompanyId], ol.[OrderId], SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Value]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.[CompanyId], ol.[OrderId]
            ) AS t
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL
            """;
        return connection.Query<dynamic>(sql, new { departmentId }).AsList();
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
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        // NHibernate types the maximum as Int32 and converts it with Convert.ToInt32 (half to even).
        const string sql = """
            SELECT t.[ProductId] AS [ProductId],
                   CAST(CASE WHEN ABS(t.[Value] % 1) = 0.5
                             THEN 2 * ROUND(t.[Value] / 2, 0)
                             ELSE ROUND(t.[Value], 0) END AS INT) AS [TopLineValue]
            FROM (
                SELECT ol.[ProductId], MAX(ol.[Quantity] * ol.[UnitPrice]) AS [Value]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.[ProductId]
            ) AS t
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.[DepartmentId] = d.[ParentDepartmentId]
            INNER JOIN [{{schema}}].[ShopDepartments] AS g ON g.[DepartmentId] = p.[ParentDepartmentId]
            WHERE g.[Name] <> N'Tools'
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        // NHibernate types the quotient as Int32 and converts it with Convert.ToInt32 (half to even).
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   CAST(CASE WHEN ABS(x.[Value] % 1) = 0.5
                             THEN 2 * ROUND(x.[Value] / 2, 0)
                             ELSE ROUND(x.[Value], 0) END AS INT) AS [Installment]
            FROM [{{schema}}].[ShopProducts] AS p
            CROSS APPLY (SELECT p.[UnitPrice] / 4 AS [Value]) AS x
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    "NHibernate types the HQL arithmetic over an Int32 and a Decimal(18,4) operand as Int32 (Int64 for the sum), so the source returns whole numbers. The SQL reproduces this by rounding half to even, as Convert.ToInt32 and Convert.ToInt64 do, and casting to INT or BIGINT. A first version that returned the unrounded decimals differed from the source in the check; the rounded version agreed. The half-to-even rule and the BIGINT type of the sum come from my knowledge of NHibernate, not from a message of the check.",
    "The LINQ navigation over Parent excludes departments without a parent (or without a grandparent), so inner joins are used. A first version with left joins that kept those departments differed from the source in the check; the inner joins agreed.",
    "In FindDepartmentsBesideBranch, departments whose parent exists but has a null ParentDepartmentId are returned, because NHibernate compares the nullable property with null-aware inequality.",
    "parentName is assumed to be non-null; with a null value FindDepartmentsNotUnder returns no rows.",
    "The Equals and GetHashCode overrides, the Serializable attributes and the virtual modifiers of the entity classes only served NHibernate and were dropped.",
    "ShopDepartment.Parent is kept as a plain property to preserve the names of the input; no query fills it."
  ]
}
```