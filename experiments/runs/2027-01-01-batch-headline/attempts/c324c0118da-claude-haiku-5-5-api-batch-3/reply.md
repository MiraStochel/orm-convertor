FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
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
    public string Name { get; set; }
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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT ol.[Description] AS [Text], o.[CustomerId] AS [CustomerId]
        FROM [{{schema}}].[ShopOrderLines] AS ol, [{{schema}}].[ShopOrders] AS o
        WHERE o.[CompanyId] = ol.[CompanyId]
          AND o.[OrderId] = ol.[OrderId]
          AND o.[CustomerId] > 0
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file named after the class, with the role CSharpEntity; the namespace is the file-scoped namespace Shop from the input.",
    "The NHibernate-specific 'virtual' modifiers were dropped, since the entity classes are plain classes in the translation; property names and types are otherwise kept as in the input.",
    "Non-nullable string properties are kept without initializers as in the input; with nullable reference types enabled this yields compiler warnings (CS8618), not errors.",
    "Table names are taken from the hbm.xml mapping: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks, each in the schema {{schema}}; only ShopOrderLines and ShopOrders are read by the query.",
    "The HQL query FindResult is translated to T-SQL with the same implicit cross join of ShopOrderLines and ShopOrders, constrained by the equality of CompanyId and OrderId and by CustomerId > 0, which preserves the HQL semantics (an inner join expressed as a comma join with a WHERE condition).",
    "The column aliases Text and CustomerId are written in brackets so that Dapper's dynamic rows carry exactly these names; the projection is returned as List<dynamic>, as the role requires.",
    "The query class is named FindResultQuery because a C# class cannot share the name of its member method; the method itself is named FindResult, as the source query name requires.",
    "The FindResult method takes only the IDbConnection parameter, since the HQL query has no parameters.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied upon by the caller and are therefore not repeated in the files; only Dapper and System.Data are written as using directives.",
    "The SQL is written as a raw string literal, which requires C# 11 or later; the build targets C# 14, so this is supported.",
    "The placeholder {{schema}} is written inside the bracketed schema identifier in the SQL text and in the mapping source, as the rules require; it is not escaped further."
  ]
}
```