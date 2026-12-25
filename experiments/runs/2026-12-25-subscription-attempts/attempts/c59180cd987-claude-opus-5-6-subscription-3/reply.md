FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public ShopDepartment? Parent { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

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
    // The source query inner-joins the parent, so root departments are not returned.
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
    // NHibernate types Int32 * Decimal(18,4) as Int32 and reads it with Convert.ToInt32,
    // which rounds half to even; the CASE expression reproduces that rounding.
    private const string Sql = """
        SELECT
            ol.[LineNumber] AS [LineNumber],
            CAST(CASE WHEN ABS(v.[Value] % 2) = 0.5
                      THEN ROUND(v.[Value], 0, 1)
                      ELSE ROUND(v.[Value], 0)
                 END AS INT) AS [Total]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        CROSS APPLY (SELECT ol.[Quantity] * ol.[UnitPrice] AS [Value]) AS v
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
    // The source query inner-joins the parent, so root departments are not returned.
    // For a null parentName the source query tests "Name is not null", which every parent satisfies.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> @parentName OR @parentName IS NULL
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
    // NHibernate types the product as Int32 and its sum as Int64; the decimal sum is computed by
    // the server and read with Convert.ToInt64, which rounds half to even.
    private const string Sql = """
        SELECT
            t.[CompanyId] AS [CompanyId],
            t.[OrderId] AS [OrderId],
            CAST(CASE WHEN ABS(t.[Value] % 2) = 0.5
                      THEN ROUND(t.[Value], 0, 1)
                      ELSE ROUND(t.[Value], 0)
                 END AS BIGINT) AS [Total]
        FROM (
            SELECT
                ol.[CompanyId],
                ol.[OrderId],
                SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Value]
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
    // The source query inner-joins the parent, so root departments are not returned;
    // a parent that is itself a root (ParentDepartmentId is null) does satisfy the inequality.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQuery
{
    // NHibernate types the product, and so its maximum, as Int32; the decimal maximum is computed
    // by the server and read with Convert.ToInt32, which rounds half to even.
    private const string Sql = """
        SELECT
            t.[ProductId] AS [ProductId],
            CAST(CASE WHEN ABS(t.[Value] % 2) = 0.5
                      THEN ROUND(t.[Value], 0, 1)
                      ELSE ROUND(t.[Value], 0)
                 END AS INT) AS [TopLineValue]
        FROM (
            SELECT
                ol.[ProductId],
                MAX(ol.[Quantity] * ol.[UnitPrice]) AS [Value]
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
    // The source query inner-joins parent and grandparent, so departments without a grandparent
    // are not returned.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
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
    // NHibernate types Decimal(18,4) / Int32 as Int32 and reads it with Convert.ToInt32,
    // which rounds half to even; the CASE expression reproduces that rounding.
    private const string Sql = """
        SELECT
            p.[ProductId] AS [ProductId],
            CAST(CASE WHEN ABS(v.[Value] % 2) = 0.5
                      THEN ROUND(v.[Value], 0, 1)
                      ELSE ROUND(v.[Value], 0)
                 END AS INT) AS [Installment]
        FROM [{{schema}}].[ShopProducts] AS p
        CROSS APPLY (SELECT p.[UnitPrice] / 4 AS [Value]) AS v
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt of the interface (Claude Agent SDK / Claude Code) with general instructions, among them one about time estimates; not used for the translation",
    "Environment details supplied by the interface: working directory, platform, shell, operating system version, current date, model name; only the model name was used, for this report",
    "The user's email address, attached automatically by the interface; ignored"
  ],
  "assumptions": [
    "Nothing was compiled or run; the statements about NHibernate 5.7.0 behaviour come from my knowledge of its source code and were not verified.",
    "LINQ '!=' through the many-to-one Parent: NHibernate's where-clause join detection treats a comparison with a missing association as null and therefore uses an inner join. Root departments are not returned by FindDepartmentsNotUnderTools, FindDepartmentsNotUnder and FindDepartmentsBesideBranch, and departments without a grandparent are not returned by FindDepartmentsWithOtherGrandparent.",
    "LINQ '!=' on a nullable column adds 'or column is null'. In FindDepartmentsBesideBranch this keeps the departments whose parent is itself a root. For the Name comparisons the addition has no effect, because the column is NOT NULL and the join is an inner join, so it is left out.",
    "A null parentName makes NHibernate generate 'Name is not null'; the SQL reproduces this with 'OR @parentName IS NULL', and the parameter is declared as string?.",
    "HQL arithmetic between an Int32 and a Decimal mapped with precision 18 and scale 4: the mapped type is a DecimalType(18,4) that is not equal to NHibernateUtil.Decimal, so NHibernate resolves the expression type to Int32. Total in FindLineTotals, TopLineValue and Installment are therefore returned as Int32, and the sum in FindOrderTotals as Int64. This is the least certain assumption: if NHibernate 5.7.0 resolves these expressions to Decimal, the four queries should return the unrounded decimal value.",
    "NHibernate reads those values with Convert.ToInt32 or Convert.ToInt64 on the decimal computed by the server, which rounds half to even; the CASE expression reproduces this in T-SQL, after the aggregation where there is one.",
    "No source query orders its rows, so the translations have no ORDER BY and the row order is taken as unspecified.",
    "ShopDepartment.Parent is kept as a plain property to preserve the property names; no column fills it and Dapper leaves it null.",
    "The Equals and GetHashCode overrides, the Serializable attributes and the virtual modifiers served NHibernate's composite identifiers and proxies and are left out, since plain classes were asked for.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable warnings.",
    "The class of each query file is named after the query with the suffix 'Query', because a C# class cannot contain a method of its own name."
  ]
}
```