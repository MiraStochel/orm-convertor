FILE: ShopCustomer.cs | CSharpEntity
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
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Serializable]
[Table("ShopOrders", Schema = "{{schema}}")]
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
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Serializable]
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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Serializable]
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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
        string sql = """
            SELECT d.DepartmentId AS DepartmentId
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> N'Tools'
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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
        string sql = """
            SELECT ol.LineNumber AS LineNumber,
                   ol.Quantity * ol.UnitPrice AS Total
            FROM [{{schema}}].[ShopOrderLines] AS ol
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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
        string sql = """
            SELECT d.DepartmentId AS DepartmentId,
                   d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> @parentName
            """;

        return connection.Query<dynamic>(sql, new { parentName }, commandTimeout: 120).ToList();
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
        string sql = """
            SELECT ol.CompanyId AS CompanyId,
                   ol.OrderId AS OrderId,
                   SUM(ol.Quantity * ol.UnitPrice) AS Total
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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
        string sql = """
            SELECT d.DepartmentId AS DepartmentId,
                   d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.ParentDepartmentId <> @departmentId
            """;

        return connection.Query<dynamic>(sql, new { departmentId }, commandTimeout: 120).ToList();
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
        string sql = """
            SELECT ol.ProductId AS ProductId,
                   MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.ProductId
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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
        string sql = """
            SELECT d.DepartmentId AS DepartmentId,
                   d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.DepartmentId = d.ParentDepartmentId
            INNER JOIN [{{schema}}].[ShopDepartments] AS g
                ON g.DepartmentId = p.ParentDepartmentId
            WHERE g.Name <> N'Tools'
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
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
        string sql = """
            SELECT p.ProductId AS ProductId,
                   p.UnitPrice / 4 AS Installment
            FROM [{{schema}}].[ShopProducts] AS p
            """;

        return connection.Query<dynamic>(sql, commandTimeout: 120).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no role in the answer and is not emitted as a file; its content is expressed by the [Table] attributes with {{schema}}, by property names equal to column names, and by the SQL text.",
    "Entity classes are plain: 'virtual', the Equals/GetHashCode overrides and the ShopDepartment.Parent navigation (not a column) are dropped; ShopDepartment.ParentDepartmentId is int?, as in the input. Composite keys are not annotated; Dapper does not need them.",
    "Non-nullable reference properties are initialized to string.Empty to avoid nullable-reference warnings.",
    "Each query class is named <QueryName>Query because a C# member cannot have the name of its enclosing class; the method keeps the query name. Each file is named <QueryName>.cs.",
    "NHibernate implicit joins (d.Parent.X, d.Parent.Parent.X) are translated to INNER JOIN on ShopDepartments. In every query here the joined column is compared with <> against a value, so a missing parent gives NULL and the row is excluded either way; inner and left join with that predicate give the same rows.",
    "The LINQ != comparisons are translated to SQL <> without null-matching extension, as NHibernate's LINQ provider does; ShopDepartments.Name is NOT NULL, so no parent-name NULL case arises.",
    "For FindDepartmentsNotUnder, a null parentName produces no rows (SQL <> NULL is unknown), as the NHibernate parameter comparison does.",
    "The literal 'Tools' is written as N'Tools'; under the collation SQL_Latin1_General_CP1_CI_AS the comparison is the same as NHibernate's parameter comparison.",
    "The HQL/LINQ queries have no ORDER BY, and none is added; the rows are assumed to be compared as a multiset.",
    "Arithmetic is performed by SQL Server in both versions: int * decimal(18,4) yields decimal(29,4); SUM of it yields decimal(38,4); UnitPrice / 4 yields decimal(29,15). The Dapper result is the value the server returns.",
    "Projection rows are dynamic Dapper rows whose members are the column aliases of the SQL select list, which equal the HQL aliases or the LINQ member names.",
    "commandTimeout: 120 is passed explicitly on every Query call to honour the stated 120-second command timeout.",
    "Parameters are named as in the source: parentName (string) and departmentId (int); they are passed as anonymous-object members and referenced as @parentName and @departmentId.",
    "Query methods take IDbConnection as the first parameter and return List<dynamic>; every query returns a projection, so no entity-typed list is returned."
  ]
}
```