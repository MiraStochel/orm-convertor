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
    public ShopDepartment? Parent { get; set; }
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = @"
SELECT d.[DepartmentId] AS [DepartmentId]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE p.[Name] <> N'Tools' OR p.[Name] IS NULL";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.[LineNumber] AS [LineNumber],
       CAST(CASE WHEN ABS(x.[v] - x.[t]) = 0.5
                 THEN x.[t] + x.[t] % 2
                 ELSE ROUND(x.[v], 0)
            END AS INT) AS [Total]
FROM [{{schema}}].[ShopOrderLines] AS ol
CROSS APPLY (SELECT ol.[Quantity] * ol.[UnitPrice] AS [v],
                    ROUND(ol.[Quantity] * ol.[UnitPrice], 0, 1) AS [t]) AS x";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE p.[Name] <> @parentName OR p.[Name] IS NULL OR @parentName IS NULL";

        return connection.Query(sql, new { parentName }).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT x.[CompanyId] AS [CompanyId],
       x.[OrderId] AS [OrderId],
       CAST(CASE WHEN ABS(x.[v] - x.[t]) = 0.5
                 THEN x.[t] + x.[t] % 2
                 ELSE ROUND(x.[v], 0)
            END AS BIGINT) AS [Total]
FROM (
    SELECT g.[CompanyId] AS [CompanyId],
           g.[OrderId] AS [OrderId],
           g.[v] AS [v],
           ROUND(g.[v], 0, 1) AS [t]
    FROM (
        SELECT ol.[CompanyId] AS [CompanyId],
               ol.[OrderId] AS [OrderId],
               CAST(SUM(ol.[Quantity] * ol.[UnitPrice]) AS DECIMAL(30, 4)) AS [v]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        GROUP BY ol.[CompanyId], ol.[OrderId]
    ) AS g
) AS x";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL";

        return connection.Query(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = @"
SELECT x.[ProductId] AS [ProductId],
       CAST(CASE WHEN ABS(x.[v] - x.[t]) = 0.5
                 THEN x.[t] + x.[t] % 2
                 ELSE ROUND(x.[v], 0)
            END AS INT) AS [TopLineValue]
FROM (
    SELECT g.[ProductId] AS [ProductId],
           g.[v] AS [v],
           ROUND(g.[v], 0, 1) AS [t]
    FROM (
        SELECT ol.[ProductId] AS [ProductId],
               MAX(ol.[Quantity] * ol.[UnitPrice]) AS [v]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        GROUP BY ol.[ProductId]
    ) AS g
) AS x";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON d.[ParentDepartmentId] = p.[DepartmentId]
INNER JOIN [{{schema}}].[ShopDepartments] AS g
    ON p.[ParentDepartmentId] = g.[DepartmentId]
WHERE g.[Name] <> N'Tools' OR g.[Name] IS NULL";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductId] AS [ProductId],
       CAST(CASE WHEN ABS(x.[v] - x.[t]) = 0.5
                 THEN x.[t] + x.[t] % 2
                 ELSE ROUND(x.[v], 0)
            END AS INT) AS [Installment]
FROM [{{schema}}].[ShopProducts] AS p
CROSS APPLY (SELECT p.[UnitPrice] / 4 AS [v],
                    ROUND(p.[UnitPrice] / 4, 0, 1) AS [t]) AS x";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface containing the user's e-mail address: ignored and not reproduced.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID): ignored, except that the model name and ID were used for the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of NHibernate 5.7.0 described below is reconstructed from memory of its source and is not verified.",
    "Shop.hbm.xml has no Dapper counterpart: its table, schema and column mapping is carried by the entity classes in Shop.cs and by the SQL texts, so no separate output file corresponds to it.",
    "Entity classes are plain: 'virtual', [Serializable] and the Equals/GetHashCode overrides that NHibernate needs for composite ids were dropped. ShopDepartment.Parent is kept as a property for name fidelity, but Dapper never populates it. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "LINQ queries with '!=' through d.Parent: assumed that NHibernate's WhereJoinDetector turns the join of the navigation into an INNER JOIN (an inequality on a navigated member cannot be true for an empty outer join in its model), while the HQL generator still emits 'x <> value or x is null'. So departments without a parent (or without a grandparent, in FindDepartmentsWithOtherGrandparent) are NOT returned. In FindDepartmentsBesideBranch, departments whose parent is a root (parent's ParentDepartmentId is NULL) ARE returned. If NHibernate in fact used LEFT JOINs here, the four department queries would additionally have to return the parentless rows.",
    "FindDepartmentsNotUnder: a null parentName is treated as NHibernate treats a null constant ('Parent.Name is not null'); for non-null values the SQL is 'p.Name <> @parentName OR p.Name IS NULL' over the inner join.",
    "HQL arithmetic: assumed that NHibernate types 'ol.Quantity * ol.UnitPrice' and 'p.UnitPrice / 4' as Int32, because the mapped Decimal(18,4) type is a precision-specific instance, not the NHibernateUtil.Decimal singleton that BinaryArithmeticOperatorNode compares against, so the Int32 operand or literal decides the type. The SQL value is then read with Convert.ToInt32 (round half to even). Accordingly sum(...) is typed Int64 (Convert.ToInt64 of the exact SQL sum) and max(...) Int32. If NHibernate in fact returned these as decimals, the four HQL queries would have to return the unrounded decimal values instead.",
    "That rounding is reproduced in T-SQL (round-half-to-even on the exact SQL result, then CAST to INT or BIGINT), so Total, TopLineValue and Installment come back as Int32, Int32 and Int32, and Total of FindOrderTotals as Int64. Values outside the integer range raise an error, as the source would throw.",
    "In FindOrderTotals the sum is cast to DECIMAL(30,4) before rounding to keep the intermediate decimal arithmetic exact; this only changes behaviour for sums far beyond the Int64 range, where the source fails as well.",
    "No ORDER BY is added: the source queries specify no order, so row order is assumed not to be compared, or to be compared after sorting.",
    "Each query class is named '<QueryName>Query', because a C# class cannot contain a member with the class's own name; the method carries the query name. Files are named after the query with the '.cs' extension.",
    "The constant \"Tools\" is written as the literal N'Tools' (NHibernate sends it as an nvarchar parameter; the comparison is equivalent). Tables are written as [{{schema}}].[Table]."
  ]
}
```