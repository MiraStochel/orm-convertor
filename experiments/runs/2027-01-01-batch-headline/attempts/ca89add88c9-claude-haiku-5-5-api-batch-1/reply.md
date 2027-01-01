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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductName] AS [ProductName], ol.[Description] AS [Description]
            FROM [{{schema}}].[ShopProducts] AS p
            LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
                ON ol.[ProductId] = p.[ProductId]
               AND p.[ProductId] IN (SELECT l.[ProductId] FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.[Quantity] > 5)
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class; entity properties follow the source names and are typed after the columns (int, string, decimal, bool, DateTime, int? and string? for nullable columns).",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; this does not affect Dapper mapping.",
    "Composite keys and NHibernate mapping details are not carried into the entity classes, since Dapper needs no key attributes and the task forbids configuration.",
    "The only query, FindResult, is translated to one raw SQL text with the HQL 'left join ... with' condition moved into the ON clause unchanged: a product's order lines are returned only when the product has some line with Quantity > 5, otherwise the product appears once with NULL Description. The uncorrelated IN subquery reads ShopOrderLines, which the HQL subquery reads.",
    "The query method returns List<dynamic> built from Query<dynamic>(sql).ToList(); the columns carry the aliases ProductName and Description, in that order.",
    "The static class holding the method is named FindResultQuery, because a member cannot share the name of its enclosing type.",
    "The {{schema}} placeholder is written as the schema of every table in the SQL text, as required; no other schema is used.",
    "The query takes no parameters, so the anonymous parameter object is omitted.",
    "The row order is not preserved by the source HQL either (no order by), so no ORDER BY is added.",
    "Column names and types follow the database definition (NVARCHAR to string, VARCHAR to string, DECIMAL(18,4) to decimal, DATETIME2(3) to DateTime, BIT to bool)."
  ]
}
```