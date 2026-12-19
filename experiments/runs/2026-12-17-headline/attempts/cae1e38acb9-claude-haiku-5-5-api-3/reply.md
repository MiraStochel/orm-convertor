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

FILE: FindRoundingAndSquareRoot.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRoundingAndSquareRootQuery
{
    private const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               ROUND(p.[UnitPrice], 0) AS [RoundedPrice],
               SQRT(p.[UnitPrice]) AS [PriceRoot]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE ROUND(p.[UnitPrice], 0) > 50
        """;

    public static List<dynamic> FindRoundingAndSquareRoot(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain public classes in file-scoped namespace Shop, one file per Java entity, named after the Java class. Java Integer maps to int, primitive int and boolean to int and bool, LocalDateTime to DateTime, BigDecimal to decimal, String to string.",
    "Nullable columns (Notes in ShopCustomers and ShopOrderLineAllocations, ParentDepartmentId in ShopDepartments) map to nullable C# types; NOT NULL string columns are initialized to string.Empty to avoid nullable warnings.",
    "The Java composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated as separate classes; Dapper needs no key declarations, so the entities carry only their columns.",
    "The Java @Table schema placeholder is not used; the schema appears as {{schema}} inside the SQL text of the query, as the rules require.",
    "The JPQL query has no parameters, so the Dapper call passes no parameter object.",
    "The JPQL query is translated to T-SQL as SELECT over [{{schema}}].[ShopProducts] with ROUND(UnitPrice, 0) in both the projection and the WHERE clause and SQRT(UnitPrice) for PriceRoot. EclipseLink round and SQL Server ROUND both round half away from zero for this scale, so the results are assumed equal.",
    "SQRT receives a DECIMAL argument, which SQL Server converts implicitly to FLOAT; the WHERE clause keeps only rows with a rounded price above 50, so the square root never receives a negative value.",
    "The query method returns List<dynamic> built from Dapper's dynamic rows with the aliases ProductId, RoundedPrice and PriceRoot, in the order the source selects them. Row order is not compared, so no ORDER BY is added.",
    "The query class is named FindRoundingAndSquareRootQuery because a member cannot share the name of its enclosing type; the method keeps the name FindRoundingAndSquareRoot, and the file is named FindRoundingAndSquareRoot.cs.",
    "The query file uses only the using directives it needs (Dapper and System.Data); System and System.Collections.Generic are implicit in the build and are not repeated.",
    "No tool, source, or external context was used; the translation relies only on the content of this message."
  ]
}
```