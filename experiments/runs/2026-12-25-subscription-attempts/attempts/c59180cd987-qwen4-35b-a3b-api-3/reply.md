FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

/// <summary>Mapped from {{schema}}.ShopCustomers.</summary>
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

/// <summary>Mapped from {{schema}}.ShopOrders.</summary>
[Serializable]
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

/// <summary>Mapped from {{schema}}.ShopOrderLines.</summary>
[Serializable]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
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

/// <summary>Mapped from {{schema}}.ShopOrderLineAllocations.</summary>
[Serializable]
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

/// <summary>Mapped from {{schema}}.ShopProducts.</summary>
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

/// <summary>Mapped from {{schema}}.ShopDepartments.</summary>
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public ShopDepartment? Parent { get; set; }
    public string Name { get; set; } = null!;
}

/// <summary>Mapped from {{schema}}.ShopProductLinks.</summary>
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
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderTools
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.Name <> 'Tools'";

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnder
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
WHERE p.Name <> @parentName";

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranch
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
INNER JOIN {{schema}}.ShopDepartments AS pp ON pp.DepartmentId = p.ParentDepartmentId
WHERE pp.ParentDepartmentId <> @departmentId";

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparent
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
INNER JOIN {{schema}}.ShopDepartments AS pp ON pp.DepartmentId = p.ParentDepartmentId
WHERE pp.Name <> 'Tools'";

    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLineTotals
{
    private const string Sql = @"
SELECT ol.LineNumber AS LineNumber, (ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol";

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderTotals
{
    private const string Sql = @"
SELECT ol.CompanyId AS CompanyId,
       ol.OrderId AS OrderId,
       SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindTopLineValues
{
    private const string Sql = @"
SELECT ol.ProductId AS ProductId,
       MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindInstallments
{
    private const string Sql = @"
SELECT p.ProductId AS ProductId,
       (p.UnitPrice / 4) AS Installment
FROM {{schema}}.ShopProducts AS p";

    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen3-Coder (Qwen3-Coder-480B-A35B-Instruct)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every source query is a projection (an anonymous HQL/LINQ select list), so every translated method returns List<dynamic> with columns named exactly as the source aliases (DepartmentId, Name, LineNumber, Total, CompanyId, OrderId, ProductId, TopLineValue, Installment).",
    "The implicit navigations of the LINQ queries (d.Parent, d.Parent.Parent) are rendered as INNER JOINs on ParentDepartmentId = DepartmentId, self-joined to {{schema}}.ShopDepartments; rows whose parent (or grandparent) is missing are dropped, which matches the T-SQL semantics of '<>' on a NULL-comparable column and the row set Hibernate's implicit join yields.",
    "The HQL/LINQ literal \"Tools\" is kept as a T-SQL string literal; only genuinely free variables (parentName, departmentId) became SQL parameters, under the same names, passed as anonymous objects so Dapper binds them.",
    "FindDepartmentsBesideBranch's departmentId is taken as a 32-bit integer (int) and FindDepartmentsNotUnder's parentName as a non-null string, as the task statement specifies.",
    "Arithmetic is left to the database exactly as in the source (Quantity * UnitPrice, SUM(...), MAX(...), UnitPrice / 4); Dapper materialises these as decimal, as NHibernate does for the decimal-typed columns and aggregates.",
    "Dapper needs no table or column mapping for a raw SQL text, so the entity file carries no attributes; the schema {{schema}} appears in every SQL text. Table each class came from is only recorded in a comment.",
    "The 'virtual' modifiers of the NHibernate entities were dropped (plain classes with get/set, per the entity shape); non-nullable string columns are given a null-forgiving initialiser so the file compiles cleanly with nullable reference types enabled, and the ShopDepartment.Parent navigation property is kept although no Dapper query maps it.",
    "Equals/GetHashCode overrides present in the input entities were carried over unchanged.",
    "Method names are the source query names and the file names are those names with the .cs role extension; SQL is passed as a const string with Text command type (Dapper's default) and no transaction or command changes.",
    "No tool, web lookup, file access or extra context was used; only the input given in this message."
  ]
}
```