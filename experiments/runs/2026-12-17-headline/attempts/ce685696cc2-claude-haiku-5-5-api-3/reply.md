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

FILE: FindGroupingOverAGroupedResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindGroupingOverAGroupedResultQueries
{
    public static List<dynamic> FindGroupingOverAGroupedResult(IDbConnection connection)
    {
        const string sql = """
            SELECT lc.Lines AS Lines, COUNT(*) AS Orders
            FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                  FROM {{schema}}.ShopOrderLines ol
                  GROUP BY ol.CompanyId, ol.OrderId) lc
            WHERE lc.CompanyId > 1
            GROUP BY lc.Lines
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "{{schema}} is written as the schema of every table, in the Table attributes and in the SQL text; it is replaced before compilation.",
    "The entity classes carry a System.ComponentModel.DataAnnotations.Schema.TableAttribute with the schema placeholder; Dapper does not read it, so mapping is by property name matching column name.",
    "Integer primary keys and non-nullable Integer/int columns are mapped to int; the nullable ParentDepartmentId is int?; nullable String Notes is string?; non-nullable String columns are string initialised to string.Empty.",
    "BigDecimal maps to decimal and LocalDateTime maps to DateTime; boolean columns map to bool.",
    "The IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated because Dapper does not need composite-key classes; the composite keys are plain properties on each entity.",
    "The JPQL count(ol) is translated to COUNT(*) in T-SQL; the primary key columns of ShopOrderLines are assumed not null, so the two counts agree.",
    "The JPQL projection is translated to a T-SQL derived table with the same aliases; the outer GROUP BY lc.Lines and the inner WHERE/GROUP BY are kept as in the source.",
    "The query method returns List<dynamic> through connection.Query(sql).ToList(); the implicit usings System, System.Collections.Generic and System.Linq are relied on for List and ToList, as the task states.",
    "The query class name FindGroupingOverAGroupedResultQueries is used because a C# method cannot share the name of its enclosing class.",
    "The query takes no parameters beyond the connection, as the task specifies, and no SQL parameter is needed.",
    "The row order is not preserved by the translation, since the task states that row order is not compared.",
    "No repository, configuration or connection string is produced, as the task specifies."
  ]
}
```