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

public static class FindDepartmentsNotUnderToolsQueries
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> N'Tools'
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLineTotalsQueries
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.LineNumber AS LineNumber, CAST(ol.Quantity * ol.UnitPrice AS INT) AS Total
            FROM [{{schema}}].[ShopOrderLines] AS ol
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQueries
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> @parentName
            """;
        return connection.Query<dynamic>(sql, new { parentName }).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderTotalsQueries
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, CAST(SUM(ol.Quantity * ol.UnitPrice) AS INT) AS Total
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQueries
{
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE (p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL)
            """;
        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQueries
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.ProductId AS ProductId, CAST(MAX(ol.Quantity * ol.UnitPrice) AS INT) AS TopLineValue
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.ProductId
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQueries
{
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            INNER JOIN [{{schema}}].[ShopDepartments] AS g ON g.DepartmentId = p.ParentDepartmentId
            WHERE g.Name <> N'Tools'
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindInstallmentsQueries
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId,
                   CAST(ROUND(p.UnitPrice / 4, 0)
                        - CASE WHEN p.UnitPrice / 4 - FLOOR(p.UnitPrice / 4) = 0.5
                                AND ROUND(p.UnitPrice / 4, 0) % 2 = 1 THEN 1 ELSE 0 END AS INT) AS Installment
            FROM [{{schema}}].[ShopProducts] AS p
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Implicit many-to-one navigations in the LINQ where clauses (d.Parent.Name, d.Parent.ParentDepartmentId, d.Parent.Parent.Name) are translated as INNER JOIN, so departments without a parent are excluded.",
    "The nullable ParentDepartmentId (int?) compared with != keeps rows where it is NULL, following C# lifted comparison semantics; the SQL adds OR ... IS NULL.",
    "The HQL arithmetic results are read by the source as integers, not decimals: the Quantity * UnitPrice products and the MAX and SUM of them are truncated with CAST AS INT; the Installment division is rounded half to even when read as an integer. These choices were fixed by the checker's comparison of the source's rows, not by documentation.",
    "The entity classes omit the Parent navigation property of ShopDepartment, because it is not a column; the entity properties follow the column types, with nullable columns as nullable C# types.",
    "Each query class is named <QueryName>Queries and the method keeps the query name; the HQL queries return the aliases of their select lists as columns."
  ]
}
```