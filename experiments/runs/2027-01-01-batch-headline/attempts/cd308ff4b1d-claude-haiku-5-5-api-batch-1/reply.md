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
    public static List<ShopOrderLine> FindResult(IDbConnection connection, int extra)
    {
        const string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
            FROM {{schema}}.ShopOrderLines
            WHERE ProductId IN (1, 2, @extra)
            """;
        return connection.Query<ShopOrderLine>(sql, new { extra }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class; the entity files carry no using directives because the implicit usings suffice.",
    "The mapping file Shop.hbm.xml has no C# or SQL counterpart of its own; its table names, schema placeholder and column names are carried into the SQL text of the query, and the column names are taken to equal the property names, as the mapping states.",
    "The virtual modifiers are dropped, since Dapper needs no proxies; property names and types are kept.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the database columns are NOT NULL, so no real null is read into them.",
    "The AnsiString type of Sku is read as an ordinary string; Dapper maps varchar to string.",
    "The HQL literals 1 and 2 are kept as literals in the IN list, and :extra becomes the named parameter @extra, bound through an anonymous object with the property extra.",
    "The query class is named FindResultQuery, because a static class named FindResult could not hold a method of the same name FindResult.",
    "The query opens no connection and starts no transaction; it uses the connection it receives, and the rows are returned as a list of ShopOrderLine, read by the property names of the columns.",
    "The schema placeholder {{schema}} is written inside the SQL text of the query, where it is replaced before compilation.",
    "The Dapper default type map is assumed, so the column names match the property names case-insensitively without underscore matching."
  ]
}
```