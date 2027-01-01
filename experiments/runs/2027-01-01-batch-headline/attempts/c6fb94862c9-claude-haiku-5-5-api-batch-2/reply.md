FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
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
SELECT d.DepartmentId AS DepartmentId
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.Name <> 'Tools'";

        return connection.Query<dynamic>(sql).ToList();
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
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";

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
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.Name <> @parentName";

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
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
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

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
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.ParentDepartmentId <> @departmentId";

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
        const string sql = @"
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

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
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
INNER JOIN {{schema}}.ShopDepartments AS g ON g.DepartmentId = p.ParentDepartmentId
WHERE g.Name <> 'Tools'";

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
        const string sql = @"
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me precisely)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Rows are returned unordered, as NHibernate returns them; no ORDER BY was added, so the comparison must treat the rows as a multiset or sort them.",
    "The implicit joins of d.Parent and d.Parent.Parent are translated as INNER JOIN on the self-referencing ShopDepartments table. A LEFT JOIN would return the same rows, because every predicate compares a joined column with <> and a missing parent yields NULL, which excludes the row.",
    "In FindDepartmentsBesideBranch, d.Parent.ParentDepartmentId is the ParentDepartmentId column of the parent row, so the parent is joined and its column is compared. It is not the department's own ParentDepartmentId.",
    "String comparisons are left to SQL Server with collation SQL_Latin1_General_CP1_CI_AS, as NHibernate's SQL would be. Dapper sends string parameters as nvarchar, as NHibernate does.",
    "Null parameter values get no special handling. A null parentName or departmentId yields no rows in both versions; this is assumed not to occur.",
    "Arithmetic is kept as written in HQL. In SQL Server int * decimal(18,4) gives decimal(29,4), and decimal(18,4) / int gives decimal(29,15). The values equal the NHibernate decimals numerically, and the quotients stay within the .NET decimal range for the column ranges.",
    "SUM and MAX over decimal expressions return decimal values equal to NHibernate's.",
    "Entity classes are plain public classes with get/set properties. The [Serializable] attributes, the virtual modifiers and the Equals and GetHashCode overrides were dropped.",
    "The many-to-one Parent navigation of ShopDepartment was dropped from the entity, because it is not a column. ParentDepartmentId stays a nullable int.",
    "Each entity carries a [Table] attribute with the table name and Schema set to the {{schema}} placeholder. Shop.hbm.xml has no translation file of its own, because the roles allow only C# files; its identity and assigned generators and its insert and update flags play no part in these reads.",
    "Each query static class is named with the suffix Query, because a C# type cannot contain a member of its own name and the method name equals the file base name.",
    "All queries are projections, so every method returns List<dynamic>; the column names of the rows are the aliases written in the SQL, which equal the HQL aliases and LINQ member names.",
    "Non-nullable string properties are initialized to string.Empty so that nullable reference types produce no warnings.",
    "The SQL uses unbracketed identifiers and table aliases. The {{schema}} placeholder is written before every table in FROM and JOIN clauses.",
    "Dapper anonymous parameter names match the SQL parameter names exactly. No type handler or type map is registered.",
    "Nothing was executed, compiled or tested; no tools were used."
  ]
}
```