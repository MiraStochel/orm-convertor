FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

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

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public ShopDepartment? Parent { get; set; }
    public string Name { get; set; } = null!;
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderTools
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
    ON d.ParentDepartmentId = parent.DepartmentId
WHERE parent.Name <> N'Tools'";

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnder
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
    ON d.ParentDepartmentId = parent.DepartmentId
WHERE parent.Name <> @parentName";

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranch
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
    ON d.ParentDepartmentId = parent.DepartmentId
WHERE parent.ParentDepartmentId <> @departmentId";

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparent
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
    ON d.ParentDepartmentId = parent.DepartmentId
INNER JOIN {{schema}}.ShopDepartments AS grandparent
    ON parent.ParentDepartmentId = grandparent.DepartmentId
WHERE grandparent.Name <> N'Tools'";

    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLineTotals
{
    private const string Sql = @"
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderTotals
{
    private const string Sql = @"
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindTopLineValues
{
    private const string Sql = @"
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindInstallments
{
    private const string Sql = @"
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p";

    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen3.8-Max (the name given to me by the system prompt)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every source query is a projection, so each translated method returns List<dynamic>, with row members named after the source aliases (DepartmentId, Name, LineNumber, Total, CompanyId, OrderId, TopLineValue, ProductId, Installment).",
    "The entity classes are kept because Shop.cs is an input file, but no query needs them: Dapper maps the hand-written result sets by column name, so they carry no mapping attributes and no table annotation; the {{schema}} schema appears in every SQL text instead.",
    "In the entity classes the 'virtual' modifiers of the NHibernate mapping were dropped (no lazy proxies with Dapper). Property names, types and nullability follow the columns of the hbm mapping; non-nullable string properties got '= null!;' initializers so the files compile without CS8618 warnings under nullable reference types. The Equals/GetHashCode overrides and [Serializable] of the input were kept, and ShopDepartment.Parent was kept as a plain navigation property (in the input it reads the same ParentDepartmentId column as ShopDepartment.ParentDepartmentId).",
    "The LINQ navigation d.Parent was translated to an INNER JOIN of ShopDepartments to itself on d.ParentDepartmentId = parent.DepartmentId. NHibernate emits an inner join for such a path expression; even with a left join the rows would be the same, because 'NULL <> value' is unknown and every compared column (parent.Name, parent.ParentDepartmentId, grandparent.Name) is NULL for a missing parent, so those rows are filtered out either way.",
    "d.Parent.ParentDepartmentId in FindDepartmentsBesideBranch needs no second join: it is the ParentDepartmentId column of the already-joined parent row. The comparison uses '<>' so rows whose parent has no parent (NULL) are excluded, exactly as the nullable LINQ comparison does.",
    "The literal \"Tools\" of the three LINQ sources is inlined as the N'Tools' Unicode literal (the column is NVARCHAR); the free variables parentName (string) and departmentId (int) become Dapper parameters @parentName and @departmentId, sent as nvarchar and int like the NHibernate String and Int32 types.",
    "No ORDER BY was added: the source queries have none, so the translation keeps the same set of rows and lets the server decide the order, as the source did.",
    "Each query file has a public static class named after the query and one public static method with the same name, taking IDbConnection connection first and then the source parameters under their source names; parameterless queries are called without a parameter object.",
    "The arithmetic and aggregate expressions are written as in the HQL (ol.Quantity * ol.UnitPrice, SUM(...), MAX(...), p.UnitPrice / 4) so SQL Server computes the same decimal results as it did for NHibernate; FindOrderTotals groups by CompanyId, OrderId and FindTopLineValues by ProductId as in the sources.",
    "SQL texts are verbatim C# strings containing the literal placeholder {{schema}}, replaced with the real schema before compilation; nothing in the translated code creates, alters or drops any object."
  ]
}
```