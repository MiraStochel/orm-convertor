FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLineAllocation other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public ShopDepartment? Parent { get; set; }
    public string Name { get; set; } = string.Empty;
}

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
            WHERE p.[Name] <> N'Tools'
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
                   CAST(ROUND(v.[RawTotal], 0) AS INT)
                   - CASE WHEN ABS(v.[RawTotal] % 1) = 0.5
                               AND CAST(ROUND(v.[RawTotal], 0) AS INT) % 2 <> 0
                          THEN CAST(SIGN(v.[RawTotal]) AS INT)
                          ELSE 0 END AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            CROSS APPLY (VALUES (ol.[Quantity] * ol.[UnitPrice])) AS v ([RawTotal])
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
        const string sql = """
            SELECT d.[DepartmentId] AS [DepartmentId],
                   d.[Name] AS [Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON d.[ParentDepartmentId] = p.[DepartmentId]
            WHERE (p.[Name] <> @parentName OR @parentName IS NULL)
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
            SELECT t.[CompanyId] AS [CompanyId],
                   t.[OrderId] AS [OrderId],
                   CAST(ROUND(t.[RawTotal], 0) AS BIGINT)
                   - CASE WHEN ABS(t.[RawTotal] % 1) = 0.5
                               AND CAST(ROUND(t.[RawTotal], 0) AS BIGINT) % 2 <> 0
                          THEN CAST(SIGN(t.[RawTotal]) AS BIGINT)
                          ELSE 0 END AS [Total]
            FROM (
                SELECT ol.[CompanyId] AS [CompanyId],
                       ol.[OrderId] AS [OrderId],
                       SUM(ol.[Quantity] * ol.[UnitPrice]) AS [RawTotal]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.[CompanyId], ol.[OrderId]
            ) AS t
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
            WHERE (p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL)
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
            SELECT t.[ProductId] AS [ProductId],
                   CAST(ROUND(t.[RawTopLineValue], 0) AS INT)
                   - CASE WHEN ABS(t.[RawTopLineValue] % 1) = 0.5
                               AND CAST(ROUND(t.[RawTopLineValue], 0) AS INT) % 2 <> 0
                          THEN CAST(SIGN(t.[RawTopLineValue]) AS INT)
                          ELSE 0 END AS [TopLineValue]
            FROM (
                SELECT ol.[ProductId] AS [ProductId],
                       MAX(ol.[Quantity] * ol.[UnitPrice]) AS [RawTopLineValue]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.[ProductId]
            ) AS t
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
            INNER JOIN [{{schema}}].[ShopDepartments] AS gp
                ON p.[ParentDepartmentId] = gp.[DepartmentId]
            WHERE gp.[Name] <> N'Tools'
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
                   CAST(ROUND(v.[RawInstallment], 0) AS INT)
                   - CASE WHEN ABS(v.[RawInstallment] % 1) = 0.5
                               AND CAST(ROUND(v.[RawInstallment], 0) AS INT) % 2 <> 0
                          THEN CAST(SIGN(v.[RawInstallment]) AS INT)
                          ELSE 0 END AS [Installment]
            FROM [{{schema}}].[ShopProducts] AS p
            CROSS APPLY (VALUES (p.[UnitPrice] / 4)) AS v ([RawInstallment])
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt describing the local environment (working directory, platform, shell, OS version, current date, model identity). It was ignored for the translation; only the model identity is used in this report.",
    "The interface automatically attached a reminder containing the user's e-mail address. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my recollection of NHibernate 5.7.0 behaviour.",
    "LINQ queries with != over d.Parent: I assume NHibernate's where-clause join detection treats a comparison on an empty outer join as never true and so turns the implied joins on Parent (and Parent.Parent) into INNER JOINs. Departments without a parent (or, for FindDepartmentsWithOtherGrandparent, without a grandparent) are therefore not returned. If NHibernate 5.7.0 actually keeps LEFT OUTER JOINs here, the four department queries would need LEFT JOIN plus OR ... IS NULL instead.",
    "NHibernate's null-aware inequality (x <> value OR x IS NULL) is kept where it can matter: on the nullable column ParentDepartmentId in FindDepartmentsBesideBranch. It is omitted for Name, which is NOT NULL and only read from inner-joined rows.",
    "FindDepartmentsNotUnder with a null parentName: I assume NHibernate's predicate reduces to the parent name being not null, so every department that has a parent is returned; the SQL does this with OR @parentName IS NULL. The parameter is declared string? so a null argument compiles without warning.",
    "The constant \"Tools\", which NHibernate sends as an nvarchar parameter, is inlined as the literal N'Tools'; the comparison uses the column collation either way.",
    "HQL arithmetic queries: I assume NHibernate 5.7.0 resolves the result type of Int32 * Decimal(18,4) and of Decimal(18,4) / integer literal to Int32, because the type mapped with precision and scale is a different instance from NHibernateUtil.Decimal and the arithmetic node compares types by reference. On that assumption sum(...) is typed Int64 and max(...) Int32, and the driver's decimal value is converted with Convert.ToInt32 / Convert.ToInt64, which rounds midpoints to even.",
    "Accordingly Total (FindLineTotals), TopLineValue and Installment are returned as INT and Total (FindOrderTotals) as BIGINT, with round-half-to-even emulated in T-SQL on the exact decimal result (for the sum, on the aggregated value, not per line). If NHibernate 5.7.0 actually types these expressions as Decimal, the rounding wrapper must be removed and the raw expression returned.",
    "Values outside the INT / BIGINT range raise an error in the translation, as the conversion would throw in NHibernate.",
    "The source queries have no ORDER BY, so none was added; row order is unspecified in both source and translation.",
    "Shop.hbm.xml has no counterpart file in Dapper; its table, schema and column mapping is carried by the SQL texts and by the property names of the entity classes in Shop.cs.",
    "Entity classes: virtual and [Serializable] were dropped as NHibernate-specific; the Equals/GetHashCode overrides of the composite-key classes were kept; non-nullable string properties are initialised to string.Empty to compile cleanly with nullable reference types.",
    "ShopDepartment.Parent is kept as a property to preserve the source's property names, but Dapper does not populate it (it has no column of its own; ParentDepartmentId carries the value).",
    "Each query class is named after its method plus the suffix Query, because C# does not allow a member to have the same name as its enclosing type; the method names equal the query names.",
    "The using directives for System.Collections.Generic and System.Linq are written explicitly although the caller also supplies them as implicit usings."
  ]
}
```