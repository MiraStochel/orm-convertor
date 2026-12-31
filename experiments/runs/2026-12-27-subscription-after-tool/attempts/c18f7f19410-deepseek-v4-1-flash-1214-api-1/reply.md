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
        WITH Lines AS
        (
            SELECT ol.LineNumber AS LineNumber,
                   ol.Quantity * ol.UnitPrice AS Amount
            FROM {{schema}}.ShopOrderLines AS ol
        ),
        RoundedLines AS
        (
            SELECT LineNumber,
                   Amount,
                   ROUND(Amount, 0, 1) AS Truncated,
                   ROUND(Amount, 0, 0) AS HalfAway
            FROM Lines
        )
        SELECT LineNumber AS LineNumber,
               CAST(
                   CASE
                       WHEN ABS(Amount - Truncated) = CAST(0.5 AS decimal(18, 4))
                            AND ABS(Truncated) % 2 = 0
                           THEN HalfAway - SIGN(Amount)
                       ELSE HalfAway
                   END AS int
               ) AS Total
        FROM RoundedLines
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
        WITH OrderTotals AS
        (
            SELECT ol.CompanyId AS CompanyId,
                   ol.OrderId AS OrderId,
                   SUM(ol.Quantity * ol.UnitPrice) AS Amount
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
        ),
        RoundedTotals AS
        (
            SELECT CompanyId,
                   OrderId,
                   Amount,
                   ROUND(Amount, 0, 1) AS Truncated,
                   ROUND(Amount, 0, 0) AS HalfAway
            FROM OrderTotals
        )
        SELECT CompanyId AS CompanyId,
               OrderId AS OrderId,
               CAST(
                   CASE
                       WHEN ABS(Amount - Truncated) = CAST(0.5 AS decimal(18, 4))
                            AND ABS(Truncated) % 2 = 0
                           THEN HalfAway - SIGN(Amount)
                       ELSE HalfAway
                   END AS bigint
               ) AS Total
        FROM RoundedTotals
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
        WITH ProductMaxima AS
        (
            SELECT ol.ProductId AS ProductId,
                   MAX(ol.Quantity * ol.UnitPrice) AS Amount
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
        ),
        RoundedMaxima AS
        (
            SELECT ProductId,
                   Amount,
                   ROUND(Amount, 0, 1) AS Truncated,
                   ROUND(Amount, 0, 0) AS HalfAway
            FROM ProductMaxima
        )
        SELECT ProductId AS ProductId,
               CAST(
                   CASE
                       WHEN ABS(Amount - Truncated) = CAST(0.5 AS decimal(18, 4))
                            AND ABS(Truncated) % 2 = 0
                           THEN HalfAway - SIGN(Amount)
                       ELSE HalfAway
                   END AS int
               ) AS TopLineValue
        FROM RoundedMaxima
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
        WITH InstallmentValues AS
        (
            SELECT p.ProductId AS ProductId,
                   p.UnitPrice / 4 AS Amount
            FROM {{schema}}.ShopProducts AS p
        ),
        RoundedInstallments AS
        (
            SELECT ProductId,
                   Amount,
                   ROUND(Amount, 0, 1) AS Truncated,
                   ROUND(Amount, 0, 0) AS HalfAway
            FROM InstallmentValues
        )
        SELECT ProductId AS ProductId,
               CAST(
                   CASE
                       WHEN ABS(Amount - Truncated) = CAST(0.5 AS decimal(18, 4))
                            AND ABS(Truncated) % 2 = 0
                           THEN HalfAway - SIGN(Amount)
                       ELSE HalfAway
                   END AS int
               ) AS Installment
        FROM RoundedInstallments
        """).ToList();
}
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Accepted the recorded NHibernate 5.7.0 behavior that arithmetic between an Int32 operand and a decimal property mapped with precision or scale is typed as Int32, while the database computes a decimal that NHibernate converts on the client using half-to-even rounding; the new SQL emulates that rounding before casting.",
    "Assumed that HQL sum over the resulting integral expression returns Int64, while the non-aggregate arithmetic, max, and division projections return Int32; the SQL therefore casts Total in FindOrderTotals to bigint and the other computed columns to int.",
    "Assumed the caller's value-by-value comparison distinguishes CLR numeric types, so the translated columns were given the same Int32/Int64 types as the source query results.",
    "Assumed the HQL sum, max, and product expressions are evaluated in SQL before the client-side conversion, so rounding was applied after SUM or MAX rather than to each contributing row.",
    "Left the entities and the four department queries unchanged because the program reported no reservation about them and they compiled and ran."
  ]
}
```