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
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> N'Tools'
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[Name] <> @parentName
            """;

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            WHERE p.[ParentDepartmentId] <> @departmentId
            """;

        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
                ON p.[DepartmentId] = d.[ParentDepartmentId]
            INNER JOIN [{{schema}}].[ShopDepartments] AS g
                ON g.[DepartmentId] = p.[ParentDepartmentId]
            WHERE g.[Name] <> N'Tools'
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate implicit joins from path expressions in the LINQ where clauses (d.Parent.Name, d.Parent.ParentDepartmentId, d.Parent.Parent.Name) are inner joins, as HQL implicit joins are; departments without a parent (or whose parent has no parent, for the grandparent query) are therefore excluded, and this is reproduced with INNER JOIN.",
    "d.Parent.ParentDepartmentId is read from the joined parent row (its ParentDepartmentId column), not from the child's ParentDepartmentId column.",
    "Each query uses the schema placeholder {{schema}} in every table reference; the hbm.xml schema attribute is not translated because Dapper maps no tables itself.",
    "No ORDER BY is added, because the source queries specify no ordering; rows are assumed to be compared as a multiset.",
    "The LINQ string literal 'Tools' is written as the Unicode literal N'Tools', which has the same comparison semantics as the parameter NHibernate would send.",
    "The parameter parentName is assumed to be non-null; a null value is passed through as SQL NULL and yields no rows under <>.",
    "The parameter departmentId is an int and is passed as an int, matching the 32-bit integer contract.",
    "Each query class is named <MethodName>Query because a C# member may not have the same name as its enclosing type; the public static method keeps the source query name.",
    "Queries return List<dynamic> via connection.Query<dynamic>(sql, ...).ToList(); the dynamic rows carry the SQL aliases, which equal the HQL aliases and LINQ projection member names.",
    "Arithmetic is kept as SQL Server arithmetic: int * decimal(18,4) for line totals, SUM and MAX over those values, and decimal(18,4) / 4 for installments; NHibernate sends the same expressions to SQL Server, so the decimal values match by value (trailing zeros in the scale do not affect equality).",
    "Entity classes are plain classes with one property per column, typed after the column; the many-to-one navigation Parent of ShopDepartment is not a column and is omitted; Equals, GetHashCode, virtual modifiers, and the Serializable attributes of the NHibernate entities are dropped because Dapper needs none of them.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings for properties without a constructor assignment.",
    "The entity classes are not used by the query methods, because each query returns dynamic rows; they are translated for completeness.",
    "The query files import only Dapper and System.Data, because System.Collections.Generic and System.Linq come from the caller's implicit usings.",
    "No repository, configuration, or connection string is produced, as the form requires."
  ]
}
```