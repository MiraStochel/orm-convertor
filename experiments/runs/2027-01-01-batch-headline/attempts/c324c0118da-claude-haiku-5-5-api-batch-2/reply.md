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
            SELECT ol.Description AS [Text], o.CustomerId AS [CustomerId]
            FROM {{schema}}.ShopOrderLines AS ol
            INNER JOIN {{schema}}.ShopOrders AS o
                ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
            WHERE o.CustomerId > 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping file Shop.hbm.xml has no Dapper counterpart and produces no file; table names, schema and column names are carried by the SQL text and the property names of the entity classes. The output contains only CSharpEntity and CSharpQuery files, as the form requires.",
    "Each entity class is in its own file named after the class, in the namespace Shop. The 'virtual' modifiers are dropped because Dapper does not need them.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are declared as string? and int?.",
    "The entity classes are not used by the FindResult query, which returns dynamic rows; they are translated for completeness and for use by other callers.",
    "The HQL implicit join (from ShopOrderLine ol, ShopOrder o with equality on CompanyId and OrderId) is translated to an INNER JOIN with the same predicates; the bag semantics of HQL are kept (no DISTINCT).",
    "The table names are ShopOrderLines and ShopOrders in the placeholder schema {{schema}}, written without brackets so the placeholder is replaced as plain text.",
    "The projected alias Text is bracketed as [Text] in T-SQL; the column names CustomerId and Text match the names the caller reads.",
    "The FindResult method takes only the connection and returns List<dynamic> built from connection.Query<dynamic>(sql).ToList(); the source query has no parameters, so no parameter object is passed.",
    "The source query's parameters, if any beyond FindResult, do not exist; no other query was translated because the input contains only one HQL file."
  ]
}
```