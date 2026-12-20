FILE: Shop.cs | CSharpEntity
```csharp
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS d
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> N'Tools'
               OR p.[Name] IS NULL
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   ol.[Quantity] * ol.[UnitPrice] AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> @parentName
               OR (p.[Name] IS NULL AND @parentName IS NOT NULL)
               OR (p.[Name] IS NOT NULL AND @parentName IS NULL)
            """;

        return connection.Query(sql, new { parentName }).ToList();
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
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId] AS [CompanyId],
                   ol.[OrderId] AS [OrderId],
                   SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[CompanyId], ol.[OrderId]
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[ParentDepartmentId] <> @departmentId
               OR p.[ParentDepartmentId] IS NULL
            """;

        return connection.Query(sql, new { departmentId }).ToList();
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
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[ProductId] AS [ProductId],
                   MAX(ol.[Quantity] * ol.[UnitPrice]) AS [TopLineValue]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            LEFT OUTER JOIN [{{schema}}].[ShopDepartments] AS gp
                ON gp.[DepartmentId] = p.[ParentDepartmentId]
            WHERE gp.[Name] <> N'Tools'
               OR gp.[Name] IS NULL
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   p.[UnitPrice] / 4 AS [Installment]
            FROM [{{schema}}].[ShopProducts] AS p
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically supplied a 'userEmail' context item (the user's email address, treated as private and not repeated here); it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, date); it was ignored and not used in the translation."
  ],
  "assumptions": [
    "NHibernate 5.7 LINQ translates member access through the nullable many-to-one 'Parent' in a Where clause as LEFT OUTER JOIN (WhereJoinDetector), because the '!=' comparison can be true when the association is null, and it adds C#-style null semantics ('or ... is null') since the path goes through a nullable association. The translations therefore use LEFT OUTER JOIN plus explicit IS NULL handling, so departments without a parent (or without a grandparent) are included.",
    "FindDepartmentsNotUnder emulates C# '!=' null semantics for the parameter: a row matches when both values are non-null and differ, or exactly one of them is null. When parentName is null this returns departments that have a parent, matching NHibernate's 'is not null' translation.",
    "FindDepartmentsBesideBranch compares the parent's ParentDepartmentId column (not the department's own column) with departmentId, treating a null value (no parent, or a root parent) as 'not equal', per lifted int? != int semantics.",
    "HQL arithmetic is emitted as the same T-SQL expressions (int * decimal(18,4), SUM, MAX, decimal / 4), so SQL Server yields the same decimal results that NHibernate reads as System.Decimal; Dapper's dynamic rows carry the same decimal values.",
    "No ORDER BY is added because the source queries have none; row comparison is assumed to be order-insensitive.",
    "Entity classes are plain POCOs: 'virtual' modifiers, [Serializable] attributes and the composite-key Equals/GetHashCode overrides were dropped because Dapper does not need them. The navigation property ShopDepartment.Parent was dropped because it reads no column of its own; the parent relationship is expressed with SQL joins on ParentDepartmentId.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; the parameter parentName is declared as 'string?' so a null value can be passed.",
    "Each query class is named '<QueryName>Query' because a C# member cannot have the same name as its enclosing type; the method keeps the query's name.",
    "String literal 'Tools' is written as N'Tools' and the string parameter is sent by Dapper as nvarchar, as NHibernate sends String parameters; comparisons follow the database collation in both cases."
  ]
}
```