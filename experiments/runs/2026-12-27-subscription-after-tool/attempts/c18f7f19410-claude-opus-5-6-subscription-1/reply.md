FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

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

    public string Description { get; set; }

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

    public string ProductName { get; set; }

    public string Sku { get; set; }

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

    public ShopDepartment? Parent { get; set; }

    public string Name { get; set; }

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

FILE: FindDepartmentsNotUnderToolsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT d.DepartmentId AS DepartmentId
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
        WHERE d_Parent.Name <> 'Tools' OR d_Parent.Name IS NULL
        """).ToList();
}
}
```

FILE: FindLineTotalsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLineTotalsQuery
{
public static List<dynamic> FindLineTotals(IDbConnection connection)
{
    List<dynamic> rows = connection.Query(
        """
        SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        """).ToList();

    // NHibernate types this product as Int32 and converts the decimal on the client, rounding half to even.
    foreach (IDictionary<string, object> row in rows)
    {
        row["Total"] = Convert.ToInt32(row["Total"]);
    }

    return rows;
}
}
```

FILE: FindDepartmentsNotUnderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
{
    return connection.Query(
        """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
        WHERE d_Parent.Name <> @parentName OR d_Parent.Name IS NULL
        """, new { parentName }).ToList();
}
}
```

FILE: FindOrderTotalsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderTotalsQuery
{
public static List<dynamic> FindOrderTotals(IDbConnection connection)
{
    List<dynamic> rows = connection.Query(
        """
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.CompanyId, ol.OrderId
        """).ToList();

    // NHibernate types the sum of an Int32 expression as Int64 and converts the decimal sum on the client, rounding half to even.
    foreach (IDictionary<string, object> row in rows)
    {
        row["Total"] = Convert.ToInt64(row["Total"]);
    }

    return rows;
}
}
```

FILE: FindDepartmentsBesideBranchQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
{
    return connection.Query(
        """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
        WHERE d_Parent.ParentDepartmentId <> @departmentId OR d_Parent.ParentDepartmentId IS NULL
        """, new { departmentId }).ToList();
}
}
```

FILE: FindTopLineValuesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQuery
{
public static List<dynamic> FindTopLineValues(IDbConnection connection)
{
    List<dynamic> rows = connection.Query(
        """
        SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        """).ToList();

    // NHibernate types this maximum as Int32 and converts the decimal on the client, rounding half to even.
    foreach (IDictionary<string, object> row in rows)
    {
        row["TopLineValue"] = Convert.ToInt32(row["TopLineValue"]);
    }

    return rows;
}
}
```

FILE: FindDepartmentsWithOtherGrandparentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
        INNER JOIN {{schema}}.ShopDepartments d_Parent_Parent ON d_Parent.ParentDepartmentId = d_Parent_Parent.DepartmentId
        WHERE d_Parent_Parent.Name <> 'Tools' OR d_Parent_Parent.Name IS NULL
        """).ToList();
}
}
```

FILE: FindInstallmentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindInstallmentsQuery
{
public static List<dynamic> FindInstallments(IDbConnection connection)
{
    List<dynamic> rows = connection.Query(
        """
        SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
        FROM {{schema}}.ShopProducts AS p
        """).ToList();

    // NHibernate types this quotient as Int32 and converts the decimal on the client, rounding half to even.
    foreach (IDictionary<string, object> row in rows)
    {
        row["Installment"] = Convert.ToInt32(row["Installment"]);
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
    "The interface supplied a system prompt (Claude Agent SDK) with the working directory, platform, shell, operating system, model name and current date; apart from the model name given in this report, it was not used for the translation.",
    "The interface supplied the user's account e-mail address; it was ignored."
  ],
  "assumptions": [
    "FindLineTotals, FindTopLineValues, FindInstallments: following the program's record, NHibernate 5.7.0 types arithmetic between a decimal mapped with precision and scale and a 32-bit integer as Int32, and converts the decimal the database computes on the client. The translation selects the same decimal and applies Convert.ToInt32, which rounds half to even, so the column holds an int and not a decimal.",
    "FindOrderTotals: NHibernate types the sum of an Int32 expression as Int64. The database sums the unrounded decimals, and only the sum is converted, with Convert.ToInt64, which rounds half to even; the column holds a long.",
    "The conversion of these four queries is done in the C# method, on the dynamic rows Dapper returns, because T-SQL ROUND rounds half away from zero. A value outside the range of the integer type raises an OverflowException.",
    "The typing of the arithmetic and of the sum rests on the program's record and on knowledge of NHibernate; nothing was run to confirm it.",
    "FindDepartmentsNotUnderTools, FindDepartmentsNotUnder, FindDepartmentsBesideBranch, FindDepartmentsWithOtherGrandparent: left as the program wrote them, since they ran without an error and carry no reservation. They assume that NHibernate joins the parent with an inner join, so departments without the parent (or grandparent) are not returned; their rows were not compared with those of the source.",
    "The files SqlQuery.sql, SqlQuery2.sql, SqlQuery3.sql and SqlQuery4.sql of the program's translation are left out: the task allows only the roles CSharpEntity and CSharpQuery, and their SQL texts stand unchanged in the four corresponding query files.",
    "The entity classes stand as the program wrote them. Dapper keeps no mapping metadata, so table, schema, column, type, key and nullability facts of Shop.hbm.xml are not recorded in the classes; the table names and the schema stand in the SQL texts.",
    "The [Serializable] attribute and the Equals and GetHashCode overrides of the composite-key classes are not carried over; no query uses them.",
    "No query lacks information in the input. No source query states an order, so none of the translated queries has an ORDER BY."
  ]
}
```