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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, IEnumerable<int> ids)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [ProductId] IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindResult is translated to a T-SQL SELECT over [{{schema}}].[ShopOrderLines] with all seven columns, filtered by WHERE [ProductId] IN @ids, because the JPQL selects the whole ShopOrderLine entity and filters on ProductId.",
    "The query class is named FindResultQuery, and its public static method is FindResult(IDbConnection connection, IEnumerable<int> ids). IEnumerable<int> is used so that a List<int> or an int[] can be passed.",
    "Dapper expands the list parameter in the IN clause. An empty list yields no rows, which matches the JPQL IN semantics with an empty collection.",
    "The result is read with connection.Query<ShopOrderLine>(...).ToList(). Column names equal property names, so Dapper maps them without attributes or type maps.",
    "Java Integer and int fields mapped to NOT NULL columns become C# int. The nullable column ParentDepartmentId becomes int?, and the nullable Notes columns become string?.",
    "Non-nullable string properties are initialized to string.Empty to satisfy nullable reference types.",
    "Java LocalDateTime maps to DateTime (DATETIME2(3) has no offset, and the server and process run in UTC). Java BigDecimal maps to decimal, and boolean maps to bool.",
    "The Java JPA annotations (@Table, @Column, @Id, @IdClass, @GeneratedValue) have no counterpart in the translation, because Dapper needs no mapping attributes. The table and schema are carried in the SQL text as [{{schema}}].[TableName].",
    "The nested CustomerOrderId, OrderLineId and OrderLineAllocationId id classes are not translated, because Dapper needs no identifier class and the composite keys are handled by the database.",
    "The entity classes carry no using directives, since DateTime and decimal are reachable through the implicit System usings supplied by the caller.",
    "The query file has no System.Collections.Generic or System.Linq using directive, because those are implicit in the caller's environment. ToList() and List<T> come from them.",
    "The SQL is a C# 11+ raw string literal. The {{schema}} placeholder sits inside it as literal text and is replaced before compilation.",
    "The row order is not compared, so the query has no ORDER BY clause."
  ]
}
```