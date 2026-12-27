FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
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
    public string Description { get; set; } = "";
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
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = "";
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
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON p.[DepartmentId] = d.[ParentDepartmentId]
WHERE p.[Name] <> N'Tools' OR p.[Name] IS NULL;";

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
    private const string Sql = @"
SELECT ol.[LineNumber] AS [LineNumber],
       ol.[Quantity] * ol.[UnitPrice] AS [Total]
FROM [{{schema}}].[ShopOrderLines] AS ol;";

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
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON p.[DepartmentId] = d.[ParentDepartmentId]
WHERE p.[Name] <> @parentName OR p.[Name] IS NULL;";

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
    private const string Sql = @"
SELECT ol.[CompanyId] AS [CompanyId],
       ol.[OrderId] AS [OrderId],
       SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Total]
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.[CompanyId], ol.[OrderId];";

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
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON p.[DepartmentId] = d.[ParentDepartmentId]
WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL;";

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
    private const string Sql = @"
SELECT ol.[ProductId] AS [ProductId],
       MAX(ol.[Quantity] * ol.[UnitPrice]) AS [TopLineValue]
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.[ProductId];";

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
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON p.[DepartmentId] = d.[ParentDepartmentId]
INNER JOIN [{{schema}}].[ShopDepartments] AS g
    ON g.[DepartmentId] = p.[ParentDepartmentId]
WHERE g.[Name] <> N'Tools' OR g.[Name] IS NULL;";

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
    private const string Sql = @"
SELECT p.[ProductId] AS [ProductId],
       p.[UnitPrice] / 4 AS [Installment]
FROM [{{schema}}].[ShopProducts] AS p;";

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
    "System prompt of the interface (Claude Agent SDK): agent identity, a note on writing speed and time estimates, model name, current date; not used for the translation",
    "Environment details supplied by the interface: working directory, operating system, shell, file-handling guidance; not used for the translation",
    "The user's email address, supplied by the interface as context; not used"
  ],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of NHibernate 5.7.0 is stated from knowledge of its LINQ and HQL translation, not verified.",
    "NHibernate LINQ joins an association path that is compared with != to a non-null value in the where clause by INNER JOIN, so departments without a parent (or without a grandparent) are not returned.",
    "NHibernate LINQ renders != between a property and a non-null value as (property <> value OR property IS NULL). FindDepartmentsBesideBranch therefore returns departments whose parent exists but has a NULL ParentDepartmentId. For the NOT NULL column Name the IS NULL branch has no effect and is kept for fidelity.",
    "parentName is never null, as its type is a non-nullable string. For a null value NHibernate would render IS NOT NULL instead, which this translation does not reproduce.",
    "NHibernate types Quantity * UnitPrice, its SUM and MAX, and UnitPrice / 4 as Decimal, so the decimal values of SQL Server are returned without cast or rounding.",
    "No source query has an ordering, so none was added and row order is not significant.",
    "The navigation property ShopDepartment.Parent was omitted because it reads no column of its own; the queries express it as a join and ParentDepartmentId remains.",
    "The virtual modifiers, [Serializable] and the Equals/GetHashCode overrides served NHibernate proxies and composite identifiers and were omitted from the plain entity classes; non-nullable strings are initialised to an empty string.",
    "Each query class is named after its query with the suffix Query, because a C# method cannot have the name of its enclosing class; the method keeps the query name."
  ]
}
```