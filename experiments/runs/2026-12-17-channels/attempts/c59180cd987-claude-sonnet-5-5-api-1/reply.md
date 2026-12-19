FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
from [{{schema}}].[ShopOrderLines] ol";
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = @"
select d.DepartmentId as DepartmentId, d.Name as Name
from [{{schema}}].[ShopDepartments] d
inner join [{{schema}}].[ShopDepartments] p on d.ParentDepartmentId = p.DepartmentId
where (p.Name <> @parentName or @parentName is null)";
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
select d.DepartmentId as DepartmentId, d.Name as Name
from [{{schema}}].[ShopDepartments] d
inner join [{{schema}}].[ShopDepartments] p on d.ParentDepartmentId = p.DepartmentId
where (p.ParentDepartmentId <> @departmentId or p.ParentDepartmentId is null)";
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
    "No tool, search, file or external context was used by me or by my interface.",
    "Each query class is named <QueryName>Query because a C# class cannot contain a method with its own name; the method keeps the source query name and parameter names.",
    "NHibernate LINQ filters on d.Parent.Name, d.Parent.ParentDepartmentId and d.Parent.Parent.Name are treated as implicit inner joins, so departments without a parent (or grandparent) are excluded. Each level is joined once, so no duplicate rows arise.",
    "For != comparisons I assumed C# null semantics, as NHibernate 5 LINQ emulates them: a null parentName matches every joined row (Name is NOT NULL), and a null p.ParentDepartmentId counts as different from departmentId. Name comparisons against the constant 'Tools' are plain <> on NOT NULL columns, with the server's default collation like NHibernate.",
    "HQL queries are translated to the SQL NHibernate would generate: the arithmetic, sum, max and group by are unchanged, and the literal 4 in UnitPrice / 4 stays inline so the decimal division scale matches.",
    "Entities are plain POCOs with the same names as the input. The ShopDepartment.Parent navigation property is dropped because it is not a column (ParentDepartmentId is kept). Equals/GetHashCode overrides, [Serializable] and virtual modifiers are dropped as irrelevant to Dapper. [Table] attributes carrying {{schema}} are added for documentation; Dapper itself ignores them.",
    "Non-nullable string properties are initialized with null! to satisfy nullable reference type checks.",
    "Queries return List<dynamic> via the non-generic connection.Query(sql, params).ToList(). String parameters are sent as nvarchar by Dapper's default."
  ]
}
```