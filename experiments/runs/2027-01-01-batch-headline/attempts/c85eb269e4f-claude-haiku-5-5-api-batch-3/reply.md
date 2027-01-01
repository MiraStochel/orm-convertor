FILE: ShopCustomer.cs | CSharpEntity
```csharp
// Table: [{{schema}}].[ShopCustomers]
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
// Table: [{{schema}}].[ShopOrders]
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
// Table: [{{schema}}].[ShopOrderLines]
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
// Table: [{{schema}}].[ShopOrderLineAllocations]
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
// Table: [{{schema}}].[ShopProducts]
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
// Table: [{{schema}}].[ShopDepartments]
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
// Table: [{{schema}}].[ShopProductLinks]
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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductName] AS [ProductName], ol.[Description] AS [Description]
FROM [{{schema}}].[ShopProducts] AS p
LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
    ON ol.[ProductId] = p.[ProductId]
    AND p.[ProductId] IN (SELECT l.[ProductId] FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.[Quantity] > 5)";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper needs no mapping attributes, so the entity classes are plain POCOs; the table each one maps to is given in a comment line with the schema written as {{schema}}.",
    "The Java IdClass nested key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no Dapper counterpart and are dropped; the composite key is simply the set of key properties on the entity.",
    "Java boxed Integer on NOT NULL columns is mapped to int; Integer on the nullable ParentDepartmentId is mapped to int?.",
    "Java String on NOT NULL columns is mapped to string initialized with string.Empty; String on nullable Notes columns is mapped to string?.",
    "Java LocalDateTime maps to DateTime (DATETIME2(3)); BigDecimal maps to decimal (DECIMAL(18,4)); boolean maps to bool (BIT).",
    "Java field names are kept as property names, so column-to-property mapping is by exact name.",
    "The JPQL entity names ShopProduct and ShopOrderLine resolve to the tables [{{schema}}].[ShopProducts] and [{{schema}}].[ShopOrderLines]; the JPQL aliases p, ol and l are kept.",
    "The JPQL LEFT JOIN with its ON condition is translated to a T-SQL LEFT JOIN with the same ON condition, so every product row is returned and Description is NULL when the product has no line with Quantity > 5 in the subquery.",
    "The query takes no parameters, so the Dapper call passes no parameter object.",
    "The result is a projection, so the method returns List<dynamic> built from Query<dynamic> with ToList(); the column names are the aliases ProductName and Description.",
    "The query class is named FindResultQuery, because a class named FindResult with a method named FindResult would not compile.",
    "The using directives for IDbConnection and Dapper are written in the query file; System, System.Collections.Generic and System.Linq come from the caller's implicit usings and are not repeated.",
    "Identifiers in the SQL text are bracketed and the SQL keywords are written in uppercase; the T-SQL is otherwise equivalent under the stated session defaults (case-insensitive collation)."
  ]
}
```