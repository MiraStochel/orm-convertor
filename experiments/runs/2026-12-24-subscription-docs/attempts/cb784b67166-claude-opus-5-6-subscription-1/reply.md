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

    // Navigation property of the source; it reads no column and Dapper leaves it null.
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
    // NHibernate joins the parent with an inner join: departments without a parent are not returned.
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

        // NHibernate types Int32 * Decimal(18,4) as Int32 and reads the column with Convert.ToInt32.
        foreach (IDictionary<string, object?> row in rows)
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    // NHibernate joins the parent with an inner join: departments without a parent are not returned.
    // For a null parentName it compares with IS NOT NULL, which every joined parent satisfies.
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> @parentName
           OR @parentName IS NULL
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

        // NHibernate types Int32 * Decimal(18,4) as Int32 and its sum as Int64:
        // the server sums the decimals and the result is read with Convert.ToInt64.
        foreach (IDictionary<string, object?> row in rows)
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
    // NHibernate joins the parent with an inner join and adds the IS NULL test to the inequality:
    // departments whose parent is a root are returned, departments without a parent are not.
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

        // NHibernate types Int32 * Decimal(18,4), and its max, as Int32 and reads the column with Convert.ToInt32.
        foreach (IDictionary<string, object?> row in rows)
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
    // NHibernate joins the parent and the grandparent with inner joins:
    // departments without a grandparent are not returned.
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

        // NHibernate types Decimal(18,4) / Int32 literal as Int32 and reads the column with Convert.ToInt32.
        foreach (IDictionary<string, object?> row in rows)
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
    "The interface supplied the user's email address as automatic context; it was ignored and not used in the translation.",
    "The interface supplied environment details (agent identity, working directory, platform, shell, operating system, current date, general handling and timing instructions); they were not used in the translation, except that the model name in this report comes from them."
  ],
  "assumptions": [
    "Nothing was compiled or run; the statements about the behaviour of NHibernate 5.7.0 come from my knowledge of it and were not verified against its source or a database.",
    "LINQ inequality through a many-to-one (d.Parent.Name != ..., d.Parent.Parent.Name != ..., d.Parent.ParentDepartmentId != ...): NHibernate makes these joins inner joins, so departments without the parent (or grandparent) are not returned.",
    "NHibernate adds 'or <column> is null' to such an inequality. This matters only for the nullable ParentDepartmentId in FindDepartmentsBesideBranch, where departments whose parent is a root are returned; Name is NOT NULL, so the test is omitted there.",
    "FindDepartmentsNotUnder: for a null parentName NHibernate would generate IS NOT NULL, so all departments that have a parent are returned; the SQL reproduces this with '@parentName IS NULL'.",
    "HQL arithmetic between Int32 and Decimal: UnitPrice is mapped with precision 18 and scale 4, so its type is not the default NHibernateUtil.Decimal instance, and I assume that NHibernate resolves the type of the mixed Int32/Decimal expression to Int32. The server computes a decimal, but the source query returns the value converted by Convert.ToInt32 (rounded to the nearest integer, halves to even). This is the least certain assumption and it affects FindLineTotals, FindOrderTotals, FindTopLineValues and FindInstallments.",
    "In FindOrderTotals the sum of an Int32-typed expression is typed Int64 by NHibernate; the server sums unrounded decimals and only the final sum is converted with Convert.ToInt64. In FindTopLineValues max keeps the type Int32.",
    "The integer conversion is done in C# on the rows Dapper returns, because T-SQL ROUND and CAST do not round halves to even. If the source query returned unrounded decimals after all, removing the foreach loop from these four methods would give them.",
    "No query of the input has an order by, so the order of the rows is not defined and none was added.",
    "ShopDepartment.Parent is kept as a property for the sake of its name, although it reads no column; Dapper never fills it.",
    "The Equals and GetHashCode overrides, the Serializable attributes and the virtual modifiers of the source entities served NHibernate's composite identifiers and proxies; they were left out of the plain Dapper classes.",
    "Shop.hbm.xml has no counterpart in Dapper: its table, schema and column names are written into the SQL texts and the property names of the entities.",
    "Each query class carries the name of its query with the suffix Query, because a C# class cannot contain a method of its own name; the method has the name of the source query."
  ]
}
```