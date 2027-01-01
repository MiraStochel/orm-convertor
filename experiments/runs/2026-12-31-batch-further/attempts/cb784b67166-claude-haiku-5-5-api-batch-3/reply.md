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
    public ShopDepartment? Parent { get; set; }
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
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.Name <> N'Tools';";

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM [{{schema}}].[ShopOrderLines] AS ol;";

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
WHERE (@parentName IS NULL OR p.Name <> @parentName);";

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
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
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.CompanyId, ol.OrderId;";

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.ParentDepartmentId <> @departmentId;";

        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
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
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.ProductId;";

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
INNER JOIN [{{schema}}].[ShopDepartments] AS gp ON gp.DepartmentId = p.ParentDepartmentId
WHERE gp.Name <> N'Tools';";

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM [{{schema}}].[ShopProducts] AS p;";

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and no role in the answer; its mapping (table, schema, columns, types, inner joins through the many-to-one Parent) is carried by the entity property names and by the SQL text. No file is emitted for it.",
    "All entity classes are in one file, Shop.cs. The entities are plain: the virtual modifiers, the [Serializable] attributes and the Equals/GetHashCode overrides are dropped; non-nullable string properties are initialized to string.Empty to avoid nullable warnings. ShopDepartment.Parent is kept as a navigation property that Dapper does not populate.",
    "Every query class is named <Method>Query, because a static class with the same name as its method would not compile.",
    "Every query returns a projection, so every method returns List<dynamic> via connection.Query<dynamic>(sql, ...).ToList(). Column aliases equal the source aliases or the projection member names.",
    "In NHibernate, a many-to-one path used in a WHERE clause (d.Parent.Name, d.Parent.Parent.Name, d.Parent.ParentDepartmentId) becomes an inner join. Departments without a parent, or whose parent has no parent, are therefore excluded, and this is reproduced with INNER JOIN.",
    "d.Parent.ParentDepartmentId is a property of the parent row, so it needs a join to the parent (the grandparent id is p.ParentDepartmentId), not the FK column of d.",
    "The comparison d.Parent.ParentDepartmentId != departmentId is translated as SQL <>, so rows whose grandparent id is NULL are excluded. C# lifted nullable semantics are not applied, because NHibernate translates the expression to HQL <>.",
    "FindDepartmentsNotUnder with a null parentName: NHibernate is assumed to translate the comparison to 'is not null', so all departments with a parent are returned. The SQL (@parentName IS NULL OR p.Name <> @parentName) reproduces this. parentName is declared as string, as the task states.",
    "The literal 'Tools' is written as the Unicode literal N'Tools', matching NHibernate's nvarchar parameter.",
    "No ORDER BY is added, because the source queries have no ordering. The caller is assumed to compare the rows as a multiset, or in an order it derives itself.",
    "Result types: Quantity * UnitPrice is decimal(29,4), SUM and MAX of it are decimal (SUM gives decimal(38,4)), and UnitPrice / 4 is decimal(29,15). Each is read as System.Decimal, and the values are exact (dividing a 4-decimal value by 4 adds at most 2 decimals). NHibernate's HQL result types are assumed to be decimal for these expressions.",
    "The integer literal 4 in UnitPrice / 4 is an int, so T-SQL performs decimal division and not integer division.",
    "The {{schema}} placeholder is used in every table reference of every SQL text, as the task requires; no C# interpolation is used, so the placeholder remains literal text until it is replaced.",
    "Parameter names in the SQL text (@parentName, @departmentId) match the anonymous object property names, so Dapper binds them by name. Queries without parameters pass an empty anonymous object.",
    "The connection is used as given; no transaction, isolation level or command timeout is set in the code."
  ]
}
```