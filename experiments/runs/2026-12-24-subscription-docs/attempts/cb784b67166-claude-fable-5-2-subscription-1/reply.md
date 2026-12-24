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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLineAllocation other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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

    // Navigation to the parent department (column ParentDepartmentId).
    // Dapper does not fill it; the queries join on ParentDepartmentId instead.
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
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> N'Tools' OR p.[Name] IS NULL
        """;

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    // NHibernate types "Quantity * UnitPrice" as Int32 and reads the decimal product with
    // Convert.ToInt32, which rounds midpoints to the even integer; the CASE reproduces that.
    private const string Sql = """
        SELECT t.[LineNumber] AS [LineNumber],
               CAST(CASE
                        WHEN ABS(t.[x] - ROUND(t.[x], 0, 1)) = 0.5
                            THEN ROUND(t.[x], 0, 1) + ROUND(t.[x], 0, 1) % 2
                        ELSE ROUND(t.[x], 0)
                    END AS INT) AS [Total]
        FROM (
            SELECT ol.[LineNumber] AS [LineNumber],
                   ol.[Quantity] * ol.[UnitPrice] AS [x]
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS t
        """;

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> @parentName OR p.[Name] IS NULL
        """;

    // NHibernate turns a comparison with a null value into "is not null".
    private const string SqlForNullParentName = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] IS NOT NULL
        """;

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        if (parentName is null)
        {
            return connection.Query(SqlForNullParentName).ToList();
        }

        return connection.Query(Sql, new { parentName }).ToList();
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
    // NHibernate types "Quantity * UnitPrice" as Int32, so sum(...) is typed Int64 and the
    // decimal sum is read with Convert.ToInt64 (midpoints round to the even integer).
    private const string Sql = """
        SELECT t.[CompanyId] AS [CompanyId],
               t.[OrderId] AS [OrderId],
               CAST(CASE
                        WHEN ABS(t.[x] - ROUND(t.[x], 0, 1)) = 0.5
                            THEN ROUND(t.[x], 0, 1) + ROUND(t.[x], 0, 1) % 2
                        ELSE ROUND(t.[x], 0)
                    END AS BIGINT) AS [Total]
        FROM (
            SELECT ol.[CompanyId] AS [CompanyId],
                   ol.[OrderId] AS [OrderId],
                   SUM(ol.[Quantity] * ol.[UnitPrice]) AS [x]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[CompanyId], ol.[OrderId]
        ) AS t
        """;

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL
        """;

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query(Sql, new { departmentId }).ToList();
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
    // NHibernate types "Quantity * UnitPrice" as Int32, max(...) keeps that type, and the
    // decimal maximum is read with Convert.ToInt32 (midpoints round to the even integer).
    private const string Sql = """
        SELECT t.[ProductId] AS [ProductId],
               CAST(CASE
                        WHEN ABS(t.[x] - ROUND(t.[x], 0, 1)) = 0.5
                            THEN ROUND(t.[x], 0, 1) + ROUND(t.[x], 0, 1) % 2
                        ELSE ROUND(t.[x], 0)
                    END AS INT) AS [TopLineValue]
        FROM (
            SELECT ol.[ProductId] AS [ProductId],
                   MAX(ol.[Quantity] * ol.[UnitPrice]) AS [x]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
        ) AS t
        """;

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        INNER JOIN [{{schema}}].[ShopDepartments] AS g
            ON g.[DepartmentId] = p.[ParentDepartmentId]
        WHERE g.[Name] <> N'Tools' OR g.[Name] IS NULL
        """;

    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    // NHibernate types "UnitPrice / 4" as Int32 (the literal 4 is Int32) and reads the decimal
    // quotient with Convert.ToInt32, which rounds midpoints to the even integer.
    private const string Sql = """
        SELECT t.[ProductId] AS [ProductId],
               CAST(CASE
                        WHEN ABS(t.[x] - ROUND(t.[x], 0, 1)) = 0.5
                            THEN ROUND(t.[x], 0, 1) + ROUND(t.[x], 0, 1) % 2
                        ELSE ROUND(t.[x], 0)
                    END AS INT) AS [Installment]
        FROM (
            SELECT p.[ProductId] AS [ProductId],
                   p.[UnitPrice] / 4 AS [x]
            FROM [{{schema}}].[ShopProducts] AS p
        ) AS t
        """;

    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    "A system reminder attached by the interface that contains the user's e-mail address; ignored and not used in the answer.",
    "Environment information attached by the interface (working directory, platform, shell, operating system, current date, model name); ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of NHibernate 5.7.0 described below is recalled from knowledge of its source and was not verified.",
    "Shop.hbm.xml has no file of its own: its table, schema and column mapping is carried by the entity classes in Shop.cs and by the SQL texts of the query files.",
    "ShopDepartment keeps the navigation property Parent (rule 5) as a nullable property that Dapper never fills; the Equals/GetHashCode overrides and [Serializable] of the composite-key classes are kept, and 'virtual' is dropped.",
    "Each query class is named <QueryName>Query because C# forbids a method with the name of its enclosing class; the method carries the query name.",
    "LINQ queries, join type: NHibernate's WhereJoinDetector treats '!=' against a non-null value with naive null propagation, so the navigations d.Parent and d.Parent.Parent become INNER JOINs. Departments without a parent (or grandparent, in FindDepartmentsWithOtherGrandparent) are therefore not returned. If NHibernate 5.7.0 uses LEFT OUTER JOINs here, these four queries would additionally return those rows.",
    "LINQ queries, inequality: NHibernate renders 'x != value' on a nullable expression as 'x <> value or x is null'. In FindDepartmentsBesideBranch, departments whose parent has ParentDepartmentId NULL are therefore returned. For the NOT NULL column Name the extra 'is null' test is kept but changes no result.",
    "FindDepartmentsNotUnder with a null parentName: NHibernate would generate 'Name is not null' with the same inner join, and the method does the same; a non-null argument is the expected case.",
    "The constant \"Tools\" is written as the literal N'Tools' rather than a parameter; NHibernate sends it as an nvarchar parameter, and the comparison is the same under the column collation.",
    "HQL queries, result types: UnitPrice is mapped as Decimal with precision 18 and scale 4, which is a type instance different from NHibernateUtil.Decimal. NHibernate's HQL arithmetic node compares operand types by reference, so with an Int32 operand (Quantity, or the literal 4) it types the expression as Int32. Hence Total in FindLineTotals, TopLineValue and Installment are returned as Int32, and sum(...) in FindOrderTotals as Int64.",
    "HQL queries, rounding: NHibernate reads those decimal results with Convert.ToInt32 / Convert.ToInt64, which round midpoints to the even integer. The SQL reproduces that rounding and casts to INT / BIGINT so the dynamic rows carry int / long values. If NHibernate 5.7.0 types these expressions as Decimal instead, the four HQL translations would have to return the unrounded decimal expressions.",
    "The source queries have no ORDER BY, so the row order is unspecified in both the source and the translation; it is assumed the comparison does not depend on row order.",
    "No command timeout, transaction or type handler is set; the caller's connection and Dapper defaults are used as given.",
    "The using directives for System.Collections.Generic and System.Linq are repeated in each query file although the caller supplies them implicitly; this is harmless."
  ]
}
```