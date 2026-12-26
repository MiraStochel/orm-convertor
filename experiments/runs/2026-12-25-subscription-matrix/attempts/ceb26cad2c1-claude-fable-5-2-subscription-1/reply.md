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
    public static List<ShopOrderLine> FindResult(IDbConnection connection, int skip, int take)
    {
        const string sql =
            "select ol1_0.[CompanyId], ol1_0.[OrderId], ol1_0.[LineNumber], ol1_0.[ProductId], " +
            "ol1_0.[Description], ol1_0.[Quantity], ol1_0.[UnitPrice] " +
            "from [{{schema}}].[ShopOrderLines] ol1_0 " +
            "order by ol1_0.[LineNumber] " +
            "offset @skip rows fetch first @take rows only";

        return connection.Query<ShopOrderLine>(sql, new { skip, take }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached system reminder containing the user's e-mail address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID); ignored except for the model name and ID, which fill the 'model' field of this report."
  ],
  "assumptions": [
    "The static class holding the query is named FindResultQuery, because C# does not allow a method to have the same name as its enclosing type (CS0542); the method itself keeps the name FindResult.",
    "The parameters skip and take are typed int and are passed to Dapper as @skip and @take; the method signature follows the caller's order (connection, skip, take), although the JPQL text names take first.",
    "The SQL mirrors what Hibernate 7 emits for SQL Server: ORDER BY LineNumber followed by OFFSET ? ROWS FETCH FIRST ? ROWS ONLY.",
    "No tie-breaker was added to the ORDER BY. The source orders by LineNumber only, so rows with the same LineNumber have no defined order in the source either; keeping the same ordering clause gives SQL Server the same query shape and the best chance of the same plan and row order. A tie-breaker would impose an order the source does not have.",
    "As in the source on SQL Server, take = 0 or a negative skip or take raises a SQL Server error; no special handling was added.",
    "Key columns mapped as Java Integer are translated to non-nullable int, because the columns are NOT NULL; only ShopDepartment.ParentDepartmentId (int?) and the Notes columns (string?) are nullable.",
    "Non-nullable string properties are initialised with string.Empty so that the files compile without nullable warnings; Dapper overwrites them with the column values.",
    "The nested JPA @IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) were not translated: Dapper has no notion of an id class, and the key columns are plain properties of the entities.",
    "LocalDateTime is translated to System.DateTime (DATETIME2(3)), BigDecimal to decimal (DECIMAL(18,4)), boolean to bool (BIT).",
    "No command timeout is set in the code; the 120-second timeout is assumed to come from the caller's connection.",
    "The placeholder {{schema}} appears only in the SQL text of the query, because Dapper entity classes carry no table mapping."
  ]
}
```