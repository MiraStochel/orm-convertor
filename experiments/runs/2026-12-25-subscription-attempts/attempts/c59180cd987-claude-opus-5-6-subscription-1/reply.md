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
        return connection.Query<dynamic>(Sql).ToList();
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
        WHERE p.[Name] <> @parentName
           OR @parentName IS NULL
        """;

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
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
    private const string Sql = """
        SELECT ol.[CompanyId] AS [CompanyId],
               ol.[OrderId] AS [OrderId],
               SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Total]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        GROUP BY ol.[CompanyId], ol.[OrderId]
        """;

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
        return connection.Query<dynamic>(Sql).ToList();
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
        return connection.Query<dynamic>(Sql).ToList();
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
    "The interface supplied the user's e-mail address; it was not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report.",
    "The interface supplied system instructions (agent identity, a note on time estimates, handling of downloaded files); they had no influence on the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the statements about NHibernate behaviour below come from knowledge of the library and were not checked against its source or a running session.",
    "NHibernate's LINQ provider turns the implicit association joins of a where clause into inner joins when the predicate compares a member behind the association with a non-null value, also for '!='. Departments without a parent (or without a grandparent in FindDepartmentsWithOtherGrandparent) are therefore not returned, and the translation uses INNER JOIN.",
    "NHibernate's LINQ provider adds 'or <member> is null' to '!=' on a nullable member. In FindDepartmentsBesideBranch, departments whose parent is itself a root department are therefore returned. For the Name comparisons the addition has no effect after an inner join, because the column Name is NOT NULL, and it is left out.",
    "If parentName is null, NHibernate translates the comparison to 'is not null', which returns every department that has a parent; the condition '@parentName IS NULL' reproduces this, and the parameter is declared as string?.",
    "NHibernate types the HQL products int * decimal, their sum and max, and decimal / 4 as Decimal and returns the value SQL Server computes without rounding it; the translation returns the same SQL expressions, with 4 kept as a literal so that the scale of the quotient is the same.",
    "The source queries have no ordering, so the translation adds no ORDER BY and the row order is unspecified.",
    "ShopDepartment.Parent is kept as a property to preserve the names of the input; it corresponds to no column of its own and no query fills it.",
    "The Equals and GetHashCode overrides, the Serializable attributes and the virtual modifiers served NHibernate (composite identifiers and proxies) and are omitted, because plain classes are asked for.",
    "Each static class carries the suffix 'Query', because a C# method cannot have the name of its enclosing class; the method carries the name of the source query."
  ]
}
```