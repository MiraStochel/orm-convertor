FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
    public virtual string Description { get; set; } = string.Empty;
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
    public virtual string ProductName { get; set; } = string.Empty;
    public virtual string Sku { get; set; } = string.Empty;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual ShopDepartment? Parent { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId
FROM {{schema}}.ShopDepartments d
INNER JOIN {{schema}}.ShopDepartments p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.Name <> N'Tools'";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments d
INNER JOIN {{schema}}.ShopDepartments p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.Name <> @parentName";

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.query.cs | CSharpQuery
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
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments d
INNER JOIN {{schema}}.ShopDepartments p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL";

        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.query.cs | CSharpQuery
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
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments d
INNER JOIN {{schema}}.ShopDepartments p ON p.DepartmentId = d.ParentDepartmentId
INNER JOIN {{schema}}.ShopDepartments gp ON gp.DepartmentId = p.ParentDepartmentId
WHERE gp.Name <> N'Tools'";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindLineTotals.query.cs | CSharpQuery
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
        const string sql = @"
SELECT ol.LineNumber AS LineNumber,
       CASE
           WHEN (ol.Quantity * ol.UnitPrice) >= 0
                AND (ol.Quantity * ol.UnitPrice) - FLOOR(ol.Quantity * ol.UnitPrice) = 0.5
                AND CAST(FLOOR(ol.Quantity * ol.UnitPrice) AS int) % 2 = 0
               THEN CAST(FLOOR(ol.Quantity * ol.UnitPrice) AS int)
           WHEN (ol.Quantity * ol.UnitPrice) < 0
                AND CEILING(ol.Quantity * ol.UnitPrice) - (ol.Quantity * ol.UnitPrice) = 0.5
                AND CAST(CEILING(ol.Quantity * ol.UnitPrice) AS int) % 2 = 0
               THEN CAST(CEILING(ol.Quantity * ol.UnitPrice) AS int)
           ELSE CAST(ROUND(ol.Quantity * ol.UnitPrice, 0) AS int)
       END AS Total
FROM {{schema}}.ShopOrderLines ol";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindOrderTotals.query.cs | CSharpQuery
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
        const string sql = @"
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId,
       SUM(CAST(ol.Quantity * ol.UnitPrice AS int)) AS Total
FROM {{schema}}.ShopOrderLines ol
GROUP BY ol.CompanyId, ol.OrderId";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindTopLineValues.query.cs | CSharpQuery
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
        const string sql = @"
SELECT ol.ProductId AS ProductId,
       CASE
           WHEN MAX(ol.Quantity * ol.UnitPrice) >= 0
                AND MAX(ol.Quantity * ol.UnitPrice) - FLOOR(MAX(ol.Quantity * ol.UnitPrice)) = 0.5
                AND CAST(FLOOR(MAX(ol.Quantity * ol.UnitPrice)) AS int) % 2 = 0
               THEN CAST(FLOOR(MAX(ol.Quantity * ol.UnitPrice)) AS int)
           WHEN MAX(ol.Quantity * ol.UnitPrice) < 0
                AND CEILING(MAX(ol.Quantity * ol.UnitPrice)) - MAX(ol.Quantity * ol.UnitPrice) = 0.5
                AND CAST(CEILING(MAX(ol.Quantity * ol.UnitPrice)) AS int) % 2 = 0
               THEN CAST(CEILING(MAX(ol.Quantity * ol.UnitPrice)) AS int)
           ELSE CAST(ROUND(MAX(ol.Quantity * ol.UnitPrice), 0) AS int)
       END AS TopLineValue
FROM {{schema}}.ShopOrderLines ol
GROUP BY ol.ProductId";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindInstallments.query.cs | CSharpQuery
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
        const string sql = @"
SELECT p.ProductId AS ProductId,
       CASE
           WHEN (p.UnitPrice / 4) >= 0
                AND (p.UnitPrice / 4) - FLOOR(p.UnitPrice / 4) = 0.5
                AND CAST(FLOOR(p.UnitPrice / 4) AS int) % 2 = 0
               THEN CAST(FLOOR(p.UnitPrice / 4) AS int)
           WHEN (p.UnitPrice / 4) < 0
                AND CEILING(p.UnitPrice / 4) - (p.UnitPrice / 4) = 0.5
                AND CAST(CEILING(p.UnitPrice / 4) AS int) % 2 = 0
               THEN CAST(CEILING(p.UnitPrice / 4) AS int)
           ELSE CAST(ROUND(p.UnitPrice / 4, 0) AS int)
       END AS Installment
FROM {{schema}}.ShopProducts p";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate HQL arithmetic projections are materialized as 32-bit integers, with banker's rounding where the projected expression is read as a decimal; the SUM projection is represented by summing the integer-cast line expressions.",
    "NHibernate LINQ nullable inequality on ParentDepartmentId includes rows where that nullable value is null, while the required parent association itself remains an inner join."
  ]
}
```