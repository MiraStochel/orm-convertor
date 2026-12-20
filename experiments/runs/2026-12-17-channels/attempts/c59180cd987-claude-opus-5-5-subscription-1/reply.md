FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS d
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE (p.[Name] <> N'Tools' OR p.[Name] IS NULL)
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
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   ol.[Quantity] * ol.[UnitPrice] AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE (p.[Name] <> @parentName
                   OR (p.[Name] IS NULL AND @parentName IS NOT NULL)
                   OR (p.[Name] IS NOT NULL AND @parentName IS NULL))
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
        const string sql = """
            SELECT ol.[CompanyId] AS [CompanyId],
                   ol.[OrderId] AS [OrderId],
                   SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[CompanyId], ol.[OrderId]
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
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE (p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL)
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
        const string sql = """
            SELECT ol.[ProductId] AS [ProductId],
                   MAX(ol.[Quantity] * ol.[UnitPrice]) AS [TopLineValue]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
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
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS gp
                ON gp.[DepartmentId] = p.[ParentDepartmentId]
            WHERE (gp.[Name] <> N'Tools' OR gp.[Name] IS NULL)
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
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   p.[UnitPrice] / 4 AS [Installment]
            FROM [{{schema}}].[ShopProducts] AS p
            """;

        return connection.Query<dynamic>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system-reminder context block containing the user's account email address. It was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, model name, knowledge cutoff, date). It was ignored except for the model name used in this report."
  ],
  "assumptions": [
    "NHibernate LINQ (WhereJoinDetector) turns the implicit join for d.Parent / d.Parent.Parent into a LEFT OUTER JOIN. The reason is that a null Parent makes the C# '!=' comparison true. NHibernate also emits a null-check on the '!=' comparison, as in (x <> v OR x IS NULL). As a result, departments without a parent (or without a grandparent) are included. The translation reproduces this.",
    "For FindDepartmentsNotUnder, the comparison with the string parameter keeps NHibernate's C#-style null semantics: a null parent name differs from a non-null parameter, and two nulls are equal. The SQL spells this out, so a null parentName also behaves as NHibernate does.",
    "FindDepartmentsBesideBranch compares the parent's ParentDepartmentId column, which is a regular property and not the identifier. A join to the parent row is therefore required. A NULL ParentDepartmentId on the parent, or a missing parent, counts as 'not equal' and the row is included.",
    "HQL arithmetic is passed to SQL Server unchanged: int * decimal(18,4), SUM/MAX over it, and decimal(18,4) / 4. NHibernate resolves these results as decimal. The values Dapper reads are the same SQL decimals NHibernate reads.",
    "Every query returns List<dynamic>. Column names come from the HQL aliases or the LINQ projection member names: DepartmentId, Name, LineNumber, Total, CompanyId, OrderId, ProductId, TopLineValue, Installment.",
    "No ORDER BY is added, because the source queries have none. Rows are assumed to be compared without regard to order.",
    "A C# member cannot share the name of its enclosing type. Each static class is therefore named <QueryName>Query, and the method keeps the query's name.",
    "Entity classes are plain POCOs that keep only column-mapped properties. NHibernate-specific members are dropped: virtual modifiers, [Serializable], composite-key Equals/GetHashCode, and the ShopDepartment.Parent navigation property, which has no column of its own. ParentDepartmentId is kept.",
    "Non-nullable string properties are initialized to string.Empty so that the code compiles without nullable warnings.",
    "All entity classes are placed in a single file Shop.cs in namespace Shop, as in the input.",
    "The parentName parameter is declared as string? so that a null value is accepted without nullable warnings. Dapper sends it as an nvarchar parameter, which matches the NVARCHAR column."
  ]
}
```