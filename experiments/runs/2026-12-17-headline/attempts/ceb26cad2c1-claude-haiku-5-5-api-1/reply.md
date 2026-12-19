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

FILE: FindPaginationWithBoundCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaginationWithBoundCountsQuery
{
    private const string Sql = """
        SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
               [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        ORDER BY [ol].[LineNumber] ASC, [ol].[CompanyId] ASC, [ol].[OrderId] ASC
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
        """;

    public static List<ShopOrderLine> FindPaginationWithBoundCounts(IDbConnection connection, int skip, int take)
    {
        return connection.Query<ShopOrderLine>(Sql, new { skip, take }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query class is named FindPaginationWithBoundCountsQuery, because C# does not allow a member to have the name of its enclosing type; the method keeps the name FindPaginationWithBoundCounts and the file keeps the name FindPaginationWithBoundCounts.cs.",
    "The JPQL 'limit :take offset :skip' is translated to 'OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY' on SQL Server 2022, with the ORDER BY the SQL Server form requires.",
    "The JPQL orders only by LineNumber, which is not unique across orders. Ties are ordered by the primary key columns CompanyId and OrderId after LineNumber, so the pagination is deterministic. The source gives no defined order for ties; this is an added choice.",
    "The query selects the seven columns of ShopOrderLines explicitly, which are exactly the columns the ShopOrderLine entity maps; the entity has no associations, so no joins are needed.",
    "Java Integer and boolean/int fields that map to NOT NULL columns are translated to non-nullable int and bool; the nullable Notes and ParentDepartmentId columns are translated to string? and int?.",
    "NOT NULL string properties are initialized to string.Empty to avoid nullable-reference warnings; no other initializers are added.",
    "Entity classes are plain classes with no mapping attributes; the table names and the schema placeholder {{schema}} appear only in the SQL text of the query file.",
    "Dapper maps result columns to properties by name, case-insensitively, so the column names of the query match the property names of the entity.",
    "Java LocalDateTime maps to DateTime (DATETIME2(3)), java.math.BigDecimal maps to decimal (DECIMAL(18,4)), and java.lang.String maps to string.",
    "Entity names in the JPQL (ShopOrderLine) are mapped to the table ShopOrderLines in the schema {{schema}}.",
    "The composite-key @IdClass classes of the input (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated as separate files, because Dapper needs no key classes and the task asks only for entity classes and query files."
  ]
}
```