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

FILE: FindRoundingAndSquareRoot.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRoundingAndSquareRootQueries
{
    public static List<dynamic> FindRoundingAndSquareRoot(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId,
                   ROUND(p.UnitPrice, 0) AS RoundedPrice,
                   SQRT(p.UnitPrice) AS PriceRoot
            FROM {{schema}}.ShopProducts AS p
            WHERE ROUND(p.UnitPrice, 0) > 50
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written verbatim in the SQL text, as the rules require; no schema is hard-coded.",
    "Table names come from the hbm.xml mapping: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "The NHibernate 'virtual' modifiers were dropped, because plain Dapper entities need no proxies.",
    "One entity class per file, named after the input class; file names are the class names with the .cs extension.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable-reference warnings under NRT; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "Sku, mapped as AnsiString in the hbm.xml, is typed as string in the entity class (varchar column read as string).",
    "The HQL 'round(x, 0)' is translated to T-SQL ROUND(x, 0), and 'sqrt(x)' to SQRT(x); SQL Server implicitly converts decimal to float for SQRT, so PriceRoot is a float (double in the caller's view) and RoundedPrice keeps the decimal type of UnitPrice.",
    "The HQL where clause round(p.UnitPrice, 0) > 50 is kept as the same predicate, so the same rows are selected.",
    "The query has no parameters, so the method takes only the connection; the constant 50 stays literal as in the HQL.",
    "The projection is read with Query<dynamic> and returned as List<dynamic>; the column aliases match the names ProductId, RoundedPrice and PriceRoot.",
    "The query class is named FindRoundingAndSquareRootQueries, because a class cannot share the name of one of its own members in C#.",
    "The using directives are limited to Dapper and System.Data; System, System.Collections.Generic and System.Linq come from the implicit usings supplied by the caller.",
    "No tool, source or external context was used; the mapping of composite keys from the hbm.xml is not reproduced, since Dapper needs no key configuration for these plain queries."
  ]
}
```