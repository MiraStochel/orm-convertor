FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Maps the table [{{schema}}].[ShopCustomers].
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

// Maps the table [{{schema}}].[ShopOrders]. Composite key: CompanyId, OrderId.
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

// Maps the table [{{schema}}].[ShopOrderLines]. Composite key: CompanyId, OrderId, LineNumber.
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

// Maps the table [{{schema}}].[ShopOrderLineAllocations].
// Composite key: CompanyId, OrderId, LineNumber, AllocationId.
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

// Maps the table [{{schema}}].[ShopProducts].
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

// Maps the table [{{schema}}].[ShopDepartments].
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

// Maps the table [{{schema}}].[ShopProductLinks].
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindCaseNestedInAnElseInAProjection.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCaseNestedInAnElseInAProjectionQuery
{
    private const string Sql = """
        SELECT ol.[LineNumber] AS [LineNumber],
               CASE WHEN ol.[Quantity] > 10 THEN 'bulk'
                    ELSE CASE WHEN ol.[Quantity] > 5 THEN 'several' ELSE 'single' END
               END AS [Volume]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        """;

    public static List<dynamic> FindCaseNestedInAnElseInAProjection(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity file becomes one C# entity class with the same name, in namespace Shop (the Java package). Each Java entity has its own file, so the entity files are ShopCustomer.cs, ShopOrder.cs, ShopOrderLine.cs, ShopOrderLineAllocation.cs, ShopProduct.cs, ShopDepartment.cs and ShopProductLink.cs.",
    "The nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes (used only by JPA @IdClass) are not translated into separate files, because Dapper needs no id class. Their key columns are kept as plain properties of the entity classes.",
    "Java Integer maps to int for NOT NULL columns and to int? for the nullable ParentDepartmentId. Java String maps to string (initialized to string.Empty) for NOT NULL columns and to string? for nullable Notes. BigDecimal maps to decimal, LocalDateTime to DateTime, boolean to bool, and Java int to int.",
    "Property names are the Java field names, which equal the column names. Dapper matches result columns to properties by name, so no mapping attributes are used; the table schema is written only in comments, as {{schema}} placeholders.",
    "The entity classes carry no attributes, because the requirement is plain classes with getters and setters and Dapper does not need annotations.",
    "The JPQL query is translated to T-SQL against [{{schema}}].[ShopOrderLines] with no WHERE clause, since the JPQL has none. The CASE expression keeps the same nesting: Quantity > 10 gives 'bulk', otherwise Quantity > 5 gives 'several', otherwise 'single'. The string literals are written without the N prefix, to match the JPQL literals.",
    "The query method is in the static class FindCaseNestedInAnElseInAProjectionQuery, because a class cannot share its name with its own method. It takes only IDbConnection connection, and returns List<dynamic> through connection.Query<dynamic>(sql).ToList(). No parameters are passed, because the query has none.",
    "The query file has the using directives Dapper and System.Data, and no others, since System.Linq and System.Collections.Generic are implicit and the query uses no other namespace.",
    "The SQL is written as a C# raw string literal (C# 11 and later, valid under C# 14), so no escaping is needed for the brackets.",
    "Dapper and the tables are assumed to be reached through the given connection, which is already open. Connection handling and the row order are not translated, because the caller compares rows without regard to order."
  ]
}
```