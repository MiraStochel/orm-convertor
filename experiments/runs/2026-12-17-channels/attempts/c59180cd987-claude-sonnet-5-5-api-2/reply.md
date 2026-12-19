FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = "";
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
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
        const string sql = @"
SELECT d.[DepartmentId] AS DepartmentId
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE p.[Name] <> N'Tools'";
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
        const string sql = @"
SELECT ol.[LineNumber] AS LineNumber, ol.[Quantity] * ol.[UnitPrice] AS Total
FROM [{{schema}}].[ShopOrderLines] AS ol";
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
        const string sql = @"
SELECT d.[DepartmentId] AS DepartmentId, d.[Name] AS Name
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE (p.[Name] <> @parentName
       OR (p.[Name] IS NULL AND @parentName IS NOT NULL)
       OR (p.[Name] IS NOT NULL AND @parentName IS NULL))";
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
        const string sql = @"
SELECT ol.[CompanyId] AS CompanyId, ol.[OrderId] AS OrderId, SUM(ol.[Quantity] * ol.[UnitPrice]) AS Total
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.[CompanyId], ol.[OrderId]";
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
        const string sql = @"
SELECT d.[DepartmentId] AS DepartmentId, d.[Name] AS Name
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE (p.[ParentDepartmentId] <> @departmentId
       OR (p.[ParentDepartmentId] IS NULL AND @departmentId IS NOT NULL)
       OR (p.[ParentDepartmentId] IS NOT NULL AND @departmentId IS NULL))";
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
        const string sql = @"
SELECT ol.[ProductId] AS ProductId, MAX(ol.[Quantity] * ol.[UnitPrice]) AS TopLineValue
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.[ProductId]";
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
        const string sql = @"
SELECT d.[DepartmentId] AS DepartmentId, d.[Name] AS Name
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON d.[ParentDepartmentId] = p.[DepartmentId]
INNER JOIN [{{schema}}].[ShopDepartments] AS g ON p.[ParentDepartmentId] = g.[DepartmentId]
WHERE g.[Name] <> N'Tools'";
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
        const string sql = @"
SELECT p.[ProductId] AS ProductId, p.[UnitPrice] / 4 AS Installment
FROM [{{schema}}].[ShopProducts] AS p";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tools, web access, files, memory, custom instructions or project context were used or supplied.",
    "Dapper has no mapping files, so the entity classes carry [Table(..., Schema = \"{{schema}}\")] attributes. The Equals/GetHashCode overrides, [Serializable] and 'virtual' were dropped because they are NHibernate proxy and identity artefacts.",
    "ShopDepartment.Parent is a navigation property with no column of its own, so it is omitted. ParentDepartmentId stays as the int? column.",
    "Non-nullable string properties are initialised to \"\" to avoid nullable warnings.",
    "Each query class is named <Method>Query because a C# class cannot contain a member with its own name. Each file is named after the query.",
    "I assumed NHibernate 5.7 LINQ turns member access through the many-to-one (d.Parent.Name, d.Parent.Parent.Name, d.Parent.ParentDepartmentId) into implicit inner joins. Departments without a parent, or without a grandparent, are therefore excluded, and I wrote INNER JOINs.",
    "I assumed NHibernate's LINQ provider makes != null-aware when both sides are nullable types: x <> y OR (x IS NULL AND y IS NOT NULL) OR (x IS NOT NULL AND y IS NULL). I wrote this form for the parameterised comparisons. For FindDepartmentsBesideBranch it means a department whose parent is a root (parent's ParentDepartmentId NULL) is returned. For FindDepartmentsNotUnder a null parentName returns every department that has a parent. Comparisons against the constant 'Tools' use plain <>, because the joined Name column is never NULL.",
    "HQL queries are translated to the equivalent T-SQL with the same expressions: Quantity * UnitPrice, SUM and MAX over that product, and UnitPrice / 4 as decimal division with SQL Server's own result type. The select-list aliases are kept as column names.",
    "String parameters are sent through Dapper's default (nvarchar) mapping. parentName is declared string? so a null value can be passed."
  ]
}
```