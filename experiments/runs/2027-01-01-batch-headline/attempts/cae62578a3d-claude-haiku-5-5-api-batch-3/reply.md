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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.ProductId IN (
            SELECT p.ProductId
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.UnitPrice > 100)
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
  "model": "Claude, made by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps no tables: the table names and the schema {{schema}} appear only in the SQL text of FindResult, as [{{schema}}].[table] references.",
    "The JPA annotations of the entities (@Table, @Column, @Id, @GeneratedValue, nullable) have no Dapper counterpart and are dropped; the entities carry only the properties named after the columns.",
    "The @IdClass key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated into separate classes; Dapper needs no key class, and the composite keys are simply the properties of each entity.",
    "Java Integer columns that are not nullable in the source (primary keys and nullable=false columns) are mapped to int; the nullable Java columns Notes and ParentDepartmentId are mapped to string? and int? respectively. The Java nullable=false String columns are mapped to non-null string with an empty default.",
    "The Java boolean fields map to bool and LocalDateTime maps to DateTime; the Java BigDecimal field maps to decimal.",
    "The JPQL query is translated to an equivalent T-SQL statement: the entity ShopOrderLine selects all seven of its columns from ShopOrderLines, filtered by ProductId IN a subquery over ShopProducts with UnitPrice > 100. The literal 100 is kept as written.",
    "The query class is named FindResultQuery, and its method is named FindResult with the connection as its only parameter, as the caller specifies; the file is named FindResult.cs.",
    "The query passes no parameters to Dapper, because the JPQL has no named or positional parameters.",
    "The column names in the database equal the column names given in the annotations, and the property names of the entities match them case-insensitively, as Dapper requires with its default settings.",
    "The entity files use no using directives, because they need only the implicit usings and the file-scoped namespace Shop."
  ]
}
```