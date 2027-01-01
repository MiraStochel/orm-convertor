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

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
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
            WHERE p.Name <> 'Tools'";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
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

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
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

FILE: FindOrderTotals.cs | CSharpQuery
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

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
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

FILE: FindTopLineValues.cs | CSharpQuery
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

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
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
            WHERE g.Name <> 'Tools'";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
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
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query returns a projection, so every query method returns List<dynamic>; the entity classes are used by no query method and are kept only as the mapped column classes.",
    "Each query class is named <query name>Query, because a C# member cannot have the name of its enclosing type; the method keeps the query name. For the .hql sources the query name is the file name without extension.",
    "Implicit joins over the many-to-one Parent navigation (d.Parent.Name, d.Parent.ParentDepartmentId, d.Parent.Parent.Name) are translated as INNER JOINs on ShopDepartments, as NHibernate's HQL generates for implicit joins in a where clause; departments without a parent (ParentDepartmentId NULL) are therefore excluded, and so are rows whose parent has no parent when the grandparent is tested.",
    "The Parent navigation property is not written into the entity class ShopDepartment, because it is not a column; the entity keeps only the columns.",
    "Equals and GetHashCode overrides of the NHibernate entities are dropped: they served NHibernate identity and do not affect the mapped columns or the query rows.",
    "Comparisons with a NULL-valued string or int parameter follow SQL semantics in both systems (<> NULL yields no row); no null check was added.",
    "String comparisons with 'Tools' use the database collation SQL_Latin1_General_CP1_CI_AS, which is the same comparison NHibernate would send to the same database.",
    "The arithmetic of the HQL expressions (Quantity * UnitPrice, UnitPrice / 4, sum, max) is evaluated by SQL Server with its own result precision and scale (for example decimal(29,4) for the product, decimal(29,15) for the quotient, decimal(38,4) for the sum); values are equal in value to what NHibernate returns from the same expression, although the scale of the returned decimal may differ.",
    "The literal 4 in FindInstallments is written as an integer literal, as in the HQL source; the division is decimal because UnitPrice is decimal, so no integer truncation occurs.",
    "The source has no ORDER BY, so none is written; the row order of the results is not defined by either source.",
    "Column names of the projections are the aliases of the HQL select list or the members of the LINQ anonymous types (DepartmentId, Name, LineNumber, Total, CompanyId, OrderId, ProductId, TopLineValue, Installment, ShopperId is not used here).",
    "Dapper maps the parameters parentName and departmentId from an anonymous object under the same names as the source parameters; no type handler or type map is registered.",
    "The {{schema}} placeholder is written as the schema of every table in the SQL text, unbracketed, as in the worked example.",
    "The entity classes carry no attributes, because Dapper maps columns to properties by name with DefaultTypeMap.MatchNamesWithUnderscores false and the names match the columns exactly."
  ]
}
```