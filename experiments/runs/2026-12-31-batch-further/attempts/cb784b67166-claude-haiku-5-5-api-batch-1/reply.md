FILE: Shop.cs | CSharpEntity
```csharp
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

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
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

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber);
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

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber)
            && Equals(AllocationId, other.AllocationId);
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
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON p.[DepartmentId] = d.[ParentDepartmentId]
WHERE p.[Name] <> N'Tools';";

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON p.[DepartmentId] = d.[ParentDepartmentId]
WHERE p.[Name] <> @parentName;";

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
    private const string Sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON p.[DepartmentId] = d.[ParentDepartmentId]
WHERE p.[ParentDepartmentId] <> @departmentId;";

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).ToList();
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
using Dapper;
using System.Data;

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
WHERE g.[Name] <> N'Tools';";

    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Implicit joins generated by navigating d.Parent (and d.Parent.Parent) in a LINQ where clause are inner joins, as in HQL. Departments without a parent (roots) therefore do not appear in FindDepartmentsNotUnderTools, FindDepartmentsNotUnder, FindDepartmentsBesideBranch and FindDepartmentsWithOtherGrandparent; the SQL uses INNER JOIN to reproduce this.",
    "NHibernate's != is emitted as a plain <> without null-safe handling, so rows whose compared value is NULL (for example a grandparent whose ParentDepartmentId is NULL in FindDepartmentsBesideBranch) are excluded; the SQL reproduces this with <>.",
    "In FindDepartmentsBesideBranch, d.Parent.ParentDepartmentId is the ParentDepartmentId column of the parent row (a joined column), not of the department row.",
    "In FindDepartmentsWithOtherGrandparent, d.Parent.Parent.Name is the Name of the grandparent row, reached through two inner joins on ParentDepartmentId = DepartmentId.",
    "The string literal 'Tools' is written as the N'Tools' literal in T-SQL; the NHibernate parameter for it is equivalent under the database collation SQL_Latin1_General_CP1_CI_AS.",
    "String parameter parentName is passed as a string (nvarchar) by Dapper; a null value would give no rows, as in NHibernate.",
    "Dapper sends int departmentId as a 32-bit integer parameter.",
    "The mapping file Shop.hbm.xml has no Dapper counterpart and produces no output file; the table, schema and column mapping is carried by the SQL text, which uses [{{schema}}] for every table.",
    "The entity classes are plain: virtual modifiers and NHibernate-specific mapping are removed; the Equals and GetHashCode overrides of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are kept as they are in the input.",
    "The many-to-one navigation property Parent of ShopDepartment is dropped, because the entity rule names properties after columns and Parent reads no column.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns map to nullable C# types (string?, int?).",
    "Each query class name carries a Query suffix (for example FindLineTotalsQuery), because a class cannot have the same name as its method. Each query file is named after the source query, with the extension .cs.",
    "The query methods return List<dynamic> built with Query<dynamic>(...).ToList(); the source queries have no ORDER BY, so no ORDER BY is added and row order is unspecified; rows are comparable as multisets.",
    "The column names of the projections are the aliases of the HQL select lists and the member names of the LINQ anonymous types, written in brackets in the SQL.",
    "Result types: int * decimal(18,4) gives decimal(29,4) in SQL Server, SUM gives decimal(38,4), MAX gives decimal(29,4), and p.UnitPrice / 4 gives decimal(29,15); all are read as decimal and compared by value. Values are assumed small enough for System.Decimal range.",
    "The HQL integer literal 4 is an integer, so the division is a decimal division on the decimal column.",
    "The source queries use no transaction, no timeout and no session settings; the translation adds none and relies on the caller's environment."
  ]
}
```