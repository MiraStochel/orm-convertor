FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

/// <summary>Row of the table [{{schema}}].[ShopCustomers] (key: CustomerId, identity).</summary>
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

/// <summary>Row of the table [{{schema}}].[ShopOrders] (key: CompanyId, OrderId).</summary>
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

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

/// <summary>Row of the table [{{schema}}].[ShopOrderLines] (key: CompanyId, OrderId, LineNumber).</summary>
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

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

/// <summary>Row of the table [{{schema}}].[ShopOrderLineAllocations] (key: CompanyId, OrderId, LineNumber, AllocationId).</summary>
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

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber)
            && Equals(AllocationId, other.AllocationId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}

/// <summary>Row of the table [{{schema}}].[ShopProducts] (key: ProductId).</summary>
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

/// <summary>Row of the table [{{schema}}].[ShopDepartments] (key: DepartmentId).</summary>
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }

    /// <summary>
    /// The parent department (ParentDepartmentId -> DepartmentId). It is not a column:
    /// Dapper does not fill it, the queries join the table to itself in SQL instead.
    /// </summary>
    public ShopDepartment? Parent { get; set; }

    public string Name { get; set; } = string.Empty;
}

/// <summary>Row of the table [{{schema}}].[ShopProductLinks] (key: LinkId).</summary>
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderTools_Query
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        // NHibernate LINQ: d.Parent.Name != "Tools"
        //   -> inner join on the parent (the comparison cannot be true for a missing parent)
        //   -> "<> or is null" for the compared value.
        const string sql = @"
SELECT d.[DepartmentId] AS [DepartmentId]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE p.[Name] <> N'Tools' OR p.[Name] IS NULL";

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

public static class FindLineTotals_Query
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.[LineNumber] AS [LineNumber],
       ol.[Quantity] * ol.[UnitPrice] AS [Total]
FROM [{{schema}}].[ShopOrderLines] AS ol";

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types the HQL expression "Int32 * Decimal(18,4)" as Int32 and reads the
        // column with Convert.ToInt32, which rounds the decimal to the nearest integer
        // (midpoint to even). The same conversion is applied here.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            object? total = columns["Total"];
            if (total is not null)
            {
                columns["Total"] = Convert.ToInt32(total);
            }
        }

        return rows;
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnder_Query
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        if (parentName is null)
        {
            // NHibernate LINQ turns a comparison with a null value into "is not null".
            const string sqlForNull = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE p.[Name] IS NOT NULL";

            return connection.Query(sqlForNull).ToList();
        }

        const string sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE p.[Name] <> @parentName OR p.[Name] IS NULL";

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

public static class FindOrderTotals_Query
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.[CompanyId] AS [CompanyId],
       ol.[OrderId] AS [OrderId],
       SUM(ol.[Quantity] * ol.[UnitPrice]) AS [Total]
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.[CompanyId], ol.[OrderId]";

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types "Int32 * Decimal(18,4)" as Int32, sum() of an Int32 as Int64, and
        // reads the column with Convert.ToInt64, which rounds the decimal sum to the nearest
        // integer (midpoint to even). The same conversion is applied here.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            object? total = columns["Total"];
            if (total is not null)
            {
                columns["Total"] = Convert.ToInt64(total);
            }
        }

        return rows;
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranch_Query
{
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        // NHibernate LINQ: d.Parent.ParentDepartmentId != departmentId
        //   -> inner join on the parent, "<> or is null" for the nullable column of the parent.
        const string sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON d.[ParentDepartmentId] = p.[DepartmentId]
WHERE p.[ParentDepartmentId] <> @departmentId OR p.[ParentDepartmentId] IS NULL";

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

public static class FindTopLineValues_Query
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.[ProductId] AS [ProductId],
       MAX(ol.[Quantity] * ol.[UnitPrice]) AS [TopLineValue]
FROM [{{schema}}].[ShopOrderLines] AS ol
GROUP BY ol.[ProductId]";

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types "Int32 * Decimal(18,4)" as Int32, max() keeps that type, and the
        // column is read with Convert.ToInt32, which rounds the decimal to the nearest integer
        // (midpoint to even). The same conversion is applied here.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            object? topLineValue = columns["TopLineValue"];
            if (topLineValue is not null)
            {
                columns["TopLineValue"] = Convert.ToInt32(topLineValue);
            }
        }

        return rows;
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparent_Query
{
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        // NHibernate LINQ: d.Parent.Parent.Name != "Tools"
        //   -> inner joins on the parent and on the grandparent, "<> or is null" for the value.
        const string sql = @"
SELECT d.[DepartmentId] AS [DepartmentId],
       d.[Name] AS [Name]
FROM [{{schema}}].[ShopDepartments] AS d
INNER JOIN [{{schema}}].[ShopDepartments] AS p
    ON d.[ParentDepartmentId] = p.[DepartmentId]
INNER JOIN [{{schema}}].[ShopDepartments] AS g
    ON p.[ParentDepartmentId] = g.[DepartmentId]
WHERE g.[Name] <> N'Tools' OR g.[Name] IS NULL";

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

public static class FindInstallments_Query
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductId] AS [ProductId],
       p.[UnitPrice] / 4 AS [Installment]
FROM [{{schema}}].[ShopProducts] AS p";

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types the HQL expression "Decimal(18,4) / 4" as Int32 (the type of the
        // integer literal) and reads the column with Convert.ToInt32, which rounds the decimal
        // to the nearest integer (midpoint to even). The same conversion is applied here.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            object? installment = columns["Installment"];
            if (installment is not null)
            {
                columns["Installment"] = Convert.ToInt32(installment);
            }
        }

        return rows;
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
    "A system prompt from the interface with the agent identity, the model name and an environment description (working directory, platform, shell, OS version, current date). Only the model name was used, for the 'model' field of this report; the rest was ignored.",
    "An automatically attached system reminder carrying the user's e-mail address. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my recollection of NHibernate 5.x and Dapper 2.1 behaviour.",
    "LINQ joins: NHibernate's where-clause join detection uses an INNER JOIN for 'd.Parent.X != value', because under SQL three-valued logic the comparison cannot be true for a missing parent. Departments without a parent (or, in FindDepartmentsWithOtherGrandparent, without a grandparent) are therefore not returned. If NHibernate 5.7.0 uses a LEFT JOIN here instead, the four department queries would additionally return those rows.",
    "LINQ '!=': NHibernate renders it as 'x <> value OR x IS NULL' when the left side can be null. This matters for FindDepartmentsBesideBranch, which also returns departments whose parent has a NULL ParentDepartmentId.",
    "FindDepartmentsNotUnder with a null parentName: NHibernate treats a null value as the null constant and renders 'd.Parent.Name is not null', so the method runs that SQL. The parameter is declared 'string?' so that both null and non-null calls compile without warnings.",
    "HQL arithmetic types: the mapping gives UnitPrice the dimensioned type Decimal(18,4), which is not the NHibernateUtil.Decimal instance. NHibernate's type resolution for binary arithmetic therefore falls through to Int32 for 'ol.Quantity * ol.UnitPrice' and for 'p.UnitPrice / 4'. sum() of an Int32 is typed Int64 and max() keeps Int32.",
    "HQL arithmetic values: NHibernate reads those columns with Convert.ToInt32 / Convert.ToInt64, which round the SQL Server decimal to the nearest integer, midpoint to even. The translation runs the same SQL expression and applies the same conversion to the column of each Dapper row, so Total (FindLineTotals), TopLineValue and Installment are Int32 and Total (FindOrderTotals) is Int64. If NHibernate 5.7.0 types these expressions as Decimal instead, the conversion loops would have to be removed.",
    "The dynamic rows are Dapper's own row objects from the non-generic Query; in the four HQL translations the computed column is replaced in place through the row's IDictionary<string, object> interface.",
    "The string constant \"Tools\" is written as the literal N'Tools'; NHibernate sends it as an nvarchar parameter, which compares identically under the given collation.",
    "No ORDER BY was added, since the source queries have none; the order of the rows is whatever SQL Server returns.",
    "Shop.hbm.xml has no file of its own: Dapper has no mapping file, so its table and column mapping is carried by the entity classes in Shop.cs (table named in a doc comment, properties named after the columns) and by the SQL texts, which write the schema as {{schema}}.",
    "Entity classes: 'virtual' and [Serializable] were dropped as NHibernate-specific; Equals/GetHashCode of the composite-key classes were kept. ShopDepartment.Parent was kept as a property that Dapper does not fill, to preserve the property names of the input. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "Each query class is named '<MethodName>_Query', because a C# class cannot have a member with its own name; the method names and parameter names are those of the source queries. Each query file is named '<MethodName>.cs'.",
    "The command timeout is left at whatever the caller supplies; the translation sets none."
  ]
}
```