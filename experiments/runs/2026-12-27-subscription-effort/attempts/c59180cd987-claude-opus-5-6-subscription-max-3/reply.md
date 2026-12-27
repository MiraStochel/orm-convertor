FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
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
        // As in NHibernate, the parent is inner joined: a department without a parent is not returned.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON d.[ParentDepartmentId] = p.[DepartmentId]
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
        // NHibernate types Quantity * UnitPrice as Int32 and reads it with Convert.ToInt32, which rounds
        // midpoints to the even number. ROUND alone would round them away from zero.
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   CAST(CASE WHEN ABS(v.[Amount]) % 2 = 0.5
                             THEN ROUND(v.[Amount], 0, 1)
                             ELSE ROUND(v.[Amount], 0) END AS INT) AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            CROSS APPLY (VALUES (ol.[Quantity] * ol.[UnitPrice])) AS v ([Amount])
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
        // As in NHibernate, the parent is inner joined: a department without a parent is not returned.
        // A null parentName returns every department that has a parent.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON d.[ParentDepartmentId] = p.[DepartmentId]
            WHERE p.[Name] <> @parentName
               OR @parentName IS NULL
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
        // NHibernate types the sum as Int64 and reads it with Convert.ToInt64, which rounds midpoints
        // to the even number. ROUND alone would round them away from zero.
        const string sql = """
            SELECT t.[CompanyId] AS [CompanyId],
                   t.[OrderId] AS [OrderId],
                   CAST(CASE WHEN ABS(t.[Amount]) % 2 = 0.5
                             THEN ROUND(t.[Amount], 0, 1)
                             ELSE ROUND(t.[Amount], 0) END AS BIGINT) AS [Total]
            FROM (
                SELECT ol.[CompanyId],
                       ol.[OrderId],
                       SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Amount]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.[CompanyId], ol.[OrderId]
            ) AS t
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
        // As in NHibernate, the parent is inner joined: a department without a parent is not returned,
        // but one whose parent is itself a root is.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON d.[ParentDepartmentId] = p.[DepartmentId]
            WHERE p.[ParentDepartmentId] <> @departmentId
               OR p.[ParentDepartmentId] IS NULL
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
        // NHibernate types the maximum as Int32 and reads it with Convert.ToInt32, which rounds midpoints
        // to the even number. ROUND alone would round them away from zero.
        const string sql = """
            SELECT t.[ProductId] AS [ProductId],
                   CAST(CASE WHEN ABS(t.[Amount]) % 2 = 0.5
                             THEN ROUND(t.[Amount], 0, 1)
                             ELSE ROUND(t.[Amount], 0) END AS INT) AS [TopLineValue]
            FROM (
                SELECT ol.[ProductId],
                       MAX(ol.[Quantity] * ol.[UnitPrice]) AS [Amount]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.[ProductId]
            ) AS t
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
        // As in NHibernate, both levels are inner joined: a department without a grandparent is not returned.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON d.[ParentDepartmentId] = p.[DepartmentId]
            INNER JOIN [{{schema}}].[ShopDepartments] AS g
                ON p.[ParentDepartmentId] = g.[DepartmentId]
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
        // NHibernate types UnitPrice / 4 as Int32 and reads it with Convert.ToInt32, which rounds
        // midpoints to the even number. ROUND alone would round them away from zero.
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   CAST(CASE WHEN ABS(v.[Amount]) % 2 = 0.5
                             THEN ROUND(v.[Amount], 0, 1)
                             ELSE ROUND(v.[Amount], 0) END AS INT) AS [Installment]
            FROM [{{schema}}].[ShopProducts] AS p
            CROSS APPLY (VALUES (p.[UnitPrice] / 4)) AS v ([Amount])
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent identity, model name, date and general working instructions. Only the model name was used, for this report.",
    "Description of the working environment in the system prompt (working directory, platform, shells, operating system). Ignored.",
    "Automatically attached reminder with the user's e-mail address. Ignored."
  ],
  "assumptions": [
    "Nothing was run. The statements about NHibernate 5.7.0 below come from what I know of its source code, and the rows and values of all eight queries depend on them.",
    "LINQ != through Parent (the four FindDepartments queries): NHibernate turns the path into an inner join, because its join detection takes a comparison with a missing parent as never true, and it adds an 'or ... is null' to the condition. A department without a parent, or without a grandparent in FindDepartmentsWithOtherGrandparent, is therefore not returned. The null check is written only in FindDepartmentsBesideBranch, where the parent's ParentDepartmentId can be null; Name is NOT NULL, so the check would change nothing in the other three.",
    "FindDepartmentsNotUnder: for a null parentName NHibernate tests that Name is not null, which returns every department that has a parent. The SQL keeps this with @parentName IS NULL, and the parameter is declared as string?.",
    "HQL arithmetic between an Int32 and UnitPrice: UnitPrice is mapped with precision and scale, so its type is not the default Decimal type that NHibernate compares with, and the expression is typed as Int32 (its sum as Int64). The values are read with Convert.ToInt32 or Convert.ToInt64, which round midpoints to the even number. The SQL does the same rounding and returns INT in FindLineTotals, FindTopLineValues and FindInstallments and BIGINT in FindOrderTotals, not the unrounded decimal.",
    "ShopDepartment.Parent is left out of the entity class: it has no column of its own, ParentDepartmentId holds the key, and the SQL does the joins. virtual, [Serializable], Equals and GetHashCode are left out because they served NHibernate's proxies and composite keys.",
    "Shop.hbm.xml has no file of its own in the answer, because Dapper has no mapping file: the entity classes carry the columns and their types, and the SQL texts name the schema and the tables they read.",
    "Each query class is named after its query with the suffix Query, because a C# method cannot have the name of its class.",
    "No source query orders its rows, so the translations have no ORDER BY, and the row order is not defined on either side."
  ]
}
```