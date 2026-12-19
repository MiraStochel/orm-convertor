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
using System;

namespace Shop;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

namespace Shop;

[Serializable]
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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> 'Tools'
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> @parentName
            """;

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
            FROM {{schema}}.ShopOrderLines AS ol
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.ParentDepartmentId <> @departmentId
            """;

        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
            INNER JOIN {{schema}}.ShopDepartments AS g ON g.DepartmentId = p.ParentDepartmentId
            WHERE g.Name <> 'Tools'
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
            FROM {{schema}}.ShopProducts AS p
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as {{schema}}.<TableName>, as the rules require; the table names come from the hbm.xml table attributes (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks).",
    "The implicit joins NHibernate builds for many-to-one paths in a where clause (d.Parent.Name, d.Parent.ParentDepartmentId, d.Parent.Parent.Name) are inner joins, so departments without a parent (or, for the grandparent query, without a grandparent) are excluded, as in the translation.",
    "d.Parent.ParentDepartmentId is the ParentDepartmentId column of the joined parent row (the grandparent id), not the ParentDepartmentId of the department itself.",
    "The Parent navigation of ShopDepartment is not translated into a property: the entity keeps only the columns (DepartmentId, ParentDepartmentId, Name), since Dapper has no navigation mapping and the queries join in SQL.",
    "The LINQ projections select only the members they name: DepartmentId, and Name where the projection has it.",
    "The HQL expressions and the LINQ comparisons are kept as the same T-SQL expressions, so the numeric precision and scale of the products, sums, maxima and divisions are those SQL Server gives to the same expressions under NHibernate.",
    "The string literal 'Tools' is written directly in the SQL text; the parameter strings are passed as string parameters, which Dapper sends as nvarchar as NHibernate does for String properties.",
    "Query methods return List<dynamic> (Query<dynamic>(...).ToList()); the row column names are the aliases of the HQL select list and the member names of the LINQ projections.",
    "No ORDER BY is added, because the source queries have none; row order is therefore not guaranteed, and the comparison is taken to be on the row multiset.",
    "Each query class is named after its method with the suffix Query, because a member cannot carry the name of its enclosing type in C#.",
    "Entity classes are one file per class; the Equals and GetHashCode overrides of the composite-key classes are kept, and the NHibernate 'virtual' modifiers are dropped.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are declared nullable.",
    "The output file names are the input base names with a .cs extension for the query files, and the class names for the entity files."
  ]
}
```