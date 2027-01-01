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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId, ROUND(p.UnitPrice, 0) AS RoundedPrice, SQRT(p.UnitPrice) AS PriceRoot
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
  "model": "Claude, by Anthropic (exact model version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is in its own file named after the class; the NHibernate 'virtual' modifiers are dropped because Dapper and plain POCO classes do not need them.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; this does not change the types or the mapping.",
    "The HBM mapping is not translated into code: Dapper maps by column-name to property-name and the table names appear only in the SQL text. No table attributes or mapping classes are produced.",
    "The query class is named FindResultQuery because a nested member named FindResult inside a class named FindResult would clash with the type name; the public static method is FindResult(IDbConnection connection), as the call contract requires.",
    "The schema placeholder {{schema}} is written unbracketed as the schema qualifier of ShopProducts in the SQL text.",
    "The HQL round(p.UnitPrice, 0) is translated to T-SQL ROUND(p.UnitPrice, 0), and sqrt(p.UnitPrice) to SQRT(p.UnitPrice); SQL Server converts the decimal argument of SQRT to float, so PriceRoot arrives as a double, which is also how NHibernate's sqrt returns its value.",
    "The WHERE clause ROUND(p.UnitPrice, 0) > 50 is kept exactly as the HQL states it, so the same rows are selected.",
    "The query has no parameters, so the anonymous parameter object is omitted and the SQL is passed alone to Dapper.",
    "Query<dynamic> returns dynamic rows whose property names are the column aliases ProductId, RoundedPrice and PriceRoot; the result is materialised with ToList() so the method returns List<dynamic>.",
    "Dapper's default command timeout is not changed in the translation; the caller's 120-second timeout applies to the connection as supplied.",
    "The ShopOrder entity file keeps a using System; directive because it uses DateTime."
  ]
}
```