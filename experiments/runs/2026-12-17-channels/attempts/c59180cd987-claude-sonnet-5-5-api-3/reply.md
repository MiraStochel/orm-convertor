FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }

    [NotMapped]
    public ShopDepartment? Parent { get; set; }

    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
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
        const string sql = @"
select d.DepartmentId as DepartmentId
from [{{schema}}].[ShopDepartments] d
inner join [{{schema}}].[ShopDepartments] p on d.ParentDepartmentId = p.DepartmentId
where p.Name <> N'Tools'";
        return connection.Query(sql).ToList();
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
        const string sql = @"
select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
from [{{schema}}].[ShopOrderLines] ol";
        return connection.Query(sql).ToList();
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
        const string sql = @"
select d.DepartmentId as DepartmentId, d.Name as Name
from [{{schema}}].[ShopDepartments] d
inner join [{{schema}}].[ShopDepartments] p on d.ParentDepartmentId = p.DepartmentId
where p.Name <> @parentName";
        return connection.Query(sql, new { parentName }).ToList();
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
        const string sql = @"
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Total
from [{{schema}}].[ShopOrderLines] ol
group by ol.CompanyId, ol.OrderId";
        return connection.Query(sql).ToList();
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
        const string sql = @"
select d.DepartmentId as DepartmentId, d.Name as Name
from [{{schema}}].[ShopDepartments] d
inner join [{{schema}}].[ShopDepartments] p on d.ParentDepartmentId = p.DepartmentId
where p.ParentDepartmentId <> @departmentId";
        return connection.Query(sql, new { departmentId }).ToList();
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
        const string sql = @"
select ol.ProductId as ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue
from [{{schema}}].[ShopOrderLines] ol
group by ol.ProductId";
        return connection.Query(sql).ToList();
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
        const string sql = @"
select d.DepartmentId as DepartmentId, d.Name as Name
from [{{schema}}].[ShopDepartments] d
inner join [{{schema}}].[ShopDepartments] p on d.ParentDepartmentId = p.DepartmentId
inner join [{{schema}}].[ShopDepartments] g on p.ParentDepartmentId = g.DepartmentId
where g.Name <> N'Tools'";
        return connection.Query(sql).ToList();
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
        const string sql = @"
select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
from [{{schema}}].[ShopProducts] p";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query classes are named <MethodName>Query (e.g. FindLineTotalsQuery) because a C# class cannot contain a member with the same name as itself. The method names are exactly as in the source.",
    "NHibernate LINQ navigation such as d.Parent.Name in a Where clause produces an implicit inner join. I translated it to an explicit INNER JOIN, so departments without a parent (or without a grandparent for the Grandparent query) are excluded.",
    "For d.Parent.ParentDepartmentId != departmentId, d.Parent.Name != parentName and the constant 'Tools' comparisons, I assumed NHibernate emits a plain <> against a parameter or constant, with no extra null-aware OR branches. Rows where the compared column is NULL are therefore excluded, as in plain SQL. A null parentName is not considered, and the parameter is typed string.",
    "String literal 'Tools' is written as N'Tools' because NHibernate sends string constants as Unicode. The Name column is NVARCHAR, so the result is the same.",
    "The HQL arithmetic (Quantity * UnitPrice, sum, max, UnitPrice / 4) is passed to SQL Server unchanged. Decimal division by the integer 4 is done by SQL Server in decimal, as it would be for the SQL NHibernate generates.",
    "The projection queries use the non-generic connection.Query(sql), which returns dynamic rows. The column aliases equal the source projection names.",
    "Entities are plain POCOs. I dropped the virtual modifiers, [Serializable], and the Equals/GetHashCode overrides, since Dapper does not need them. ShopDepartment.Parent is kept but marked [NotMapped] and is never filled by Dapper. Non-nullable string properties default to string.Empty. [Table] attributes carry the {{schema}} schema.",
    "All entity classes are in one file, Shop.cs, in the namespace Shop."
  ]
}
```