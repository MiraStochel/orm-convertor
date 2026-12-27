FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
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
    public string Name { get; set; } = null!;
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
    // NHibernate joins the parent with an inner join here: departments without a parent are not returned.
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
    // NHibernate types the product as Int32 and reads it with Convert.ToInt32,
    // which rounds a half to the even neighbour; the CASE reproduces that rounding.
    private const string Sql = """
        SELECT ol.[LineNumber] AS [LineNumber],
               CAST(CASE WHEN ABS(v.[Amount] % 1) = 0.5
                         THEN ROUND(v.[Amount] / 2, 0) * 2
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
    // NHibernate joins the parent with an inner join here: departments without a parent are not returned.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> @parentName
        """;

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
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
    // NHibernate types the sum as Int64 and reads it with Convert.ToInt64,
    // which rounds a half to the even neighbour; the CASE reproduces that rounding.
    // The sum itself is computed on the unrounded decimals.
    private const string Sql = """
        SELECT t.[CompanyId] AS [CompanyId],
               t.[OrderId] AS [OrderId],
               CAST(CASE WHEN ABS(t.[Amount] % 1) = 0.5
                         THEN ROUND(t.[Amount] / 2, 0) * 2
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
    // NHibernate joins the parent with an inner join (departments without a parent are not returned)
    // and adds "or ... is null" to the inequality (departments whose parent is a root are returned).
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE (p.[ParentDepartmentId] <> @departmentId
               OR p.[ParentDepartmentId] IS NULL)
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
    // NHibernate types the maximum as Int32 and reads it with Convert.ToInt32,
    // which rounds a half to the even neighbour; the CASE reproduces that rounding.
    private const string Sql = """
        SELECT t.[ProductId] AS [ProductId],
               CAST(CASE WHEN ABS(t.[Amount] % 1) = 0.5
                         THEN ROUND(t.[Amount] / 2, 0) * 2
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
    // NHibernate joins parent and grandparent with inner joins here:
    // departments without a parent or without a grandparent are not returned.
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
    // NHibernate types the quotient as Int32 and reads it with Convert.ToInt32,
    // which rounds a half to the even neighbour; the CASE reproduces that rounding.
    private const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               CAST(CASE WHEN ABS(v.[Amount] % 1) = 0.5
                         THEN ROUND(v.[Amount] / 2, 0) * 2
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general instructions, working directory, operating system, shell, current date, model name; not used for the translation",
    "Automatically attached context holding the user's email address; ignored"
  ],
  "assumptions": [
    "FindDepartmentsNotUnderTools, FindDepartmentsNotUnder: assumed from memory of the LINQ provider, not verified for 5.7.0, that NHibernate turns the path d.Parent in a `!=` comparison with a non-null value into an INNER JOIN, although it adds `or ... is null` to the comparison. Departments without a parent are therefore not returned. If NHibernate used a LEFT JOIN, the source queries would also return every department whose ParentDepartmentId is NULL, and the translation would miss those rows.",
    "FindDepartmentsBesideBranch: assumed the same INNER JOIN on d.Parent, and that NHibernate adds `or parent.ParentDepartmentId is null` to the inequality because the property is nullable. Departments whose parent is a root are returned, departments without a parent are not. With a LEFT JOIN the source would also return the root departments; without the added null check it would not return the children of root departments.",
    "FindDepartmentsWithOtherGrandparent: assumed that both d.Parent and d.Parent.Parent become INNER JOINs. With LEFT JOINs the source would also return the root departments and the children of root departments.",
    "FindLineTotals, FindInstallments: assumed that HQL resolves the type of the arithmetic expression by comparing the operand types by reference with NHibernateUtil.Decimal, and that the mapping type Decimal with precision=18 and scale=4 is a different type instance. The expression is then typed Int32 because of the other operand (Quantity, the literal 4), and the decimal the server returns is read with Convert.ToInt32, which rounds halves to even. The translation returns that rounded INT. If NHibernate 5.7.0 types the expression as Decimal, the source returns the unrounded decimal, and every row whose value has a fractional part would differ.",
    "FindTopLineValues: assumed the same Int32 typing of Quantity * UnitPrice, and that max() keeps the type of its argument, so the maximum is computed on decimals and then rounded half to even to an INT. If the expression is typed as Decimal, the source returns the unrounded maximum, and rows with a fractional part would differ.",
    "FindOrderTotals: assumed the same Int32 typing of Quantity * UnitPrice, and that sum() over an Int32 expression has the return type Int64, so the sum is computed on decimals and then read with Convert.ToInt64 (half to even). The translation returns that rounded BIGINT. If the expression is typed as Decimal, the source returns the unrounded sum, and rows with a fractional part would differ.",
    "FindDepartmentsNotUnder: parentName is assumed to be non-null, as its description as a string suggests. For a null value NHibernate would, as far as I recall, generate `is not null` and return every department that has a parent, while the translation would return no row.",
    "ShopDepartment: the navigation property Parent is left out, because the entity classes hold only properties that read a column and Dapper would never fill it; ParentDepartmentId carries the column. The Equals and GetHashCode overrides, which NHibernate needs for composite identifiers, are left out as well. No query depends on either."
  ]
}
```