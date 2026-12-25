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
    public ShopDepartment? Parent { get; set; }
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        const string sql = @"
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> @parentName OR @parentName IS NULL";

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
            WHERE p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL";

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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, date, model name, general agent instructions); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the behaviour of NHibernate 5.7.0 is taken from memory.",
    "For a comparison with != through a many-to-one path, the NHibernate LINQ provider is assumed to join the association with an inner join, because it treats the comparison as unable to be true for a missing association. Departments without a parent (or without a grandparent, in FindDepartmentsWithOtherGrandparent) are therefore not returned.",
    "NHibernate LINQ is assumed to add 'or <column> is null' to a != comparison of a mapped property. This is kept in FindDepartmentsBesideBranch, so departments whose parent exists but has no parent itself are returned. It is left out for Name, which is NOT NULL in the inner-joined table.",
    "If parentName is null, NHibernate is assumed to translate the comparison to 'is not null', which returns every department that has a parent; the condition '@parentName IS NULL' reproduces this, and the parameter is declared string? for that reason.",
    "HQL arithmetic between an Int32 and a Decimal(18,4) operand is assumed to be typed Decimal by NHibernate, also inside sum and max, so the values are returned as SQL Server computes them, without rounding to an integer.",
    "The literal 4 in FindInstallments is assumed to reach SQL Server as an integer literal, so the scale of the quotient is the same in both versions.",
    "The source queries have no order by, so no row order is imposed.",
    "The property ShopDepartment.Parent is kept to preserve the names of the input; no query fills it.",
    "The Equals and GetHashCode overrides, the Serializable attributes and the virtual modifiers were dropped, because they serve NHibernate's composite identifiers and proxies only."
  ]
}
```