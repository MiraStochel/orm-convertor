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

FILE: FindQuantifiedComparisonOverAny.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindQuantifiedComparisonOverAnyQuery
{
    private const string Sql = @"SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
FROM {{schema}}.ShopDepartments d
WHERE d.ParentDepartmentId < ANY (SELECT c.DepartmentId FROM {{schema}}.ShopDepartments c WHERE c.ParentDepartmentId = d.DepartmentId)";

    public static List<ShopDepartment> FindQuantifiedComparisonOverAny(IDbConnection connection)
    {
        return connection.Query<ShopDepartment>(Sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml is not written out as a file: Dapper has no mapping file, and the answer may contain no configuration. Its table names and schema are carried into the SQL text as {{schema}}.ShopDepartments and so on; its column names match the entity property names, so Dapper maps columns to properties by name.",
    "Entity classes were written for all seven classes of Shop.cs, one file each, in the namespace Shop. The NHibernate 'virtual' modifier was dropped because Dapper does not need proxies. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are typed as nullable.",
    "The HQL 'some' quantifier is translated to T-SQL 'ANY' with a correlated subquery. The condition ParentDepartmentId < ANY (child DepartmentIds) is true only when ParentDepartmentId is not NULL and some child row satisfies the comparison, which is the same row set as the source HQL.",
    "The HQL selects whole ShopDepartment entities, so the query selects DepartmentId, ParentDepartmentId and Name from {{schema}}.ShopDepartments with the aliases d and c, and maps the rows to ShopDepartment.",
    "The query takes no parameters; it is called with an empty anonymous object (new { }) as Dapper's parameter argument.",
    "The SQL is kept as a verbatim string constant in the query class FindQuantifiedComparisonOverAnyQuery, with the schema placeholder unquoted, assuming the replacement value is a plain identifier.",
    "The SQL is run with IDbConnection and no transaction, command timeout or other options; the connection is assumed to be open, as the caller guarantees."
  ]
}
```