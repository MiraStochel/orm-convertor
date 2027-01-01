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
            FROM [{{schema}}].[ShopDepartments] d
            INNER JOIN [{{schema}}].[ShopDepartments] p ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> N'Tools'
            """;
        return connection.Query<dynamic>(sql).ToList();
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
        // The source reads the product as Int32, rounding halves to the even number.
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   CAST(ROUND(x.[Value], 0) - CASE WHEN ABS(x.[Value] % 2) = 0.5 THEN SIGN(x.[Value]) ELSE 0 END AS INT) AS [Total]
            FROM [{{schema}}].[ShopOrderLines] ol
            CROSS APPLY (SELECT ol.[Quantity] * ol.[UnitPrice] AS [Value]) x
            """;
        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] d
            INNER JOIN [{{schema}}].[ShopDepartments] p ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> @parentName OR @parentName IS NULL
            """;
        return connection.Query<dynamic>(sql, new { parentName }).ToList();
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
        // The source reads the sum as Int64, rounding halves to the even number.
        const string sql = """
            SELECT x.[CompanyId] AS [CompanyId], x.[OrderId] AS [OrderId],
                   CAST(ROUND(x.[Value], 0) - CASE WHEN ABS(x.[Value] % 2) = 0.5 THEN SIGN(x.[Value]) ELSE 0 END AS BIGINT) AS [Total]
            FROM (
                SELECT ol.[CompanyId], ol.[OrderId], SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Value]
                FROM [{{schema}}].[ShopOrderLines] ol
                GROUP BY ol.[CompanyId], ol.[OrderId]
            ) x
            """;
        return connection.Query<dynamic>(sql).ToList();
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
            FROM [{{schema}}].[ShopDepartments] d
            INNER JOIN [{{schema}}].[ShopDepartments] p ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL
            """;
        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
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
        // The source reads the maximum as Int32, rounding halves to the even number.
        const string sql = """
            SELECT x.[ProductId] AS [ProductId],
                   CAST(ROUND(x.[Value], 0) - CASE WHEN ABS(x.[Value] % 2) = 0.5 THEN SIGN(x.[Value]) ELSE 0 END AS INT) AS [TopLineValue]
            FROM (
                SELECT ol.[ProductId], MAX(ol.[Quantity] * ol.[UnitPrice]) AS [Value]
                FROM [{{schema}}].[ShopOrderLines] ol
                GROUP BY ol.[ProductId]
            ) x
            """;
        return connection.Query<dynamic>(sql).ToList();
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
            FROM [{{schema}}].[ShopDepartments] d
            INNER JOIN [{{schema}}].[ShopDepartments] p ON p.[DepartmentId] = d.[ParentDepartmentId]
            INNER JOIN [{{schema}}].[ShopDepartments] g ON g.[DepartmentId] = p.[ParentDepartmentId]
            WHERE g.[Name] <> N'Tools'
            """;
        return connection.Query<dynamic>(sql).ToList();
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
        // The source reads the quotient as Int32, rounding halves to the even number.
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   CAST(ROUND(x.[Value], 0) - CASE WHEN ABS(x.[Value] % 2) = 0.5 THEN SIGN(x.[Value]) ELSE 0 END AS INT) AS [Installment]
            FROM [{{schema}}].[ShopProducts] p
            CROSS APPLY (SELECT p.[UnitPrice] / 4 AS [Value]) x
            """;
        return connection.Query<dynamic>(sql).ToList();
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
    "The HQL arithmetic that mixes Int32 with the mapped Decimal(18,4) is typed by NHibernate as an integer: FindLineTotals, FindTopLineValues and FindInstallments return Int32, and the sum in FindOrderTotals returns Int64. Returning the plain decimals differed from the source in the check; returning integers agreed. The explanation by NHibernate's type resolution is from my own knowledge, not from its source code.",
    "The conversion to an integer happens after the database has computed the value (after SUM and MAX) and rounds halves to the even number, as Convert.ToInt32 and Convert.ToInt64 do. The SQL reproduces this with ROUND and a correction for exact halves. If the application really wants the fractional amounts, the source itself loses them; the translation keeps that behaviour.",
    "Navigations through Parent in the LINQ filters are inner joins: departments without a parent (or without a grandparent in FindDepartmentsWithOtherGrandparent) are not returned. In FindDepartmentsBesideBranch a parent that has no parent of its own satisfies the inequality and its children are returned.",
    "A null parentName is assumed to mean 'the parent name is not null', so every department with a parent is returned; I do not know whether the check covers this case.",
    "The entity classes drop the virtual modifiers, the Serializable attributes and the Equals/GetHashCode overrides, which served NHibernate's proxies and composite identifiers. ShopDepartment.Parent is kept as a plain property that no query fills.",
    "Each query class is named after its query with the suffix Query, because a C# class cannot contain a method of its own name.",
    "No query of the source defines an order, so none of the translations does."
  ]
}
```