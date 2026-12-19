FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: [{{schema}}].[ShopCustomers]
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

// Table: [{{schema}}].[ShopOrders]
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

// Table: [{{schema}}].[ShopOrderLines]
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

// Table: [{{schema}}].[ShopOrderLineAllocations]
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

// Table: [{{schema}}].[ShopProducts]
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

// Table: [{{schema}}].[ShopDepartments]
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

// Table: [{{schema}}].[ShopProductLinks]
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindNestedInUnderADisjunctionAsTheRightSideOfInQuery
{
    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] ol
WHERE ol.[Quantity] > 1
  AND ol.[ProductId] IN (
        SELECT l2.[ToProductId]
        FROM [{{schema}}].[ShopProductLinks] l2
        WHERE l2.[FromProductId] = 3
           OR l2.[FromProductId] IN (
                SELECT l1.[ToProductId]
                FROM [{{schema}}].[ShopProductLinks] l1
                WHERE l1.[FromProductId] = 3))";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity maps to one C# class with the same name, in file-scoped namespace Shop; the properties follow the column names and the Java field names, and types follow the Java-to-.NET mapping (Integer/int to int, int? for the nullable ParentDepartmentId, boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime, String to string, with string? for nullable Notes columns).",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference type analysis does not warn; this has no effect on mapped values.",
    "The nested IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are JPA-only and are not translated: Dapper needs no key classes, and composite keys are not represented in the entity classes.",
    "No table-mapping attribute is used, because Dapper needs none and no extra package may be referenced; the schema of each table appears in an SQL text and in a comment above each entity class.",
    "The JPQL query is translated to T-SQL over [{{schema}}].[ShopOrderLines] (alias ol) and [{{schema}}].[ShopProductLinks] (aliases l2 and l1); the literal 3 and the threshold 1 are kept as written in the JPQL.",
    "The query returns all seven columns of ShopOrderLines, in the order CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice, so that Dapper maps each row to a ShopOrderLine by column name.",
    "The query method takes only the connection because the source query has no parameters.",
    "The class holding the method is named FindNestedInUnderADisjunctionAsTheRightSideOfInQuery, because a C# member cannot have the same name as its enclosing type; the method keeps the query name.",
    "Entity files are named after their classes with the extension .cs; the query file is named after the source query with the extension .cs, in place of the .jpql file.",
    "Result rows are materialised with Dapper's buffered Query and converted to a List with System.Linq's ToList, which the caller's implicit usings supply.",
    "The IN subquery over ToProductId is null-safe because ToProductId is declared NOT NULL in the schema; the row order is not guaranteed and is not compared."
  ]
}
```