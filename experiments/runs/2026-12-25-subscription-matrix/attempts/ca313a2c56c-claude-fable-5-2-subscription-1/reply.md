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
        "WHERE ol.[ProductId] IN (1, 2, 3)";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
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
    "A system reminder attached automatically by the interface with the user's account email address; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); only the model name was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "The static class holding the query method is named FindResultQuery, because C# does not allow a method to have the same name as its enclosing type (CS0542); the method itself keeps the name FindResult.",
    "The nested JPA IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because Dapper has no composite-key class concept; the key columns are plain properties of the entity classes.",
    "Java Integer fields mapped to NOT NULL columns are translated to non-nullable int; only ShopDepartment.ParentDepartmentId (a NULL column) is int?.",
    "String properties for NOT NULL columns are non-nullable string initialised to string.Empty; string properties for NULL columns (Notes) are string?.",
    "BigDecimal over DECIMAL(18,4) is mapped to decimal, LocalDateTime over DATETIME2(3) to DateTime, and boolean over BIT to bool.",
    "The entity classes carry no mapping attributes, since Dapper maps columns to properties by name and the property names equal the column names.",
    "The schema placeholder {{schema}} is written inside an ordinary (non-interpolated) string literal, so it is replaced textually before compilation.",
    "The JPQL literal list (1, 2, 3) is kept as literals in the T-SQL text, because the source query has no parameters.",
    "The command timeout and the transaction are left to the caller's environment; the method sets neither."
  ]
}
```