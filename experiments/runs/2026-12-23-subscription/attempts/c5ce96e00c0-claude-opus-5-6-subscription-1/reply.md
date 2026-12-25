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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> N'Tools' OR p.[Name] IS NULL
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

        // NHibernate types the product as Int32 and reads it with Convert.ToInt32 (half to even).
        foreach (dynamic item in rows)
        {
            var row = (IDictionary<string, object?>)item;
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
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[Name] <> @parentName OR @parentName IS NULL
        """;

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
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

        // NHibernate types the sum of an Int32 expression as Int64 and reads it with
        // Convert.ToInt64 (half to even); the sum itself is computed unrounded by the server.
        foreach (dynamic item in rows)
        {
            var row = (IDictionary<string, object?>)item;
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
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL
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

        // NHibernate types the maximum like its argument, Int32, and reads it with
        // Convert.ToInt32 (half to even).
        foreach (dynamic item in rows)
        {
            var row = (IDictionary<string, object?>)item;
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
    private const string Sql = """
        SELECT d.[DepartmentId] AS [DepartmentId],
               d.[Name] AS [Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        INNER JOIN [{{schema}}].[ShopDepartments] AS p
            ON p.[DepartmentId] = d.[ParentDepartmentId]
        INNER JOIN [{{schema}}].[ShopDepartments] AS g
            ON g.[DepartmentId] = p.[ParentDepartmentId]
        WHERE g.[Name] <> N'Tools' OR g.[Name] IS NULL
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

        // NHibernate types the quotient as Int32 and reads it with Convert.ToInt32 (half to even).
        foreach (dynamic item in rows)
        {
            var row = (IDictionary<string, object?>)item;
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
    "The user's email address, attached by the interface; not used for the translation",
    "Environment information from the interface (working directory, platform, shell, OS version, current date, notes on handling files); not used for the translation",
    "System instructions of the interface (Claude Agent SDK identity, a note on time estimates); not used for the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; the behaviour of NHibernate 5.7.0 is stated from memory of its source code, together with the findings of the check given in the message.",
    "HQL arithmetic: NHibernate recognises a decimal operand only when its type is the default Decimal type instance. A property mapped with precision 18 and scale 4 has a type instance of its own, so an expression of an Int32 and such a Decimal is typed Int32. The check, which found the unrounded decimals of all four arithmetic queries to differ, is consistent with this; the exact rounding is inferred, not confirmed.",
    "NHibernate reads an Int32 result with Convert.ToInt32, which rounds a decimal to the nearest integer and a half to the even neighbour. T-SQL's ROUND and CAST round differently, so the SQL returns the unrounded value and the query method converts it in C#. Total of FindLineTotals, TopLineValue and Installment are therefore int values.",
    "NHibernate types sum over an Int32 expression as Int64, so Total of FindOrderTotals is a long, converted with Convert.ToInt64. SUM and MAX are computed by the server over the unrounded products, and only the result is rounded.",
    "A value outside the range of the integer type raises an OverflowException, as the same conversion does in NHibernate.",
    "The converted value is written back into the dynamic row of Dapper through its IDictionary<string, object> interface; the names and the order of the columns stay as they are.",
    "LINQ inequality through the many-to-one Parent: NHibernate turns the join into an inner join, so departments without a parent (or, in FindDepartmentsWithOtherGrandparent, without a grandparent) are not returned.",
    "NHibernate's LINQ provider translates 'x != value' on a mapped property as 'x <> value or x is null'. In FindDepartmentsBesideBranch, departments whose parent exists but is itself a root department are therefore returned.",
    "If parentName is null, FindDepartmentsNotUnder returns every department that has a parent; the condition '@parentName IS NULL' reproduces NHibernate's 'is not null' comparison, and the parameter is declared as string? for that reason.",
    "The source queries have no order by, so none was added and the row order is unspecified.",
    "The entities are plain classes: the virtual modifiers, the Serializable attributes and the Equals/GetHashCode overrides, which NHibernate needs for proxies and composite keys, were dropped. ShopDepartment.Parent was kept as a property, but no query fills it.",
    "Each query class is named after its query with the suffix Query, because a C# class cannot contain a method with its own name; the method carries the name of the query.",
    "Shop.hbm.xml has no file of its own in the translation: its table and column names are written into the SQL texts, and the entity properties have the names of the columns."
  ]
}
```