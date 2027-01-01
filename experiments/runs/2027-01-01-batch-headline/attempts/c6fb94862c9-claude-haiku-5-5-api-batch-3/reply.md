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
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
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
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> @parentName
            """;

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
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
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.ParentDepartmentId <> @departmentId
            """;

        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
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
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p1 ON p1.DepartmentId = d.ParentDepartmentId
            INNER JOIN {{schema}}.ShopDepartments AS p2 ON p2.DepartmentId = p1.ParentDepartmentId
            WHERE p2.Name <> N'Tools'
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

public static class FindLineTotalsQuery
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
            FROM {{schema}}.ShopOrderLines AS ol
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
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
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
            FROM {{schema}}.ShopProducts AS p
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not confirmed by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate implicit many-to-one joins from the LINQ paths d.Parent.Name, d.Parent.ParentDepartmentId and d.Parent.Parent.Name are inner joins, so departments with a NULL ParentDepartmentId (and, for the grandparent query, departments whose parent has no parent) are excluded; the SQL uses INNER JOIN to reproduce this.",
    "d.Parent.ParentDepartmentId reads the ParentDepartmentId column of the joined parent row (a join, not a shortcut to the foreign key); rows where that value is NULL are excluded by <> in both NHibernate and SQL Server.",
    "Self-joins of ShopDepartments are aliased: d (department), p (parent), p1 and p2 (parent and grandparent).",
    "String literal 'Tools' is written as N'Tools' (nvarchar literal); the comparison uses the database collation SQL_Latin1_General_CP1_CI_AS in both systems.",
    "The string parameter parentName and the int parameter departmentId are passed by Dapper as anonymous-object members with the same names as the SQL parameters; a null parentName yields no rows, as with NHibernate.",
    "HQL arithmetic: ol.Quantity * ol.UnitPrice is decimal(29,4) in SQL Server and SUM/MAX keep scale 4; p.UnitPrice / 4 yields decimal(29,15) in SQL Server. Because UnitPrice has scale 4, the quotient has at most 6 decimal places, so its value is exact in both systems; values are compared numerically.",
    "No ORDER BY is added, because the source queries have none; the row order is unspecified in both systems.",
    "The navigation property Parent of ShopDepartment is not translated, because it is not a column; the NHibernate Equals/GetHashCode overrides, the [Serializable] attributes and the virtual modifiers are dropped because Dapper does not need them.",
    "Each entity class is written to its own file (ShopCustomer.cs, ShopOrder.cs, ShopOrderLine.cs, ShopOrderLineAllocation.cs, ShopProduct.cs, ShopDepartment.cs, ShopProductLink.cs); non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "Shop.hbm.xml has no role in the allowed roles and is not written as a file; its table names, schema and column names are carried into the SQL text using {{schema}} as the schema of each table.",
    "The query classes are named with the suffix Query (for example FindDepartmentsNotUnderQuery) because a member method cannot have the same name as its enclosing class; the method names are kept as in the input.",
    "The queries return List<dynamic> through connection.Query<dynamic>, whose rows keep the column aliases of the source select lists as their names.",
    "The SQL text uses C# raw string literals, which are not interpolated, so the {{schema}} placeholder stays in the text for replacement."
  ]
}
```