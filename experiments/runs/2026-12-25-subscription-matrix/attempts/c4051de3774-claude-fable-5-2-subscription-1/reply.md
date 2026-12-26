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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql =
        "SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], " +
        "ol.[Description], ol.[Quantity], ol.[UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] AS ol " +
        "WHERE ol.[Quantity] > 1 " +
        "AND ol.[ProductId] IN (" +
            "SELECT l2.[ToProductId] " +
            "FROM [{{schema}}].[ShopProductLinks] AS l2 " +
            "WHERE l2.[FromProductId] = 3 " +
            "OR l2.[FromProductId] IN (" +
                "SELECT l1.[ToProductId] " +
                "FROM [{{schema}}].[ShopProductLinks] AS l1 " +
                "WHERE l1.[FromProductId] = 3))";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a system reminder containing the user's email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report, and the rest was ignored."
  ],
  "assumptions": [
    "The query method is named FindResult after the query file; because a C# member cannot have the name of its enclosing type, the static class is named FindResultQuery.",
    "The nested @IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, since Dapper has no notion of an identity class and the composite key columns are plain properties of the entities.",
    "Java Integer fields mapped to NOT NULL columns (including all key columns) are translated to non-nullable int; only ShopDepartment.ParentDepartmentId (nullable column) is int?.",
    "String properties over NOT NULL columns are non-nullable string initialised to string.Empty; Notes properties over nullable columns are string?.",
    "BigDecimal maps to decimal, LocalDateTime to DateTime, boolean to bool.",
    "The literal 3 and the literal 1 of the JPQL are kept as inline literals in the SQL, as the source query has no parameters.",
    "The select list names exactly the mapped columns of ShopOrderLines so that Dapper's default name matching fills each property.",
    "The token {{schema}} is written literally in a non-interpolated string so that it is replaced before compilation."
  ]
}
```