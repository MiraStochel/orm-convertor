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

    // Association over ParentDepartmentId; Dapper does not load it by itself.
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    // NHibernate inner-joins the parent here, so departments without a parent are not returned.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLineTotalsQuery
{
    // NHibernate types Int32 * Decimal(18,4) as Int32 and reads the value with Convert.ToInt32,
    // which rounds to the nearest integer, halves to the even one.
    private const string Sql = """
        SELECT ol.[LineNumber] AS [LineNumber],
               CAST(CASE WHEN ABS(v.[Amount] % 1) = 0.5
                         THEN ROUND(v.[Amount], 0, 1) + ROUND(v.[Amount], 0, 1) % 2
                         ELSE ROUND(v.[Amount], 0)
                    END AS INT) AS [Total]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        CROSS APPLY (SELECT ol.[Quantity] * ol.[UnitPrice] AS [Amount]) AS v
        """;

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    // NHibernate inner-joins the parent here, so departments without a parent are not returned.
    // For a null parameter it generates "Name is not null", which holds for every parent.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE (p.[Name] <> @parentName OR @parentName IS NULL)
        """;

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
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
    // NHibernate types the product as Int32 and its sum as Int64; the decimal sum is computed by the
    // server and then read with Convert.ToInt64, which rounds halves to the even integer.
    private const string Sql = """
        SELECT t.[CompanyId] AS [CompanyId],
               t.[OrderId] AS [OrderId],
               CAST(CASE WHEN ABS(t.[Amount] % 1) = 0.5
                         THEN ROUND(t.[Amount], 0, 1) + ROUND(t.[Amount], 0, 1) % 2
                         ELSE ROUND(t.[Amount], 0)
                    END AS BIGINT) AS [Total]
        FROM (
            SELECT ol.[CompanyId],
                   ol.[OrderId],
                   SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Amount]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[CompanyId], ol.[OrderId]
        ) AS t
        """;

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    // NHibernate inner-joins the parent and adds "or ... is null" for the nullable column:
    // children of a root department are returned, root departments themselves are not.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE (p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL)
        """;

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).ToList();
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
    // NHibernate types the product, and so its maximum, as Int32; the decimal maximum is computed by
    // the server and then read with Convert.ToInt32, which rounds halves to the even integer.
    private const string Sql = """
        SELECT t.[ProductId] AS [ProductId],
               CAST(CASE WHEN ABS(t.[Amount] % 1) = 0.5
                         THEN ROUND(t.[Amount], 0, 1) + ROUND(t.[Amount], 0, 1) % 2
                         ELSE ROUND(t.[Amount], 0)
                    END AS INT) AS [TopLineValue]
        FROM (
            SELECT ol.[ProductId],
                   MAX(ol.[Quantity] * ol.[UnitPrice]) AS [Amount]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
        ) AS t
        """;

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    // NHibernate inner-joins both levels, so departments without a grandparent are not returned.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        INNER JOIN [{{schema}}].[ShopDepartments] AS g
            ON g.[DepartmentId] = p.[ParentDepartmentId]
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindInstallmentsQuery
{
    // NHibernate types Decimal(18,4) / Int32 as Int32; the server divides as decimal and the value is
    // then read with Convert.ToInt32, which rounds halves to the even integer.
    private const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               CAST(CASE WHEN ABS(v.[Amount] % 1) = 0.5
                         THEN ROUND(v.[Amount], 0, 1) + ROUND(v.[Amount], 0, 1) % 2
                         ELSE ROUND(v.[Amount], 0)
                    END AS INT) AS [Installment]
        FROM [{{schema}}].[ShopProducts] AS p
        CROSS APPLY (SELECT p.[UnitPrice] / 4 AS [Amount]) AS v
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
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it had no effect on the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run; all statements about NHibernate 5.7.0 behaviour come from my knowledge of its source and were not verified.",
    "HQL arithmetic: the mapping gives UnitPrice precision 18 and scale 4, so its NHibernate type is a separate DecimalType instance that the HQL type resolution does not recognise as NHibernateUtil.Decimal. With an Int32 operand on the other side, the expression is therefore typed Int32. FindLineTotals, FindTopLineValues and FindInstallments thus return Int32 values, and FindOrderTotals returns Int64 because sum over Int32 is typed Int64.",
    "NHibernate reads those values with Convert.ToInt32 / Convert.ToInt64, which round to the nearest integer with halves to the even one. The SQL reproduces this rounding after the server has computed the decimal product, sum, maximum or quotient. If NHibernate typed these expressions as Decimal instead, the CASE and CAST would have to be replaced by the plain decimal expression.",
    "LINQ '!=' through the Parent association: NHibernate uses inner joins for a comparison with a non-null value, so departments without a parent (or without a grandparent in FindDepartmentsWithOtherGrandparent) are not returned.",
    "FindDepartmentsBesideBranch: NHibernate adds an 'is null' alternative for the nullable ParentDepartmentId of the joined parent, so children of root departments are returned.",
    "FindDepartmentsNotUnder: for a null parentName NHibernate generates 'Name is not null', so all departments with a parent are returned; the parameter is declared as string? and the SQL covers that case.",
    "No query has an ORDER BY in the source, so none was added and the row order is unspecified.",
    "The Equals/GetHashCode overrides, the virtual modifiers and the Serializable attributes were dropped, because they served NHibernate's composite keys and proxies and the entities are asked for as plain classes.",
    "ShopDepartment.Parent is kept as a property to preserve the names of the input; Dapper does not fill it and no query needs it.",
    "Each query class is named after its query with the suffix 'Query', because a C# class cannot contain a method with its own name."
  ]
}
```