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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId], [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        ORDER BY [ol].[LineNumber] ASC, [ol].[CompanyId] ASC, [ol].[OrderId] ASC
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection, int skip, int take)
    {
        return connection.Query<ShopOrderLine>(Sql, new { skip, take }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are translated for the seven Java entities only. The nested IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because Dapper uses no composite-key identity classes and they read no columns.",
    "Java types map to C# types: Integer and int to int, boolean to bool, String to string, BigDecimal (DECIMAL(18,4)) to decimal, LocalDateTime (DATETIME2(3)) to DateTime. Nullable columns (Notes, ParentDepartmentId) map to string? and int?. Non-null string properties are initialised to string.Empty to avoid nullable warnings.",
    "The Java nullable=false constraints are not enforced in the C# entities; they only mirror the NOT NULL columns.",
    "The JPQL 'select ol ... limit :take offset :skip' is translated to T-SQL 'ORDER BY ... OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY', selecting all seven columns of [{{schema}}].[ShopOrderLines].",
    "The source orders only by LineNumber, which is not unique in ShopOrderLines (the key is CompanyId, OrderId, LineNumber). I added CompanyId and OrderId as tie-breakers so that the page content and order are deterministic. If the caller requires the exact source ordering among equal LineNumber values, this tie-break is a deliberate deviation.",
    "SQL Server requires OFFSET/FETCH to have a non-negative skip and a take greater than zero. A take of 0 raises an error in SQL Server; I assume the caller passes a take of at least 1.",
    "The query class is named FindResultQuery, placed in the file FindResult.cs, because the method name FindResult is to be kept and cannot share its name with the enclosing class.",
    "Dapper maps columns to properties by name, case-insensitively, and the column names equal the property names, so no column aliases are needed. The anonymous parameter object new { skip, take } supplies @skip and @take as int values.",
    "The SQL text is a raw string literal with the {{schema}} placeholder left in every table reference, as the rules require, and it uses the bracketed T-SQL identifiers of SQL Server 2022.",
    "The DATETIME2 to DateTime mapping is not exercised by FindResult, since ShopOrders is not read by any query in this translation."
  ]
}
```