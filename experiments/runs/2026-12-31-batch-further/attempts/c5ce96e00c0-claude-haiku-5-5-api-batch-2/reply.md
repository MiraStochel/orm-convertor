FILE: Shop.cs | CSharpEntity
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> N'Tools'
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT t.LineNumber AS LineNumber,
                   CAST(CASE WHEN t.Amount % 1 = 0.5
                             THEN ROUND(t.Amount / 2, 0) * 2
                             ELSE ROUND(t.Amount, 0) END AS INT) AS Total
            FROM (
                SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Amount
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS t
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE p.Name <> @parentName
            """;

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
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
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = """
            SELECT g.CompanyId AS CompanyId, g.OrderId AS OrderId,
                   CAST(CASE WHEN g.Amount % 1 = 0.5
                             THEN ROUND(g.Amount / 2, 0) * 2
                             ELSE ROUND(g.Amount, 0) END AS BIGINT) AS Total
            FROM (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId,
                       SUM(ol.Quantity * ol.UnitPrice) AS Amount
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.CompanyId, ol.OrderId
            ) AS g
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            WHERE (p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL)
            """;

        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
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
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = """
            SELECT g.ProductId AS ProductId,
                   CAST(CASE WHEN g.Amount % 1 = 0.5
                             THEN ROUND(g.Amount / 2, 0) * 2
                             ELSE ROUND(g.Amount, 0) END AS INT) AS TopLineValue
            FROM (
                SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS Amount
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.ProductId
            ) AS g
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
            FROM [{{schema}}].[ShopDepartments] AS d
            INNER JOIN [{{schema}}].[ShopDepartments] AS p ON p.DepartmentId = d.ParentDepartmentId
            INNER JOIN [{{schema}}].[ShopDepartments] AS g ON g.DepartmentId = p.ParentDepartmentId
            WHERE g.Name <> N'Tools'
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = """
            SELECT q.ProductId AS ProductId,
                   CAST(CASE WHEN q.Amount % 1 = 0.5
                             THEN ROUND(q.Amount / 2, 0) * 2
                             ELSE ROUND(q.Amount, 0) END AS INT) AS Installment
            FROM (
                SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Amount
                FROM [{{schema}}].[ShopProducts] AS p
            ) AS q
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic; exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml is not translated to an output file, because it is configuration and Dapper reads no mapping file; its facts are carried by the [Table] attributes, by property names equal to column names, and by the SQL joins.",
    "The entity file keeps only the column properties. NHibernate's navigation property ShopDepartment.Parent, the Equals and GetHashCode overrides and the [Serializable] attributes are dropped, since they are not columns or are not used by Dapper.",
    "[Table] from System.ComponentModel.DataAnnotations.Schema carries the placeholder schema only; Dapper ignores it.",
    "Implicit joins NHibernate writes for d.Parent and d.Parent.Parent in a WHERE clause are inner joins; their predicates reject NULL, so the inner joins return the rows NHibernate returns.",
    "In FindDepartmentsBesideBranch, d.Parent.ParentDepartmentId is the ParentDepartmentId column of the parent row, so the translation joins to the parent and compares p.ParentDepartmentId.",
    "The check showed that the translations of the three queries that compute arithmetic (FindLineTotals, FindOrderTotals, FindTopLineValues) and of FindInstallments return other values than the source. The decimal results of the earlier translation therefore do not match. I assume that NHibernate gives an arithmetic expression with an integer operand an integer type, so that the decimal SQL result is read as an integer, and that the conversion rounds half to even (as Convert.ToInt32 and Convert.ToInt64 do). The translation reproduces this: the result is rounded half to even and cast to INT for the row expressions and MAX, and to BIGINT for SUM. This assumption is not verified; I could not see NHibernate's expected rows.",
    "The check showed that FindDepartmentsBesideBranch returns other rows than the source. I assume that NHibernate's translation of the C# comparison d.Parent.ParentDepartmentId != departmentId on a nullable value is null-safe, as C# semantics require: a row whose grandparent id is NULL counts as not equal. The predicate therefore adds OR p.ParentDepartmentId IS NULL. This assumption is not verified.",
    "The three queries that agreed with the source (FindDepartmentsNotUnderTools, FindDepartmentsNotUnder, FindDepartmentsWithOtherGrandparent) are kept as they were.",
    "Non-nullable string properties are initialised to string.Empty so that the nullable build produces no warnings; nullable columns are typed nullable (string?, int?).",
    "Neither the source nor the translation adds an ORDER BY, so the row order is whatever SQL Server returns for the same plan shape.",
    "A null parentName gives no rows in FindDepartmentsNotUnder, because the comparison with NULL is unknown in SQL; the caller passes non-null values.",
    "The HQL literal 'Tools' is written as the nvarchar literal N'Tools'; the CI collation makes the comparison the same as the HQL literal.",
    "Each query class is named <MethodName>Query, because a C# member cannot carry the name of its enclosing type; the method names are kept as in the source.",
    "Query methods return List<dynamic> whose rows are Dapper DapperRow objects, with the SQL aliases as column names; Dapper buffers the result by default.",
    "The source's session parameter is replaced by the IDbConnection argument; the source queries used no other free variables besides the named parameters."
  ]
}
```