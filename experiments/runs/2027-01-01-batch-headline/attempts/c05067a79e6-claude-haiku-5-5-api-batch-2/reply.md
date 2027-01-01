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
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.ProductId IN (
            SELECT ol2.ProductId
            FROM {{schema}}.ShopOrderLines AS ol2
            INNER JOIN {{schema}}.ShopOrders AS o
                ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
            WHERE o.CustomerId > 1)
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (large language model by Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the properties that map the Java columns; the Java @Table, @Column, @Id, @IdClass and @GeneratedValue annotations have no Dapper counterpart and are not written. Dapper matches properties to result columns by name, and the property names equal the column names.",
    "The nested Java id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are JPA identity plumbing only; they are not translated, because Dapper needs no identity class for composite keys.",
    "C# types follow the Java types: Integer primary keys and Integer columns declared nullable=false become int; Integer without nullable=false (ShopDepartment.ParentDepartmentId) becomes int?; primitive int becomes int; primitive boolean becomes bool; BigDecimal becomes decimal; LocalDateTime becomes DateTime; String with nullable=false becomes string initialised to string.Empty; String without nullable=false (Notes) becomes string?.",
    "The database columns with nullable=false or primary-key role are assumed to contain no NULL values, so that the non-nullable C# types read them without error.",
    "The database types are assumed to be int for the integer columns, decimal for UnitPrice, datetime2 for PlacedAt and bit for the boolean columns; Dapper converts compatible numeric types itself.",
    "The SQL text of FindResult is a direct translation of the JPQL: the outer select reads the ShopOrderLines rows whose ProductId is in the ProductId set of the subquery; the subquery joins ShopOrderLines to ShopOrders on CompanyId and OrderId and keeps rows where CustomerId is greater than 1. No DISTINCT is added, because the outer select has no join and its rows are unique by the primary key (CompanyId, OrderId, LineNumber).",
    "The column list of the outer select is explicit and follows the order given in the caller's specification (CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice), instead of ol.*, so that the mapped columns are exactly those of the entity.",
    "The query class is named FindResultQuery, because a C# member may not have the same name as its enclosing type; the method keeps the query name FindResult. The file is named FindResult.cs.",
    "The table references are written as {{schema}}.ShopOrderLines and {{schema}}.ShopOrders without brackets; the placeholder is replaced by a plain schema name before compilation.",
    "FindResult takes no parameters, so Dapper is called without an anonymous parameter object; the result is materialised with ToList().",
    "The entity classes contain no using directives, because they need none beyond the implicit System namespace; the query file declares the using directives for Dapper and System.Data.",
    "Dapper runs with default settings: no type handlers are registered and name matching is case-insensitive, as the default of DefaultTypeMap applies."
  ]
}
```