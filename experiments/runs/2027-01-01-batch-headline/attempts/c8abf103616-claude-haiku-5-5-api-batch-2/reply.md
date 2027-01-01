FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public virtual int LinkId { get; set; }
    public virtual int FromProductId { get; set; }
    public virtual int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.ProductId IN (
    SELECT ol2.ProductId
    FROM {{schema}}.ShopOrderLines AS ol2
    INNER JOIN {{schema}}.ShopOrders AS o
        ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
    WHERE o.CustomerId > 1)";

        return connection.Query<ShopOrderLine>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not confirmed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class of Shop.cs is written to its own file named after the class; the namespace is Shop, file-scoped.",
    "Entity classes keep the input's property names and types; non-nullable reference properties (Name, Description, ProductName, Sku) are kept as in the input and may produce nullable-reference warnings, not errors.",
    "The mapping file is used only for table and column names: every table is written as {{schema}}.<table> in the SQL text, and the column names equal the property names, so Dapper's default name matching applies without attributes or type maps.",
    "Type mapping: Int32 to int, Boolean to bool (SQL bit), Decimal to decimal, DateTime to DateTime, AnsiString to string (varchar), and nullable columns to nullable C# types.",
    "The HQL query is translated to T-SQL: 'from ShopOrderLine ol' to {{schema}}.ShopOrderLines, the subquery to a SELECT from ShopOrderLines joined to ShopOrders, and the HQL 'inner join ... with' condition to the ON clause. The IN predicate is not correlated, and ProductId is a non-null column, so the result set matches the HQL semantics.",
    "The query class is named FindResultQuery because a static class named FindResult could not contain a method named FindResult; the method itself is named FindResult as required.",
    "The query has no parameters, so Dapper is called with an empty anonymous object; the System, System.Collections.Generic and System.Linq usings come from the implicit usings and are not repeated.",
    "The SQL is a verbatim string literal, not an interpolated string, so the {{schema}} placeholder is left as plain text for replacement before compilation.",
    "The rows are returned as a List of ShopOrderLine, since the query returns whole entities; the order of rows is not guaranteed and is not compared by the caller."
  ]
}
```