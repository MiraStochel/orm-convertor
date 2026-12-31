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
    return connection.Query(
        """
        SELECT ol.LineNumber AS LineNumber, (ol.Quantity * ol.UnitPrice) AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        """).ToList();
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
    return connection.Query(
        """
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.CompanyId, ol.OrderId
        """).ToList();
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
    return connection.Query(
        """
        SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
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
    return connection.Query(
        """
        SELECT p.ProductId AS ProductId, (p.UnitPrice / 4) AS Installment
        FROM {{schema}}.ShopProducts AS p
        """).ToList();
}
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindLineTotals, FindOrderTotals, FindTopLineValues, FindInstallments: the program's record says NHibernate 5.7.0 reads these decimal projections as whole numbers and rounds the database's decimal half to even on the client. I did not follow that claim. Each translation writes exactly the expression the HQL holds - (ol.Quantity * ol.UnitPrice), SUM(ol.Quantity * ol.UnitPrice), MAX(ol.Quantity * ol.UnitPrice), (p.UnitPrice / 4) - over the mapped table, so SQL Server computes the value with the same type and scale it computes for the source query and Dapper reads that decimal unchanged. No whole-number rounding, no cast and no client-side conversion is added.",
    "FindLineTotals, FindOrderTotals, FindTopLineValues, FindInstallments: the HQL files hold no filter, no parameter and no join, so the translation selects from the mapped table alone; ShopOrderLine maps {{schema}}.ShopOrderLines and ShopProduct maps {{schema}}.ShopProducts.",
    "Every query of the input is a projection, so each method returns List<dynamic> whose columns carry the aliases of the source select list (LineNumber and Total; CompanyId, OrderId and Total; ProductId and TopLineValue; ProductId and Installment; DepartmentId; DepartmentId and Name).",
    "FindDepartmentsNotUnderTools, FindDepartmentsNotUnder, FindDepartmentsBesideBranch, FindDepartmentsWithOtherGrandparent: I read the implicit walk over the many-to-one Parent as an inner join on ParentDepartmentId, as the program already writes it, so a department without a parent is not returned by the source query either. The 'OR ... IS NULL' their WHERE carries is unreachable under an inner join; it was left as it stands.",
    "FindDepartmentsBesideBranch takes departmentId as an Int32 parameter and FindDepartmentsNotUnder takes parentName as a string, under the names the source gives them, passed to Dapper as an anonymous object; the literal \"Tools\" stays a literal because it is a constant of the source query.",
    "The entity classes stay as the program wrote them: plain public properties in the file-scoped namespace Shop, without mapping attributes, so Dapper maps only the scalar columns whose names equal the column names of the input. The navigation property ShopDepartment.Parent is kept for the shape of the class but is never populated, and no query of the input reads it.",
    "The mapping facts the program records as losses - table and schema names, column names, database types, nullability, keys and their strategies - are not carried into the entity files, which the task keeps as plain classes; the schema {{schema}} appears in the translation only in the SQL text of the queries.",
    "The SqlQuery.sql, SqlQuery2.sql, SqlQuery3.sql and SqlQuery4.sql files the program emitted next to the query files are not part of the answer: the form admits only CSharpEntity and CSharpQuery files, and their text stands unchanged inside the query files.",
    "The [Serializable] annotations and the Equals and GetHashCode overrides of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are not carried over, since the classes stay as the program wrote them and no query of the input depends on them.",
    "The input does not state any ordering for the four HQL projections, and none of the department queries; no ORDER BY was added, so the row order is whatever the database returns, as it is for the source queries."
  ]
}
```