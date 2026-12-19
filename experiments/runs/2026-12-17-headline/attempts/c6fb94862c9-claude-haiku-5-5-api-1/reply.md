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
    public string Description { get; set; } = string.Empty;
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    private const string Sql = """
        SELECT d.DepartmentId AS DepartmentId
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
        WHERE p.Name <> N'Tools'
        """;

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
    private const string Sql = """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
        WHERE p.Name <> @parentName
        """;

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
    private const string Sql = """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
        WHERE p.ParentDepartmentId <> @departmentId
        """;

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
    private const string Sql = """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
        INNER JOIN {{schema}}.ShopDepartments AS g ON g.DepartmentId = p.ParentDepartmentId
        WHERE g.Name <> N'Tools'
        """;

    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindLineTotalsQuery
{
    private const string Sql = """
        SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        """;

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderTotalsQuery
{
    private const string Sql = """
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.CompanyId, ol.OrderId
        """;

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindTopLineValuesQuery
{
    private const string Sql = """
        SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        """;

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindInstallmentsQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
        FROM {{schema}}.ShopProducts AS p
        """;

    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not confirmed by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and no file is produced for it; its table, schema and column names are written into the SQL text and the entity properties.",
    "Entity classes keep only the column properties. The many-to-one navigation Parent, the Equals and GetHashCode overrides and the Serializable attributes are dropped, since Dapper needs none of them. Non-null string properties are initialized to string.Empty to avoid nullable warnings.",
    "Query classes are named with a Query suffix (for example FindLineTotalsQuery) because C# forbids a member having the same name as its enclosing type, and the method names are kept as the source query names.",
    "The implicit inner joins that NHibernate generates for d.Parent.Name, d.Parent.ParentDepartmentId and d.Parent.Parent.Name are written as INNER JOIN, so departments without a parent are excluded from the four Parent-based queries, as in the source.",
    "In FindDepartmentsBesideBranch, d.Parent.ParentDepartmentId is not the identifier of ShopDepartment, so NHibernate does not optimize it to the foreign key column; it is translated as a join to the parent row.",
    "The literal 'Tools' is kept as a literal (N'Tools') in the SQL text; the string parameters are passed as Dapper parameters with the source names.",
    "A null parentName or departmentId yields no rows in both NHibernate and the SQL translation, since the comparison with NULL is unknown; this is assumed to be the same behaviour.",
    "The source queries have no ordering; no ORDER BY is added, so the caller is assumed to compare the rows as a multiset.",
    "Values of the projected columns are read by Dapper as the SQL Server result types (int, decimal, int?, string). Decimal results of SQL Server arithmetic (int times decimal, sum, max, decimal division) may carry a different scale than NHibernate reports, but compare equal by value.",
    "Each query row is a DapperRow dynamic whose members are the column aliases of the SELECT list, which match the HQL aliases and the LINQ projection member names.",
    "ShopOrderLine.Quantity * ShopOrderLine.UnitPrice is computed in SQL Server, which converts the int operand to decimal before multiplying; the value is taken to equal the NHibernate result.",
    "ParentDepartmentId is mapped insert=false and update=false in the source; this only affects writes and does not change the read queries.",
    "The Sku property mapped as AnsiString is typed as string in the entity."
  ]
}
```