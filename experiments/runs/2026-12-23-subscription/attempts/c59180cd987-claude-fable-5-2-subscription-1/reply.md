FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

// Table [{{schema}}].[ShopCustomers]; key: CustomerId (identity).
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

// Table [{{schema}}].[ShopOrders]; key: CompanyId, OrderId.
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Table [{{schema}}].[ShopOrderLines]; key: CompanyId, OrderId, LineNumber.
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

// Table [{{schema}}].[ShopOrderLineAllocations]; key: CompanyId, OrderId, LineNumber, AllocationId.
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

// Table [{{schema}}].[ShopProducts]; key: ProductId.
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

// Table [{{schema}}].[ShopDepartments]; key: DepartmentId.
// Parent is the department referenced by ParentDepartmentId; Dapper does not populate it
// (no column carries that name), the queries join the table to itself in SQL instead.
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public ShopDepartment? Parent { get; set; }
    public string Name { get; set; } = string.Empty;
}

// Table [{{schema}}].[ShopProductLinks]; key: LinkId.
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
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON d.[ParentDepartmentId] = p.[DepartmentId]
            WHERE p.[Name] <> N'Tools' OR p.[Name] IS NULL
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   ol.[Quantity] * ol.[UnitPrice] AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        // NHibernate turns "x != <null value>" into "x is not null".
        if (parentName is null)
        {
            const string sqlForNull = """
                SELECT d.[DepartmentId] AS [DepartmentId],
                       d.[Name] AS [Name]
                FROM [{{schema}}].[ShopDepartments] AS d
                INNER JOIN [{{schema}}].[ShopDepartments] AS p
                    ON d.[ParentDepartmentId] = p.[DepartmentId]
                WHERE p.[Name] IS NOT NULL
                """;

            return connection.Query(sqlForNull).ToList();
        }

        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON d.[ParentDepartmentId] = p.[DepartmentId]
            WHERE p.[Name] <> @parentName OR p.[Name] IS NULL
            """;

        return connection.Query(sql, new { parentName }).ToList();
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
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId] AS [CompanyId],
                   ol.[OrderId] AS [OrderId],
                   SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[CompanyId], ol.[OrderId]
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON d.[ParentDepartmentId] = p.[DepartmentId]
            WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL
            """;

        return connection.Query(sql, new { departmentId }).ToList();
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
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[ProductId] AS [ProductId],
                   MAX(ol.[Quantity] * ol.[UnitPrice]) AS [TopLineValue]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON d.[ParentDepartmentId] = p.[DepartmentId]
            INNER JOIN [{{schema}}].[ShopDepartments] AS g
                ON p.[ParentDepartmentId] = g.[DepartmentId]
            WHERE g.[Name] <> N'Tools' OR g.[Name] IS NULL
            """;

        return connection.Query(sql).ToList();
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
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   p.[UnitPrice] / 4 AS [Installment]
            FROM [{{schema}}].[ShopProducts] AS p
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached interface note giving the user's account e-mail address; ignored and not reproduced.",
    "An interface-supplied environment description (working directory, platform, shell, OS version, current date, model identity); ignored except for the model identity, which is used only in the model field of this report."
  ],
  "assumptions": [
    "Main assumption, from memory of NHibernate 5.7 and not verified by running it: for a LINQ where-clause of the form d.Parent.X != value, the HQL is 'X != :p or X is null', but the WhereJoinDetector treats the comparison as unable to be true for a missing parent and makes the join on Parent an INNER join. The four department queries therefore use INNER JOINs plus 'OR ... IS NULL', and departments without a parent (or without a grandparent in FindDepartmentsWithOtherGrandparent) are not returned. If NHibernate in fact keeps a LEFT join here, those four queries would additionally have to return such departments.",
    "FindDepartmentsNotUnder: when parentName is null, NHibernate translates the comparison to 'Name is not null'; the method reproduces that with a separate SQL text, and the parameter is declared string? so that a null argument compiles without a warning.",
    "The constant \"Tools\" is written as the literal N'Tools' instead of a parameter; NHibernate sends it as an nvarchar parameter, which compares identically under the database collation.",
    "The HQL arithmetic (Quantity * UnitPrice, UnitPrice / 4, SUM and MAX over the product) is emitted as the same T-SQL expressions NHibernate generates, with no CAST or ROUND, so SQL Server returns the same decimal values; the literal 4 stays an integer literal as in the HQL.",
    "No ORDER BY is added because the source queries have none; row order is whatever SQL Server returns and the comparison is assumed not to depend on it.",
    "Shop.hbm.xml has no Dapper counterpart file: its table, schema and column mapping is carried by the entity classes in Shop.cs (table named in a comment on each class) and by the SQL texts.",
    "The entity classes are kept in one file Shop.cs as in the input; virtual modifiers, [Serializable] and the Equals/GetHashCode overrides needed by NHibernate composite ids are dropped because Dapper does not need them.",
    "ShopDepartment.Parent is kept as a property to preserve the input's property names, but Dapper never populates it.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable-reference warnings.",
    "Each query class is named <QueryName>Query, because a C# class cannot contain a method with its own name; the method carries the query name. Output files are named <QueryName>.cs.",
    "Each query file repeats using directives for System.Collections.Generic and System.Linq although the caller's implicit usings also supply them, so that the file is self-contained.",
    "No command timeout, transaction or Dapper setting is configured in the translation; the connection is used as given."
  ]
}
```