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
    public static List<ShopDepartment> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT d.[DepartmentId],
       d.[ParentDepartmentId],
       d.[Name]
FROM [{{schema}}].[ShopDepartments] AS d
WHERE d.[DepartmentId] < ALL (
    SELECT c.[ParentDepartmentId]
    FROM [{{schema}}].[ShopDepartments] AS c
    WHERE c.[DepartmentId] > d.[DepartmentId]
);";

        return connection.Query<ShopDepartment>(sql).ToList();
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
    "The interface attached a context note with the user's email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was used only to name the model in this report and otherwise ignored."
  ],
  "assumptions": [
    "The query method is named FindResult after the source query; because a C# member cannot carry the name of its enclosing type, the static class is named FindResultQuery.",
    "The JPQL '< ALL (subquery)' is kept as T-SQL '< ALL (subquery)', which is what EclipseLink generates. A row is returned when the subquery is empty, and is not returned when the subquery yields a NULL ParentDepartmentId (unless the result is already false).",
    "Java Integer and int fields mapped to NOT NULL INT columns are translated to C# int; the nullable ParentDepartmentId column is translated to int?.",
    "NOT NULL string columns are non-nullable string properties initialised to string.Empty; nullable NVARCHAR columns are string?.",
    "LocalDateTime on DATETIME2(3) is translated to System.DateTime, BigDecimal on DECIMAL(18,4) to decimal, boolean on BIT to bool.",
    "The nested IdClass types (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no Dapper counterpart and are not translated; the key columns are plain properties of the entity classes.",
    "The {{schema}} placeholder is written inside a non-interpolated verbatim string, so that it is replaced textually before compilation.",
    "No command timeout and no transaction are set in the query method; the settings of the caller apply."
  ]
}
```