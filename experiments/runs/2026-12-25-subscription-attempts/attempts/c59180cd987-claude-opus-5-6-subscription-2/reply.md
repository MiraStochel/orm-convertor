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
    public ShopDepartment? Parent { get; set; }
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
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    // The source inner-joins the parent: departments without a parent are not returned.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> N'Tools'
        """;

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).AsList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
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
        List<dynamic> rows = connection.Query<dynamic>(Sql).AsList();

        // NHibernate types Int32 * Decimal(18,4) as Int32 and converts the value it reads
        // with Convert.ToInt32 (rounding half to even).
        foreach (IDictionary<string, object> row in rows)
        {
            row["Total"] = Convert.ToInt32(row["Total"]);
        }

        return rows;
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    // The source inner-joins the parent: departments without a parent are not returned.
    // A null parentName becomes "Name is not null" in the source, which holds for every joined parent.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> @parentName
           OR @parentName IS NULL
        """;

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).AsList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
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
        List<dynamic> rows = connection.Query<dynamic>(Sql).AsList();

        // NHibernate types Int32 * Decimal(18,4) as Int32 and the sum of it as Int64; the server sums
        // the exact decimals, and the sum is converted with Convert.ToInt64 (rounding half to even).
        foreach (IDictionary<string, object> row in rows)
        {
            row["Total"] = Convert.ToInt64(row["Total"]);
        }

        return rows;
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
    // The source inner-joins the parent: departments without a parent are not returned,
    // while departments whose parent is itself a root are.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[ParentDepartmentId] <> @departmentId
           OR p.[ParentDepartmentId] IS NULL
        """;

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).AsList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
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
        List<dynamic> rows = connection.Query<dynamic>(Sql).AsList();

        // NHibernate types Int32 * Decimal(18,4), and the maximum of it, as Int32 and converts
        // the value it reads with Convert.ToInt32 (rounding half to even).
        foreach (IDictionary<string, object> row in rows)
        {
            row["TopLineValue"] = Convert.ToInt32(row["TopLineValue"]);
        }

        return rows;
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
    // The source inner-joins parent and grandparent: departments lacking either are not returned.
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
        return connection.Query<dynamic>(Sql).AsList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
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
        List<dynamic> rows = connection.Query<dynamic>(Sql).AsList();

        // NHibernate types Decimal(18,4) / Int32 as Int32 and converts the value it reads
        // with Convert.ToInt32 (rounding half to even).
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
    "Claude Code / Claude Agent SDK system prompt: agent identity, model name, current date, a note on time estimates, and environment details (working directory, operating system, shell, file-handling advice); not used for the translation, except the model name for this report",
    "Context block attached by Claude Code containing the user's e-mail address; not used"
  ],
  "assumptions": [
    "Nothing was compiled or run; the statements about NHibernate 5.7.0 behaviour come from knowledge of the library and were not verified.",
    "NHibernate LINQ turns a navigation path compared with != in a Where clause into an inner join, so departments without a parent (or, for FindDepartmentsWithOtherGrandparent, without a grandparent) are not returned.",
    "In FindDepartmentsBesideBranch, NHibernate adds an 'is null' alternative for the nullable column ParentDepartmentId, so departments whose parent is a root department are returned.",
    "A null parentName is translated by NHibernate into 'is not null'; FindDepartmentsNotUnder therefore returns every department that has a parent in that case.",
    "The mapping of UnitPrice with precision 18 and scale 4 gives a Decimal type instance that NHibernate's HQL arithmetic does not recognise as its default Decimal type. An expression combining it with an Int32 operand is therefore typed Int32: Total of FindLineTotals, TopLineValue and Installment are read as Int32, and the sum in FindOrderTotals as Int64. This is the least certain assumption; if NHibernate returns decimals instead, the conversion loops in these four files have to be removed.",
    "The server computes these expressions as exact decimals and NHibernate converts the value it reads with Convert.ToInt32 or Convert.ToInt64, which round half to even. The translation applies the same conversion to the Dapper rows after the query, and an out-of-range value throws an OverflowException.",
    "No query of the input has an ORDER BY, so the order of the rows is unspecified and none was added.",
    "The entity classes drop the virtual modifiers, the Serializable attribute and the Equals/GetHashCode overrides, which serve NHibernate proxies and composite identifiers. The navigation property ShopDepartment.Parent is kept, but no query fills it.",
    "Each query class is named after its query with the suffix Query, because a C# class cannot contain a method of its own name; the method carries the query name."
  ]
}
```