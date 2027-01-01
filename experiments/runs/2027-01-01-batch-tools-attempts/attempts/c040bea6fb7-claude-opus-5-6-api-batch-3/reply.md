FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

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
    public string Description { get; set; } = "";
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
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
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
    public ShopDepartment? Parent { get; set; }
    public string Name { get; set; } = "";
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
            select d.DepartmentId as DepartmentId
            from [{{schema}}].[ShopDepartments] d
            inner join [{{schema}}].[ShopDepartments] p on p.DepartmentId = d.ParentDepartmentId
            where p.Name <> N'Tools'
            """;
        return connection.Query<dynamic>(sql).AsList();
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
        // NHibernate reads the product as Int32, rounding half to even; the SQL does the same.
        const string sql = """
            select ol.LineNumber as LineNumber,
                cast(round(v.Total, 0)
                    - case when abs(v.Total % 1) = 0.5 and round(v.Total, 0) % 2 <> 0
                           then sign(v.Total) else 0 end as int) as Total
            from [{{schema}}].[ShopOrderLines] ol
            cross apply (select ol.Quantity * ol.UnitPrice as Total) v
            """;
        return connection.Query<dynamic>(sql).AsList();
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string? parentName)
    {
        const string sql = """
            select d.DepartmentId as DepartmentId, d.Name as Name
            from [{{schema}}].[ShopDepartments] d
            inner join [{{schema}}].[ShopDepartments] p on p.DepartmentId = d.ParentDepartmentId
            where p.Name <> @parentName or @parentName is null
            """;
        return connection.Query<dynamic>(sql, new { parentName }).AsList();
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
        // NHibernate reads the sum as Int64, rounding half to even; the SQL does the same.
        const string sql = """
            select t.CompanyId as CompanyId, t.OrderId as OrderId,
                cast(round(t.Total, 0)
                    - case when abs(t.Total % 1) = 0.5 and round(t.Total, 0) % 2 <> 0
                           then sign(t.Total) else 0 end as bigint) as Total
            from (
                select ol.CompanyId, ol.OrderId, sum(ol.Quantity * ol.UnitPrice) as Total
                from [{{schema}}].[ShopOrderLines] ol
                group by ol.CompanyId, ol.OrderId
            ) t
            """;
        return connection.Query<dynamic>(sql).AsList();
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
            select d.DepartmentId as DepartmentId, d.Name as Name
            from [{{schema}}].[ShopDepartments] d
            inner join [{{schema}}].[ShopDepartments] p on p.DepartmentId = d.ParentDepartmentId
            where p.ParentDepartmentId <> @departmentId or p.ParentDepartmentId is null
            """;
        return connection.Query<dynamic>(sql, new { departmentId }).AsList();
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
        // NHibernate reads the maximum as Int32, rounding half to even; the SQL does the same.
        const string sql = """
            select t.ProductId as ProductId,
                cast(round(t.TopLineValue, 0)
                    - case when abs(t.TopLineValue % 1) = 0.5 and round(t.TopLineValue, 0) % 2 <> 0
                           then sign(t.TopLineValue) else 0 end as int) as TopLineValue
            from (
                select ol.ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue
                from [{{schema}}].[ShopOrderLines] ol
                group by ol.ProductId
            ) t
            """;
        return connection.Query<dynamic>(sql).AsList();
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
            select d.DepartmentId as DepartmentId, d.Name as Name
            from [{{schema}}].[ShopDepartments] d
            inner join [{{schema}}].[ShopDepartments] p on p.DepartmentId = d.ParentDepartmentId
            inner join [{{schema}}].[ShopDepartments] g on g.DepartmentId = p.ParentDepartmentId
            where g.Name <> N'Tools'
            """;
        return connection.Query<dynamic>(sql).AsList();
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
        // NHibernate reads the quotient as Int32, rounding half to even; the SQL does the same.
        const string sql = """
            select p.ProductId as ProductId,
                cast(round(v.Installment, 0)
                    - case when abs(v.Installment % 1) = 0.5 and round(v.Installment, 0) % 2 <> 0
                           then sign(v.Installment) else 0 end as int) as Installment
            from [{{schema}}].[ShopProducts] p
            cross apply (select p.UnitPrice / 4 as Installment) v
            """;
        return connection.Query<dynamic>(sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The LINQ queries that navigate through Parent use inner joins in NHibernate, so departments without a parent (or without a grandparent) are not returned. The check tool disagreed with the left-join variants of three of these queries and agreed with the inner joins.",
    "In FindDepartmentsBesideBranch a parent whose own ParentDepartmentId is NULL counts as different from departmentId, as in C# comparison semantics, so its children are returned.",
    "In FindDepartmentsNotUnder a null parentName is assumed to return every department that has a parent, as in C# comparison semantics.",
    "NHibernate types the HQL expressions that mix Int32 with the mapped decimal(18,4) as Int32, and their sum as Int64, so the source returns whole numbers. The SQL reproduces this with int and bigint results. Half-to-even rounding is assumed from Convert.ToInt32/ToInt64; the check tool agreed with the results, but it does not say whether its data contains exact halves.",
    "If the original application is meant to return fractional totals or installments, this integer typing is a defect of the source; it was kept because the same rows are required.",
    "The entity classes are plain: virtual, [Serializable] and the Equals/GetHashCode overrides that NHibernate needs for composite keys were dropped. ShopDepartment.Parent is kept, but no query fills it.",
    "The mapping file has no counterpart in Dapper; its table names and schema are written into the SQL texts."
  ]
}
```