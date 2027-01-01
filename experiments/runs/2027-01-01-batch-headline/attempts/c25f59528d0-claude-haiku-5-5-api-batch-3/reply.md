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
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE EXISTS (
                SELECT a.[AllocationId]
                FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                WHERE a.[CompanyId] = ol.[CompanyId]
                  AND a.[OrderId] = ol.[OrderId]
                  AND a.[LineNumber] = ol.[LineNumber])
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every entity file is a plain public class in namespace Shop with auto-properties; Dapper needs no attributes, so the JPA annotations (table, column, id, identity, IdClass) are dropped. Table and schema mapping lives in the SQL text instead.",
    "The schema placeholder {{schema}} is written as the schema of every table in the SQL text, as the rules require.",
    "Java Integer is translated to int for columns declared NOT NULL (CompanyId, OrderId, LineNumber, ProductId, CustomerId, CustomerId identity, AllocationId, DepartmentId, LinkId, FromProductId, ToProductId, ProductId of ShopProducts, Quantity and AllocatedQuantity). Java Integer for the nullable column ParentDepartmentId is int?, and nullable Notes columns are string?.",
    "Java int and boolean become int and bool; BigDecimal becomes decimal (DECIMAL(18,4) holds exactly); LocalDateTime becomes DateTime (DATETIME2(3) has no offset, so no time zone conversion is applied); String for NOT NULL columns is initialized to string.Empty to satisfy nullable reference types.",
    "The nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes (the JPA composite-key identifier classes) are not translated: Dapper has no identity map or composite-key identifier concept, and the composite keys are enforced only by the database.",
    "The JPQL query FindResult.jpql is translated to T-SQL: select ol from ShopOrderLine ol where exists (...) becomes SELECT of the seven columns of ShopOrderLines filtered by WHERE EXISTS over ShopOrderLineAllocations correlated on CompanyId, OrderId and LineNumber. The EXISTS form yields each order line at most once, so no DISTINCT is needed. No ORDER BY is added because the order of rows is not compared.",
    "The query method is named FindResult, and its holding class is FindResultQuery; it takes only the IDbConnection and returns List<ShopOrderLine>, which Dapper fills by matching the column names to the property names (case-insensitive default matching).",
    "The SQL is a constant raw string literal, and the call uses connection.Query<ShopOrderLine>(sql) without parameters, because the source query has none.",
    "The file name FindResult.cs is chosen for the query file; the entity file names follow the class names.",
    "The namespace Shop is taken from the package of the input Java files."
  ]
}
```