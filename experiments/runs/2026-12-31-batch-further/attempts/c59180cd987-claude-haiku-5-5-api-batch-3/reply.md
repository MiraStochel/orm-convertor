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
            SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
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
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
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
            WHERE p.ParentDepartmentId <> @departmentId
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
            SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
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
            SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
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
    "The implicit joins that NHibernate creates for the navigation d.Parent (and d.Parent.Parent) are translated as INNER JOINs. The compared columns (Name, ParentDepartmentId of the parent) are compared with <> under SQL semantics, so a department without a parent, or a parent without a grandparent, is excluded whether the join is inner or left.",
    "NHibernate translates the LINQ '!=' into the SQL '<>' operator, which yields no match for NULL. Therefore in FindDepartmentsBesideBranch, a parent whose ParentDepartmentId is NULL (a top-level parent) is excluded, although C# semantics would include it. This is the assumed behaviour of NHibernate 5.7.",
    "The parameters parentName and departmentId are assumed to be non-null; for a null parentName the SQL '<>' yields no rows, and the behaviour of NHibernate for a null captured constant was not verified.",
    "The literal 'Tools' is written as N'Tools'. The database collation SQL_Latin1_General_CP1_CI_AS makes the comparison case-insensitive in both the HQL-generated SQL and this SQL, so the results agree.",
    "Arithmetic (Quantity * UnitPrice, UnitPrice / 4, SUM, MAX) is passed to SQL Server unchanged, as NHibernate also does; the result types follow the T-SQL rules (for example decimal(29,4) for int times decimal(18,4), and decimal(29,15) for decimal(18,4) divided by an int), and the values are the same as those NHibernate returns.",
    "No ORDER BY is added, because neither the HQL nor the LINQ sources define an order; the comparison is therefore assumed to be order-insensitive.",
    "The Dapper calls use anonymous parameter objects with the shorthand member names (new { parentName }, new { departmentId }), so the parameter names match the C# parameter names.",
    "The class ShopDepartment keeps the names DepartmentId, ParentDepartmentId and Name; the entities are not used by the queries, which return projections."
  ]
}
```