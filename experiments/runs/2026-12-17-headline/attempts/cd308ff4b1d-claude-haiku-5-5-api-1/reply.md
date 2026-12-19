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

FILE: FindInListWithABoundValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindInListWithABoundValueQuery
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.ProductId IN (1, 2, @extra)
        """;

    public static List<ShopOrderLine> FindInListWithABoundValue(IDbConnection connection, int extra)
    {
        return connection.Query<ShopOrderLine>(Sql, new { extra }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not certain from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping file Shop.hbm.xml and the HQL file have no role in the answer; their content is carried into the SQL text (table, schema, columns) and the entity classes (property names and types).",
    "One entity file is written per mapped class, so seven entity files are produced, each with the properties of its mapped columns.",
    "NHibernate-specific details (virtual modifiers, identity and assigned generators, composite-id declarations, AnsiString as a mapping type) are dropped; Sku, an AnsiString column, is mapped to a C# string property.",
    "Non-nullable reference-type properties are initialised to string.Empty so that the code compiles without nullable warnings; nullable columns (Notes, ParentDepartmentId) use nullable types.",
    "The table is referenced as {{schema}}.ShopOrderLines without brackets, and the schema placeholder is used in the SQL text as the schema of the table.",
    "The HQL literal list (1, 2, :extra) is translated to the SQL list (1, 2, @extra); the bound parameter extra is an int, as stated in the call specification.",
    "The SQL selects the seven columns named in the call specification, in that order, and Dapper maps them to the entity properties by name (case-insensitively), so the method returns whole ShopOrderLine entities.",
    "The query class is named FindInListWithABoundValueQuery so that the method name FindInListWithABoundValue stays unchanged inside it.",
    "The NHibernate proxy and session-level behaviour (lazy loading, change tracking, first-level cache) is not reproduced; the method returns plain materialised rows, not tracked entities.",
    "No connection, transaction or command timeout is set by the code; the caller supplies the open connection."
  ]
}
```