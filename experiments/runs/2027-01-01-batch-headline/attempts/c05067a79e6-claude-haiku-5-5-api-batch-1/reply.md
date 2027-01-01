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
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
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
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema in the [Table] attributes of the entity classes and in the SQL text, as [{{schema}}].[Table]; it is replaced before compilation.",
    "Dapper does not read the [Table] attribute; it is informational only. Column mapping relies on Dapper's default case-insensitive match of column names to property names.",
    "Entity properties are named after the Java fields. Java Integer maps to int, and the Java primary key columns and the columns annotated nullable = false map to non-nullable C# types.",
    "Columns without nullable = false are treated as nullable: Notes maps to string?, and ParentDepartmentId maps to int?.",
    "The Java LocalDateTime maps to DateTime, and BigDecimal maps to decimal. No time-zone conversion is applied; the process and server run in UTC.",
    "The Java boolean fields map to bool, and the SQL columns are assumed to be bit.",
    "The IdClass composite keys and their nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are not translated. Dapper needs no key declaration, and the SQL preserves row identity through the same primary key columns.",
    "The JPQL select of the entity with an IN subquery is translated to a SELECT from ShopOrderLines with a WHERE ... IN (subquery). The subquery joins ShopOrderLines to ShopOrders on CompanyId and OrderId and filters o.CustomerId > 1. Each ShopOrderLine row is returned once, since the outer query does not join.",
    "The JPQL aliases ol, ol2 and o are kept as SQL aliases. The column names and the table names are the ones given in the Java annotations.",
    "FindResult takes only the connection, and the Dapper call passes no parameters. The method returns List<ShopOrderLine>, produced by ToList on the Dapper result.",
    "The query class is named FindResultQuery, so that it does not share a name with the method FindResult. The method keeps the query name.",
    "Dapper's default settings apply: no type handlers, no type maps, and MatchNamesWithUnderscores is false.",
    "The C# raw string literal carries the SQL text. Its T-SQL is valid under the session settings given in the environment description.",
    "The entity and query files use file-scoped namespace Shop, and the implicit usings System, System.Collections.Generic and System.Linq are not repeated. Each file includes the using directives it needs beyond those."
  ]
}
```