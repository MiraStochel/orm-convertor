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
    public ShopDepartment? Parent { get; set; }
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    // NHibernate joins the parent with an inner join here: departments without a parent are not returned.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> N'Tools'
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
        SELECT ol.[LineNumber] AS [LineNumber],
               ol.[Quantity] * ol.[UnitPrice] AS [Total]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        """;

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query<dynamic>(Sql).ToList();

        // NHibernate types Int32 * Decimal(18,4) as Int32 and reads the value with Convert.ToInt32,
        // which rounds to the nearest integer and a half to the even one.
        foreach (IDictionary<string, object> row in rows)
        {
            row["Total"] = Convert.ToInt32((decimal)row["Total"]);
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
    // NHibernate joins the parent with an inner join here: departments without a parent are not returned.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> @parentName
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
        SELECT ol.[CompanyId] AS [CompanyId],
               ol.[OrderId] AS [OrderId],
               SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Total]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        GROUP BY ol.[CompanyId], ol.[OrderId]
        """;

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query<dynamic>(Sql).ToList();

        // NHibernate types Int32 * Decimal(18,4) as Int32 and the sum over it as Int64. The server sums
        // the exact decimals; only the finished sum is read with Convert.ToInt64 (half to even).
        foreach (IDictionary<string, object> row in rows)
        {
            row["Total"] = Convert.ToInt64((decimal)row["Total"]);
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
    // The parent is inner-joined (departments without a parent are not returned),
    // while a parent that is itself a root satisfies the inequality.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE (p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL)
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
        SELECT ol.[ProductId] AS [ProductId],
               MAX(ol.[Quantity] * ol.[UnitPrice]) AS [TopLineValue]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        GROUP BY ol.[ProductId]
        """;

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query<dynamic>(Sql).ToList();

        // NHibernate types Int32 * Decimal(18,4), and the maximum over it, as Int32 and reads the value
        // with Convert.ToInt32, which rounds to the nearest integer and a half to the even one.
        foreach (IDictionary<string, object> row in rows)
        {
            row["TopLineValue"] = Convert.ToInt32((decimal)row["TopLineValue"]);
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
    // NHibernate joins both levels with inner joins here: departments without a grandparent are not returned.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        INNER JOIN [{{schema}}].[ShopDepartments] AS g
            ON g.[DepartmentId] = p.[ParentDepartmentId]
        WHERE g.[Name] <> N'Tools'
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
        SELECT p.[ProductId] AS [ProductId],
               p.[UnitPrice] / 4 AS [Installment]
        FROM [{{schema}}].[ShopProducts] AS p
        """;

    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query<dynamic>(Sql).ToList();

        // NHibernate types Decimal(18,4) / Int32 as Int32 and reads the value with Convert.ToInt32,
        // which rounds to the nearest integer and a half to the even one.
        foreach (IDictionary<string, object> row in rows)
        {
            row["Installment"] = Convert.ToInt32((decimal)row["Installment"]);
        }

        return rows;
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates; it had no bearing on the translation.",
    "The previous answer and the result of its check, both supplied in the message."
  ],
  "assumptions": [
    "I compiled and ran nothing; the NHibernate behaviour described here comes from memory of its source code and from the check result in the message.",
    "HQL arithmetic between an Int32 operand and a property mapped as Decimal with precision 18 and scale 4 is typed Int32 by NHibernate: the mapped type is a different instance from NHibernateUtil.Decimal, so the decimal case is missed and the Int32 case applies. The check result, in which exactly the four arithmetic queries differed, fits this.",
    "NHibernate therefore reads Quantity * UnitPrice, max(Quantity * UnitPrice) and UnitPrice / 4 with Convert.ToInt32, and sum(Quantity * UnitPrice) as Int64 with Convert.ToInt64. Both round to the nearest integer, and a half to the even integer.",
    "The server still computes, sums and compares the exact decimals; only the finished value of each row is rounded. The translation does this in C# after the query, because T-SQL ROUND rounds a half away from zero and CAST to INT truncates.",
    "The rounded values are written back into the dynamic rows Dapper returns, so the column names and their order stay as they are. Total is a 32-bit integer in FindLineTotals and a 64-bit integer in FindOrderTotals; TopLineValue and Installment are 32-bit integers.",
    "A value outside the range of the integer type raises an OverflowException, as the conversion in NHibernate is assumed to do.",
    "For a '!=' comparison through a many-to-one path (d.Parent.Name, d.Parent.Parent.Name, d.Parent.ParentDepartmentId), the NHibernate LINQ provider emits inner joins, so departments without the parent (or grandparent) are not returned.",
    "For '!=' on a nullable member, NHibernate adds 'or <member> is null'. This is kept for Parent.ParentDepartmentId, so children of a root department are returned. It is omitted for Name, which is NOT NULL and inner-joined, so the check could never be true.",
    "parentName is never null, because it is described as a string and declared non-nullable.",
    "No query has an ordering in the source, so none was added and row order is unspecified.",
    "The entities are plain classes: the virtual modifiers, the [Serializable] attributes and the Equals/GetHashCode overrides, which served NHibernate proxies and composite identifiers, were dropped.",
    "ShopDepartment.Parent is kept to preserve the property names; no query fills it.",
    "Each static class carries the query name with the suffix 'Query', because a C# method cannot have the same name as its enclosing class; the method carries the exact query name."
  ]
}
```