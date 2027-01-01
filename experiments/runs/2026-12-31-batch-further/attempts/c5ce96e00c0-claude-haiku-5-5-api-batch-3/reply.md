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

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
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
            SELECT ol.LineNumber AS LineNumber, CAST(ol.Quantity * ol.UnitPrice AS INT) AS Total
            FROM [{{schema}}].[ShopOrderLines] AS ol
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, CAST(SUM(ol.Quantity * ol.UnitPrice) AS BIGINT) AS Total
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

public static class FindDepartmentsBesideBranchQuery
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

public static class FindTopLineValuesQuery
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

public static class FindDepartmentsWithOtherGrandparentQuery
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

public static class FindInstallmentsQuery
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId, CAST(p.UnitPrice / 4 AS INT) AS Installment
            FROM [{{schema}}].[ShopProducts] AS p
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not exposed to me by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is in its own file named after the class; the entity files carry no using directives, since DateTime and string need only the implicit System usings.",
    "The entity classes are plain: the NHibernate 'virtual' modifiers, the [Serializable] attributes, and the Equals/GetHashCode overrides are dropped. The Parent navigation of ShopDepartment is dropped because it is not a column; its ParentDepartmentId column is kept as int?.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, Notes of allocations) are string?.",
    "Shop.hbm.xml produces no C# file of its own; its mapping is expressed by the entity shapes and by the schema placeholder in each SQL text. Every table name is written as [{{schema}}].[Table].",
    "Every query returns a projection, so every query method returns List<dynamic> built from connection.Query<dynamic>(sql, parameters).ToList(); column names are the aliases of the SQL select list, matching the HQL aliases and the LINQ projection members.",
    "Each query class is named <MethodName>Query because a class cannot share its name with a member of the same name.",
    "The implicit joins that NHibernate creates for the navigation d.Parent (and d.Parent.Parent) are inner joins, so a department without a parent, or a parent without a grandparent, is not returned by the queries that navigate through it.",
    "The check reported that FindLineTotals, FindOrderTotals, FindTopLineValues and FindInstallments return other values than the source. The arithmetic was passed to SQL Server as decimal and the aggregates were decimal. The correction assumes that NHibernate 5.7 gives an HQL arithmetic or aggregate expression that has an integer operand the integer type (Int32 for the expression, Int64 for sum), and reads the decimal SQL value into that type by truncating the fraction. The expressions are therefore converted with CAST to INT (BIGINT for SUM), which truncates toward zero in SQL Server. This is an inference from the check's disagreement, not a verified fact; the check did not show the expected values.",
    "FindInstallments: under the assumption above, UnitPrice / 4 is truncated, so a price of 19.99 gives 4 and not 4.9975.",
    "FindDepartmentsBesideBranch: the check reported that its rows differ. The correction assumes that NHibernate's '!=' on the nullable ParentDepartmentId keeps the rows where the parent's ParentDepartmentId is NULL, which SQL's <> alone would drop. The predicate is therefore (p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL), and the join stays inner. This is an inference from the check, not a verified fact.",
    "The other queries (FindDepartmentsNotUnderTools, FindDepartmentsNotUnder, FindDepartmentsWithOtherGrandparent) were reported to agree and are kept as they were.",
    "The literal 'Tools' is written as N'Tools'. The database collation SQL_Latin1_General_CP1_CI_AS makes the comparison case-insensitive in both the HQL-generated SQL and this SQL, so the results agree.",
    "No ORDER BY is added, because neither the HQL nor the LINQ sources define an order; the comparison is therefore assumed to be order-insensitive.",
    "The Dapper calls use anonymous parameter objects with the shorthand member names (new { parentName }, new { departmentId }), so the parameter names match the C# parameter names.",
    "The parameters parentName and departmentId are assumed to be non-null.",
    "No query was run; the corrections rest on the check's reported disagreements and on the assumptions listed here."
  ]
}
```