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
using Dapper;
using System.Data;

namespace Shop;

public static class FindQuantifiedComparisonOverAnyQuery
{
    public static List<ShopDepartment> FindQuantifiedComparisonOverAny(IDbConnection connection)
    {
        const string sql = @"SELECT d.DepartmentId, d.ParentDepartmentId, d.Name FROM {{schema}}.ShopDepartments AS d WHERE d.ParentDepartmentId < ANY (SELECT c.DepartmentId FROM {{schema}}.ShopDepartments AS c WHERE c.ParentDepartmentId = d.DepartmentId)";

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not stated by the model itself",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL 'x < some (subquery)' is translated to T-SQL 'x < ANY (subquery)', which is true when x is less than at least one subquery value; an empty subquery yields no rows, as in HQL.",
    "ParentDepartmentId is nullable (HQL/mapping has no not-null), so it is typed int?; rows with a NULL ParentDepartmentId are excluded by the comparison in both HQL and SQL.",
    "The correlated subquery reads ShopDepartments again under alias c with c.ParentDepartmentId = d.DepartmentId, exactly as the HQL states.",
    "The query has no parameters, so the method takes only the connection and passes no parameter object to Dapper.",
    "The query is written as an inline SQL text with a local constant; the result columns are DepartmentId, ParentDepartmentId, Name, which Dapper maps by name to the ShopDepartment properties.",
    "Each input entity class is translated to its own entity file named after the class (ShopCustomer.cs, ShopOrder.cs, ShopOrderLine.cs, ShopOrderLineAllocation.cs, ShopProduct.cs, ShopDepartment.cs, ShopProductLink.cs); the 'virtual' modifiers are dropped because the classes are plain.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings under nullable reference types; nullable columns (Notes) are typed string?.",
    "Sku (AnsiString in the mapping) is translated to string, and the Decimal, DateTime and Boolean mapping types to decimal, DateTime and bool.",
    "The NHibernate mapping file Shop.hbm.xml has no output file: Dapper uses no mapping, so the table names ({{schema}}.ShopDepartments) and column names live in the SQL text and in the property names.",
    "Only the translated query needs ToList() from System.Linq, which is an implicit using, so no extra using directive is written for it.",
    "The query has no ORDER BY, and the caller does not compare row order, so none is added."
  ]
}
```