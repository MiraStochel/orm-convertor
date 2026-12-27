FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Row of [{{schema}}].[ShopCustomers].</summary>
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

/// <summary>Row of [{{schema}}].[ShopOrders].</summary>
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

/// <summary>Row of [{{schema}}].[ShopOrderLines].</summary>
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

/// <summary>Row of [{{schema}}].[ShopOrderLineAllocations].</summary>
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

/// <summary>Row of [{{schema}}].[ShopProducts].</summary>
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

/// <summary>Row of [{{schema}}].[ShopDepartments].</summary>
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

/// <summary>Row of [{{schema}}].[ShopProductLinks].</summary>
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
    // Inner join: a department without a parent is not returned.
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
    // Inner join: a department without a parent is not returned.
    // A null parentName means "parent name is not null", as in the LINQ source.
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
    // Inner join: a department without a parent is not returned.
    // A department whose parent is itself a root is returned (IS NULL branch).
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
    // Inner joins: a department without a parent or a grandparent is not returned.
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
    "The interface supplied the user's e-mail address; ignored.",
    "The interface supplied environment details (working directory, platform, shell, operating system version, current date) and general agent instructions; not used for the translation."
  ],
  "assumptions": [
    "NHibernate's behaviour is taken from memory of its LINQ provider and HQL translator; nothing was compiled or run.",
    "The LINQ provider is assumed to use an inner join for a many-to-one path inside a != comparison with a non-null value. Departments without a parent (or, for FindDepartmentsWithOtherGrandparent, without a grandparent) are therefore not returned.",
    "In FindDepartmentsBesideBranch the compared property ParentDepartmentId is mapped as nullable, so NHibernate is assumed to add an 'is null' alternative to the inequality: departments whose parent is a root are returned, while departments that have no parent are not.",
    "A null parentName in FindDepartmentsNotUnder is assumed to become 'is not null' in the LINQ provider; the SQL returns every department with a parent in that case. The parameter is declared as string? for this reason.",
    "The HQL arithmetic over Int32 and Decimal is assumed to be typed as Decimal by NHibernate and returned without rounding, so the plain T-SQL expressions give the same values. The literal 4 stays inline so that the scale of the division is the same.",
    "The source queries have no ORDER BY, so the translations have none and row order is unspecified.",
    "The navigation property ShopDepartment.Parent is omitted because the entity classes are to hold only properties for the columns they read; ParentDepartmentId carries the column. The virtual modifiers, the Serializable attributes and the Equals/GetHashCode overrides, which served NHibernate, are omitted as well.",
    "Each query class is named after its query with the suffix Query, because a C# class cannot contain a method with the class's own name; the method keeps the source name."
  ]
}
```