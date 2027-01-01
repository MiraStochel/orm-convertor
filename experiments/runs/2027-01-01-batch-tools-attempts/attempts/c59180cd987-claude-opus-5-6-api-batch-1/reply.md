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
    // NHibernate reads Int32 * Decimal(18,4) as Int32, rounding half to even.
    private const string Sql = """
        SELECT
            t.[LineNumber] AS [LineNumber],
            CAST(CASE
                WHEN ABS(t.[RawValue] % 1) = 0.5 THEN 2 * ROUND(t.[RawValue] / 2, 0)
                ELSE ROUND(t.[RawValue], 0)
            END AS INT) AS [Total]
        FROM (
            SELECT
                ol.[LineNumber],
                ol.[Quantity] * ol.[UnitPrice] AS [RawValue]
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS t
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
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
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
    // NHibernate types the product as Int32 and its sum as Int64: the exact decimal sum
    // is computed by the server and then rounded half to even.
    private const string Sql = """
        SELECT
            t.[CompanyId] AS [CompanyId],
            t.[OrderId] AS [OrderId],
            CAST(CASE
                WHEN ABS(t.[RawValue] % 1) = 0.5 THEN 2 * ROUND(t.[RawValue] / 2, 0)
                ELSE ROUND(t.[RawValue], 0)
            END AS BIGINT) AS [Total]
        FROM (
            SELECT
                ol.[CompanyId],
                ol.[OrderId],
                SUM(ol.[Quantity] * ol.[UnitPrice]) AS [RawValue]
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
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[ParentDepartmentId] <> @departmentId
           OR p.[ParentDepartmentId] IS NULL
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
    // NHibernate reads max(Int32 * Decimal(18,4)) as Int32, rounding half to even.
    private const string Sql = """
        SELECT
            t.[ProductId] AS [ProductId],
            CAST(CASE
                WHEN ABS(t.[RawValue] % 1) = 0.5 THEN 2 * ROUND(t.[RawValue] / 2, 0)
                ELSE ROUND(t.[RawValue], 0)
            END AS INT) AS [TopLineValue]
        FROM (
            SELECT
                ol.[ProductId],
                MAX(ol.[Quantity] * ol.[UnitPrice]) AS [RawValue]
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
    // NHibernate reads Decimal(18,4) / Int32 as Int32, rounding half to even.
    private const string Sql = """
        SELECT
            t.[ProductId] AS [ProductId],
            CAST(CASE
                WHEN ABS(t.[RawValue] % 1) = 0.5 THEN 2 * ROUND(t.[RawValue] / 2, 0)
                ELSE ROUND(t.[RawValue], 0)
            END AS INT) AS [Installment]
        FROM (
            SELECT
                p.[ProductId],
                p.[UnitPrice] / 4 AS [RawValue]
            FROM [{{schema}}].[ShopProducts] AS p
        ) AS t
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it had no bearing on the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the NHibernate behaviour described here is from memory of its implementation.",
    "HQL arithmetic: UnitPrice is mapped with precision 18 and scale 4, so its type is not the same as NHibernate's default Decimal type. An operation between it and an Int32 is therefore taken to be typed Int32. FindLineTotals, FindTopLineValues and FindInstallments return INT and FindOrderTotals returns BIGINT (sum of an Int32 expression is Int64). If NHibernate 5.7.0 instead types these expressions as Decimal, the unrounded RawValue column would be the right result.",
    "NHibernate converts the decimal the server returns with Convert.ToInt32 or Convert.ToInt64, which round half to even. The SQL reproduces this on the final value, after SUM or MAX and not per line.",
    "LINQ inequality on Parent.Name and Parent.Parent.Name: Name is mapped not-null, so NHibernate emits a plain <> without an IS NULL alternative. Departments without the parent or grandparent are not returned.",
    "FindDepartmentsBesideBranch: ParentDepartmentId is mapped nullable, so NHibernate adds OR ... IS NULL, and it is assumed to join Parent with an inner join. Departments whose parent is a root are returned; root departments themselves are not.",
    "parentName is never null, as its declared type string says.",
    "The Parent navigation property of ShopDepartment is omitted because it reads no column of its own; the queries express it as joins. The Equals and GetHashCode overrides and the virtual and Serializable markers are omitted because they served NHibernate only.",
    "Row order is not significant, because no source query has an order by.",
    "Each query class is named after its query with the suffix Query, because a class cannot contain a method with its own name."
  ]
}
```