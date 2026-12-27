FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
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
    public string Description { get; set; } = "";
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
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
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
    public string Name { get; set; } = "";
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
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        // The inner join leaves out departments without a parent, as the source query does.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> N'Tools'
            """;

        return connection.Query<dynamic>(sql).ToList();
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
        // NHibernate types Int32 * Decimal(18,4) as Int32 in HQL and converts the value
        // with Convert.ToInt32, which rounds halves to the even neighbour.
        const string sql = """
            SELECT
                ol.[LineNumber] AS [LineNumber],
                CAST(CASE WHEN ABS(t.[Exact] % 1) = 0.5
                          THEN 2 * ROUND(t.[Exact] / 2, 0)
                          ELSE ROUND(t.[Exact], 0)
                     END AS INT) AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            CROSS APPLY (VALUES (ol.[Quantity] * ol.[UnitPrice])) AS t([Exact])
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        // The inner join leaves out departments without a parent, as the source query does.
        // A null parentName turns the source condition into "is not null", true for every parent.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> @parentName
               OR @parentName IS NULL
            """;

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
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
        // NHibernate types the product as Int32 and its sum as Int64: the exact sum is
        // converted with Convert.ToInt64, which rounds halves to the even neighbour.
        const string sql = """
            SELECT
                t.[CompanyId] AS [CompanyId],
                t.[OrderId] AS [OrderId],
                CAST(CASE WHEN ABS(t.[Exact] % 1) = 0.5
                          THEN 2 * ROUND(t.[Exact] / 2, 0)
                          ELSE ROUND(t.[Exact], 0)
                     END AS BIGINT) AS [Total]
            FROM (
                SELECT ol.[CompanyId], ol.[OrderId], SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Exact]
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        // The parent must exist (inner join), but a parent that is itself a root is kept:
        // NHibernate adds "or ... is null" for the nullable ParentDepartmentId.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[ParentDepartmentId] <> @departmentId
               OR p.[ParentDepartmentId] IS NULL
            """;

        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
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
        // NHibernate types the product, and so its maximum, as Int32: the exact maximum is
        // converted with Convert.ToInt32, which rounds halves to the even neighbour.
        const string sql = """
            SELECT
                t.[ProductId] AS [ProductId],
                CAST(CASE WHEN ABS(t.[Exact] % 1) = 0.5
                          THEN 2 * ROUND(t.[Exact] / 2, 0)
                          ELSE ROUND(t.[Exact], 0)
                     END AS INT) AS [TopLineValue]
            FROM (
                SELECT ol.[ProductId], MAX(ol.[Quantity] * ol.[UnitPrice]) AS [Exact]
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        // The inner joins leave out departments without a grandparent, as the source query does.
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId], d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            INNER JOIN [{{schema}}].[ShopDepartments] AS g
                ON g.[DepartmentId] = p.[ParentDepartmentId]
            WHERE g.[Name] <> N'Tools'
            """;

        return connection.Query<dynamic>(sql).ToList();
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
        // NHibernate types Decimal(18,4) / integer literal as Int32 in HQL and converts the
        // exact quotient with Convert.ToInt32, which rounds halves to the even neighbour.
        const string sql = """
            SELECT
                p.[ProductId] AS [ProductId],
                CAST(CASE WHEN ABS(t.[Exact] % 1) = 0.5
                          THEN 2 * ROUND(t.[Exact] / 2, 0)
                          ELSE ROUND(t.[Exact], 0)
                     END AS INT) AS [Installment]
            FROM [{{schema}}].[ShopProducts] AS p
            CROSS APPLY (VALUES (p.[UnitPrice] / 4)) AS t([Exact])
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
    "A system reminder with the user's e-mail address: supplied by the interface, ignored",
    "A system prompt with agent instructions (including a note on writing speed) and environment details (working directory, platform, shell, model name, date): supplied by the interface, not used for the translation; only the model name was used, in this report"
  ],
  "assumptions": [
    "FindLineTotals, FindTopLineValues, FindInstallments: assumed that the HQL arithmetic node of NHibernate 5.7.0 compares operand types with NHibernateUtil.Decimal by equality, that the mapped type Decimal with precision 18 and scale 4 is not equal to it, and that the result type therefore falls through to Int32 because the other operand (Quantity, or the literal 4) is Int32. The value is then read with Convert.ToInt32, which rounds to the nearest integer and halves to even. This is recalled from the NHibernate source, not verified for 5.7.0. If it does not hold, the source returns the unrounded decimal, and Total, TopLineValue and Installment here would be wrong wherever the exact value has a fraction, and would be int instead of decimal elsewhere; the remedy is to select the column [Exact] directly.",
    "FindOrderTotals: assumed the same Int32 typing of Quantity * UnitPrice, and in addition that HQL sum over an Int32-typed expression is typed Int64, so that the exact decimal sum is computed by the server and only then rounded (halves to even) to a 64-bit integer. If it does not hold, the source returns the unrounded decimal sum, and Total here would differ wherever the sum has a fraction.",
    "FindDepartmentsBesideBranch: assumed that the LINQ provider of NHibernate 5.7.0 joins d.Parent with an inner join for a != comparison with a non-null value, while adding 'or ParentDepartmentId is null' because that property is nullable. So departments whose parent is a root are returned, and departments without a parent are not. If the provider used a left join instead, the source would also return the departments without a parent; if it did not add the null check, the source would not return the departments whose parent is a root.",
    "FindDepartmentsNotUnderTools, FindDepartmentsNotUnder, FindDepartmentsWithOtherGrandparent: assumed that departments without a parent (or without a grandparent) are not returned. This holds if the provider uses inner joins, or if it adds no null check because Name is mapped not-null; only if both failed would the source also return those departments.",
    "Mapping of ShopDepartment, ShopOrder, ShopOrderLine, ShopOrderLineAllocation: the navigation property Parent is left out because it reads no column of its own (ParentDepartmentId carries the value) and Dapper would not fill it; the Equals and GetHashCode overrides are left out because they serve only NHibernate's composite identifiers. No query result depends on either."
  ]
}
```