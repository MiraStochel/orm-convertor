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
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    // NHibernate joins the parent with an inner join here: departments without a parent are not returned.
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.[DepartmentId] = d.[ParentDepartmentId]
WHERE p.[Name] <> N'Tools';";

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    // NHibernate types Int32 * Decimal(18,4) as Int32 and reads the value with Convert.ToInt32,
    // which rounds halves to the even neighbour; the CASE expression does the same.
    private const string Sql = @"
SELECT ol.[LineNumber] AS [LineNumber],
       CAST(CASE WHEN ABS(v.[Amount] % 1) = 0.5
                 THEN ROUND(v.[Amount] / 2, 0) * 2
                 ELSE ROUND(v.[Amount], 0)
            END AS INT) AS [Total]
FROM [{{schema}}].[ShopOrderLines] AS ol
CROSS APPLY (VALUES (ol.[Quantity] * ol.[UnitPrice])) AS v ([Amount]);";

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    // NHibernate joins the parent with an inner join here: departments without a parent are not returned.
    // A null parentName becomes "is not null" in NHibernate, which every joined parent satisfies.
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.[DepartmentId] = d.[ParentDepartmentId]
WHERE p.[Name] <> @parentName OR @parentName IS NULL;";

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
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
    // NHibernate types Int32 * Decimal(18,4) as Int32 and its sum as Int64; the exact sum is read with
    // Convert.ToInt64, which rounds halves to the even neighbour; the CASE expression does the same.
    private const string Sql = @"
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
) AS t;";

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    // NHibernate joins the parent with an inner join (departments without a parent are not returned)
    // and adds "or ... is null" for the nullable column of the joined parent.
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.[DepartmentId] = d.[ParentDepartmentId]
WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL;";

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).ToList();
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
    // NHibernate types Int32 * Decimal(18,4), and the max of it, as Int32 and reads the value with
    // Convert.ToInt32, which rounds halves to the even neighbour; the CASE expression does the same.
    private const string Sql = @"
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
) AS t;";

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    // NHibernate uses inner joins here: departments without a parent or a grandparent are not returned.
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.[DepartmentId] = d.[ParentDepartmentId]
INNER JOIN [{{schema}}].[ShopDepartments] AS g ON g.[DepartmentId] = p.[ParentDepartmentId]
WHERE g.[Name] <> N'Tools';";

    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    // NHibernate types Decimal(18,4) / Int32 literal as Int32 and reads the value with Convert.ToInt32,
    // which rounds halves to the even neighbour; the CASE expression does the same.
    private const string Sql = @"
SELECT p.[ProductId] AS [ProductId],
       CAST(CASE WHEN ABS(v.[Amount] % 1) = 0.5
                 THEN ROUND(v.[Amount] / 2, 0) * 2
                 ELSE ROUND(v.[Amount], 0)
            END AS INT) AS [Installment]
FROM [{{schema}}].[ShopProducts] AS p
CROSS APPLY (VALUES (p.[UnitPrice] / 4)) AS v ([Amount]);";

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
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of NHibernate 5.7.0 described here is from memory of its source and was not verified.",
    "LINQ '!=' through the many-to-one Parent: NHibernate's where-join detection turns the join into an inner join, because under SQL three-valued logic the comparison cannot be true for a missing parent. Departments without a parent (or, for FindDepartmentsWithOtherGrandparent, without a grandparent) are therefore not returned.",
    "FindDepartmentsBesideBranch: NHibernate adds 'or ... is null' for the nullable ParentDepartmentId of the joined parent, so departments whose parent is a root department are returned, while root departments themselves are not.",
    "FindDepartmentsNotUnder: a null parentName is translated by NHibernate to 'is not null', so the query then returns every department that has a parent; the parameter is declared as string?.",
    "HQL arithmetic: the mapping declares precision and scale, so UnitPrice has a Decimal(18,4) type instance different from NHibernateUtil.Decimal. The result type of an operation between it and an Int32 operand is then resolved as Int32. Total in FindLineTotals, TopLineValue and Installment are therefore returned as 32-bit integers, and the sum in FindOrderTotals as a 64-bit integer.",
    "NHibernate converts those decimal results with Convert.ToInt32 / Convert.ToInt64, which round halves to even; the SQL reproduces this on the exact decimal result, after the aggregation where there is one.",
    "No query has an ORDER BY in the source, so none was added and the row order is not defined.",
    "The navigation property ShopDepartment.Parent was left out of the entity because it is not a column and Dapper does not fill it; ParentDepartmentId is kept. The virtual modifiers, [Serializable] and the Equals/GetHashCode overrides, which served NHibernate proxies and composite identifiers, were left out as well.",
    "The static classes carry the suffix 'Query' because a C# method cannot have the name of its enclosing class; the methods keep the names of the source queries."
  ]
}
```