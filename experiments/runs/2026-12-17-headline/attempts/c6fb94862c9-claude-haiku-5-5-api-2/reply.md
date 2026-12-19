FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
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
    public string Name { get; set; } = string.Empty;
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

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT ol.LineNumber AS LineNumber,
                   ol.Quantity * ol.UnitPrice AS Total
            FROM {{schema}}.ShopOrderLines AS ol
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT d.DepartmentId AS DepartmentId,
                   d.Name AS Name
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> @parentName
            """;

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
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
            SELECT ol.CompanyId AS CompanyId,
                   ol.OrderId AS OrderId,
                   SUM(ol.Quantity * ol.UnitPrice) AS Total
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT d.DepartmentId AS DepartmentId,
                   d.Name AS Name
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
            SELECT ol.ProductId AS ProductId,
                   MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT d.DepartmentId AS DepartmentId,
                   d.Name AS Name
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p1 ON p1.DepartmentId = d.ParentDepartmentId
            INNER JOIN {{schema}}.ShopDepartments AS p2 ON p2.DepartmentId = p1.ParentDepartmentId
            WHERE p2.Name <> 'Tools'
            """;

        return connection.Query<dynamic>(sql).ToList();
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
            SELECT p.ProductId AS ProductId,
                   p.UnitPrice / 4 AS Installment
            FROM {{schema}}.ShopProducts AS p
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, large language model by Anthropic (exact version not reported to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate implicit joins (LINQ navigation such as d.Parent.Name and HQL paths through a many-to-one) are translated as INNER JOIN, so departments with no parent are excluded, as HQL implicit joins do.",
    "The join for d.Parent is p.DepartmentId = d.ParentDepartmentId; for d.Parent.Parent a second self-join on p1.ParentDepartmentId = p2.DepartmentId is used.",
    "d.Parent.ParentDepartmentId in FindDepartmentsBesideBranch needs the parent row, so it is read from the joined alias p; rows whose parent has a NULL ParentDepartmentId are excluded, as with NHibernate.",
    "The string literal 'Tools' stays a literal in the SQL because the source query has no parameter for it; parentName is assumed to be non-null, since NHibernate's handling of a null comparison value may differ from SQL's <> NULL.",
    "Entity classes are plain public classes: the virtual modifiers, the [Serializable] attributes, the Equals and GetHashCode overrides (composite-id identity concerns of NHibernate) and the Parent navigation property of ShopDepartment (not a column) were dropped.",
    "Each entity class carries a Table attribute with Schema = \"{{schema}}\"; the mapping file is not translated because Dapper needs no mapping and no configuration is to be produced.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are typed as nullable.",
    "ShopProduct.Sku (AnsiString in the mapping) is typed as string; it is not read by any query.",
    "Each query class is named <MethodName>Query because a class cannot have the same name as a member of it; the method keeps the source query's name and takes the source's parameters.",
    "The schema placeholder is written unquoted (e.g. {{schema}}.ShopOrderLines), as the input writes table names.",
    "No ORDER BY and no DISTINCT are added, because the source queries have neither; row order is unspecified in both versions.",
    "Decimal arithmetic in SQL Server (for example p.UnitPrice / 4 gives decimal(29,15)) may change the scale of the returned value compared with NHibernate; the numeric values are equal.",
    "The Total column of FindOrderTotals is SUM over decimal(29,4), returned by SQL Server as decimal(38,4); the values are equal to those of NHibernate's sum.",
    "The unused entity ShopOrderLineAllocation and the unused ShopProductLink are translated too, as every input class is to be translated."
  ]
}
```