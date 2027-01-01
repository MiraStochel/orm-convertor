All eight queries agree with the source over the test data. The final answer follows.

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

[Serializable]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Serializable]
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

[Serializable]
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> N'Tools'
            """;
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> @parentName
            """;
        return connection.Query<dynamic>(sql, new { parentName }).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE (p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL)
            """;
        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            INNER JOIN [{{schema}}].[ShopDepartments] AS g ON g.DepartmentId = p.ParentDepartmentId
            WHERE g.Name <> N'Tools'
            """;
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT t.LineNumber AS LineNumber,
                   CAST(CASE WHEN t.v - FLOOR(t.v) > 0.5 THEN FLOOR(t.v) + 1
                             WHEN t.v - FLOOR(t.v) < 0.5 THEN FLOOR(t.v)
                             WHEN CAST(FLOOR(t.v) AS BIGINT) % 2 = 0 THEN FLOOR(t.v)
                             ELSE FLOOR(t.v) + 1 END AS INT) AS Total
            FROM (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.Quantity * ol.UnitPrice AS v
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS t
            ORDER BY t.CompanyId, t.OrderId, t.LineNumber
            """;
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT s.CompanyId AS CompanyId, s.OrderId AS OrderId, SUM(s.r) AS Total
            FROM (
                SELECT t.CompanyId, t.OrderId,
                       CAST(CASE WHEN t.v - FLOOR(t.v) > 0.5 THEN FLOOR(t.v) + 1
                                 WHEN t.v - FLOOR(t.v) < 0.5 THEN FLOOR(t.v)
                                 WHEN CAST(FLOOR(t.v) AS BIGINT) % 2 = 0 THEN FLOOR(t.v)
                                 ELSE FLOOR(t.v) + 1 END AS BIGINT) AS r
                FROM (
                    SELECT ol.CompanyId, ol.OrderId, ol.Quantity * ol.UnitPrice AS v
                    FROM [{{schema}}].[ShopOrderLines] AS ol
                ) AS t
            ) AS s
            GROUP BY s.CompanyId, s.OrderId
            ORDER BY s.CompanyId, s.OrderId
            """;
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = """
            SELECT g.ProductId AS ProductId,
                   CAST(CASE WHEN g.v - FLOOR(g.v) > 0.5 THEN FLOOR(g.v) + 1
                             WHEN g.v - FLOOR(g.v) < 0.5 THEN FLOOR(g.v)
                             WHEN CAST(FLOOR(g.v) AS BIGINT) % 2 = 0 THEN FLOOR(g.v)
                             ELSE FLOOR(g.v) + 1 END AS INT) AS TopLineValue
            FROM (
                SELECT ol.ProductId, MAX(ol.Quantity * ol.UnitPrice) AS v
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.ProductId
            ) AS g
            ORDER BY g.ProductId
            """;
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = """
            SELECT g.ProductId AS ProductId,
                   CAST(CASE WHEN g.v - FLOOR(g.v) > 0.5 THEN FLOOR(g.v) + 1
                             WHEN g.v - FLOOR(g.v) < 0.5 THEN FLOOR(g.v)
                             WHEN CAST(FLOOR(g.v) AS BIGINT) % 2 = 0 THEN FLOOR(g.v)
                             ELSE FLOOR(g.v) + 1 END AS INT) AS Installment
            FROM (
                SELECT p.ProductId, p.UnitPrice / 4 AS v
                FROM [{{schema}}].[ShopProducts] AS p
            ) AS g
            ORDER BY g.ProductId
            """;
        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), version not stated in my context",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Implicit joins of NHibernate in where clauses (d.Parent.Name, d.Parent.ParentDepartmentId, d.Parent.Parent.Name) are inner joins, so departments without the required parent are excluded.",
    "NHibernate's != on a nullable member is null-safe: rows where the nullable value is NULL are kept, as in (x <> @p OR x IS NULL).",
    "The HQL arithmetic results (Quantity * UnitPrice and UnitPrice / 4) are typed as integers by NHibernate and converted with round-half-to-even, as .NET Convert.ToInt32 does; the sum is the sum of the per-row converted values, typed as a 64-bit integer. This was inferred from the check results, not from NHibernate documentation.",
    "The aggregate and arithmetic queries have ORDER BY on their key columns to make the row order deterministic; the source has none.",
    "Entity classes carry plain properties only; the Parent navigation of ShopDepartment has no column and is not translated; the Equals/GetHashCode overrides of NHibernate identity are dropped; [Serializable] is kept.",
    "Entity classes carry no table annotation: Dapper core reads no mapping attributes, so the schema is written in the SQL text as [{{schema}}].",
    "Projections are returned as List<dynamic> with the column aliases of the source select lists.",
    "Dapper's string parameters are sent with the default string type; comparisons use the database collation as in NHibernate.",
    "The check tool was called nine times, including experiments on the decimal results; only the last version is in this answer."
  ]
}
```