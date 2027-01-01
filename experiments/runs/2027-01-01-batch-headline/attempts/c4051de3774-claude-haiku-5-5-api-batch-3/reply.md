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
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 1
              AND ol.[ProductId] IN (
                    SELECT l2.[ToProductId]
                    FROM [{{schema}}].[ShopProductLinks] AS l2
                    WHERE l2.[FromProductId] = 3
                       OR l2.[FromProductId] IN (
                            SELECT l1.[ToProductId]
                            FROM [{{schema}}].[ShopProductLinks] AS l1
                            WHERE l1.[FromProductId] = 3))
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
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
    "Every entity file is a plain class with get/set properties named after the Java fields and typed after the columns: Integer on a NOT NULL column becomes int, Integer on a nullable column becomes int?, String on NOT NULL becomes string initialised to string.Empty, String on a nullable column becomes string?, boolean becomes bool, BigDecimal becomes decimal, LocalDateTime becomes DateTime (DATETIME2(3) keeps its milliseconds through ADO.NET).",
    "The JPA-only parts were dropped: @IdClass, the nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes with their equals/hashCode, and the generation strategy of ShopCustomer. Dapper needs none of them, and the composite keys are handled by the SQL text alone.",
    "FindResult.jpql is translated to one T-SQL SELECT over [{{schema}}].[ShopOrderLines] and [{{schema}}].[ShopProductLinks], with the same nesting of IN and OR as the JPQL. The literals 1 and 3 stay inline, so the method takes only the connection and no parameters.",
    "Every column is bracketed in the SQL, and the row set is materialised with ToList(). The rows are mapped to ShopOrderLine by column name, which Dapper matches case-insensitively with its default settings.",
    "The query class is named FindResultQuery, because the method FindResult cannot share its name with the class that holds it. The file name is FindResult.cs.",
    "ShopOrder is read by its composite key (CompanyId, OrderId) in the entity. The query does not touch ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments or ShopCustomers, so no query file was written for them.",
    "Every file contains only the usings it needs beyond the implicit ones. The entity files need none, and the query file needs System.Data and Dapper."
  ]
}
```