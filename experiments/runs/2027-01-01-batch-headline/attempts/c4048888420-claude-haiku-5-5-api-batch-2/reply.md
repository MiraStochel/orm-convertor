FILE: Shop.cs | CSharpEntity
```csharp
using System;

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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopDepartment> FindResult(IDbConnection connection)
    {
        const string sql = @"SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
FROM [{{schema}}].[ShopDepartments] AS d
WHERE d.[ParentDepartmentId] < ANY (
    SELECT c.[DepartmentId]
    FROM [{{schema}}].[ShopDepartments] AS c
    WHERE c.[ParentDepartmentId] = d.[DepartmentId])";

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes from Shop.cs are translated into one file, Shop.cs, in namespace Shop. The NHibernate 'virtual' modifiers are dropped, and non-nullable string properties are initialised to string.Empty to satisfy nullable reference types. Nullable columns (Notes, Notes, ParentDepartmentId) are typed as nullable.",
    "Shop.hbm.xml has no file in the output because the role set has no mapping-file role. Its information is carried by the {{schema}}-qualified SQL text and by the property names and types of the entity classes.",
    "Dapper maps columns to properties by case-insensitive name with DefaultTypeMap.MatchNamesWithUnderscores false, so the SELECT list uses the exact column names as aliases of the entity properties.",
    "The HQL 'x < some (subquery)' is translated to T-SQL 'x < ANY (subquery)', which SQL Server accepts as a synonym of SOME. Its meaning matches the HQL: a row qualifies when the parent id is less than at least one child's DepartmentId. A NULL ParentDepartmentId makes the comparison unknown, so such rows are excluded, as in the source.",
    "The source query has no ordering and the order of rows is not compared, so the SQL has no ORDER BY.",
    "FindResult takes only the IDbConnection parameter, since the source HQL has no named parameters.",
    "The query returns a buffered List<ShopDepartment> through Query<T>(...).ToList(), using the implicit System.Linq import supplied by the caller.",
    "Each SQL table reference is written as [{{schema}}].[TableName], including the reference inside the subquery.",
    "The using directives Dapper and System.Data are written in the query file. System is written in the entity file because DateTime needs it. The other implicit usings are not repeated."
  ]
}
```