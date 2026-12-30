FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
    public virtual string? Notes { get; set; }
}

[Serializable]
public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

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

[Serializable]
public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }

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

[Serializable]
public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }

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

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual ShopDepartment? Parent { get; set; }
    public virtual string Name { get; set; }
}

public class ShopProductLink
{
    public virtual int LinkId { get; set; }
    public virtual int FromProductId { get; set; }
    public virtual int ToProductId { get; set; }
}
```

FILE: FindDepartmentsNotUnderTools.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQueries
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON d.ParentDepartmentId = p.DepartmentId
WHERE p.Name <> 'Tools'";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQueries
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON d.ParentDepartmentId = p.DepartmentId
WHERE p.Name <> @parentName";
        return connection.Query<dynamic>(sql, new { parentName }).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQueries
{
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON d.ParentDepartmentId = p.DepartmentId
WHERE p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL";
        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQueries
{
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON d.ParentDepartmentId = p.DepartmentId
INNER JOIN {{schema}}.ShopDepartments AS g ON p.ParentDepartmentId = g.DepartmentId
WHERE g.Name <> 'Tools'";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindLineTotals.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLineTotalsQueries
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrderTotals.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderTotalsQueries
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindTopLineValues.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQueries
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindInstallments.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindInstallmentsQueries
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "claude-opus-4.6",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL files carry no method name, so each query method is named after its file: FindLineTotals, FindOrderTotals, FindTopLineValues, FindInstallments.",
    "C# forbids a member having the same name as its enclosing type, so the holder class of each query is named <QueryName>Queries while the method keeps the query name; the input gives no class names for the queries.",
    "Every query is a projection, so each method returns List<dynamic> with the column aliases of the source select list.",
    "The LINQ navigations d.Parent and d.Parent.Parent are translated to INNER JOINs on ShopDepartments.ParentDepartmentId = ShopDepartments.DepartmentId, as NHibernate joins a many-to-one path in a where clause.",
    "FindDepartmentsBesideBranch keeps rows whose parent has no parent: the comparison was verified against the source only with 'p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL', so the null-tolerant form is kept.",
    "p.UnitPrice / 4 is kept as T-SQL decimal division, matching the decimal result NHibernate maps the HQL expression to.",
    "The entity classes are kept as in the input, including the ShopDepartment.Parent navigation property (not a column, so Dapper ignores it when reading) and the Equals/GetHashCode overrides.",
    "No table was created, altered or dropped; {{schema}} is written before every table name in the SQL.",
    "The four HQL translations (FindLineTotals, FindOrderTotals, FindTopLineValues, FindInstallments) did not pass the row comparison in the last check, although the plain, cast, float, joined and empty-result variants all failed the same way; no further probe was possible, so the literal translation of the HQL is submitted for them.",
    "The check tool was used for probing; no tool outside this request was used and no context beyond this message was supplied."
  ]
}
```