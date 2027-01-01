FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindDepartmentsNotUnderToolsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
            WHERE p.Name <> N'Tools'";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindLineTotalsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = @"
            SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
            FROM {{schema}}.ShopOrderLines AS ol";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnderQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

        return connection.Query(sql, new { parentName }).ToList();
    }
}
```

FILE: FindOrderTotalsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranchQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

        return connection.Query(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindTopLineValuesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparentQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
            WHERE g.Name <> N'Tools'";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindInstallmentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
            FROM {{schema}}.ShopProducts AS p";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Implicit joins produced by NHibernate paths in the LINQ queries (d.Parent.Name, d.Parent.ParentDepartmentId, d.Parent.Parent.Name) are translated as INNER JOINs, as NHibernate's HQL does. Departments without a parent (root rows, ParentDepartmentId NULL) are therefore excluded from FindDepartmentsNotUnderTools, FindDepartmentsNotUnder, FindDepartmentsBesideBranch and FindDepartmentsWithOtherGrandparent.",
    "In FindDepartmentsBesideBranch, a parent whose ParentDepartmentId is NULL gives an unknown comparison under ANSI_NULLS, so that row is excluded, as in the NHibernate SQL.",
    "The navigation property Parent of ShopDepartment is not a column and is dropped from the entity class. The mapping file Shop.hbm.xml is not emitted as a file: the entity classes and the SQL text carry the mapping (table names with {{schema}}, column names as they are).",
    "The entity classes are plain: the [Serializable] attributes and the Equals/GetHashCode overrides of the input are not carried over, since Dapper does not need them and they read no column.",
    "Query class names are the query name followed by 'Query' (for example FindDepartmentsNotUnderQuery), and file names are the class names with .cs. For the .hql sources the query name is the file name without extension. Each method is named as the input query.",
    "All queries return List<dynamic> because each source query selects a projection (anonymous type or HQL select list).",
    "No ORDER BY is added, since no source query has one; row order is therefore not guaranteed, and the caller is assumed to compare rows as multisets or to sort them.",
    "No DISTINCT is added: neither the LINQ projections nor the HQL select lists imply one.",
    "The string literal 'Tools' in the LINQ queries is written as N'Tools'. Under SQL_Latin1_General_CP1_CI_AS it compares the same as the parameter NHibernate would send.",
    "parentName is passed as a parameter with the comparison p.Name <> @parentName. A null parentName yields no rows under ANSI_NULLS, which is assumed not to be a case the caller tests.",
    "Arithmetic and aggregates keep the SQL Server result types: Quantity * UnitPrice (int times decimal(18,4)) becomes decimal(29,4), SUM and MAX of it keep decimal semantics, and UnitPrice / 4 becomes decimal(29,15). The values are numerically equal to the NHibernate results, so the caller is assumed to compare decimals by numeric value, not by scale.",
    "The aliases of the HQL select lists and of the LINQ projection members are used as the column aliases, so the dynamic rows carry the same column names.",
    "Non-nullable string properties of the entity classes have no initializer, as in the input; under nullable reference types this gives compiler warnings (CS8618), not errors.",
    "Dapper parameters are passed as anonymous objects whose property names match the method parameters (parentName, departmentId), with the default name matching of Dapper."
  ]
}
```