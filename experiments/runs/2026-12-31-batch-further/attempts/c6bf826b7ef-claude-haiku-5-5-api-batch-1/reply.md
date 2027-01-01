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
  "model": "Claude (Anthropic); the exact model version is not exposed to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query returns a projection, so every query method returns List<dynamic> and runs connection.Query(sql[, new { ... }]).ToList().",
    "The output file and class of each query are named <MethodName>Query, following the worked example; the methods keep the names of the input queries.",
    "Shop.hbm.xml has no output file: the answer contains only entity files and query files, as in the worked example. The mapping is carried by the table names in the SQL and by the property names of the entity classes, which match the column names, so Dapper's default mapping applies.",
    "The mapped tables are referenced unbracketed as {{schema}}.<TableName>, following the worked example.",
    "Entity classes keep the mapped columns only: the virtual navigation property ShopDepartment.Parent is not a column and is omitted; virtual, Equals/GetHashCode overrides and [Serializable] are dropped.",
    "Non-nullable reference properties are kept without initializers, as in the input; with nullable reference types enabled they may raise warning CS8618 but no error.",
    "NHibernate's implicit joins in a where clause (d.Parent.Name, d.Parent.Parent.Name, d.Parent.ParentDepartmentId) are inner joins; therefore departments without a parent (or whose parent has no parent, in the grandparent query) are excluded, and the translation uses INNER JOIN to the parent (and grandparent) rows.",
    "NHibernate translates != to SQL <>; under ANSI_NULLS a NULL operand yields unknown, so rows with a NULL compared value are excluded. In FindDepartmentsBesideBranch this excludes departments whose parent has a NULL ParentDepartmentId.",
    "A null parentName in FindDepartmentsNotUnder is passed as a null parameter, so p.Name <> NULL yields no rows; I assumed NHibernate does not rewrite the comparison with a null parameter into IS NOT NULL.",
    "String literals 'Tools' are written as N'Tools' against NVARCHAR columns; the CI collation makes the comparison case-insensitive in both the source and the translation.",
    "The queries have no ORDER BY, as in the input; rows are assumed to be compared as multisets.",
    "Dapper's dynamic rows are case-insensitive; column names are the aliases of the select list. Decimal results keep their SQL Server types (decimal(29,4) for products of Quantity and UnitPrice, decimal(38,4) for sums, decimal(29,15) for UnitPrice / 4); the values are exact, so only the scale of the returned decimal may differ from NHibernate's.",
    "The HQL division UnitPrice / 4 is executed by SQL Server as decimal division; since the divisor is 4 and UnitPrice has scale 4, the quotient terminates within scale 15 and no truncation occurs.",
    "Query parameters are passed by Dapper as anonymous-object members named after the C# parameters (parentName as NVARCHAR, departmentId as INT)."
  ]
}
```