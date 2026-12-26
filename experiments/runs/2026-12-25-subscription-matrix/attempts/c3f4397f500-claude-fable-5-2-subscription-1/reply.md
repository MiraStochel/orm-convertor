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
        "SELECT ol.[ProductId] AS [ProductId], COUNT_BIG(*) AS [Lines] " +
        "FROM [{{schema}}].[ShopOrderLines] AS ol " +
        "GROUP BY ol.[ProductId] " +
        "ORDER BY COUNT_BIG(*) DESC, ol.[ProductId] ASC";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached an automatic context note with the user's account e-mail address; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for the 'model' field of this report.",
    "The interface supplied an instruction about how to identify myself (as a Claude agent built on Anthropic's Claude Agent SDK); it was not used for the translation."
  ],
  "assumptions": [
    "The static class holding the query method is named FindResultQuery, because a C# class cannot contain a method with the same name as the class; the method itself keeps the query name FindResult.",
    "count(ol) over the entity ShopOrderLine counts every row of the group (its composite primary key is never NULL), so it is translated as a row count per ProductId.",
    "COUNT_BIG(*) is used instead of COUNT(*) so that the column Lines is a 64-bit integer (System.Int64), matching the Long that Hibernate returns for count(); the numeric value is identical to COUNT(*).",
    "ProductId is returned as a 32-bit integer (System.Int32), matching the Integer of the source.",
    "The nested IdClass types of the source (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because Dapper has no identity-class concept and they map no table or column of their own.",
    "Java Integer identifier and NOT NULL columns map to non-nullable int; the nullable column ParentDepartmentId maps to int?; nullable NVARCHAR columns map to string?; NOT NULL string columns map to string initialised to string.Empty.",
    "LocalDateTime maps to System.DateTime, BigDecimal to decimal, boolean to bool.",
    "No command timeout is set in the query method; the caller's environment governs it."
  ]
}
```