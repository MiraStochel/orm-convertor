FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindCorrelatedExistsOverThreeColumns.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCorrelatedExistsOverThreeColumnsQueries
{
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
               ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            WHERE a.[CompanyId] = ol.[CompanyId]
              AND a.[OrderId] = ol.[OrderId]
              AND a.[LineNumber] = ol.[LineNumber])
        """;

    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
        => connection.Query<ShopOrderLine>(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query select ol ... where exists (...) is translated to a T-SQL SELECT over [{{schema}}].[ShopOrderLines] with a correlated EXISTS over [{{schema}}].[ShopOrderLineAllocations] matching on CompanyId, OrderId and LineNumber.",
    "The projected AllocationId of the subquery is dropped, because EXISTS only tests for the presence of a row and its value does not affect the result.",
    "The SQL has no ORDER BY, since the caller does not compare row order.",
    "Each entity class carries a System.ComponentModel.DataAnnotations.Schema.TableAttribute with the table name and Schema = \"{{schema}}\". Dapper does not use this attribute; it is present only to carry the schema placeholder. No Dapper.Contrib dependency is used.",
    "Java composite-key classes (@IdClass nested classes such as CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, since Dapper needs no key class; key handling is left to the SQL and the caller.",
    "Java types are mapped as follows: Integer and int to int, String to string, BigDecimal to decimal, LocalDateTime to DateTime, boolean to bool.",
    "Columns declared nullable in the Java entities or NULL in the schema (ShopCustomer.Notes, ShopOrderLineAllocation.Notes, ShopDepartment.ParentDepartmentId) are mapped to nullable C# types (string?, int?).",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings under the enabled nullable context.",
    "Java's Integer identity and key fields are mapped to non-nullable int, because the database columns are NOT NULL.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQueries, because a static class cannot share the name of its own member method FindCorrelatedExistsOverThreeColumns.",
    "The SQL text is a C# raw string literal; the {{schema}} placeholder is written inside it as required and is replaced before compilation.",
    "Dapper maps result columns to entity properties by name, case-insensitively; the SQL column aliases equal the property names, so no explicit mapping is needed.",
    "Hibernate's managed entities are replaced by plain objects read per row; with the primary key (CompanyId, OrderId, LineNumber) of ShopOrderLines, the EXISTS query yields no duplicate rows, so the row sets match."
  ]
}
```