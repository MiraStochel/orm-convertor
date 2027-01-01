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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   CASE WHEN EXISTS (
                            SELECT 1
                            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                            WHERE a.[CompanyId] = ol.[CompanyId]
                              AND a.[OrderId] = ol.[OrderId]
                              AND a.[LineNumber] = ol.[LineNumber])
                        THEN 1 ELSE 0 END AS [IsAllocated]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 1;
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, large language model by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are written one per file, with no Dapper or data-annotation attributes, because Dapper maps columns to properties by name; the schema {{schema}} appears only in the SQL text, since the entity classes carry no table annotation.",
    "Non-nullable string properties are initialised to string.Empty so that the files compile without nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are declared as string? and int?.",
    "The query file is named FindResult.cs instead of FindResult.query.cs, and its static class is named FindResultQuery, since the method name FindResult is kept as the source names it.",
    "The EF query (filter Quantity > 1, Any() over ShopOrderLineAllocations matched on CompanyId, OrderId and LineNumber, conditional 1 : 0) is translated to a SELECT with a CASE WHEN EXISTS subquery, returning IsAllocated as an int with values 1 or 0.",
    "The method returns List<dynamic> from connection.Query(sql).ToList(), with no parameters, and does not open or close the connection, which the caller supplies open.",
    "The row order is not significant, as the caller states, so the SQL has no ORDER BY.",
    "The SQL uses only integer comparisons, so the collation, ANSI and language settings of the environment do not affect the result.",
    "Dapper's default buffered query and the command timeout of the caller apply; no transaction is begun."
  ]
}
```