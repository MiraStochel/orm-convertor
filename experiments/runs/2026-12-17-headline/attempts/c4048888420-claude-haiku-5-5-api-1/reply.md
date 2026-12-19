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
    private const string Sql = """
        SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        WHERE d.[ParentDepartmentId] < ANY (
            SELECT c.[DepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS c
            WHERE c.[ParentDepartmentId] = d.[DepartmentId])
        """;

    public static List<ShopDepartment> FindQuantifiedComparisonOverAny(IDbConnection connection)
    {
        return connection.Query<ShopDepartment>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and no role in the answer; its table, schema, column and type information is carried by the SQL text of the query and by the property names and types of the entity classes.",
    "Shop.cs was split into one entity file per class (seven files), each in file-scoped namespace Shop; the virtual modifiers were dropped because Dapper does not need them.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "Type mapping: AnsiString (VARCHAR Sku) to string, DateTime2 to DateTime, Decimal(18,4) to decimal, Boolean to bool, Int32 to int.",
    "No Table attribute is used: Dapper does not read one, and it would require an extra namespace. The schema placeholder appears only in the SQL text.",
    "The query class is named FindQuantifiedComparisonOverAnyQuery because a class cannot share its name with the method FindQuantifiedComparisonOverAny that it holds.",
    "The HQL 'd.ParentDepartmentId < some (subquery)' is translated to T-SQL 'd.[ParentDepartmentId] < ANY (subquery)', which SQL Server accepts as the same quantified comparison; NULL semantics are unchanged (rows with a NULL ParentDepartmentId or without a matching subquery row are excluded).",
    "The query returns whole ShopDepartment entities selected by the columns DepartmentId, ParentDepartmentId and Name, in no particular order, as the caller does not compare order.",
    "The query has no parameters, so the Dapper call passes no parameter object.",
    "The connection passed in is assumed to be open; Dapper does not open it.",
    "Query results are materialised with ToList() (System.Linq is an implicit using) into List<ShopDepartment>."
  ]
}
```