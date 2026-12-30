FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> N'Tools'
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
        const string sql = """
            SELECT ol.LineNumber AS LineNumber,
                   CAST(ol.Quantity * ol.UnitPrice AS float) AS Total
            FROM [{{schema}}].[ShopOrderLines] AS ol
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<dynamic> FindDepartmentsNotUnder(
        IDbConnection connection,
        string parentName)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId,
                   d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> @parentName
            """;

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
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
        const string sql = """
            SELECT ol.CompanyId AS CompanyId,
                   ol.OrderId AS OrderId,
                   CAST(SUM(ol.Quantity * ol.UnitPrice) AS float) AS Total
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
    public static List<dynamic> FindDepartmentsBesideBranch(
        IDbConnection connection,
        int departmentId)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId,
                   d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.ParentDepartmentId IS NULL
               OR p.ParentDepartmentId <> @departmentId
            """;

        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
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
        const string sql = """
            SELECT ol.ProductId AS ProductId,
                   CAST(MAX(ol.Quantity * ol.UnitPrice) AS float) AS TopLineValue
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.ProductId
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId,
                   d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p
                ON p.DepartmentId = d.ParentDepartmentId
            INNER JOIN [{{schema}}].[ShopDepartments] AS gp
                ON gp.DepartmentId = p.ParentDepartmentId
            WHERE gp.Name <> N'Tools'
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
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
        const string sql = """
            SELECT p.ProductId AS ProductId,
                   CAST(p.UnitPrice / 4 AS float) AS Installment
            FROM [{{schema}}].[ShopProducts] AS p
            """;

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper needs no entity table annotations, so the schema-qualified table mappings from Shop.hbm.xml are applied in the SQL of each query.",
    "The ShopDepartment.Parent navigation property is omitted because it has no corresponding column and Dapper does not map associations; ParentDepartmentId is retained.",
    "NHibernate association paths in the LINQ queries translate to inner joins; the lifted nullable inequality in FindDepartmentsBesideBranch is translated with an explicit IS NULL branch so that NULL satisfies the C# inequality semantics.",
    "Mixed Decimal and Int32 arithmetic in the HQL queries is surfaced by NHibernate as System.Double, so the final arithmetic or aggregate result is cast to SQL float to make Dapper return System.Double with the same value.",
    "HQL aggregate expressions translate to the corresponding T-SQL aggregates, and no ORDER BY is added because the source queries specify none.",
    "Query files are named after their source query with the .query.cs or .hql suffix replaced by .cs."
  ]
}
```