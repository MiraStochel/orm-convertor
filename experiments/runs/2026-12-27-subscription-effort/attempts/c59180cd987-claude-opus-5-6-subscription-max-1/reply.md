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
        // NHibernate joins the parent with an inner join: a department without a parent is not returned.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON d.[ParentDepartmentId] = p.[DepartmentId]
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
        // HQL types Int32 * Decimal(18,4) as Int32; NHibernate reads it with Convert.ToInt32, which rounds half to even.
        const string sql = """
            SELECT t.[LineNumber] AS [LineNumber],
                   CAST(CASE WHEN ABS(t.[Total] % 2) = 0.5
                             THEN ROUND(t.[Total], 0, 1)
                             ELSE ROUND(t.[Total], 0)
                        END AS INT) AS [Total]
            FROM (
                SELECT ol.[LineNumber] AS [LineNumber],
                       ol.[Quantity] * ol.[UnitPrice] AS [Total]
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS t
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
        // NHibernate turns an inequality with a null parameter into IS NOT NULL: every department with a parent.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON d.[ParentDepartmentId] = p.[DepartmentId]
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
        // HQL types the product as Int32 and its sum as Int64; NHibernate reads it with Convert.ToInt64, which rounds half to even.
        const string sql = """
            SELECT t.[CompanyId] AS [CompanyId],
                   t.[OrderId] AS [OrderId],
                   CAST(CASE WHEN ABS(t.[Total] % 2) = 0.5
                             THEN ROUND(t.[Total], 0, 1)
                             ELSE ROUND(t.[Total], 0)
                        END AS BIGINT) AS [Total]
            FROM (
                SELECT ol.[CompanyId] AS [CompanyId],
                       ol.[OrderId] AS [OrderId],
                       SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Total]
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
        // The parent must exist (inner join), but the parent's own ParentDepartmentId may be null and then counts as different.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON d.[ParentDepartmentId] = p.[DepartmentId]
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
        // HQL types the product and its max as Int32; NHibernate reads it with Convert.ToInt32, which rounds half to even.
        const string sql = """
            SELECT t.[ProductId] AS [ProductId],
                   CAST(CASE WHEN ABS(t.[TopLineValue] % 2) = 0.5
                             THEN ROUND(t.[TopLineValue], 0, 1)
                             ELSE ROUND(t.[TopLineValue], 0)
                        END AS INT) AS [TopLineValue]
            FROM (
                SELECT ol.[ProductId] AS [ProductId],
                       MAX(ol.[Quantity] * ol.[UnitPrice]) AS [TopLineValue]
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
        // NHibernate uses inner joins on both levels: a department without a grandparent is not returned.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON d.[ParentDepartmentId] = p.[DepartmentId]
            INNER JOIN [{{schema}}].[ShopDepartments] AS g ON p.[ParentDepartmentId] = g.[DepartmentId]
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
        // HQL types Decimal(18,4) / Int32 as Int32; NHibernate reads it with Convert.ToInt32, which rounds half to even.
        const string sql = """
            SELECT t.[ProductId] AS [ProductId],
                   CAST(CASE WHEN ABS(t.[Installment] % 2) = 0.5
                             THEN ROUND(t.[Installment], 0, 1)
                             ELSE ROUND(t.[Installment], 0)
                        END AS INT) AS [Installment]
            FROM (
                SELECT p.[ProductId] AS [ProductId],
                       p.[UnitPrice] / 4 AS [Installment]
                FROM [{{schema}}].[ShopProducts] AS p
            ) AS t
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
    "System prompt of the interface: Claude Agent SDK identity, guidance on time estimates, environment description (working directory, platform, shell, OS version, date) and the model name. Only the model name was used, for this report.",
    "System reminder attached automatically to the message, containing the user's e-mail address. Ignored."
  ],
  "assumptions": [
    "LINQ inequality over a nullable reference: NHibernate joins d.Parent and d.Parent.Parent with inner joins, because the condition cannot become true for a missing parent. Departments without a parent (or without a grandparent in FindDepartmentsWithOtherGrandparent) are therefore not returned.",
    "FindDepartmentsBesideBranch: ParentDepartmentId is mapped as nullable, so NHibernate adds 'or ... is null' to the inequality. Children of a root department are returned, root departments themselves are not.",
    "FindDepartmentsNotUnder: for a null parentName NHibernate writes 'is not null', which returns every department that has a parent. The SQL does the same, so the parameter is declared as string?.",
    "HQL arithmetic: NHibernate types an Int32 combined with the mapped Decimal(18,4) as Int32, because a decimal type with its own precision and scale is not equal to NHibernateUtil.Decimal. max() keeps Int32 and sum() turns it into Int64. The value is read with Convert.ToInt32 or Convert.ToInt64, which round half to even. Total, TopLineValue and Installment are therefore whole numbers, returned here as INT, and as BIGINT for the sum.",
    "The four points above come from memory of how NHibernate works and were not checked by running it. If the source returns unrounded decimals for the HQL queries, the rounding expression in FindLineTotals, FindOrderTotals, FindTopLineValues and FindInstallments has to be removed.",
    "Shop.hbm.xml has no file of its own in the translation: Dapper has no mapping file, the property names equal the column names, and the table names and the schema stand in the SQL texts.",
    "ShopDepartment.Parent is a navigation and not a column, so it is not in the entity class; the queries express it as a join on ParentDepartmentId. The virtual modifiers, [Serializable], Equals and GetHashCode served NHibernate and were dropped.",
    "No source query has an order by, so the row order is unspecified in the source and in the translation.",
    "The query classes carry the suffix Query, because a C# method cannot have the name of its enclosing class. The method names are those of the source queries."
  ]
}
```