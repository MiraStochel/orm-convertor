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
    public string Description { get; set; } = null!;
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

FILE: FindDepartmentsNotUnderToolsQuery.cs | CSharpQuery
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
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON d.ParentDepartmentId = p.DepartmentId
            WHERE p.Name <> N'Tools' OR p.Name IS NULL";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindLineTotalsQuery.cs | CSharpQuery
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
            SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
            FROM {{schema}}.ShopOrderLines AS ol";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnderQuery.cs | CSharpQuery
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
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON d.ParentDepartmentId = p.DepartmentId
            WHERE (@parentName IS NULL AND p.Name IS NOT NULL)
               OR p.Name <> @parentName
               OR (@parentName IS NOT NULL AND p.Name IS NULL)";

        return connection.Query(sql, new { parentName }).ToList();
    }
}
```

FILE: FindOrderTotalsQuery.cs | CSharpQuery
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
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranchQuery.cs | CSharpQuery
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
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON d.ParentDepartmentId = p.DepartmentId
            WHERE p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL";

        return connection.Query(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindTopLineValuesQuery.cs | CSharpQuery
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
            SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparentQuery.cs | CSharpQuery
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
            FROM {{schema}}.ShopDepartments AS d
            INNER JOIN {{schema}}.ShopDepartments AS p ON d.ParentDepartmentId = p.DepartmentId
            INNER JOIN {{schema}}.ShopDepartments AS gp ON p.ParentDepartmentId = gp.DepartmentId
            WHERE gp.Name <> N'Tools' OR gp.Name IS NULL";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindInstallmentsQuery.cs | CSharpQuery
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
            SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
            FROM {{schema}}.ShopProducts AS p";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt with environment details (working directory, platform, shell, OS version, current date, model identity). It was ignored, except that the model identity fills the 'model' field of this report.",
    "The interface attached a system reminder with a 'userEmail' entry (the user's email address). It was ignored and is not used anywhere in the translation."
  ],
  "assumptions": [
    "Nothing was run or looked up: the NHibernate 5.7.0 behaviour below is reproduced from memory, not verified.",
    "NHibernate's LINQ provider turns the association navigation in the Where clause (d.Parent, d.Parent.Parent) into a join and makes it an INNER join, because its analysis treats '!=' as yielding null, never true, when the joined side is missing. Departments without a parent (or, for the grandparent query, without a grandparent) are therefore not returned. If NHibernate 5.7.0 in fact emits a LEFT OUTER JOIN here, those rows would be missing from the four department queries.",
    "For '!=' against a non-null value where the left side is nullable, NHibernate emits 'x <> value OR x IS NULL'. This is reproduced; it only changes the result in FindDepartmentsBesideBranch (the nullable ParentDepartmentId of the parent), since Name is NOT NULL.",
    "If parentName is passed as null, NHibernate translates the comparison to 'd.Parent.Name is not null'. The SQL of FindDepartmentsNotUnder reproduces this case as well; the parameter stays declared as non-nullable string, as the task describes it.",
    "The constant \"Tools\" is written as the literal N'Tools' instead of a parameter; the comparison is the same under the database collation.",
    "HQL arithmetic and aggregates (Quantity * UnitPrice, SUM, MAX, UnitPrice / 4) are passed to SQL Server unchanged by NHibernate, with no cast, and are read as decimal; the same T-SQL expressions are used, so precision and scale of the values are the same.",
    "The sources have no ORDER BY, so none was added; row order is whatever SQL Server returns.",
    "Each query is placed in a file and static class named <QueryName>Query (the class cannot have the same name as its method), with the method named exactly as the query.",
    "ShopDepartment.Parent is kept as a nullable property to preserve the property names of the input; it corresponds to no column and Dapper leaves it null.",
    "The [Serializable] attributes, the virtual modifiers and the Equals/GetHashCode overrides of the NHibernate composite-id classes are dropped, as in the worked example.",
    "Non-nullable string properties are initialised with null! only to avoid nullable warnings.",
    "Table names are written as {{schema}}.TableName without brackets, as in the worked example."
  ]
}
```