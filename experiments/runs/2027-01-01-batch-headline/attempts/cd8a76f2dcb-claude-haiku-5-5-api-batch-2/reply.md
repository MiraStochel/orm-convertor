FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.ShopCustomers; key: CustomerId (identity)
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

// Table: {{schema}}.ShopOrders; key: (CompanyId, OrderId)
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public System.DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.ShopOrderLines; key: (CompanyId, OrderId, LineNumber)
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

// Table: {{schema}}.ShopOrderLineAllocations; key: (CompanyId, OrderId, LineNumber, AllocationId)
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

// Table: {{schema}}.ShopProducts; key: ProductId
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

// Table: {{schema}}.ShopDepartments; key: DepartmentId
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

// Table: {{schema}}.ShopProductLinks; key: LinkId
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
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 1
              AND ol.ProductId IN (
                  SELECT l2.ToProductId
                  FROM {{schema}}.ShopProductLinks AS l2
                  WHERE l2.FromProductId = 3
                     OR l2.FromProductId IN (
                         SELECT l1.ToProductId
                         FROM {{schema}}.ShopProductLinks AS l1
                         WHERE l1.FromProductId = 3))
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not certain to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The composite-key nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: Dapper needs no key class, and the entities carry only the mapped columns.",
    "The query class is named FindResultQuery, because a member named FindResult inside a class named FindResult would be a compile error; the public static method is named FindResult as required.",
    "Nullability: primary-key and nullable=false columns map to non-nullable C# types (int, string, decimal, bool); columns without nullable=false (ShopCustomers.Notes, ShopOrderLineAllocations.Notes, ShopDepartments.ParentDepartmentId) map to nullable types (string?, int?).",
    "Non-nullable string properties are initialized to string.Empty so that nullable reference types produce no warnings; Dapper overwrites them with the column values.",
    "Java Integer primary keys and foreign keys map to int; int primitives map to int; BigDecimal maps to decimal; LocalDateTime maps to System.DateTime, with the column assumed to be datetime2.",
    "The JPQL query is translated to T-SQL with the same structure: the outer ShopOrderLines filter, the IN subquery on ShopProductLinks, and the nested IN subquery for the second level. The literals 1 and 3 stay inline, as in the source, and the query takes no parameters.",
    "The query selects the seven columns in the order the caller reads them. The rows are not duplicated, because the translation is a plain IN filter with no joins, as in the JPQL.",
    "Entity files carry a comment with the table name and the key, written with {{schema}} as the schema, since Dapper needs no table annotation.",
    "Entity and query files use fully qualified System.DateTime and no extra usings beyond Dapper and System.Data in the query file, so the files compile under the implicit usings named in the task.",
    "The query runs on the connection as given, with no transaction and no additional Dapper settings."
  ]
}
```