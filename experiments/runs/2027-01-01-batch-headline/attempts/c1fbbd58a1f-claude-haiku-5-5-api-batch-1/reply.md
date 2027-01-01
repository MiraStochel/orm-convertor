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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = "SELECT ol.ProductId AS ProductId, COUNT(*) AS Lines FROM [{{schema}}].[ShopOrderLines] AS ol GROUP BY ol.ProductId ORDER BY COUNT(*) DESC, ol.ProductId ASC";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not confirmed by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because Dapper needs no composite-key class; the entity classes carry the same key columns as plain properties.",
    "Entity classes carry a System.ComponentModel.DataAnnotations.Schema.Table attribute with the table name and Schema = \"{{schema}}\" to keep the schema mapping; Dapper does not use it for mapping, and property names match column names so no column attributes are needed.",
    "Non-nullable Java Integer id and foreign-key columns map to int; nullable columns (Notes, ParentDepartmentId) map to nullable types; Java primitive int and boolean map to int and bool; Java BigDecimal maps to decimal; LocalDateTime maps to DateTime; String properties that are not nullable are initialised to string.Empty to avoid nullable warnings.",
    "The JPQL projection is translated to SQL over the table ShopOrderLines of schema {{schema}}, grouped by ProductId and ordered by count descending then ProductId ascending, as the JPQL specifies; count(ol) is translated to COUNT(*), which counts the same rows because the entity has no null-ambiguity in this grouping.",
    "Hibernate returns count as Long (bigint); COUNT(*) in SQL Server returns int, so the Lines values in the dynamic rows are int; the values are numerically equal, and the row order is the same.",
    "The query class is named FindResultQuery and its method is FindResult(IDbConnection connection) returning List<dynamic>, since the query returns a projection; the method materialises the rows with Dapper's non-generic Query and ToList.",
    "The table and schema identifiers in the SQL are bracket-quoted as [{{schema}}].[ShopOrderLines] so that the replaced schema name is delimited correctly."
  ]
}
```