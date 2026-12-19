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

    public record CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }
    }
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

    public record OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }
    }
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

    public record OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }
    }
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

FILE: FindSubqueryWithAJoinAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryWithAJoinAsTheRightSideOfInQuery
{
    public static List<ShopOrderLine> FindSubqueryWithAJoinAsTheRightSideOfIn(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.ProductId IN (
                SELECT ol2.ProductId
                FROM [{{schema}}].[ShopOrderLines] AS ol2
                INNER JOIN [{{schema}}].[ShopOrders] AS o
                    ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
                WHERE o.CustomerId > 1)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer fields without nullable=false are mapped to int?; Integer fields with nullable=false and all @Id Integer fields are mapped to int; String fields without nullable=false are mapped to string?; String fields with nullable=false are mapped to string initialised to string.Empty; BigDecimal to decimal; LocalDateTime to DateTime; boolean to bool; int to int.",
    "The database column types are not given in the input; they are assumed to be compatible with these C# types (for example decimal for UnitPrice, datetime2 for PlacedAt, bit for the boolean columns).",
    "Every table is written as [{{schema}}].[TableName] in the SQL text, with the schema placeholder left for the caller to replace.",
    "The JPQL literal 1 in o.CustomerId > 1 is kept as a literal in the SQL, because the method takes only the connection and no parameter.",
    "The query method is named FindSubqueryWithAJoinAsTheRightSideOfIn, as the query name requires; its enclosing static class is named FindSubqueryWithAJoinAsTheRightSideOfInQuery, because a member cannot carry the name of its enclosing type.",
    "Dapper maps result columns to properties by name, case-insensitively; the SQL selects the seven columns under their property names, so no aliases are needed.",
    "No parameters are passed to Dapper, since the query has no parameters apart from the connection.",
    "The IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as nested public records with get/set properties, so that their value equality corresponds to the Java equals and hashCode; Serializable is dropped because it has no meaning here. Dapper does not use them for mapping.",
    "Entity classes carry no key or column attributes, because Dapper maps by name and needs no key metadata; the composite keys are therefore not enforced by the translated code, which only reads.",
    "The entity classes contain no using directives, because they need none beyond the implicit System namespace.",
    "The JPQL semantics are preserved: the IN subquery is kept as an IN subquery, so rows are returned without deduplication beyond what the database does for the same SQL."
  ]
}
```