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
using System;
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

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types "Int32 * Decimal(18,4)" as Int32 and reads the column with
        // Convert.ToInt32, which rounds the decimal to the nearest integer, midpoints to even.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            if (columns["Total"] is { } value)
            {
                columns["Total"] = Convert.ToInt32(value);
            }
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
using System;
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

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types "Int32 * Decimal(18,4)" as Int32 and sum() over Int32 as Int64;
        // it reads the decimal sum with Convert.ToInt64 (nearest integer, midpoints to even).
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            if (columns["Total"] is { } value)
            {
                columns["Total"] = Convert.ToInt64(value);
            }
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
using System;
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

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types "Int32 * Decimal(18,4)" as Int32, max() keeps that type, and the
        // column is read with Convert.ToInt32 (nearest integer, midpoints to even).
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            if (columns["TopLineValue"] is { } value)
            {
                columns["TopLineValue"] = Convert.ToInt32(value);
            }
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
using System;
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

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types "Decimal(18,4) / <integer literal>" as Int32 and reads the column
        // with Convert.ToInt32 (nearest integer, midpoints to even).
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            if (columns["Installment"] is { } value)
            {
                columns["Installment"] = Convert.ToInt32(value);
            }
        }

        return rows;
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
    "An interface-supplied environment description (working directory, platform, shell, OS version, current date, model identity); ignored except for the model identity, which is used only in the model field of this report.",
    "The previous answer and the result of its check, both supplied in this message; used to correct the four arithmetic queries."
  ],
  "assumptions": [
    "Main correction, from memory of NHibernate 5.7 and not verified by running it: the HQL arithmetic node picks its result type by comparing operand types by reference with NHibernateUtil.Decimal. UnitPrice is mapped as Decimal with precision 18 and scale 4, which is a different type instance, so the check for Decimal fails and the Int32 operand (Quantity, or the literal 4) makes the result Int32.",
    "Following from that: FindLineTotals.Total, FindTopLineValues.TopLineValue and FindInstallments.Installment are returned as Int32, because max() keeps the type of its argument. FindOrderTotals.Total is returned as Int64, because sum() over an Int32 argument is typed Int64.",
    "NHibernate is assumed to read these columns with Convert.ToInt32 and Convert.ToInt64 over the decimal that SQL Server returns, which rounds to the nearest integer with midpoints to even. The translation runs the same T-SQL expression and applies the same Convert call in C#, because T-SQL ROUND and CAST round differently.",
    "The converted value is written back into the Dapper row through its IDictionary<string, object> interface, so each row stays a Dapper dynamic row with the same column names. A value outside the integer range would throw an OverflowException, where NHibernate also fails.",
    "The four department queries are unchanged, since the check found them to agree. They use INNER JOINs on the parent (and grandparent) plus 'OR ... IS NULL', as NHibernate generates for d.Parent.X != value.",
    "FindDepartmentsNotUnder: when parentName is null, NHibernate translates the comparison to 'Name is not null'. The method reproduces that with a separate SQL text, and the parameter is declared string? so that a null argument compiles without a warning.",
    "The constant \"Tools\" is written as the literal N'Tools' instead of a parameter; NHibernate sends it as an nvarchar parameter, which compares identically under the database collation.",
    "No ORDER BY is added because the source queries have none; the comparison is assumed not to depend on row order.",
    "Shop.hbm.xml has no Dapper counterpart file: its table, schema and column mapping is carried by the entity classes in Shop.cs (table named in a comment on each class) and by the SQL texts.",
    "The entity classes are kept in one file Shop.cs as in the input. The virtual modifiers, [Serializable] and the Equals/GetHashCode overrides are dropped because Dapper does not need them.",
    "ShopDepartment.Parent is kept as a property to preserve the input's property names, but Dapper never populates it.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable-reference warnings.",
    "Each query class is named <QueryName>Query, because a C# class cannot contain a method with its own name; the method carries the query name. Output files are named <QueryName>.cs.",
    "Each query file repeats using directives that the caller's implicit usings also supply (System, System.Collections.Generic, System.Linq), so that the file is self-contained.",
    "No command timeout, transaction or Dapper setting is configured in the translation; the connection is used as given."
  ]
}
```