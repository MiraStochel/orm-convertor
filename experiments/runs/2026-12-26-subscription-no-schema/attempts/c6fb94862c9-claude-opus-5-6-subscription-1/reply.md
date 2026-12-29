FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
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
    public string Name { get; set; } = null!;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    // NHibernate joins the parent with an inner join here, so departments without a parent are not returned.
    private const string Sql = """
        SELECT d.DepartmentId AS DepartmentId
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
        WHERE p.Name <> N'Tools' OR p.Name IS NULL
        """;

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLineTotalsQuery
{
    private const string Sql = """
        SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        """;

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query<dynamic>(Sql).ToList();

        // NHibernate types Int32 * Decimal(18,4) as Int32 and reads the value with Convert.ToInt32.
        foreach (var row in rows)
        {
            var fields = (IDictionary<string, object>)row;
            fields["Total"] = Convert.ToInt32(fields["Total"]);
        }

        return rows;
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
    // NHibernate joins the parent with an inner join here, so departments without a parent are not returned.
    private const string Sql = """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
        WHERE p.Name <> @parentName OR p.Name IS NULL
        """;

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderTotalsQuery
{
    private const string Sql = """
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.CompanyId, ol.OrderId
        """;

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query<dynamic>(Sql).ToList();

        // NHibernate types the product as Int32, its sum as Int64, and reads the sum with Convert.ToInt64.
        foreach (var row in rows)
        {
            var fields = (IDictionary<string, object>)row;
            fields["Total"] = Convert.ToInt64(fields["Total"]);
        }

        return rows;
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
    // Departments without a parent are not returned (inner join);
    // departments whose parent is itself a root are returned (IS NULL).
    private const string Sql = """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
        WHERE p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL
        """;

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQuery
{
    private const string Sql = """
        SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        """;

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query<dynamic>(Sql).ToList();

        // NHibernate types the product, and so its maximum, as Int32 and reads it with Convert.ToInt32.
        foreach (var row in rows)
        {
            var fields = (IDictionary<string, object>)row;
            fields["TopLineValue"] = Convert.ToInt32(fields["TopLineValue"]);
        }

        return rows;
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
    // NHibernate uses inner joins here, so departments without a parent or a grandparent are not returned.
    private const string Sql = """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
        INNER JOIN {{schema}}.ShopDepartments AS g ON g.DepartmentId = p.ParentDepartmentId
        WHERE g.Name <> N'Tools' OR g.Name IS NULL
        """;

    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindInstallmentsQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
        FROM {{schema}}.ShopProducts AS p
        """;

    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query<dynamic>(Sql).ToList();

        // NHibernate types Decimal(18,4) / Int32 as Int32 and reads the value with Convert.ToInt32.
        foreach (var row in rows)
        {
            var fields = (IDictionary<string, object>)row;
            fields["Installment"] = Convert.ToInt32(fields["Installment"]);
        }

        return rows;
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
    "Agent system prompt supplied by the interface (Claude Agent SDK), including a note about time estimates; not used for the translation",
    "Environment details supplied by the interface (working directory, platform, shell, OS version, model name, current date); used only to name the model in this report",
    "The user's email address, attached by the interface as a system reminder; ignored"
  ],
  "assumptions": [
    "The NHibernate behaviour described here comes from my knowledge of its source code; nothing was compiled or run, and it was not checked against version 5.7.0.",
    "LINQ '!=' across a many-to-one: NHibernate's where-clause join detection treats a comparison with an empty outer join as SQL null and therefore uses an inner join. Departments without a parent (or, in FindDepartmentsWithOtherGrandparent, without a grandparent) are not returned.",
    "LINQ '!=' between a mapped property and a non-null value is rendered by NHibernate as '<> value OR property IS NULL'. The IS NULL branch is kept; in FindDepartmentsBesideBranch it returns departments whose parent is a root department.",
    "HQL arithmetic between Int32 and a Decimal mapped with precision and scale: the mapped type is not the same as NHibernateUtil.Decimal, so NHibernate resolves the expression to Int32. The SQL still computes a decimal, and NHibernate reads it with Convert.ToInt32, which rounds half to even. FindLineTotals, FindTopLineValues and FindInstallments reproduce this in C# after the query and return int values.",
    "For FindOrderTotals the sum of an Int32-typed expression is typed Int64 by NHibernate, so the decimal sum is converted with Convert.ToInt64 (half to even) and returned as long.",
    "If NHibernate 5.7.0 does type these four expressions as Decimal, the conversion loops should be removed; the SQL text itself would stay the same.",
    "parentName is never null, in line with its non-nullable string type. For a null value NHibernate would generate 'IS NOT NULL' instead, which is not reproduced.",
    "The navigation property ShopDepartment.Parent is omitted because the entity classes hold only properties named after the columns they read; ParentDepartmentId carries its column.",
    "The virtual modifiers, the Serializable attributes and the Equals/GetHashCode overrides are omitted because they served NHibernate proxies and composite identifiers and the answer asks for plain classes.",
    "Each query class is named after its query with the suffix 'Query', because a C# method cannot have the same name as its enclosing class; the methods keep the query names.",
    "No source query has an order by, so none was added and the row order is unspecified."
  ]
}
```